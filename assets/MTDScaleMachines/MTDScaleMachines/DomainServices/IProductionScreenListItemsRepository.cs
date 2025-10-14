using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MTDScaleMachines.DomainServices
{
    public interface IProductionScreenListItemsRepository : IRepositoryGet<DomainBase.ProductionScreenListItem>
    {
        List<DomainBase.ProductionScreenListItem> GetProductionScreenListItemsForStartDate(DateTime date, DomainServices.IEFBaseUnit baseUnit);
        int CountTodayProducedForLineId(DateTime date, int lineId, IEFBaseUnit baseUnit);
    }
}