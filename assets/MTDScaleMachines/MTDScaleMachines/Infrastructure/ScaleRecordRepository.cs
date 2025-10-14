using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MTDScaleMachines.DomainServices;

namespace MTDScaleMachines.Infrastructure
{
    public class ScaleRecordRepository : IScaleRecordRepository
    {
        public DomainBase.ScaleRecord RetrieveById(int id, IEFBaseUnit baseUnit)
        {
            return baseUnit.DefaultRetrieve<DomainBase.ScaleRecord, EFModel.ScaleRecords>().ToList().Where(x => x.Id == id).FirstOrDefault() as DomainBase.ScaleRecord;
        }

        public void Create(DomainBase.ScaleRecord theEntity, IEFBaseUnit baseUnit)
        {
            baseUnit.DefaultCreate<DomainBase.ScaleRecord, EFModel.ScaleRecords>(theEntity);
        }

        public void Update(DomainBase.ScaleRecord theEntity, IEFBaseUnit baseUnit)
        {
            baseUnit.DefaultUpdate<DomainBase.ScaleRecord, EFModel.ScaleRecords>(theEntity);
        }

        public DomainBase.ScaleRecord RetrieveByPartNumberAndSerialNumber(string partNumber, string serialNumber, IEFBaseUnit baseUnit)
        {
            return AutoMapper.Mapper.Map<DomainBase.ScaleRecord>(baseUnit.GetScaleRecordHistoryByPartNumberAndSerialNumber(partNumber, serialNumber));
        }

        public void CreateScaleRecordHistory(DomainBase.ScaleRecordHistory theEntity, IEFBaseUnit baseUnit)
        {
            baseUnit.DefaultCreate<DomainBase.ScaleRecordHistory, EFModel.ScaleRecordsHistory>(theEntity);
        }
    }
}