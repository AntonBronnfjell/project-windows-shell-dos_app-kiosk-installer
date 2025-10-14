using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MTDScaleMachines.DomainServices
{
    public interface IScaleProductListItemsRepository : IRepositoryGet<DomainBase.ScaleProduct>
    {
        List<DomainBase.ScaleProduct> RetrieveScaleProducts(IEFBaseUnit baseUnit);
    }
}
