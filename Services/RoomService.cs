using MySql.Data.MySqlClient;
using HotelManagementSystem.Models;
using System;
using System.Collections.Generic;

namespace HotelManagementSystem.Services
{
    public class RoomService
    {
        public void AddRoom(Room room)
        {
            using (var connection = DatabaseConnection.GetConnection())
            {
                connection.Open();
                string query = @"INSERT INTO rooms (room_number, room_type, capacity, price_per_night, status) 
                                VALUES (@roomNumber, @roomType, @capacity, @price, @status)";

                using (var cmd = new MySqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@roomNumber", room.RoomNumber);
                    cmd.Parameters.AddWithValue("@roomType", room.RoomType);
                    cmd.Parameters.AddWithValue("@capacity", room.Capacity);
                    cmd.Parameters.AddWithValue("@price", room.PricePerNight);
                    cmd.Parameters.AddWithValue("@status", room.Status ?? "Available");
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<Room> GetAllRooms()
        {
            var rooms = new List<Room>();
            using (var connection = DatabaseConnection.GetConnection())
            {
                connection.Open();
                string query = "SELECT * FROM rooms";
                using (var cmd = new MySqlCommand(query, connection))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            rooms.Add(new Room
                            {
                                Id = (int)reader["id"],
                                RoomNumber = reader["room_number"].ToString(),
                                RoomType = reader["room_type"].ToString(),
                                Capacity = (int)reader["capacity"],
                                PricePerNight = (decimal)reader["price_per_night"],
                                Status = reader["status"].ToString(),
                                CreatedAt = (DateTime)reader["created_at"]
                            });
                        }
                    }
                }
            }
            return rooms;
        }

        public List<Room> GetAvailableRooms(DateTime checkIn, DateTime checkOut)
        {
            var rooms = new List<Room>();
            using (var connection = DatabaseConnection.GetConnection())
            {
                connection.Open();
                string query = @"SELECT * FROM rooms WHERE id NOT IN 
                                (SELECT room_id FROM reservations 
                                 WHERE status='Active' AND 
                                 ((check_in_date < @checkOut AND check_out_date > @checkIn)))
                                 AND status='Available'";

                using (var cmd = new MySqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@checkIn", checkIn);
                    cmd.Parameters.AddWithValue("@checkOut", checkOut);
                    
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            rooms.Add(new Room
                            {
                                Id = (int)reader["id"],
                                RoomNumber = reader["room_number"].ToString(),
                                RoomType = reader["room_type"].ToString(),
                                Capacity = (int)reader["capacity"],
                                PricePerNight = (decimal)reader["price_per_night"],
                                Status = reader["status"].ToString(),
                                CreatedAt = (DateTime)reader["created_at"]
                            });
                        }
                    }
                }
            }
            return rooms;
        }

        public void UpdateRoom(Room room)
        {
            using (var connection = DatabaseConnection.GetConnection())
            {
                connection.Open();
                string query = @"UPDATE rooms SET room_type=@roomType, capacity=@capacity, 
                                price_per_night=@price, status=@status WHERE id=@id";

                using (var cmd = new MySqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@id", room.Id);
                    cmd.Parameters.AddWithValue("@roomType", room.RoomType);
                    cmd.Parameters.AddWithValue("@capacity", room.Capacity);
                    cmd.Parameters.AddWithValue("@price", room.PricePerNight);
                    cmd.Parameters.AddWithValue("@status", room.Status);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void DeleteRoom(int id)
        {
            using (var connection = DatabaseConnection.GetConnection())
            {
                connection.Open();
                string query = "DELETE FROM rooms WHERE id=@id";
                using (var cmd = new MySqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}