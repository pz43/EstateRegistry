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

        private void btnAddNewApartment_Click(object sender, RoutedEventArgs e)
        {
            AddApartmentForm addForm = new AddApartmentForm();
            addForm.Owner = this;
            if (addForm.ShowDialog() == true)
            {
                LoadData(); // Перезагружаем таблицу, чтобы сразу увидеть новую квартиру!
            }
        }
        private void btnApplyFilter_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Считываем выбранное количество комнат
                int selectedRooms = cmbRoomsFilter.SelectedIndex; // 0 - "Все", 1 - "1", 2 - "2" и т.д.

                // Считываем метраж и цену (если пусто — ставим дефолтные границы)
                double minArea = string.IsNullOrWhiteSpace(txtMinAreaFilter.Text) ? 0 : Convert.ToDouble(txtMinAreaFilter.Text);
                decimal maxPrice = string.IsNullOrWhiteSpace(txtMaxPriceFilter.Text) ? decimal.MaxValue : Convert.ToDecimal(txtMaxPriceFilter.Text);

                // Если выбрано "Все", то просто грузим всё подряд с учетом метража и цены
                if (selectedRooms == 0)
                {
                    dgApartments.ItemsSource = _repo.GetAllApartments(); // Для простоты возвращаем общую базу
                }
                else
                {
                    // Фильтруем список из базы данных с помощью встроенного поиска LINQ
                    var allApartments = _repo.GetAllApartments();
                    var filtered = allApartments.FindAll(a => a.RoomsCount == selectedRooms && a.Area >= minArea && a.Price <= maxPrice);
                    dgApartments.ItemsSource = filtered;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка фильтрации! Проверьте корректность числовых данных.\nДетали: {ex.Message}", "Ошибка");
            }
        }
    }
}