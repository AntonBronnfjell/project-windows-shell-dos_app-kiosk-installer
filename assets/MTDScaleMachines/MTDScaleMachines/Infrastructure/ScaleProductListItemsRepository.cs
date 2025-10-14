using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MTDScaleMachines.DomainServices;

namespace MTDScaleMachines.Infrastructure
{
    public class ScaleProductListItemsRepository : ListItemRepositoryBase<DomainBase.ScaleProduct, EFModel.ScaleProducts>, DomainServices.IScaleProductListItemsRepository
    {

        public List<DomainBase.ScaleProduct> RetrieveScaleProducts(IEFBaseUnit baseUnit)
        {
            return AutoMapper.Mapper.Map<IEnumerable<DomainBase.ScaleProduct>>(baseUnit.RetrieveScaleProducts()).ToList<DomainBase.ScaleProduct>();
        }
    }
}
