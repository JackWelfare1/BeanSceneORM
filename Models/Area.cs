using System.Collections.Generic;

namespace BeanSceneORM.Models
{
    public class Area
    {
        public int AreaID { get; set; }
        public string AreaName { get; set; }   // Main, Outside, Balcony

        // Navigation property: one Area has many Tables
        public ICollection<RestaurantTable> Tables { get; set; } = new List<RestaurantTable>();
    }
}
