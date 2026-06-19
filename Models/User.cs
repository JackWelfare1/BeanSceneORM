using System.Collections.Generic;

namespace BeanSceneORM.Models
{
    public class User
    {
        public int UserID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }   // stored as a hashed value
        public string Role { get; set; }       // Manager, Staff, Member

        // Optional link to a Guest record (used when Role == "Member")
        public int? GuestID { get; set; }
        public Guest Guest { get; set; }

        // Navigation property: a Staff/Manager User may have created many Reservations
        public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
    }
}
