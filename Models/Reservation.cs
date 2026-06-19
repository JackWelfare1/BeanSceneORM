using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BeanSceneORM.Models
{
    public class Reservation
    {
        public int ReservationID { get; set; }

        public int SittingID { get; set; }
        public Sitting Sitting { get; set; }

        public int GuestID { get; set; }
        public Guest Guest { get; set; }

        public int? UserID { get; set; }
        public User User { get; set; }

        public TimeSpan ReservationTime { get; set; }
        public int Duration { get; set; }
        public int GuestCount { get; set; }
        public string Source { get; set; }     // Online, Mobile, In-Person, Email, Phone
        public string Status { get; set; } = "Pending";
        public string Notes { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Concurrency token - maps to a SQL Server rowversion column
        [Timestamp]
        public byte[] RowVersion { get; set; }

        // Many-to-many navigation: a Reservation can be assigned to many Tables
        public ICollection<RestaurantTable> Tables { get; set; } = new List<RestaurantTable>();
    }
}
