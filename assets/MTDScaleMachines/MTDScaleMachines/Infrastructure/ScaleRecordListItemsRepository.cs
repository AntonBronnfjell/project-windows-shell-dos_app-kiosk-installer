using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MTDScaleMachines.Infrastructure
{
    public class ScaleRecordListItemsRepository : ListItemRepositoryBase<DomainBase.ScaleRecord, EFModel.ScaleRecords>, DomainServices.IScaleRecordListItemsRepository
    {
        public List<DomainBase.ScaleRecord> RetrieveScaleRecordsForDateFromTo(DateTime from, DateTime to, DomainServices.IEFBaseUnit baseUnit)
        {
            return AutoMapper.Mapper.Map<IEnumerable<DomainBase.ScaleRecord>>(baseUnit.RetrieveScaleRecordsForDateFromTo(from, to)).ToList();
        }

        public int CountScaleRecordsFromTo(DateTime from, DateTime to, DomainServices.IEFBaseUnit baseUnit)
        {
            return baseUnit.CountScaleRecordsFromTo(from, to);
        }

        public int CountScaleRecordsFromToLineId(DateTime from, DateTime to, int lineId, DomainServices.IEFBaseUnit baseUnit)
        {
            return baseUnit.CountScaleRecordsFromToLineId(from, to, lineId);
        }

        public int CountScaleRecordsFromTodayLineId(DateTime from, int lineId, DomainServices.IEFBaseUnit baseUnit)
        {
            return baseUnit.CountScaleRecordsFromTodayLineId(from, lineId);
        }

        public List<DomainBase.ScaleRecordsListItem> RetrieveScaleRecordListItemBySerialNumber(string serialNumber, DomainServices.IEFBaseUnit baseUnit)
        {
            return AutoMapper.Mapper.Map<IEnumerable<DomainBase.ScaleRecordsListItem>>(baseUnit.RetrieveScaleRecordsListItemsOfSerialNumber(serialNumber)).ToList();
        }

        public List<DomainBase.ScaleReworksListItem> RetrieveScaleReworksListItemsOfSerialNumber(string serialNumber, DomainServices.IEFBaseUnit baseUnit)
        {
            return AutoMapper.Mapper.Map<IEnumerable<DomainBase.ScaleReworksListItem>>(baseUnit.RetrieveScaleReworksListItemsOfSerialNumber(serialNumber)).ToList();
        }
    }
}
