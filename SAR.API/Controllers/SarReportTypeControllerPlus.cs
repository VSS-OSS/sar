using Inventec.Core;
using SAR.API.Base;
using SAR.EFMODEL.DataModels;
using SAR.MANAGER.Manager;
using SAR.SDO;
using System;
using System.Web.Http;

namespace SAR.API.Controllers
{
    public partial class SarReportTypeController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<string>), "param")]
        [ActionName("GetByCode")]
        [AllowAnonymous]
        public ApiResult GetByCode(ApiParam<string> param)
        {
            try
            {
                ApiResultObject<SAR_REPORT_TYPE> result = new ApiResultObject<SAR_REPORT_TYPE>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(SarReportTypeManager), "Get", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    SAR_REPORT_TYPE resultData = managerContainer.Run<SAR_REPORT_TYPE>();
                    result = PackResult<SAR_REPORT_TYPE>(resultData);
                }
                return new ApiResult(result, this.ActionContext);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return null;
            }
        }

        [HttpPost]
        [ActionName("MakeFromStore")]
        public ApiResult MakeFromStore(ApiParam<SarReportTypeMakeFromStoreSDO> param)
        {
            try
            {
                ApiResultObject<bool> result = new ApiResultObject<bool>(false, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(SarReportTypeManager), "MakeFromStore", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    bool resultData = managerContainer.Run<bool>();
                    result = PackResult<bool>(resultData);
                }
                return new ApiResult(result, this.ActionContext);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return null;
            }
        }
    }
}
