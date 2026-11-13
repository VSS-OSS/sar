using System;
using System.Configuration;

namespace SAR.MANAGER.Config
{
    /// <summary>
    /// Cau hinh gui bao cao qua email, doc tu 1 khoa SAR.SendMail trong Web.config cua dich vu
    /// (SAR khong co bang cau hinh rieng; khong dua tham so may chu thu vao bang cau hinh vi may tram tai ca bang ve).
    /// Gia tri gom cac truong cach nhau boi dau |, theo thu tu:
    /// Bat/tat | Nguong tep dinh kem (MB) | May chu thu | Cong | Ma hoa ket noi | Hop thu gui | Ten hien thi | Mat khau
    /// vd: 1|10|smtp.gmail.com|587|1|hopthu@example.com|He thong bao cao|matkhau
    /// Mat khau dat cuoi cung de duoc phep chua dau |
    /// </summary>
    class SendMailCFG
    {
        private const string SEND_MAIL_KEY = "SAR.SendMail";
        private const char SEPARATOR = '|';
        private const long DEFAULT_MAX_ATTACH_SIZE_MB = 10;

        private const int FIELD_COUNT = 8;
        private const int INDEX__ENABLE = 0;
        private const int INDEX__MAX_ATTACH_SIZE_MB = 1;
        private const int INDEX__HOST = 2;
        private const int INDEX__PORT = 3;
        private const int INDEX__ENABLE_SSL = 4;
        private const int INDEX__USERNAME = 5;
        private const int INDEX__DISPLAY_NAME = 6;
        private const int INDEX__PASSWORD = 7;

        /// <summary>
        /// 1: bat; 0, de trong hoac khong khai bao khoa: tat
        /// </summary>
        internal static bool IsEnable
        {
            get
            {
                return GetField(INDEX__ENABLE) == "1";
            }
        }

        /// <summary>
        /// De trong hoac khai sai thi lay mac dinh 10 MB
        /// </summary>
        internal static long MaxAttachSizeInByte
        {
            get
            {
                long mb = DEFAULT_MAX_ATTACH_SIZE_MB;
                string value = GetField(INDEX__MAX_ATTACH_SIZE_MB);
                long parsed;
                if (!String.IsNullOrWhiteSpace(value) && long.TryParse(value, out parsed) && parsed > 0)
                {
                    mb = parsed;
                }
                return mb * 1024 * 1024;
            }
        }

        internal static string SmtpHost { get { return GetField(INDEX__HOST); } }

        internal static int SmtpPort
        {
            get
            {
                int port;
                return int.TryParse(GetField(INDEX__PORT), out port) ? port : 0;
            }
        }

        internal static bool SmtpEnableSsl { get { return GetField(INDEX__ENABLE_SSL) == "1"; } }

        internal static string SmtpUserName { get { return GetField(INDEX__USERNAME); } }

        /// <summary>
        /// Ten hien thi cua hop thu gui tren moi thu; de trong thi chi hien dia chi hop thu
        /// </summary>
        internal static string SmtpDisplayName { get { return GetField(INDEX__DISPLAY_NAME); } }

        internal static string SmtpPassword { get { return GetField(INDEX__PASSWORD); } }

        /// <summary>
        /// Da khai bao du tham so may chu thu hay chua (mat khau co the de trong neu may chu cho phep gui khong xac thuc)
        /// </summary>
        internal static bool IsSmtpConfigured
        {
            get
            {
                return !String.IsNullOrWhiteSpace(SmtpHost)
                    && SmtpPort > 0
                    && !String.IsNullOrWhiteSpace(SmtpUserName);
            }
        }

        /// <summary>
        /// Lay truong thu index cua khoa SAR.SendMail; khong co khoa hoac thieu truong thi tra ve null
        /// </summary>
        private static string GetField(int index)
        {
            string value = ConfigurationManager.AppSettings[SEND_MAIL_KEY];
            if (value == null)
            {
                return null;
            }
            string[] fields = value.Split(new char[] { SEPARATOR }, FIELD_COUNT);
            return index < fields.Length ? fields[index].Trim() : null;
        }
    }
}
