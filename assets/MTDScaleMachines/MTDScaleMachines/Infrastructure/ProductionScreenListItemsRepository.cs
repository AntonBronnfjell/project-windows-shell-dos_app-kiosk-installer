using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MTDScaleMachines.DomainServices;

namespace MTDScaleMachines.Infrastructure
{
    public class ProductionScreenListItemsRepository :
        ListItemRepositoryBase<DomainBase.ProductionScreenListItem, EFModel.ProductionScreenListItems>
        , DomainServices.IProductionScreenListItemsRepository
    {
        public List<DomainBase.ProductionScreenListItem> GetProductionScreenListItemsForStartDate(DateTime date, DomainServices.IEFBaseUnit baseUnit)
        {
            return AutoMapper.Mapper.Map<IEnumerable<DomainBase.ProductionScreenListItem>>(baseUnit.GetProductionScreenListItemsForStartDate(date)).ToList();
        }

        public int CountTodayProducedForLineId(DateTime date, int lineId, IEFBaseUnit baseUnit)
        {
            return baseUnit.CountTodayProducedForLineId(date, lineId);
        }
    }
}