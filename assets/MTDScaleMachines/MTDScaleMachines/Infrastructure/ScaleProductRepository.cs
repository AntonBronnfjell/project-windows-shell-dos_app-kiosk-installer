using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MTDScaleMachines.DomainServices;

namespace MTDScaleMachines.Infrastructure
{
    public class ScaleProductRepository : IScaleProductRepository
    {
        public DomainBase.ScaleProduct RetrieveById(int id, IEFBaseUnit baseUnit)
        {
            return baseUnit.DefaultRetrieve<DomainBase.ScaleProduct, EFModel.ScaleProducts>().ToList().Where(x => x.Id == id).FirstOrDefault() as DomainBase.ScaleProduct;
        }

        public void Create(DomainBase.ScaleProduct theEntity, IEFBaseUnit baseUnit)
        {
            baseUnit.DefaultCreate<DomainBase.ScaleProduct, EFModel.ScaleProducts>(theEntity);
        }

        public void Update(DomainBase.ScaleProduct theEntity, IEFBaseUnit baseUnit)
        {
            baseUnit.DefaultUpdate<DomainBase.ScaleProduct, EFModel.ScaleProducts>(theEntity);
        }
    }
}