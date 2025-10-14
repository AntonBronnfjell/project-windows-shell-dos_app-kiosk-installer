using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MTDScaleMachines.DomainBase
{
    public class ScaleReworkOTP:DomainBase
    {
        public int LineId { get; set; }
        public int ReworkId { get; set; }
        public System.DateTime ExpirationDate { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public bool IsExpired { get; set; }
        public int ExpirationHour { get; set; }
        public int ExpirationMinute { get; set; }
        public int CreatedByUserId { get; set; }
        public int OTP { get; set; }
    }
}
