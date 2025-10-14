using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MTDScaleMachines.DomainBase
{
    public class User : DomainBase
    {
        public string UserName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public byte[] Guid { get; set; }
        public int UserTypeId { get; set; }
        public int OwnerId { get; set; }
        public int Number { get; set; }
        public string Password { get; set; }
        public Nullable<System.DateTime> LastLogin { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public bool IsAssigned { get; set; }
        public bool IsAssignable { get; set; }
        public Nullable<int> ShiftId { get; set; }
        public bool IsActive { get; set; }
        public Nullable<int> MainLocationId { get; set; }

        public string FullName
        {
            get
            {
                return this.FirstName + " " + this.LastName;
            }
        }
    }
}