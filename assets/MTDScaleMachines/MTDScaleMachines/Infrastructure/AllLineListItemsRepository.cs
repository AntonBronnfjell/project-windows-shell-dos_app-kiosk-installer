using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MTDScaleMachines.Infrastructure
{
    public class AllLineListItemsRepository : ListItemRepositoryBase<DomainBase.Line,EFModel.Line>
        , DomainServices.IAllLineListItemsRepository
    {
    }
}