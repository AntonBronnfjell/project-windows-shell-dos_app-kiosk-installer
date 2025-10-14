using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MTDScaleMachines.DomainServices
{
    public interface IRepositoryDestroy<TEntity> where TEntity : DomainBase.DomainBase
    {
        void Destroy(TEntity theEntity, IEFBaseUnit baseUnit);
    }
}