using System;
using System.Windows;
using System.Windows.Controls;
using EstateRegistry.Entities;
using EstateRegistry.BusinessLogic;

namespace EstateRegistry.Forms
{
    public partial class ApplicationForm : Window
    {
        private readonly DealService _dealService = new DealService();

        public ApplicationForm()
        {
            InitializeComponent();
            // Привязываем клики к кнопкам программно для надежности
            btnSaveApplication.Click += BtnSaveApplication_Click;
            btnCancel.Click += (s, e) => DialogResult = false;
        }

        private void BtnSaveApplication_Click(object sender, RoutedEventArgs e)
        {
            // --- 🛡️ БЛОК ВАЛИДАЦИИ (Требование ТЗ) ---
            if (string.IsNullOrWhiteSpace(txtMinArea.Text) || string.IsNullOrWhiteSpace(txtMaxPrice.Text))
            {
                MessageBox.Show("Пожалуйста, заполните поля Метраж и Бюджет!", "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Проверка: метраж должен быть числом
            if (!double.TryParse(txtMinArea.Text, out double minArea) || minArea <= 0)
            {
                MessageBox.Show("Метраж должен быть положительным числом!", "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Проверка: цена должна быть числом
            if (!decimal.TryParse(txtMaxPrice.Text, out decimal maxPrice) || maxPrice <= 0)
            {
                MessageBox.Show("Бюджет должен быть положительным числом!", "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int? desiredFloor = null;
            if (!string.IsNullOrWhiteSpace(txtDesiredFloor.Text))
            {
                if (!int.TryParse(txtDesiredFloor.Text, out int floor) || floor <= 0)
                {
                    MessageBox.Show("Этаж должен быть числом!", "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                desiredFloor = floor;
            }

            // --- КОНЕЦ ВАЛИДАЦИИ ---

            // Собираем объект заявки
            string dealTypeStr = (cmbDealType.SelectedItem as ComboBoxItem).Content.ToString().Contains("Обмен") ? "exchange" : "purchase";
            int rooms = cmbRooms.SelectedIndex == 0 ? 1 : cmbRooms.SelectedIndex; // если "Не важно", ставим 1 для теста

            DealApplication app = new DealApplication
            {
                DealType = dealTypeStr,
                RoomsCount = rooms,
                MinArea = minArea,
                DesiredFloor = desiredFloor,
                MaxPrice = maxPrice
            };

            // Для теста привяжем к нашему первому покупателю из базы (Сидоров, ID = 3)
            int testClientId = 3;

            // Запускаем бизнес-логику!
            _dealService.ProcessApplication(app, testClientId);

            DialogResult = true; // Закрываем окно и обновляем таблицу
        }
    }
}