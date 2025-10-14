using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MTDScaleMachines.Infrastructure
{
    public class UserListItemsRepository : ListItemRepositoryBase<DomainBase.User, EFModel.Users>
       , DomainServices.IUserListItemsRepository
    {
    }
}