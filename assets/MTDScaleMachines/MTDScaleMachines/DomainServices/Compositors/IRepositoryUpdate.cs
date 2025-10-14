using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MTDScaleMachines.DomainServices
{
    public interface IRepositoryUpdate<TEntity> : IRepositoryGetOne<TEntity> where TEntity : DomainBase.DomainBase
    {
        void Update(TEntity theEntity, IEFBaseUnit baseUnit);
    }
}
