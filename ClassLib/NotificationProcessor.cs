namespace ClassLib
{
    public static class NotificationProcessor // Используем статический класс, если метод не зависит от состояния экземпляра
    {
        /// <summary>
        /// Filters and sorts a list of notifications based on provided options.
        /// </summary>
        /// <param name="notifications">The input collection of notifications.</param>
        /// <param name="options">The options defining filter and sort criteria.</param>
        /// <returns>A filtered and sorted enumerable of notifications.</returns>
        public static IEnumerable<Notification> FilterAndSort(
            IEnumerable<Notification> notifications,
            NotificationFilterOptions options
        )
        {
            if (notifications == null)
            {
                // Логично возвращать пустую коллекцию, если входная коллекция null
                return Enumerable.Empty<Notification>();
            }

            // Приводим к IQueryable для эффективного построения запроса LINQ.
            // При вызове ToList/GetEnumerator запрос будет выполнен.
            var query = notifications.AsQueryable();

            // 1. Фильтрация
            // IsRead
            if (options?.IsRead.HasValue == true)
            {
                query = query.Where(n => n.IsRead == options.IsRead.Value);
            }

            // Types
            if (options?.Types != null && options.Types.Length > 0)
            {
                query = query.Where(n => options.Types.Contains(n.Type));
            }

            // MinPriority
            if (options?.MinPriority.HasValue == true)
            {
                query = query.Where(n => n.Priority >= options.MinPriority.Value);
            }

            // SearchText
            if (!string.IsNullOrWhiteSpace(options?.SearchText))
            {
                var searchTextLower = options.SearchText.ToLowerInvariant();
                query = query.Where(n =>
                    (!string.IsNullOrEmpty(n.Title) && n.Title.Contains(searchTextLower, StringComparison.InvariantCultureIgnoreCase)) ||
                    (!string.IsNullOrEmpty(n.Content) && n.Content.Contains(searchTextLower, StringComparison.InvariantCultureIgnoreCase))
                );
            }

            // 2. Сортировка
            // Важно: сначала сортировка, потом фильтрация может быть неэффективной.
            // Мы сначала фильтруем, потом сортируем.
            IOrderedQueryable<Notification>? orderedQuery = null;

            if (options?.SortBy.HasValue == true)
            {
                switch (options.SortBy.Value)
                {
                    case SortNotificationBy.Date:
                        orderedQuery = options.Descending ? query.OrderByDescending(n => n.CreatedAt) : query.OrderBy(n => n.CreatedAt);
                        break;
                    case SortNotificationBy.Priority:
                        orderedQuery = options.Descending ? query.OrderByDescending(n => n.Priority) : query.OrderBy(n => n.Priority);
                        break;
                    case SortNotificationBy.Title:
                        orderedQuery = options.Descending ? query.OrderByDescending(n => n.Title) : query.OrderBy(n => n.Title);
                        break;
                    default:
                        // Если SortBy задан, но не соответствует известным значениям, можно бросить исключение или отсортировать по умолчанию.
                        // Для простоты, отсортируем по ID по возрастанию, если значение неизвестно.
                        orderedQuery = query.OrderBy(n => n.Id);
                        break;
                }
            }
            else
            {
                // Если SortBy не задан, всё равно нужно обеспечить стабильный порядок вывода, например, по ID.
                orderedQuery = query.OrderBy(n => n.Id);
            }

            // Применяем сортировку (если была задана или использована по умолчанию)
            query = orderedQuery;

            // Возвращаем результат как IEnumerable
            return query;
        }
    }
}
