using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MTDScaleMachines.DomainServices
{
    public interface IRepositoryCreateOne<TEntity> where TEntity : DomainBase.DomainBase
    {
        TEntity CreateAndReturn(TEntity theEntity, IEFBaseUnit baseUnit);
    }
}
