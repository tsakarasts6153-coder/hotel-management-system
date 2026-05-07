using MySql.Data.MySqlClient;
using HotelManagementSystem.Models;
using System;
using System.Collections.Generic;

namespace HotelManagementSystem.Services
{
    public class ReservationService
    {
        public void AddReservation(Reservation reservation)
        {
            using (var connection = DatabaseConnection.GetConnection())
            {
                connection.Open();
                string query = @"INSERT INTO reservations (customer_id, room_id, check_in_date, check_out_date, total_price, status) 
                                VALUES (@customerId, @roomId, @checkIn, @checkOut, @totalPrice, @status)";

                using (var cmd = new MySqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@customerId", reservation.CustomerId);
                    cmd.Parameters.AddWithValue("@roomId", reservation.RoomId);
                    cmd.Parameters.AddWithValue("@checkIn", reservation.CheckInDate);
                    cmd.Parameters.AddWithValue("@checkOut", reservation.CheckOutDate);
                    cmd.Parameters.AddWithValue("@totalPrice", reservation.TotalPrice);
                    cmd.Parameters.AddWithValue("@status", reservation.Status ?? "Active");
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<Reservation> GetAllReservations()
        {
            var reservations = new List<Reservation>();
            using (var connection = DatabaseConnection.GetConnection())
            {
                connection.Open();
                string query = "SELECT * FROM reservations";
                using (var cmd = new MySqlCommand(query, connection))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            reservations.Add(new Reservation
                            {
                                Id = (int)reader["id"],
                                CustomerId = (int)reader["customer_id"],
                                RoomId = (int)reader["room_id"],
                                CheckInDate = (DateTime)reader["check_in_date"],
                                CheckOutDate = (DateTime)reader["check_out_date"],
                                TotalPrice = (decimal)reader["total_price"],
                                Status = reader["status"].ToString(),
                                CreatedAt = (DateTime)reader["created_at"]
                            });
                        }
                    }
                }
            }
            return reservations;
        }

        public void CancelReservation(int id)
        {
            using (var connection = DatabaseConnection.GetConnection())
            {
                connection.Open();
                string query = "UPDATE reservations SET status='Cancelled' WHERE id=@id";
                using (var cmd = new MySqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}