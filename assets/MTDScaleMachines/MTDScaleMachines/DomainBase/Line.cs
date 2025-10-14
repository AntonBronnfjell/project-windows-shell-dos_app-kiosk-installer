using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MTDScaleMachines.DomainBase
{
    public class Line : DomainBase
    {
        public string Alias { get; set; }
        public string NameE { get; set; }
        public bool IsActive { get; set; }
        public int AreaId { get; set; }
        public bool IsScheduled { get; set; }
        public Area Area { get; set; }
        public Nullable<int> OwnerId { get; set; }
        public Nullable<bool> IsHJInteractive { get; set; }
        public Nullable<int> LocationId { get; set; }
        public Nullable<bool> IsMattecInteractive { get; set; }
    }
}