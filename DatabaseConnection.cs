using System;
using MySql.Data.MySqlClient;

namespace HotelManagementSystem
{
    public class DatabaseConnection
    {
        private static readonly string connectionString = "Server=localhost;Database=hotel_db;Uid=root;Pwd=your_password;";

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }

        public static void InitializeDatabase()
        {
            try
            {
                using (var connection = GetConnection())
                {
                    connection.Open();
                    string[] queries = new string[]
                    {
                        // Customers Table
                        @"CREATE TABLE IF NOT EXISTS customers (
                            id INT PRIMARY KEY AUTO_INCREMENT,
                            first_name VARCHAR(100) NOT NULL,
                            last_name VARCHAR(100) NOT NULL,
                            email VARCHAR(100) UNIQUE,
                            phone VARCHAR(20),
                            address VARCHAR(255),
                            created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
                        )",
                        // Rooms Table
                        @"CREATE TABLE IF NOT EXISTS rooms (
                            id INT PRIMARY KEY AUTO_INCREMENT,
                            room_number VARCHAR(10) NOT NULL UNIQUE,
                            room_type VARCHAR(50) NOT NULL,
                            capacity INT NOT NULL,
                            price_per_night DECIMAL(10,2) NOT NULL,
                            status VARCHAR(20) DEFAULT 'Available',
                            created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
                        )",
                        // Reservations Table
                        @"CREATE TABLE IF NOT EXISTS reservations (
                            id INT PRIMARY KEY AUTO_INCREMENT,
                            customer_id INT NOT NULL,
                            room_id INT NOT NULL,
                            check_in_date DATE NOT NULL,
                            check_out_date DATE NOT NULL,
                            total_price DECIMAL(10,2),
                            status VARCHAR(20) DEFAULT 'Active',
                            created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
                            FOREIGN KEY (customer_id) REFERENCES customers(id) ON DELETE CASCADE,
                            FOREIGN KEY (room_id) REFERENCES rooms(id) ON DELETE CASCADE
                        )"
                    };

                    foreach (var query in queries)
                    {
                        using (var cmd = new MySqlCommand(query, connection))
                        {
                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Veritabanı başarıyla hazırlandı!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Veritabanı hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}