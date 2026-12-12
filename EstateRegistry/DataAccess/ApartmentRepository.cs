using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using EstateRegistry.Entities;

namespace EstateRegistry.DataAccess
{
    /// <summary>
    /// Класс для выполнения SQL-запросов к таблице квартир
    /// </summary>
    public class ApartmentRepository
    {
        private readonly DatabaseContext _context = new DatabaseContext();

        /// <summary>
        /// Получить все квартиры из картотеки для отображения в таблице
        /// </summary>
        public List<Apartment> GetAllApartments()
        {
            List<Apartment> apartments = new List<Apartment>();
            string query = "SELECT * FROM apartments";

            // Метод GetConnection() уже содержит try-catch и защитит от вылета
            using (MySqlConnection connection = _context.GetConnection())
            {
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Apartment apartment = new Apartment
                            {
                                Id = Convert.ToInt32(reader["id"]),
                                OwnerId = reader["owner_id"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["owner_id"]),
                                Area = Convert.ToDouble(reader["area"]),
                                RoomsCount = Convert.ToInt32(reader["rooms_count"]),
                                Floor = Convert.ToInt32(reader["floor"]),
                                TotalFloors = Convert.ToInt32(reader["total_floors"]),
                                Address = reader["address"].ToString(),
                                Price = Convert.ToDecimal(reader["price"]),
                                Status = reader["status"].ToString()
                            };
                            apartments.Add(apartment);
                        }
                    }
                }
            }
            return apartments;
        }
    public void AddApartment(Apartment apt)
        {
            string query = @"INSERT INTO apartments (owner_id, area, rooms_count, floor, total_floors, address, price, status) 
                     VALUES (@owner, @area, @rooms, @floor, @total, @address, @price, 'available')";

            using (MySql.Data.MySqlClient.MySqlConnection connection = _context.GetConnection())
            {
                using (MySql.Data.MySqlClient.MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@owner", apt.OwnerId);
                    command.Parameters.AddWithValue("@area", apt.Area);
                    command.Parameters.AddWithValue("@rooms", apt.RoomsCount);
                    command.Parameters.AddWithValue("@floor", apt.Floor);
                    command.Parameters.AddWithValue("@total", apt.TotalFloors);
                    command.Parameters.AddWithValue("@address", apt.Address);
                    command.Parameters.AddWithValue("@price", apt.Price);
                    command.ExecuteNonQuery();
                }
            }
        }

    }
}
