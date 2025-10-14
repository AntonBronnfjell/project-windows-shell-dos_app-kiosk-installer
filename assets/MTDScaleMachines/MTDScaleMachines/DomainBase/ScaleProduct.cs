using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MTDScaleMachines.DomainBase
{
    public class ScaleProduct : DomainBase
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public double Weight { get; set; }
        public double MaxTolerance { get; set; }
        public double MinTolerance { get; set; }
    }
}