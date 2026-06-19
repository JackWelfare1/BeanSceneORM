using System.Collections.Generic;

namespace BeanSceneORM.Models
{
    public class Guest
    {
        public int GuestID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }

        // Navigation property: one Guest has many Reservations
        public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();

        // Navigation property: a Guest may have one linked User account (Member)
        public User User { get; set; }
    }
}
