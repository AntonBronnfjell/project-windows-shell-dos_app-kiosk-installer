using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MTDScaleMachines.DomainServices
{
    public interface ILineScalePortsRepository :
        IRepositoryGetOne<DomainBase.LineScalePort>,
        IRepositoryUpdate<DomainBase.LineScalePort>,
        IRepositoryCreate<DomainBase.LineScalePort>
    {
    }
}
