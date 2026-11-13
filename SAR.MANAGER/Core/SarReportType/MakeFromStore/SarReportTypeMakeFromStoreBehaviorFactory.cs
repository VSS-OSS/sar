using Inventec.Core;
using SAR.SDO;
using System;

namespace SAR.MANAGER.Core.SarReportType.MakeFromStore
{
    class SarReportTypeMakeFromStoreBehaviorFactory
    {
        internal static ISarReportTypeMakeFromStore MakeISarReportTypeMakeFromStore(CommonParam param, object data)
        {
            ISarReportTypeMakeFromStore result = null;
            try
            {
                if (data.GetType() == typeof(SarReportTypeMakeFromStoreSDO))
                {
                    result = new SarReportTypeMakeFromStoreBehaviorSDO(param, (SarReportTypeMakeFromStoreSDO)data);
                }
                if (result == null) throw new NullReferenceException();
            }
            catch (NullReferenceException ex)
            {
                MANAGER.Base.BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__FactoryKhoiTaoDoiTuongThatBai);
                Inventec.Common.Logging.LogSystem.Error("Factory khong khoi tao duoc doi tuong." + data.GetType().ToString() + Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => data), data), ex);
                result = null;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = null;
            }
            return result;
        }
    }
}
