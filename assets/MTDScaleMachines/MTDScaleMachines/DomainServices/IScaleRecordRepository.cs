using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MTDScaleMachines.DomainServices
{
    public interface IScaleRecordRepository :
        IRepositoryCreate<DomainBase.ScaleRecord>,
        IRepositoryGetOne<DomainBase.ScaleRecord>,
        IRepositoryUpdate<DomainBase.ScaleRecord>
    {
        DomainBase.ScaleRecord RetrieveByPartNumberAndSerialNumber(string partNumber, string serialNumber, IEFBaseUnit baseUnit);
        void CreateScaleRecordHistory(DomainBase.ScaleRecordHistory theEntity, IEFBaseUnit baseUnit);
    }
}
