using System.Collections.Generic;

namespace BeanSceneORM.Models
{
    // Named RestaurantTable instead of Table to avoid clashing with the C# keyword / EF Core's Table attribute
    public class RestaurantTable
    {
        public int TableID { get; set; }
        public string TableName { get; set; }   // e.g. M1, O5, B10
        public int Capacity { get; set; }

        public int AreaID { get; set; }
        public Area Area { get; set; }

        // Many-to-many navigation: a Table can be assigned to many Reservations
        public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
    }
}
