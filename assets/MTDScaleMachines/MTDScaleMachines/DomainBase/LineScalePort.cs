using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MTDScaleMachines.DomainBase
{
    public class LineScalePort : DomainBase
    {
        public int LineId { get; set; }
        public string PortName { get; set; }
    }
}
