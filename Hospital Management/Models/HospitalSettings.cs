using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Hospital_Management.Models
{
    public class HospitalSettings : BaseEntity
    {

        [ForeignKey("Hospital")]
        public int HospitalId { get; set; }

        public bool SmsNotification { get; set; } = true;

        public bool EmailNotification { get; set; } = true;

        public bool EmergencyEnabled { get; set; }  = true;

        public bool OnlineBooking { get; set; }  = true;

        
        public Hospital? Hospital { get; set; }
    }
}
