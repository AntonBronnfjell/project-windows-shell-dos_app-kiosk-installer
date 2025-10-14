using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MTDScaleMachines.DomainBase
{
    public class ScaleReworkAccessUser:DomainBase
    {
        public string Identifier { get; set; }
        public string Access { get; set; }
        public bool IsActive { get; set; }
    }
}
