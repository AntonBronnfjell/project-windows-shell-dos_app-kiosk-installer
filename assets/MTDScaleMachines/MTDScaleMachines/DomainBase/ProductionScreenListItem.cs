using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MTDScaleMachines.DomainBase
{
    public class ProductionScreenListItem : DomainBase
    {
        public Nullable<int> LineId { get; set; }
        public string LineName { get; set; }
        public System.DateTime Timestamp { get; set; }
        public int StartTime { get; set; }
        public int EndTime { get; set; }
        public string ItemNumber { get; set; }
        public string Model { get; set; }
        public int PlannedQty { get; set; }
        public int ActualQty { get; set; }
        public string WorkOrder { get; set; }
        public int WorkOrderQty { get; set; }
        public int WorkOrderActualQty { get; set; }
        public bool IsScheduled { get; set; }
        public Nullable<double> ItemTackTime { get; set; }
        public Nullable<double> LineAvgTackTime { get; set; }
        public Nullable<int> Sequence { get; set; }
        public Nullable<System.DateTime> UpdatedTimeStamp { get; set; }
    }

    public class ProductionScreenSchedules : ProductionScreenListItem
    {
        public string schedule { get; set; }
        public int totalHourlyQty { get; set; }
        public int totalTargetQty { get; set; }
        public string color { get; set; }
        public List<Elements> elements { get; set; }
    }

    public class Elements
    {
        public string hourInteval { get; set; }
        public int endTime { get; set; }
        public int startTime { get; set; }
        public int hourlyTarget { get; set; }
        public int hourlyQty { get; set; }
        public int scheduleTarget { get; set; }
        public int scheduleQty { get; set; }
    }
}
