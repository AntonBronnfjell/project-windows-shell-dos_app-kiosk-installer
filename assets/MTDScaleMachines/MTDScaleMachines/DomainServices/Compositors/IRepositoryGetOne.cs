using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MTDScaleMachines.DomainServices
{
    public interface IRepositoryGetOne<TEntity> where TEntity : DomainBase.DomainBase
    {
        TEntity RetrieveById(int id, IEFBaseUnit baseUnit);
    }
}
