using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MTDScaleMachines.DomainServices;

namespace MTDScaleMachines.Infrastructure
{
    public class ParameterTypesRepository : IParameterTypesRepository
    {
        public DomainBase.ParameterType RetrieveById(int id, IEFBaseUnit baseUnit)
        {
            return baseUnit.DefaultRetrieve<DomainBase.ParameterType, EFModel.ParameterTypes>().ToList().Where(x => x.Id == id).FirstOrDefault() as DomainBase.ParameterType;
        }
    }
}
