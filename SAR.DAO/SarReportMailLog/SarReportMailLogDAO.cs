using SAR.EFMODEL.DataModels;
using Inventec.Common.Repository;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace SAR.DAO.SarReportMailLog
{
    public partial class SarReportMailLogDAO : EntityBase
    {
        private SarReportMailLogCreate CreateWorker
        {
            get
            {
                return (SarReportMailLogCreate)Worker.Get<SarReportMailLogCreate>();
            }
        }

        public bool Create(SAR_REPORT_MAIL_LOG data)
        {
            bool result = false;
            try
            {
                result = CreateWorker.Create(data);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        public bool CreateList(List<SAR_REPORT_MAIL_LOG> listData)
        {
            bool result = false;
            try
            {
                result = CreateWorker.CreateList(listData);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }
    }
}
