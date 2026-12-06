using System;

namespace EstateRegistry.Entities
{
    /// <summary>
    /// Класс сущности Квартиры (Картотека объектов недвижимости)
    /// </summary>
    public class Apartment
    {
        public int Id { get; set; }
        public int? OwnerId { get; set; } // ID клиента-продавца
        public double Area { get; set; } // Метраж квартиры
        public int RoomsCount { get; set; } // Количество комнат
        public int Floor { get; set; } // Этаж
        public int TotalFloors { get; set; } // Всего этажей в доме
        public string Address { get; set; } // Адрес квартиры
        public decimal Price { get; set; } // Стоимость квартиры
        public string Status { get; set; } // Статус (available, reserved, sold)
    }
}
