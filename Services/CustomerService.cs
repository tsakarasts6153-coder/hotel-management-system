using MySql.Data.MySqlClient;
using HotelManagementSystem.Models;
using System;
using System.Collections.Generic;

namespace HotelManagementSystem.Services
{
    public class CustomerService
    {
        public void AddCustomer(Customer customer)
        {
            using (var connection = DatabaseConnection.GetConnection())
            {
                connection.Open();
                string query = @"INSERT INTO customers (first_name, last_name, email, phone, address) 
                                VALUES (@firstName, @lastName, @email, @phone, @address)";

                using (var cmd = new MySqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@firstName", customer.FirstName);
                    cmd.Parameters.AddWithValue("@lastName", customer.LastName);
                    cmd.Parameters.AddWithValue("@email", customer.Email ?? "");
                    cmd.Parameters.AddWithValue("@phone", customer.Phone ?? "");
                    cmd.Parameters.AddWithValue("@address", customer.Address ?? "");
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<Customer> GetAllCustomers()
        {
            var customers = new List<Customer>();
            using (var connection = DatabaseConnection.GetConnection())
            {
                connection.Open();
                string query = "SELECT * FROM customers";
                using (var cmd = new MySqlCommand(query, connection))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            customers.Add(new Customer
                            {
                                Id = (int)reader["id"],
                                FirstName = reader["first_name"].ToString(),
                                LastName = reader["last_name"].ToString(),
                                Email = reader["email"].ToString(),
                                Phone = reader["phone"].ToString(),
                                Address = reader["address"].ToString(),
                                CreatedAt = (DateTime)reader["created_at"]
                            });
                        }
                    }
                }
            }
            return customers;
        }

        public void UpdateCustomer(Customer customer)
        {
            using (var connection = DatabaseConnection.GetConnection())
            {
                connection.Open();
                string query = @"UPDATE customers SET first_name=@firstName, last_name=@lastName, 
                                email=@email, phone=@phone, address=@address WHERE id=@id";

                using (var cmd = new MySqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@id", customer.Id);
                    cmd.Parameters.AddWithValue("@firstName", customer.FirstName);
                    cmd.Parameters.AddWithValue("@lastName", customer.LastName);
                    cmd.Parameters.AddWithValue("@email", customer.Email ?? "");
                    cmd.Parameters.AddWithValue("@phone", customer.Phone ?? "");
                    cmd.Parameters.AddWithValue("@address", customer.Address ?? "");
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void DeleteCustomer(int id)
        {
            using (var connection = DatabaseConnection.GetConnection())
            {
                connection.Open();
                string query = "DELETE FROM customers WHERE id=@id";
                using (var cmd = new MySqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}