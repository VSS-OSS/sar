using Inventec.Core;
using SAR.MANAGER.Core.SarReportType.MakeFromStore;
using System;

namespace SAR.MANAGER.Core.SarReportType
{
    partial class SarReportTypeMakeFromStore : BeanObjectBase, IDelegacy
    {
        object entity;

        internal SarReportTypeMakeFromStore(CommonParam param, object data)
            : base(param)
        {
            entity = data;
        }

        bool IDelegacy.Execute()
        {
            bool result = false;
            try
            {
                if (TypeCollection.SarReportType.Contains(entity.GetType()))
                {
                    ISarReportTypeMakeFromStore behavior = SarReportTypeMakeFromStoreBehaviorFactory.MakeISarReportTypeMakeFromStore(param, entity);
                    result = behavior != null ? behavior.Run() : false;
                }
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
