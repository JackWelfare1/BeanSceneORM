using System;
using System.Collections.Generic;

namespace BeanSceneORM.Models
{
    public class Sitting
    {
        public int SittingID { get; set; }
        public string SittingType { get; set; }      // Breakfast, Lunch, Dinner, Special Event
        public DateTime SittingDate { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public int Capacity { get; set; }
        public bool IsClosed { get; set; }

        // Navigation property: one Sitting has many Reservations
        public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
    }
}
