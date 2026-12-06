namespace EstateRegistry.Entities
{
    /// <summary>
    /// Класс сущности Клиента (Покупатель / Продавец)
    /// </summary>
    public class Client
    {
        public int Id { get; set; }
        public string FullName { get; set; } // ФИО риелтора/клиента
        public string Phone { get; set; } // Телефон
        public string ClientType { get; set; } // buyer, seller, both
    }
}
