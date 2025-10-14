using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MTDScaleMachines.DomainBase
{
    public class ScaleReworksListItem:DomainBase
    {
        public string CurrentUPC { get; set; }
        public string SerialNumber { get; set; }
        public System.DateTime Timestamp { get; set; }
        public bool IsValidToSpec { get; set; }
        public double ExpectedWeight { get; set; }
        public double ScaleWeight { get; set; }
        public double WeightDifference { get; set; }
        public bool IsOverWeight { get; set; }
        public bool IsUnderWeight { get; set; }
        public int LineId { get; set; }
        public string Line { get; set; }
        public bool IsRework { get; set; }
        public string PartNumber { get; set; }
        public string Note { get; set; }
        public double MaxToleranceSpec { get; set; }
        public double MinToleranceSpec { get; set; }
        public double MaxToleranceTotal { get; set; }
        public double MinToleranceTotal { get; set; }
        public int ReworkId { get; set; }
        public Nullable<System.DateTime> ReworkDate { get; set; }
        public string ReworkDescription { get; set; }
        public string ReworkItemNumber { get; set; }
        public string ReworkType { get; set; }
        public string ReworkCreatedBy { get; set; }
    }
}
