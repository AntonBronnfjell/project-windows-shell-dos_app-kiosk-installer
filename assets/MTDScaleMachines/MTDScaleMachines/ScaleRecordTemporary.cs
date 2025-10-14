using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MTDScaleMachines.DomainBase;

namespace MTDScaleMachines
{
    public class ScaleRecordTemporary
    {
        public ScaleRecord record {get;set;}
        public OperationOption option {get;set;}
    }

    public class ScaleReworkTemporary
    {
        public ScaleRework record { get; set; }
        public OperationOption option { get; set; }
    }

}
