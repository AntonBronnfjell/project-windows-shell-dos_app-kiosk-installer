using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MTDScaleMachines.DomainBase
{
    public class ParameterType : DomainBase
    {
        public string Description { get; set; }
        public string Value { get; set; }
        public bool IsEnabled { get; set; }
        public System.DateTime LastUpdatedDate { get; set; }
    }
}
