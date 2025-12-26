namespace Server.Modules.Sorting;

/// <summary>
/// Результат сортировки с метаданными
/// </summary>
public class SortResult
{
    public int[] SortedArray { get; set; } = new int[0];
    public int PassesCount { get; set; }
    public long ExecutionTimeMs { get; set; }
    public DateTime CompletionTime { get; set; }
}

/// <summary>
/// Модуль челночной сортировки (Cocktail Shaker Sort)
/// Алгоритм Дональда Кнута - двунаправленная пузырьковая сортировка
/// </summary>
public class CocktailShakerSortModule
{
    /// <summary>
    /// Сортирует массив чисел методом челночной сортировки (по возрастанию)
    /// </summary>
    /// <param name="array">Массив для сортировки</param>
    /// <returns>Отсортированный массив</returns>
    public int[] Sort(int[] array)
    {
        if (array == null || array.Length == 0)
            return new int[0];
        
        if (array.Length <= 1)
            return (int[])array.Clone();

        var sortedArray = (int[])array.Clone();
        bool swapped = true;
        int start = 0;
        int end = sortedArray.Length - 1;

        while (swapped)
        {
            swapped = false;

            // Проход слева направо (прямой проход)
            for (int i = start; i < end; i++)
            {
                if (sortedArray[i] > sortedArray[i + 1])
                {
                    (sortedArray[i], sortedArray[i + 1]) = (sortedArray[i + 1], sortedArray[i]);
                    swapped = true;
                }
            }

            // Если ничего не было заменено, массив отсортирован
            if (!swapped)
                break;

            // Сужаем правую границу (последний элемент уже на своем месте)
            end--;
            swapped = false;

            // Проход справа налево (обратный проход)
            for (int i = end; i > start; i--)
            {
                if (sortedArray[i] < sortedArray[i - 1])
                {
                    (sortedArray[i], sortedArray[i - 1]) = (sortedArray[i - 1], sortedArray[i]);
                    swapped = true;
                }
            }

            // Сужаем левую границу (первый элемент уже на своем месте)
            start++;
        }

        return sortedArray;
    }

    /// <summary>
    /// Сортирует массив с указанием направления
    /// </summary>
    /// <param name="array">Массив для сортировки</param>
    /// <param name="ascending">true для сортировки по возрастанию, false для убывания</param>
    /// <returns>Отсортированный массив</returns>
    public int[] Sort(int[] array, bool ascending)
    {
        var sorted = Sort(array);
        if (!ascending)
        {
            Array.Reverse(sorted);
        }
        return sorted;
    }

    /// <summary>
    /// Сортирует массив с возвратом метаданных (количество проходов, время выполнения)
    /// </summary>
    /// <param name="array">Массив для сортировки</param>
    /// <param name="ascending">true для сортировки по возрастанию, false для убывания</param>
    /// <returns>Результат сортировки с метаданными</returns>
    public SortResult SortWithMetadata(int[] array, bool ascending = true)
    {
        var startTime = DateTime.UtcNow;
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();

        if (array == null || array.Length == 0)
        {
            return new SortResult
            {
                SortedArray = new int[0],
                PassesCount = 0,
                ExecutionTimeMs = 0,
                CompletionTime = DateTime.UtcNow
            };
        }
        
        if (array.Length <= 1)
        {
            return new SortResult
            {
                SortedArray = (int[])array.Clone(),
                PassesCount = 0,
                ExecutionTimeMs = 0,
                CompletionTime = DateTime.UtcNow
            };
        }

        var sortedArray = (int[])array.Clone();
        bool swapped = true;
        int start = 0;
        int end = sortedArray.Length - 1;
        int passesCount = 0;

        while (swapped)
        {
            swapped = false;

            // Проход слева направо (прямой проход)
            for (int i = start; i < end; i++)
            {
                if (ascending ? sortedArray[i] > sortedArray[i + 1] : sortedArray[i] < sortedArray[i + 1])
                {
                    (sortedArray[i], sortedArray[i + 1]) = (sortedArray[i + 1], sortedArray[i]);
                    swapped = true;
                }
            }
            
            passesCount++; // Учитываем прямой проход

            // Если ничего не было заменено, массив отсортирован
            if (!swapped)
                break;

            // Сужаем правую границу (последний элемент уже на своем месте)
            end--;
            swapped = false;

            // Проход справа налево (обратный проход)
            for (int i = end; i > start; i--)
            {
                if (ascending ? sortedArray[i] < sortedArray[i - 1] : sortedArray[i] > sortedArray[i - 1])
                {
                    (sortedArray[i], sortedArray[i - 1]) = (sortedArray[i - 1], sortedArray[i]);
                    swapped = true;
                }
            }
            
            passesCount++; // Учитываем обратный проход

            // Сужаем левую границу (первый элемент уже на своем месте)
            start++;
        }

        stopwatch.Stop();
        var completionTime = DateTime.UtcNow;

        return new SortResult
        {
            SortedArray = sortedArray,
            PassesCount = passesCount,
            ExecutionTimeMs = stopwatch.ElapsedMilliseconds,
            CompletionTime = completionTime
        };
    }
}

