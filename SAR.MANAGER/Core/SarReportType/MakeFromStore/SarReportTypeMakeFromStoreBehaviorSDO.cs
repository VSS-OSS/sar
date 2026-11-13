using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using Inventec.Fss.Client;
using Inventec.Fss.Utility;
using SAR.EFMODEL.DataModels;
using SAR.Filter;
using SAR.MANAGER.Base;
using SAR.MANAGER.Core.Check;
using SAR.MANAGER.Core.SarReportTemplate;
using SAR.MANAGER.Core.SarReportTemplate.Get;
using SAR.MANAGER.Core.SarReportType.Get;
using SAR.MANAGER.Core.SarRetyFofi;
using SAR.MANAGER.Core.SarRetyFofi.Get;
using SAR.SDO;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;

namespace SAR.MANAGER.Core.SarReportType.MakeFromStore
{
    class SarReportTypeMakeFromStoreBehaviorSDO : BeanObjectBase, ISarReportTypeMakeFromStore
    {
        SarReportTypeMakeFromStoreSDO entity;
        List<FileUploadInfo> fileUploadInfos;
        internal SarReportTypeMakeFromStoreBehaviorSDO(CommonParam param, SarReportTypeMakeFromStoreSDO data)
            : base(param)
        {
            entity = data;
        }

        bool ISarReportTypeMakeFromStore.Run()
        {
            bool result = false;
            SAR_REPORT_TYPE reportType = null;
            SAR_REPORT_TEMPLATE template = null;
            try
            {
                if (Check())
                {
                    // Run SqlScript khoi tao loai bao cao, mau bao cao, dieu kien loc
                    if (!this.RunSqlScript(entity.SqlScript))
                    {
                        return false;
                    }

                    // Lấy dữ liệu SarReportType theo ReportTypeCode truyền lên
                    if (!this.MakeReportTypeByCode(entity.ReportTypeCode, ref reportType))
                    {
                        return false;
                    }

                    //Từ SarReportType lấy ra SarReportTemplate
                    if (!this.MakeReportTemplate(reportType.ID, ref template))
                    {
                        throw new Exception();
                    }

                    //Cập nhật SarReportType:
                    //Description = ApiData.Description
                    //DllCode = ‘TKB00000’
                    if (!this.UpdateReportType(reportType, entity.Description))
                    {
                        throw new Exception();
                    }

                    //Lấy file template từ StoreTemplateUrl (link tải file từ chợ):
                    // Lưu tệp lấy được vào FSS
                    if (!this.UploadFile(entity, reportType, template))
                    {
                        throw new Exception();
                    }

                    //Cập nhật lại thông tin REPORT_TEMPLATE_URL của SarReportTemplate:
                    if (!this.UpdateReportTemplate(reportType, template))
                    {
                        throw new Exception();
                    }
                    result = true;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                result = false;
                this.RollbackData(reportType, template);
                return false;
            }
            return result;
        }

        private bool RunSqlScript(String SqlScript)
        {
            bool result = false;
            try
            {
                string script = String.Format("{0}{1}{2}", "BEGIN", SqlScript, "END;");
                result = Base.DAOWorker.SqlDAO.Execute(script);
                if (!result)
                {
                    SAR.MANAGER.Base.BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.SarReportType_DAOMakeFromStoreRunScriptThatBai);
                    SAR.MANAGER.Base.MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.SarReportType_DAOMakeFromStoreRunScriptThatBai);
                    return false;
                }
            }
            catch (Exception ex)
            {
                param.HasException = true;
                SAR.MANAGER.Base.BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.SarReportType_DAOMakeFromStoreRunScriptThatBai);
                SAR.MANAGER.Base.MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.SarReportType_DAOMakeFromStoreRunScriptThatBai);
                Inventec.Common.Logging.LogSystem.Error(ex);
                return false;
            }
            return result;
        }

        private bool MakeReportTypeByCode(String ReportTypeCode, ref SAR_REPORT_TYPE result)
        {
            bool valid = true;
            try
            {
                result = DAOWorker.SarReportTypeDAO.GetByCode(ReportTypeCode, new SarReportTypeFilterQuery().Query());
                if (result == null)
                {
                    SAR.MANAGER.Base.MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.SarReportType_MaBaoCaoKhongChinhXac);
                    return false;
                }
            }
            catch (Exception ex)
            {
                param.HasException = true;
                SAR.MANAGER.Base.MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.SarReportType_MaBaoCaoKhongChinhXac);
                Inventec.Common.Logging.LogSystem.Error(ex);
                return false;
            }
            return valid;
        }

        private bool MakeReportTemplate(long reportTypeId, ref SAR_REPORT_TEMPLATE template)
        {
            bool valid = true;
            try
            {
                SarReportTemplateFilterQuery filter = new SarReportTemplateFilterQuery();
                filter.REPORT_TYPE_ID = reportTypeId;
                List<SAR_REPORT_TEMPLATE> listData = new SarReportTemplateBO().Get<List<SAR_REPORT_TEMPLATE>>(filter);
                if (!IsNotNullOrEmpty(listData))
                {
                    SAR.MANAGER.Base.MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.SarReportTemplate_KhongTaoDuocMauBaoCao);
                    return false;
                }
                template = listData.FirstOrDefault();
            }
            catch (Exception ex)
            {
                param.HasException = true;
                SAR.MANAGER.Base.MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.SarReportTemplate_KhongTaoDuocMauBaoCao);
                Inventec.Common.Logging.LogSystem.Error(ex);
                return false;
            }
            return valid;
        }

        private bool Check()
        {
            bool result = true;
            try
            {
                result = result && SarReportTypeCheckVerifyValidData.Verify(param, entity);
                result = result && SarReportTypeCheckVerifyExistsCode.Verify(param, entity.ReportTypeCode, null);
            }
            catch (Exception ex)
            {
                param.HasException = true;
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        private bool UpdateReportType(SAR_REPORT_TYPE reportType, string Description)
        {
            bool valid = true;
            try
            {
                reportType.DESCRIPTION = Description;
                reportType.DLL_CODE = "TKB00000";


                if (!DAOWorker.SarReportTypeDAO.Update(reportType))
                {
                    SAR.MANAGER.Base.MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.SarReportType_CapNhatBaoCaoThatBai);
                    return false;
                }

            }
            catch (Exception ex)
            {
                param.HasException = true;
                SAR.MANAGER.Base.MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.SarReportType_CapNhatBaoCaoThatBai);
                Inventec.Common.Logging.LogSystem.Error(ex);
                return false;
            }
            return valid;
        }

        private  bool UploadFile(SarReportTypeMakeFromStoreSDO entity, SAR_REPORT_TYPE reportType, SAR_REPORT_TEMPLATE temp)
        {
            bool success = false;
            try
            {
                //var fileDowload = FileDownload.GetFile(entity.StoreTemplateUrl, BaseUriStore.GetFssUri);
                //string file = System.IO.Path.GetFileName(entity.StoreTemplateUrl);
                Stream fileDowload = null;
                //WebClient cln = new WebClient();
                using (var client = new WebClient())
                {
                    fileDowload = client.OpenRead(entity.StoreTemplateUrl);
                }
                //var fileDowload = cln.OpenRead(entity.StoreTemplateUrl);
                if (fileDowload == null)
                {
                    SAR.MANAGER.Base.MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.SarReportTemplate_TepMauBaoCaoKhongTonTai);
                    return false;
                }

                List<FileHolder> fileHolders = new List<FileHolder>();

                FileHolder file = new FileHolder();
                string extension = ".xlsx";
                file.FileName = reportType.REPORT_TYPE_CODE + "_" + reportType.REPORT_TYPE_NAME + "_" + temp.REPORT_TEMPLATE_CODE + "_" + temp.REPORT_TEMPLATE_NAME + extension;
                file.Content = new System.IO.MemoryStream();
                fileDowload.CopyTo(file.Content);
                file.Content.Position = 0;
                fileHolders.Add(file);

                fileUploadInfos = FileUpload.UploadFile(ManagerConstant.DSS_CLIENT_CODE, FileStoreLocation.REPORT_TEMPLATE, fileHolders, true);
                if (fileUploadInfos != null && fileUploadInfos.Count > 0)
                {
                    success = true;
                }

            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }

            return success;
        }

        public bool UpdateReportTemplate(SAR_REPORT_TYPE reportType, SAR_REPORT_TEMPLATE temp)
        {
            bool valid = true;
            try
            {
                string extension = System.IO.Path.GetExtension(fileUploadInfos[0].OriginalName);
                string originalName = reportType.REPORT_TYPE_CODE + "_" + reportType.REPORT_TYPE_NAME + "_" + temp.REPORT_TEMPLATE_CODE + "_" + temp.REPORT_TEMPLATE_NAME + extension;
                temp.REPORT_TEMPLATE_URL = "{\"FILE_NAME\":\"" + originalName + "\",\"URL\":\"" + fileUploadInfos[0].Url.Replace("\\", "\\\\") + "\",\"EXTENSION\":\"" + temp.EXTENSION_RECEIVE + "\"}";
                temp.REPORT_TEMPLATE_URL = temp.REPORT_TEMPLATE_URL.Replace("\\", "\\\\");
                Mapper.CreateMap<SAR_REPORT_TEMPLATE, SAR_REPORT_TEMPLATE>();
                var raw = Mapper.Map<SAR_REPORT_TEMPLATE, SAR_REPORT_TEMPLATE>(temp);
                valid = DAOWorker.SarReportTemplateDAO.Update(raw);
                Mapper.CreateMap<SAR_REPORT_TEMPLATE, SarReportTemplateSDO>();
                temp = Mapper.Map<SAR_REPORT_TEMPLATE, SarReportTemplateSDO>(raw);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return false;
            }
            return valid;
        }

        private List<SAR_RETY_FOFI> MakeRetyFofi(long? reportTypeId)
        {
            List<SAR_RETY_FOFI> lstRetyFofi = null;
            try 
	        {	        
		        SarRetyFofiFilterQuery filter = new SarRetyFofiFilterQuery();
                filter.REPORT_TYPE_ID = reportTypeId;
                lstRetyFofi = new SarRetyFofiBO().Get<List<SAR_RETY_FOFI>>(filter);
	        }
	        catch (Exception ex)
	        {
                Inventec.Common.Logging.LogSystem.Error(ex);
		        throw;
	        }
            return lstRetyFofi;
        }


        private void RollbackData(SAR_REPORT_TYPE reportType, SAR_REPORT_TEMPLATE template)
        {
            try
            {
                if (template != null)
                    {
                        if (!DAOWorker.SarReportTemplateDAO.Truncate(template))
                        {
                            LogSystem.Warn("Rollback du lieu SAR_REPORT_TEMPLATE that bai, can kiem tra lai." + LogUtil.TraceData("SAR_REPORT_TEMPLATE", template));
                        }
                    }
                if (reportType != null)
	            {
                    List<SAR_RETY_FOFI> lstRetyFofi = MakeRetyFofi(reportType.ID);
                    if (lstRetyFofi != null && lstRetyFofi.Count > 0)
	                {
		                if (!DAOWorker.SarRetyFofiDAO.TruncateList(lstRetyFofi))
                        {
                            LogSystem.Warn("Rollback du lieu SAR_RETY_FOFI that bai, can kiem tra lai." + LogUtil.TraceData("SAR_RETY_FOFI", lstRetyFofi));
                        }
	                }

                    if (!DAOWorker.SarReportTypeDAO.Truncate(reportType))
                    {
                        LogSystem.Warn("Rollback du lieu SAR_REPORT_TYPE that bai, can kiem tra lai." + LogUtil.TraceData("SAR_REPORT_TYPE", reportType));
                    }
	            }
                
            }
            catch (Exception)
            {
                
                throw;
            }
        }
    }
}
