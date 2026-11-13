using SAR.API.Base;
using SAR.MANAGER.Token;
using Inventec.Common.Logging;
using Inventec.Core;
using Inventec.Token;
using System;
using System.Web.Http;

namespace SAR.API.Controllers
{
    public class TokenController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<string>), "param")]
        [ActionName("UpdateLanguage")]
        public ApiResult UpdateLanguage(ApiParam<string> param)
        {
            try
            {
                TokenManager mng = new TokenManager();
                ApiResultObject<bool> result = mng.UpdateLanguage(param.ApiData);
                return new ApiResult(result, this.ActionContext);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<string>), "param")]
        [ActionName("GetLanguage")]
        public ApiResult GetLanguage(ApiParam<string> param)
        {
            try
            {
                TokenManager mng = new TokenManager();
                ApiResultObject<string> result = mng.GetLanguage();
                return new ApiResult(result, this.ActionContext);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        /// <summary>
        /// Xoa credential cua token trong RAM cua backend nay.
        /// ACS goi endpoint nay khi khoa / vo hieu hoa / xoa tai khoan va khi doi mat khau
        /// (xem AuthTokenManager.RemoveResourceSession, cau hinh o key Inventec.Token.ResourceSystem.Address).
        /// Neu khong co endpoint nay, token cu van duoc backend chap nhan cho den khi het han (TokenTimeout).
        ///
        /// Token can thu hoi duoc gui o header TokenCode; ApiAuthenticationFilter xac thuc header do
        /// roi ResourceTokenManager.RemoveSession() xoa dung credential cua chinh request nay.
        /// Khong dat [AllowAnonymous]: chi ai co token do moi xoa duoc token do.
        /// </summary>
        [HttpPost]
        [ActionName("RemoveSession")]
        public ApiResult RemoveSession()
        {
            try
            {
                ApiResultObject<bool> result = PackResult(Inventec.Token.ResourceSystem.ResourceTokenManager.RemoveSession());
                return new ApiResult(result, this.ActionContext);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }
    }
}
