using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MTDScaleMachines.DomainServices;

namespace MTDScaleMachines.Infrastructure
{
    public class LineScalePortsRepository : ILineScalePortsRepository
    {
        public DomainBase.LineScalePort RetrieveById(int id, IEFBaseUnit baseUnit)
        {
            return baseUnit.DefaultRetrieve<DomainBase.LineScalePort, EFModel.LineScalePorts>().ToList().Where(x => x.Id == id).FirstOrDefault() as DomainBase.LineScalePort;
        }

        public void Create(DomainBase.LineScalePort theEntity, IEFBaseUnit baseUnit)
        {
            baseUnit.DefaultCreate<DomainBase.LineScalePort, EFModel.LineScalePorts>(theEntity);
        }

        public void Update(DomainBase.LineScalePort theEntity, IEFBaseUnit baseUnit)
        {
            baseUnit.DefaultUpdate<DomainBase.LineScalePort, EFModel.LineScalePorts>(theEntity);
        }
    }
}
