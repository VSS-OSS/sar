using Inventec.Core;
using SAR.EFMODEL.DataModels;
using SAR.SDO;
using System;
using System.Collections.Generic;

namespace SAR.MANAGER.Core.Check
{
    class SarReportTypeCheckVerifyValidData
    {
        internal static bool Verify(CommonParam param, SAR_REPORT_TYPE data)
        {
            bool result = true;
            try
            {
                if (data == null) throw new ArgumentNullException("data");
            }
            catch (ArgumentNullException ex)
            {
                SAR.MANAGER.Base.BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__ThieuThongTinBatBuoc);
                Inventec.Common.Logging.LogSystem.Warn(ex);
                result = false;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
                param.HasException = true;
            }
            return result;
        }

        internal static bool Verify(CommonParam param, List<SAR_REPORT_TYPE> datas)
        {
            bool result = true;
            try
            {
                if (datas == null) throw new ArgumentNullException("datas");
                foreach (var data in datas)
                {

                }
            }
            catch (ArgumentNullException ex)
            {
                SAR.MANAGER.Base.BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__ThieuThongTinBatBuoc);
                Inventec.Common.Logging.LogSystem.Warn(ex);
                result = false;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
                param.HasException = true;
            }
            return result;
        }

        internal static bool Verify(CommonParam param, SarReportTypeMakeFromStoreSDO data)
        {
            bool result = true;
            try
            {
                if (data == null) throw new ArgumentNullException("data");
                if (String.IsNullOrEmpty(data.ReportTypeCode)) throw new ArgumentNullException("ReportTypeCode");
                if (String.IsNullOrEmpty(data.SqlScript)) throw new ArgumentNullException("SqlScript");
                if (String.IsNullOrEmpty(data.ReportTypeName)) throw new ArgumentNullException("ReportTypeName");
                if (String.IsNullOrEmpty(data.StoreTemplateUrl)) throw new ArgumentNullException("StoreTemplateUrl");
            }
            catch (ArgumentNullException ex)
            {
                SAR.MANAGER.Base.BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__ThieuThongTinBatBuoc);
                Inventec.Common.Logging.LogSystem.Warn(ex);
                result = false;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
                param.HasException = true;
            }
            return result;
        }
    }
}
