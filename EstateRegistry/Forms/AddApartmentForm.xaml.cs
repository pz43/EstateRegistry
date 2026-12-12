using System;
using System.Windows;
using EstateRegistry.Entities;
using EstateRegistry.DataAccess;

namespace EstateRegistry.Forms
{
    public partial class AddApartmentForm : Window
    {
        private readonly ApartmentRepository _repo = new ApartmentRepository();

        public AddApartmentForm()
        {
            InitializeComponent();
            btnSave.Click += BtnSave_Click;
            btnCancel.Click += (s, e) => DialogResult = false;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            // --- 🛡️ Патч Валидации ---
            if (string.IsNullOrWhiteSpace(txtAddress.Text) || string.IsNullOrWhiteSpace(txtArea.Text) ||
                string.IsNullOrWhiteSpace(txtRooms.Text) || string.IsNullOrWhiteSpace(txtPrice.Text))
            {
                MessageBox.Show("Заполните обязательные поля (Адрес, Метраж, Комнаты, Цена)!", "Ошибка");
                return;
            }

            if (!double.TryParse(txtArea.Text, out double area) || area <= 0 ||
                !int.TryParse(txtRooms.Text, out int rooms) || rooms <= 0 ||
                !decimal.TryParse(txtPrice.Text, out decimal price) || price <= 0 ||
                !int.TryParse(txtFloor.Text, out int floor) || floor <= 0 ||
                !int.TryParse(txtTotalFloors.Text, out int totalFloors) || totalFloors <= 0)
            {
                MessageBox.Show("Поля Метраж, Комнаты, Этаж и Цена должны содержать только положительные числа!", "Ошибка валидации");
                return;
            }

            if (floor > totalFloors)
            {
                MessageBox.Show("Текущий этаж не может быть выше этажности дома!", "Ошибка логики");
                return;
            }
            // --- Конец валидации ---

            Apartment apt = new Apartment
            {
                OwnerId = 1, // Тестовый продавец из БД
                Address = txtAddress.Text,
                Area = area,
                RoomsCount = rooms,
                Floor = floor,
                TotalFloors = totalFloors,
                Price = price
            };

            _repo.AddApartment(apt);
            MessageBox.Show("Объект успешно добавлен в картотеку недвижимости!", "Успех");
            DialogResult = true;
        }
    }
}
