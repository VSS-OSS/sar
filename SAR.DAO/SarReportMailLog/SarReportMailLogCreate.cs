using SAR.DAO.Base;
using SAR.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace SAR.DAO.SarReportMailLog
{
    partial class SarReportMailLogCreate : EntityBase
    {
        public SarReportMailLogCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<SAR_REPORT_MAIL_LOG>();
        }

        private BridgeDAO<SAR_REPORT_MAIL_LOG> bridgeDAO;

        public bool Create(SAR_REPORT_MAIL_LOG data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<SAR_REPORT_MAIL_LOG> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
