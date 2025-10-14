using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MTDScaleMachines.DomainServices
{
    public interface IRepositoryCount
    {
        int Count(IEFBaseUnit efb);
    }
    public interface IRepositoryGet<TEntity>
    {
        IEnumerable<TEntity> Retrieve(IEFBaseUnit efb);
    }
}