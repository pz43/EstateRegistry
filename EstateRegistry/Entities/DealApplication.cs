using System;

namespace EstateRegistry.Entities
{
    /// <summary>
    /// Класс сущности Заявки на купле-продажу
    /// </summary>
    public class DealApplication
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public string DealType { get; set; } // purchase, sale

        // Критерии подбора недвижимости из ТЗ
        public double? MinArea { get; set; } // Желаемый метраж
        public int? RoomsCount { get; set; } // Желаемое количество комнат
        public int? DesiredFloor { get; set; } // Желаемый этаж
        public decimal? MaxPrice { get; set; } // Максимальный бюджет

        public string Status { get; set; } // active, processed, waiting_list, cancelled
        public DateTime CreatedAt { get; set; } // Дата создания
    }
}
