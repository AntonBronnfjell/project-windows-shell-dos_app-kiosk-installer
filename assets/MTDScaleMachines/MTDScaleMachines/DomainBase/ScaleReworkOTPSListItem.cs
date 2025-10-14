using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MTDScaleMachines.DomainBase
{
    public class ScaleReworkOTPSListItem:DomainBase
    {
        public int LineId { get; set; }
        public int ReworkId { get; set; }
        public System.DateTime ExpirationDate { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public bool IsExpired { get; set; }
        public int ExpirationHour { get; set; }
        public int ExpirationMinute { get; set; }
        public int CreatedByUserId { get; set; }
        public string Name { get; set; }
        public string Identifier { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public string ItemNumber { get; set; }
        public string ReworkType { get; set; }
        public string CreatedBy { get; set; }
        public int OTP { get; set; }
    }
}
