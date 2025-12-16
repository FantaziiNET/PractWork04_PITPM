namespace ClassLib
{
    public enum NotificationType
    {
        Info,
        Warning,
        Error,
        System
    }

    // Определение enum для поля сортировки
    public enum SortNotificationBy
    {
        Date,      // Сортировка по дате создания (CreatedAt)
        Priority,  // Сортировка по приоритету (Priority)
        Title      // Сортировка по заголовку (Title)
    }

    // Класс уведомления
    public class Notification
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty; // Используем инициализатор для избежания warning CS8618
        public string? Content { get; set; }
        public NotificationType Type { get; set; } // Info, Warning, Error, System
        public DateTime CreatedAt { get; set; }
        public int Priority { get; set; } // 0 (низкий) до 5 (высокий)
        public bool IsRead { get; set; }
    }

    // Класс опций фильтрации и сортировки
    public class NotificationFilterOptions
    {
        public bool? IsRead { get; set; }
        public NotificationType[]? Types { get; set; } // список нужных типов
        public string? SearchText { get; set; }
        public int? MinPriority { get; set; }
        public SortNotificationBy? SortBy { get; set; } // по Date, Priority, Title
        public bool Descending { get; set; }
    }
}
