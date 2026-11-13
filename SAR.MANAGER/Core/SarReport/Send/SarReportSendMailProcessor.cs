using ACS.EFMODEL.DataModels;
using ACS.Filter;
using Inventec.Common.Logging;
using Inventec.Core;
using Newtonsoft.Json.Linq;
using SAR.EFMODEL.DataModels;
using SAR.MANAGER.Base;
using SAR.MANAGER.Config;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;

namespace SAR.MANAGER.Core.SarReport.Send
{
    /// <summary>
    /// Gui thu kem tep bao cao toi tung nguoi nhan sau khi da luu danh sach nguoi nhan thanh cong.
    /// Moi loi phat sinh o day chi sinh thong bao + ghi nhat ky, khong lam that bai thao tac Gui bao cao.
    /// </summary>
    class SarReportSendMailProcessor : BeanObjectBase
    {
        internal const string SKIP_REASON__NO_EMAIL = "NO_EMAIL";
        internal const string SKIP_REASON__REPORT_NOT_DONE = "REPORT_NOT_DONE";
        internal const string SKIP_REASON__FILE_NOT_FOUND = "FILE_NOT_FOUND";
        internal const string SKIP_REASON__FILE_TOO_LARGE = "FILE_TOO_LARGE";
        internal const string SKIP_REASON__MAIL_SERVER_ERROR = "MAIL_SERVER_ERROR";

        private const int MAX_LENGTH__LOGINNAME = 50;
        private const int MAX_LENGTH__EMAIL = 200;
        private const int MAX_LENGTH__ERROR_CONTENT = 2000;
        private const int MAX_LENGTH__ATTACH_FILE_NAME = 500;

        private SAR_REPORT report;
        private string senderLoginname;
        private string senderEmail;
        private string attachFileName;
        private long? attachFileSize;
        private long sendTime;
        private List<SAR_REPORT_MAIL_LOG> logs = new List<SAR_REPORT_MAIL_LOG>();

        internal SarReportSendMailProcessor(CommonParam param)
            : base(param)
        {
        }

        /// <param name="data">Ban ghi bao cao da duoc luu danh sach nguoi nhan (day du thong tin REPORT_STT_ID, REPORT_URL, REPORT_NAME)</param>
        internal void Run(SAR_REPORT data)
        {
            try
            {
                if (data == null || !SendMailCFG.IsEnable)
                {
                    return;
                }

                if (!SendMailCFG.IsSmtpConfigured)
                {
                    LogSystem.Warn("Da bat gui bao cao qua email nhung khoa SAR.SendMail trong Web.config chua khai bao du may chu thu, cong, hop thu gui.");
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.SarReport_SendMail__ChuaKhaiBaoCauHinhMayChuThu);
                    return;
                }

                this.report = data;
                this.senderLoginname = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                this.sendTime = long.Parse(DateTime.Now.ToString("yyyyMMddHHmmss"));

                List<string> receivers = ParseReceivers(data.JSON_READER);
                if (receivers.Count == 0)
                {
                    return;
                }

                List<string> loginnames = new List<string>(receivers);
                if (!String.IsNullOrWhiteSpace(senderLoginname))
                {
                    loginnames.Add(senderLoginname);
                }
                Dictionary<string, ACS_USER> dicUser = GetAcsUsers(loginnames);

                ACS_USER sender = null;
                if (!String.IsNullOrWhiteSpace(senderLoginname))
                {
                    dicUser.TryGetValue(senderLoginname.ToLower(), out sender);
                }
                //Nguoi gui chua khai email van gui thu, chi bo dia chi tra loi; khong chan, khong canh bao
                this.senderEmail = sender != null && !String.IsNullOrWhiteSpace(sender.EMAIL) ? sender.EMAIL.Trim() : null;

                if (data.REPORT_STT_ID != IMSys.DbConfig.SAR_RS.SAR_REPORT_STT.ID__HT)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.SarReport_SendMail__BaoCaoChuaHoanThanh);
                    AddSkipLogs(receivers, dicUser, SKIP_REASON__REPORT_NOT_DONE, null);
                    return;
                }

                byte[] fileContent = GetReportFile(data);
                this.attachFileName = MakeAttachFileName(data);
                if (fileContent == null || fileContent.Length == 0)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.SarReport_SendMail__KhongLayDuocTepBaoCao);
                    AddSkipLogs(receivers, dicUser, SKIP_REASON__FILE_NOT_FOUND, null);
                    return;
                }

                this.attachFileSize = fileContent.LongLength;
                if (fileContent.LongLength > SendMailCFG.MaxAttachSizeInByte)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.SarReport_SendMail__TepVuotDungLuongChoPhep);
                    AddSkipLogs(receivers, dicUser, SKIP_REASON__FILE_TOO_LARGE, null);
                    return;
                }

                List<string> noEmailReceivers = new List<string>();
                List<KeyValuePair<string, string>> emailReceivers = new List<KeyValuePair<string, string>>();
                foreach (string loginname in receivers)
                {
                    ACS_USER user = null;
                    dicUser.TryGetValue(loginname.ToLower(), out user);
                    if (user != null && !String.IsNullOrWhiteSpace(user.EMAIL))
                    {
                        emailReceivers.Add(new KeyValuePair<string, string>(loginname, user.EMAIL.Trim()));
                    }
                    else
                    {
                        noEmailReceivers.Add(loginname);
                        AddLog(loginname, null, false, SKIP_REASON__NO_EMAIL, null);
                    }
                }

                List<string> failedReceivers = SendMails(emailReceivers, sender, fileContent);

                int successCount = emailReceivers.Count - failedReceivers.Count;
                if (successCount > 0)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.SarReport_SendMail__GuiThanhCong, successCount.ToString());
                }
                if (noEmailReceivers.Count > 0)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.SarReport_SendMail__NguoiNhanChuaKhaiBaoEmail, String.Join(", ", noEmailReceivers));
                }
                if (failedReceivers.Count > 0)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.SarReport_SendMail__GuiThatBai, String.Join(", ", failedReceivers));
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            finally
            {
                SaveLogs();
            }
        }

        /// <summary>
        /// Gui tung thu rieng cho tung nguoi nhan, tra ve danh sach tai khoan gui that bai
        /// </summary>
        private List<string> SendMails(List<KeyValuePair<string, string>> emailReceivers, ACS_USER sender, byte[] fileContent)
        {
            List<string> failedReceivers = new List<string>();
            if (emailReceivers.Count == 0)
            {
                return failedReceivers;
            }

            //Ten hien thi lay tu cau hinh (truong 7 cua SAR.SendMail), khong lay ho ten nguoi thuc hien
            string displayName = SendMailCFG.SmtpDisplayName;
            string senderName = sender != null && !String.IsNullOrWhiteSpace(sender.USERNAME) ? sender.USERNAME.Trim() : senderLoginname;
            string subject = String.Format("[Báo cáo] {0}", report.REPORT_NAME);
            string body = new StringBuilder()
                .AppendLine(String.Format("Người gửi: {0} ({1})", senderName, senderLoginname))
                .AppendLine(String.Format("Báo cáo: {0}", report.REPORT_NAME))
                .AppendLine()
                .AppendLine("Tệp báo cáo được đính kèm theo thư này.")
                .ToString();

            MailAddress replyTo = null;
            if (!String.IsNullOrWhiteSpace(senderEmail))
            {
                try
                {
                    replyTo = new MailAddress(senderEmail);
                }
                catch (FormatException)
                {
                    LogSystem.Warn(String.Format("Email nguoi gui khong dung dinh dang, bo dia chi tra loi. SENDER={0}", senderLoginname));
                }
            }

            // Dich vu chay .NET 4.5 mac dinh chi bat TLS 1.0; may chu thu hien nay (vd Gmail) yeu cau TLS 1.2
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;

            using (SmtpClient client = new SmtpClient(SendMailCFG.SmtpHost, SendMailCFG.SmtpPort))
            {
                client.EnableSsl = SendMailCFG.SmtpEnableSsl;
                client.DeliveryMethod = SmtpDeliveryMethod.Network;
                client.UseDefaultCredentials = false;
                if (!String.IsNullOrEmpty(SendMailCFG.SmtpPassword))
                {
                    client.Credentials = new NetworkCredential(SendMailCFG.SmtpUserName, SendMailCFG.SmtpPassword);
                }

                foreach (var receiver in emailReceivers)
                {
                    try
                    {
                        using (MailMessage mail = new MailMessage())
                        using (MemoryStream attachStream = new MemoryStream(fileContent))
                        {
                            mail.From = String.IsNullOrWhiteSpace(displayName)
                                ? new MailAddress(SendMailCFG.SmtpUserName)
                                : new MailAddress(SendMailCFG.SmtpUserName, displayName, Encoding.UTF8);
                            if (replyTo != null)
                            {
                                mail.ReplyToList.Add(replyTo);
                            }
                            mail.To.Add(new MailAddress(receiver.Value));
                            mail.Subject = subject;
                            mail.SubjectEncoding = Encoding.UTF8;
                            mail.Body = body;
                            mail.BodyEncoding = Encoding.UTF8;
                            mail.IsBodyHtml = false;

                            Attachment attachment = new Attachment(attachStream, attachFileName);
                            attachment.NameEncoding = Encoding.UTF8;
                            mail.Attachments.Add(attachment);

                            client.Send(mail);
                        }
                        AddLog(receiver.Key, receiver.Value, true, null, null);
                    }
                    catch (Exception ex)
                    {
                        // Khong ghi thong tin dang nhap hop thu vao nhat ky; chi ghi mo ta loi may chu thu tra ve
                        LogSystem.Warn(String.Format("Gui email bao cao that bai. REPORT_ID={0}, RECEIVER={1}. {2}", report.ID, receiver.Key, ex.Message));
                        failedReceivers.Add(receiver.Key);
                        AddLog(receiver.Key, receiver.Value, false, SKIP_REASON__MAIL_SERVER_ERROR, GetErrorContent(ex));
                    }
                }
            }
            return failedReceivers;
        }

        /// <summary>
        /// JSON_READER la danh sach ten dang nhap nguoi nhan do may tram gui len.
        /// Chap nhan mang chuoi, mang doi tuong co truong LOGINNAME, hoac chuoi phan tach boi , ; |
        /// </summary>
        internal static List<string> ParseReceivers(string jsonReader)
        {
            List<string> result = new List<string>();
            if (String.IsNullOrWhiteSpace(jsonReader))
            {
                return result;
            }

            string text = jsonReader.Trim();
            try
            {
                if (text.StartsWith("["))
                {
                    foreach (JToken token in JArray.Parse(text))
                    {
                        if (token.Type == JTokenType.Object)
                        {
                            JToken value = ((JObject)token).Properties()
                                .Where(p => String.Equals(p.Name, "LOGINNAME", StringComparison.OrdinalIgnoreCase))
                                .Select(p => p.Value)
                                .FirstOrDefault();
                            if (value != null) result.Add(value.ToString());
                        }
                        else if (token.Type != JTokenType.Null)
                        {
                            result.Add(token.ToString());
                        }
                    }
                }
                else
                {
                    result.AddRange(text.Split(new char[] { ',', ';', '|' }));
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error("Khong doc duoc danh sach nguoi nhan tu JSON_READER: " + jsonReader);
                LogSystem.Error(ex);
            }

            return result
                .Select(o => o != null ? o.Trim().Trim('"') : null)
                .Where(o => !String.IsNullOrWhiteSpace(o))
                .GroupBy(o => o.ToLower())
                .Select(g => g.First())
                .ToList();
        }

        private Dictionary<string, ACS_USER> GetAcsUsers(List<string> loginnames)
        {
            Dictionary<string, ACS_USER> result = new Dictionary<string, ACS_USER>();
            try
            {
                AcsUserFilter filter = new AcsUserFilter();
                filter.LOGINNAMEs = loginnames.Distinct().ToList();
                // Dung CommonParam rieng de thong bao cua ACS khong lan vao ket qua tra ve may tram
                CommonParam acsParam = new CommonParam();
                var ro = ApiConsumerStore.AcsConsumer.Get<Inventec.Core.ApiResultObject<List<ACS_USER>>>("/api/AcsUser/Get", acsParam, filter);
                if (ro != null && ro.Data != null)
                {
                    foreach (ACS_USER user in ro.Data)
                    {
                        if (user != null && !String.IsNullOrWhiteSpace(user.LOGINNAME))
                        {
                            result[user.LOGINNAME.Trim().ToLower()] = user;
                        }
                    }
                }
                else
                {
                    LogSystem.Warn("Khong lay duoc thong tin tai khoan tu ACS." + LogUtil.TraceData("loginnames", loginnames));
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return result;
        }

        /// <summary>
        /// Lay dung tep ma chuc nang Tai ve (SarReport/GetFile) dang dung: file tren FSS theo REPORT_URL
        /// </summary>
        private byte[] GetReportFile(SAR_REPORT data)
        {
            try
            {
                if (String.IsNullOrWhiteSpace(data.REPORT_URL))
                {
                    return null;
                }
                using (MemoryStream stream = Inventec.Fss.Client.FileDownload.GetFile(data.REPORT_URL))
                {
                    return stream != null ? stream.ToArray() : null;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        private static string MakeAttachFileName(SAR_REPORT data)
        {
            string extension = "";
            string urlFileName = "";
            try
            {
                if (!String.IsNullOrWhiteSpace(data.REPORT_URL))
                {
                    string path = data.REPORT_URL.Split('?')[0].Replace('\\', '/');
                    urlFileName = path.Substring(path.LastIndexOf('/') + 1);
                    extension = Path.GetExtension(urlFileName);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }

            string name = !String.IsNullOrWhiteSpace(data.REPORT_NAME) ? data.REPORT_NAME.Trim() : Path.GetFileNameWithoutExtension(urlFileName);
            if (String.IsNullOrWhiteSpace(name))
            {
                name = !String.IsNullOrWhiteSpace(data.REPORT_CODE) ? data.REPORT_CODE : "BaoCao";
            }
            foreach (char c in Path.GetInvalidFileNameChars())
            {
                name = name.Replace(c, '_');
            }
            return name + extension;
        }

        private void AddSkipLogs(List<string> receivers, Dictionary<string, ACS_USER> dicUser, string reasonCode, string errorContent)
        {
            foreach (string loginname in receivers)
            {
                ACS_USER user = null;
                dicUser.TryGetValue(loginname.ToLower(), out user);
                string email = user != null && !String.IsNullOrWhiteSpace(user.EMAIL) ? user.EMAIL.Trim() : null;
                AddLog(loginname, email, false, reasonCode, errorContent);
            }
        }

        private void AddLog(string receiverLoginname, string receiverEmail, bool isSuccess, string reasonCode, string errorContent)
        {
            SAR_REPORT_MAIL_LOG log = new SAR_REPORT_MAIL_LOG();
            log.REPORT_ID = report.ID;
            log.SENDER_LOGINNAME = Cut(senderLoginname, MAX_LENGTH__LOGINNAME) ?? "";
            log.SENDER_EMAIL = Cut(senderEmail, MAX_LENGTH__EMAIL);
            log.RECEIVER_LOGINNAME = Cut(receiverLoginname, MAX_LENGTH__LOGINNAME);
            log.RECEIVER_EMAIL = Cut(receiverEmail, MAX_LENGTH__EMAIL);
            log.SEND_TIME = sendTime;
            log.IS_SUCCESS = (short)(isSuccess ? 1 : 0);
            log.SKIP_REASON_CODE = reasonCode;
            log.ERROR_CONTENT = Cut(errorContent, MAX_LENGTH__ERROR_CONTENT);
            log.ATTACH_FILE_NAME = Cut(attachFileName, MAX_LENGTH__ATTACH_FILE_NAME);
            log.ATTACH_FILE_SIZE = attachFileSize;
            logs.Add(log);
        }

        private void SaveLogs()
        {
            try
            {
                if (logs.Count > 0 && !DAOWorker.SarReportMailLogDAO.CreateList(logs))
                {
                    LogSystem.Error("Ghi nhat ky gui email bao cao that bai." + LogUtil.TraceData("logs", logs));
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        private static string GetErrorContent(Exception ex)
        {
            StringBuilder sb = new StringBuilder();
            Exception e = ex;
            while (e != null)
            {
                if (sb.Length > 0) sb.Append(" | ");
                sb.Append(e.Message);
                e = e.InnerException;
            }
            return sb.ToString();
        }

        private static string Cut(string value, int maxLength)
        {
            if (value == null) return null;
            // Cot VARCHAR2 tinh theo BYTE, tieng Viet UTF-8 co the chiem toi 3 byte/ky tu
            while (Encoding.UTF8.GetByteCount(value) > maxLength)
            {
                value = value.Substring(0, value.Length - 1);
            }
            return value;
        }
    }
}
