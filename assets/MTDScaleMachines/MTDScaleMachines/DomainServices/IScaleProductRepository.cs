using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MTDScaleMachines.DomainServices
{
    public interface IScaleProductRepository :
        IRepositoryCreate<DomainBase.ScaleProduct>,
        IRepositoryGetOne<DomainBase.ScaleProduct>,
        IRepositoryUpdate<DomainBase.ScaleProduct>
    {
    }
}
