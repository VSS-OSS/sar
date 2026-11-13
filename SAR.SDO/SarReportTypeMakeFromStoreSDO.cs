using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SAR.SDO
{
    public class SarReportTypeMakeFromStoreSDO
    {
        public string ReportTypeCode
        {
            get;
            set;
        }

        public string SqlScript
        {
            get;
            set;
        }

        public string Description
        {
            get;
            set;
        }

        public string ReportTypeName
        {
            get;
            set;
        }

        public string StoreTemplateUrl
        {
            get;
            set;
        }
    }
}
