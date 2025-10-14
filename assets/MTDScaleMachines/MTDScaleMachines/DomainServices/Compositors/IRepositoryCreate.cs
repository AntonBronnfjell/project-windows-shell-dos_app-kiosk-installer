using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MTDScaleMachines.DomainServices
{
    public interface IRepositoryCreate<TEntity> : IRepositoryGetOne<TEntity> where TEntity : DomainBase.DomainBase
    {
        void Create(TEntity theEntity, IEFBaseUnit baseUnit);
    }
}
