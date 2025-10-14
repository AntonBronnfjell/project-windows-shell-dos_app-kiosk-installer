using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MTDScaleMachines.DomainBase
{
    public class Area : DomainBase
    {
        public string Alias { get; set; }
        public string Name { get; set; }
        public int AreaTypeId { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public Nullable<int> OwnerId { get; set; }
    }
}