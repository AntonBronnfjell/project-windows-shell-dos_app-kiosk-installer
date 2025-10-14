using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MTDScaleMachines.DomainBase
{
    public class ScaleReworkIdentifier:DomainBase
    {
        public string Identifier { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public bool IsActive { get; set; }
        public System.DateTime ArchivedDate { get; set; }
        public string ItemNumber { get; set; }
        public string ReworkType { get; set; }
    }
}
