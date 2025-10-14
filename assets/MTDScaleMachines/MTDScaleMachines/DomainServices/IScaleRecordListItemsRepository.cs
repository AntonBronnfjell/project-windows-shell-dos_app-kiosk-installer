using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MTDScaleMachines.DomainServices
{
    public interface IScaleRecordListItemsRepository : IRepositoryGet<DomainBase.ScaleRecord>
    {
        List<DomainBase.ScaleRecord> RetrieveScaleRecordsForDateFromTo(DateTime from, DateTime to, DomainServices.IEFBaseUnit baseUnit);
        int CountScaleRecordsFromTo(DateTime from, DateTime to, DomainServices.IEFBaseUnit baseUnit);
        int CountScaleRecordsFromToLineId(DateTime from, DateTime to, int lineId, DomainServices.IEFBaseUnit baseUnit);
        int CountScaleRecordsFromTodayLineId(DateTime from, int lineId, DomainServices.IEFBaseUnit baseUnit);
        List<DomainBase.ScaleRecordsListItem> RetrieveScaleRecordListItemBySerialNumber(string serialNumber, DomainServices.IEFBaseUnit baseUnit);
        List<DomainBase.ScaleReworksListItem> RetrieveScaleReworksListItemsOfSerialNumber(string serialNumber, DomainServices.IEFBaseUnit baseUnit);
    }
}
