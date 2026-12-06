using System;
using System.Windows;
using EstateRegistry.DataAccess;

namespace EstateRegistry.Forms
{
    public partial class MainRegistryForm : Window
    {
        private readonly ApartmentRepository _repo = new ApartmentRepository();

        public MainRegistryForm()
        {
            InitializeComponent();
            LoadData(); // Грузим данные при старте окна
        }

        /// <summary>
        /// Подгрузка квартир из базы данных в DataGrid
        /// </summary>
        private void LoadData()
        {
            try
            {
                dgApartments.ItemsSource = _repo.GetAllApartments();
            }
            catch { /* Ошибка уже обработана внутри контекста */ }
        }

        /// <summary>
        /// Нажатие на кнопку "Оформить новую заявку..."
        /// </summary>
        private void btnOpenApplicationForm_Click(object sender, RoutedEventArgs e)
        {
            // Открываем второе окно поверх главного
            ApplicationForm appForm = new ApplicationForm();
            appForm.Owner = this;
            if (appForm.ShowDialog() == true)
            {
                LoadData(); // Перезагружаем таблицу, если что-то изменилось
            }
        }

        // Заглушка для добавления квартиры (чтобы проект компилировался)
        private void btnAddNewApartment_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Функция добавления новых объектов будет доступна в финальном релизе.", "Служебное сообщение");
        }
        private void btnApplyFilter_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Фильтрация картотеки будет добавлена в финальном патче.", "Информационное уведомление");
        }
    }
}