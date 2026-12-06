using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using EstateRegistry.DataAccess;
using EstateRegistry.Entities;
using System.Windows;

namespace EstateRegistry.BusinessLogic
{
    public class DealService
    {
        private readonly DatabaseContext _context = new DatabaseContext();

        /// <summary>
        /// Главный алгоритм обработки заявки (Поиск вариантов или сохранение в лист ожидания)
        /// </summary>
        public void ProcessApplication(DealApplication app, int clientId)
        {
            // 1. Формируем SQL-запрос для поиска подходящих вариантов
            // Ищем свободные квартиры, подходящие под критерии (комнаты, метраж и бюджет)
            string searchQuery = @"SELECT * FROM apartments 
                                   WHERE status = 'available' 
                                   AND rooms_count = @rooms 
                                   AND area >= @minArea 
                                   AND price <= @maxPrice";

            List<Apartment> matchedApartments = new List<Apartment>();

            using (MySqlConnection connection = _context.GetConnection())
            {
                using (MySqlCommand command = new MySqlCommand(searchQuery, connection))
                {
                    command.Parameters.AddWithValue("@rooms", app.RoomsCount);
                    command.Parameters.AddWithValue("@minArea", app.MinArea ?? 0);
                    command.Parameters.AddWithValue("@maxPrice", app.MaxPrice ?? decimal.MaxValue);

                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            matchedApartments.Add(new Apartment { Id = Convert.ToInt32(reader["id"]) });
                        }
                    }
                }

                // 2. Проверяем результаты поиска
                if (matchedApartments.Count > 0)
                {
                    // Варианты найдены! Берем первый попавшийся и бронируем его
                    int apartmentId = matchedApartments[0].Id;

                    // Обновляем статус квартиры
                    string updateApartment = "UPDATE apartments SET status = 'reserved' WHERE id = @id";
                    using (MySqlCommand cmd = new MySqlCommand(updateApartment, connection))
                    {
                        cmd.Parameters.AddWithValue("@id", apartmentId);
                        cmd.ExecuteNonQuery();
                    }

                    // Сохраняем заявку со статусом 'processed' (Обработана)
                    string insertApp = @"INSERT INTO deal_applications (client_id, deal_type, min_area, rooms_count, max_price, status) 
                                         VALUES (@clientId, @dealType, @minArea, @rooms, @maxPrice, 'processed')";
                    using (MySqlCommand cmd = new MySqlCommand(insertApp, connection))
                    {
                        cmd.Parameters.AddWithValue("@clientId", clientId);
                        cmd.Parameters.AddWithValue("@dealType", app.DealType);
                        cmd.Parameters.AddWithValue("@minArea", app.MinArea);
                        cmd.Parameters.AddWithValue("@rooms", app.RoomsCount);
                        cmd.Parameters.AddWithValue("@maxPrice", app.MaxPrice);
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show($"Успешно! Найдена подходящая квартира (ID: {apartmentId}) и забронирована за клиентом.",
                                    "Информационное уведомление", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    // ПОДХОДЯЩИХ ВАРИАНТОВ НЕТ! 
                    // Автоматически сохраняем в базу со статусом 'waiting_list' (Лист ожидания) по ТЗ
                    string insertWaiting = @"INSERT INTO deal_applications (client_id, deal_type, min_area, rooms_count, max_price, status) 
                                             VALUES (@clientId, @dealType, @minArea, @rooms, @maxPrice, 'waiting_list')";

                    using (MySqlCommand cmd = new MySqlCommand(insertWaiting, connection))
                    {
                        cmd.Parameters.AddWithValue("@clientId", clientId);
                        cmd.Parameters.AddWithValue("@dealType", app.DealType);
                        cmd.Parameters.AddWithValue("@minArea", app.MinArea);
                        cmd.Parameters.AddWithValue("@rooms", app.RoomsCount);
                        cmd.Parameters.AddWithValue("@maxPrice", app.MaxPrice);
                        cmd.ExecuteNonQuery();
                    }

                    // Оповещаем риелтора (Требование ТЗ)
                    MessageBox.Show("Подходящих вариантов не обнаружено!\nКлиент занесен в клиентскую базу.\nЗаявка сохранена в ЛИСТ ОЖИДАНИЯ.",
                                    "Информационное уведомление", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
        }
    }
}