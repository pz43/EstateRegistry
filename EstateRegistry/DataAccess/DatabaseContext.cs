using MySql.Data.MySqlClient;
using System;

namespace EstateRegistry.DataAccess
{
    /// <summary>
    /// Класс для управления подключением к базе данных MySQL/MariaDB (Open Server)
    /// </summary>
    public class DatabaseContext
    {
        // Строка подключения к нашему Open Server
        // Пароль оставляем пустым "", так как по умолчанию в Open Server пароля у root нет
        private readonly string _connectionString = "Server=127.0.0.1;Port=3306;Database=real_estate_db;Uid=root;Pwd=;charset=utf8mb4;";

        /// <summary>
        /// Метод для получения открытого соединения с базой данных
        /// </summary>
        public MySqlConnection GetConnection()
        {
            MySqlConnection connection = new MySqlConnection(_connectionString);
            try
            {
                connection.Open();
                return connection;
            }
            catch (Exception ex)
            {
                // Если база данных отключена или порт занят, выводим понятную ошибку
                System.Windows.MessageBox.Show(
                    $"Ошибка подключения к базе данных Open Server!\nУбедитесь, что флажок зелёный.\nДетали: {ex.Message}",
                    "Ошибка DA_Connection",
                    System.Windows.MessageBoxButton.OK,
                    System.Windows.MessageBoxImage.Error
                );
                throw;
            }
        }
    }
}
