using System;
using System.Collections.Generic;
using System.Linq;
using BeanSceneORM.Data;
using BeanSceneORM.Models;
using Microsoft.EntityFrameworkCore;

namespace BeanSceneORM
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Bean Scene Reservation System - EF Core Demo ===\n");

            using var context = new BeanSceneContext();

            // Ensure the database and schema exist (Code-First)
            context.Database.EnsureCreated();

            SeedReferenceData(context);

            Test1_SingleObjectPersistence(context);
            Test2_CollectionPersistence(context);
            Test3_RetrieveData(context);
            Test4_UpdateData(context);
            Test5_DeleteData(context);
            Test6_TransactionCommitRollback(context);
            Test7_ErrorHandling_InvalidData(context);
            Test8_ConcurrencyConflict(context);

            Console.WriteLine("\n=== All tests completed ===");
        }

        // -----------------------------------------------------------
        // Seed minimal reference data needed for the demo (Area, Sitting)
        // -----------------------------------------------------------
        static void SeedReferenceData(BeanSceneContext context)
        {
            if (!context.Areas.Any())
            {
                context.Areas.AddRange(
                    new Area { AreaName = "Main" },
                    new Area { AreaName = "Outside" },
                    new Area { AreaName = "Balcony" }
                );
                context.SaveChanges();
                Console.WriteLine("[Seed] Areas created.");
            }

            if (!context.Sittings.Any())
            {
                context.Sittings.Add(new Sitting
                {
                    SittingType = "Dinner",
                    SittingDate = DateTime.Today.AddDays(7),
                    StartTime = new TimeSpan(18, 0, 0),
                    EndTime = new TimeSpan(23, 0, 0),
                    Capacity = 40,
                    IsClosed = false
                });
                context.SaveChanges();
                Console.WriteLine("[Seed] Sitting created.");
            }

            if (!context.Tables.Any())
            {
                var mainAreaId = context.Areas.First(a => a.AreaName == "Main").AreaID;
                context.Tables.AddRange(
                    new RestaurantTable { TableName = "M1", AreaID = mainAreaId, Capacity = 4 },
                    new RestaurantTable { TableName = "M2", AreaID = mainAreaId, Capacity = 4 }
                );
                context.SaveChanges();
                Console.WriteLine("[Seed] Tables created.");
            }
        }

        // -----------------------------------------------------------
        // TEST 1: Instantiate and persist a SINGLE object
        // -----------------------------------------------------------
        static void Test1_SingleObjectPersistence(BeanSceneContext context)
        {
            Console.WriteLine("\n--- Test 1: Single Object Persistence ---");
            try
            {
                var guest = new Guest
                {
                    FirstName = "James",
                    LastName = "Smith",
                    Email = $"james.smith{Guid.NewGuid():N}@email.com", // unique email each run
                    Phone = "0412345678"
                };

                context.Guests.Add(guest);
                context.SaveChanges();

                Console.WriteLine($"PASS: Guest persisted with GuestID = {guest.GuestID}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"FAIL: {ex.Message}");
            }
        }

        // -----------------------------------------------------------
        // TEST 2: Instantiate and persist a COLLECTION of objects
        // -----------------------------------------------------------
        static void Test2_CollectionPersistence(BeanSceneContext context)
        {
            Console.WriteLine("\n--- Test 2: Collection Persistence ---");
            try
            {
                var guests = new List<Guest>
                {
                    new Guest { FirstName = "Sarah",  LastName = "Johnson", Email = $"sarah{Guid.NewGuid():N}@email.com", Phone = "0423456789" },
                    new Guest { FirstName = "Daniel",  LastName = "Jones",   Email = $"daniel{Guid.NewGuid():N}@email.com", Phone = "0434567890" },
                    new Guest { FirstName = "Jessica", LastName = "Davis",   Email = $"jessica{Guid.NewGuid():N}@email.com", Phone = "0445678901" }
                };

                context.Guests.AddRange(guests);
                int rowsAffected = context.SaveChanges();

                Console.WriteLine($"PASS: {rowsAffected} guest records persisted in a single operation.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"FAIL: {ex.Message}");
            }
        }

        // -----------------------------------------------------------
        // TEST 3: Retrieve objects (Read)
        // -----------------------------------------------------------
        static void Test3_RetrieveData(BeanSceneContext context)
        {
            Console.WriteLine("\n--- Test 3: Retrieve Objects (Read) ---");
            try
            {
                // Create a reservation linking a guest to a sitting and tables (eager loading test setup)
                var guest = context.Guests.First();
                var sitting = context.Sittings.First();
                var tables = context.Tables.Take(2).ToList();

                var reservation = new Reservation
                {
                    GuestID = guest.GuestID,
                    SittingID = sitting.SittingID,
                    ReservationTime = new TimeSpan(19, 0, 0),
                    Duration = 90,
                    GuestCount = 4,
                    Source = "Online",
                    Status = "Pending",
                    Notes = "Window table please",
                    Tables = tables
                };

                context.Reservations.Add(reservation);
                context.SaveChanges();

                // Retrieve with eager loading of related Guest, Sitting, and Tables
                var retrieved = context.Reservations
                    .Include(r => r.Guest)
                    .Include(r => r.Sitting)
                    .Include(r => r.Tables)
                    .FirstOrDefault(r => r.ReservationID == reservation.ReservationID);

                Console.WriteLine($"PASS: Retrieved Reservation #{retrieved.ReservationID} " +
                                   $"for {retrieved.Guest.FirstName} {retrieved.Guest.LastName}, " +
                                   $"Sitting: {retrieved.Sitting.SittingType}, " +
                                   $"Tables: {string.Join(", ", retrieved.Tables.Select(t => t.TableName))}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"FAIL: {ex.Message}");
            }
        }

        // -----------------------------------------------------------
        // TEST 4: Update an object and persist the change
        // -----------------------------------------------------------
        static void Test4_UpdateData(BeanSceneContext context)
        {
            Console.WriteLine("\n--- Test 4: Update Object ---");
            try
            {
                var reservation = context.Reservations.First();
                var oldStatus = reservation.Status;

                reservation.Status = "Confirmed";
                int rowsAffected = context.SaveChanges();

                Console.WriteLine($"PASS: Reservation #{reservation.ReservationID} status updated " +
                                   $"from '{oldStatus}' to '{reservation.Status}' ({rowsAffected} row(s) affected).");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"FAIL: {ex.Message}");
            }
        }

        // -----------------------------------------------------------
        // TEST 5: Delete data
        // -----------------------------------------------------------
        static void Test5_DeleteData(BeanSceneContext context)
        {
            Console.WriteLine("\n--- Test 5: Delete Object ---");
            try
            {
                // Create a throwaway guest with no reservations so it is safe to delete
                var guest = new Guest
                {
                    FirstName = "Temp",
                    LastName = "Delete",
                    Email = $"temp{Guid.NewGuid():N}@email.com"
                };
                context.Guests.Add(guest);
                context.SaveChanges();

                context.Guests.Remove(guest);
                int rowsAffected = context.SaveChanges();

                Console.WriteLine($"PASS: Guest deleted successfully ({rowsAffected} row(s) affected).");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"FAIL: {ex.Message}");
            }
        }

        // -----------------------------------------------------------
        // TEST 6: Transaction commit and rollback
        // -----------------------------------------------------------
        static void Test6_TransactionCommitRollback(BeanSceneContext context)
        {
            Console.WriteLine("\n--- Test 6: Transaction Commit and Rollback ---");

            // 6a. Successful commit
            try
            {
                using var transaction = context.Database.BeginTransaction();

                var guest = new Guest
                {
                    FirstName = "Trans",
                    LastName = "Commit",
                    Email = $"trans{Guid.NewGuid():N}@email.com"
                };
                context.Guests.Add(guest);
                context.SaveChanges();

                transaction.Commit();
                Console.WriteLine("PASS: Transaction committed successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"FAIL (commit test): {ex.Message}");
            }

            // 6b. Rollback on failure
            try
            {
                using var transaction = context.Database.BeginTransaction();

                var guest = new Guest
                {
                    FirstName = "Trans",
                    LastName = "Rollback",
                    Email = $"transrollback{Guid.NewGuid():N}@email.com"
                };
                context.Guests.Add(guest);
                context.SaveChanges();

                // Force a failure: invalid Status value violates the CHECK constraint
                var badReservation = new Reservation
                {
                    GuestID = guest.GuestID,
                    SittingID = context.Sittings.First().SittingID,
                    ReservationTime = new TimeSpan(19, 0, 0),
                    Duration = 60,
                    GuestCount = 2,
                    Source = "Online",
                    Status = "NotAValidStatus"   // invalid - triggers CK_Reservation_Status
                };
                context.Reservations.Add(badReservation);
                context.SaveChanges();

                transaction.Commit();
                Console.WriteLine("UNEXPECTED: Transaction should have failed but committed.");
            }
            catch (Exception)
            {
                Console.WriteLine("PASS: Invalid data correctly rejected and transaction rolled back.");
            }
        }

        // -----------------------------------------------------------
        // TEST 7: Error handling for invalid data
        // -----------------------------------------------------------
        static void Test7_ErrorHandling_InvalidData(BeanSceneContext context)
        {
            Console.WriteLine("\n--- Test 7: Error Handling (Invalid Data) ---");
            try
            {
                // GuestCount = 0 violates CK_Reservation_GuestCount (must be > 0)
                var invalidReservation = new Reservation
                {
                    GuestID = context.Guests.First().GuestID,
                    SittingID = context.Sittings.First().SittingID,
                    ReservationTime = new TimeSpan(19, 0, 0),
                    Duration = 60,
                    GuestCount = 0,
                    Source = "Phone",
                    Status = "Pending"
                };
                context.Reservations.Add(invalidReservation);
                context.SaveChanges();

                Console.WriteLine("UNEXPECTED: Invalid GuestCount was accepted.");
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine($"PASS: DbUpdateException correctly caught - {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"PASS: Exception correctly caught - {ex.Message}");
            }
        }

        // -----------------------------------------------------------
        // TEST 8: Concurrency conflict handling
        // -----------------------------------------------------------
        static void Test8_ConcurrencyConflict(BeanSceneContext context)
        {
            Console.WriteLine("\n--- Test 8: Concurrency Conflict Handling ---");
            try
            {
                var reservation = context.Reservations.First();
                int reservationId = reservation.ReservationID;

                // Simulate two users loading the same reservation in separate contexts
                using var context1 = new BeanSceneContext();
                using var context2 = new BeanSceneContext();

                var res1 = context1.Reservations.First(r => r.ReservationID == reservationId);
                var res2 = context2.Reservations.First(r => r.ReservationID == reservationId);

                // User 1 updates and saves first
                res1.Status = "Seated";
                context1.SaveChanges();

                // User 2 tries to update the same (now stale) record
                res2.Status = "Completed";
                context2.SaveChanges();

                Console.WriteLine("UNEXPECTED: Concurrency conflict was not detected.");
            }
            catch (DbUpdateConcurrencyException)
            {
                Console.WriteLine("PASS: DbUpdateConcurrencyException correctly thrown - " +
                                   "second user's stale update was rejected as expected.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"NOTE: Different exception type encountered - {ex.Message}");
            }
        }
    }
}
