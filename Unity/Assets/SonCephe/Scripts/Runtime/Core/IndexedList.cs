using System.Collections.Generic;

namespace SonCephe.Core
{
    /// <summary>
    /// Kayıt listeleri için sabit süreli ekleme/çıkarma: her öğe kendi dizinini tutar, çıkarırken sondaki öğe yerine taşınır.
    /// Bir harita hücresi yüzlerce eşya/ışık/kapı ile gelip gidince List.Contains/Remove toplamda karesel süre harcıyordu. Sıra korunmaz.
    /// </summary>
    public interface IIndexed { int ListIndex { get; set; } }

    public static class IndexedList
    {
        /// <summary>Öğenin ListIndex'i kayıtlı değilken -1 olmalıdır.</summary>
        public static void AddIndexed<T>(this List<T> list, T item) where T : class, IIndexed
        {
            int i = item.ListIndex;
            if (i >= 0 && i < list.Count && ReferenceEquals(list[i], item)) return;
            item.ListIndex = list.Count; list.Add(item);
        }

        public static void RemoveIndexed<T>(this List<T> list, T item) where T : class, IIndexed
        {
            int i = item.ListIndex, last = list.Count - 1;
            item.ListIndex = -1;
            if (i < 0 || i > last || !ReferenceEquals(list[i], item)) return;
            var moved = list[last];
            list[i] = moved;
            if (!ReferenceEquals(moved, item)) moved.ListIndex = i;   // yok edilmiş Unity nesnesi de olabilir: yönetilen alanı yazmak güvenli
            list.RemoveAt(last);
        }
    }
}
