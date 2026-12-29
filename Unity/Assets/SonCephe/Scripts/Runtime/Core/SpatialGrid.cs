using System;
using System.Collections.Generic;

namespace SonCephe.Core
{
    /// <summary>Izgaraya kaydolan nesne: hangi gözde ve gözün kaçıncı sırasında olduğunu kendisi tutar (kayıtlı değilken GridSlot -1).</summary>
    public interface IGridItem { long GridCell { get; set; } int GridSlot { get; set; } }

    /// <summary>
    /// Yatay düzlemde gözlere bölünmüş kayıt: "yakınımdakiler" sorusu bütün listeyi gezmeden yanıtlanır.
    /// Ekleme, taşıma ve çıkarma sabit sürelidir; ısındıktan sonra bellek ayırmaz (boşalan gözler saklanıp yeniden kullanılır). Saf sınıftır, testlidir.
    /// </summary>
    public sealed class SpatialGrid<T> where T : class, IGridItem
    {
        struct Slot { public T item; public float x, z; }
        sealed class Bucket { public Slot[] a = new Slot[4]; public int n; }

        readonly Dictionary<long, Bucket> m_Cells = new Dictionary<long, Bucket>(256);
        readonly Stack<Bucket> m_Free = new Stack<Bucket>(64);
        readonly float m_Inv;

        public int Count { get; private set; }
        public int CellCount => m_Cells.Count;

        public SpatialGrid(float cellSize) { m_Inv = 1f / Math.Max(0.01f, cellSize); }

        int Axis(float v) => (int)Math.Floor(v * m_Inv);
        static long Key(int x, int z) => ((long)x << 32) | (uint)z;

        /// <summary>Kaydeder ya da kayıtlıysa yeni yerine taşır.</summary>
        public void Put(T item, float x, float z)
        {
            long k = Key(Axis(x), Axis(z));
            if (item.GridSlot >= 0)
            {
                if (item.GridCell == k && m_Cells.TryGetValue(k, out var same) && item.GridSlot < same.n && ReferenceEquals(same.a[item.GridSlot].item, item))
                { same.a[item.GridSlot].x = x; same.a[item.GridSlot].z = z; return; }
                Remove(item);
            }
            if (!m_Cells.TryGetValue(k, out var b)) { b = m_Free.Count > 0 ? m_Free.Pop() : new Bucket(); m_Cells[k] = b; }
            if (b.n == b.a.Length) Array.Resize(ref b.a, b.n * 2);
            b.a[b.n] = new Slot { item = item, x = x, z = z };
            item.GridCell = k; item.GridSlot = b.n++;
            Count++;
        }

        public void Remove(T item)
        {
            int i = item.GridSlot;
            item.GridSlot = -1;
            if (i < 0 || !m_Cells.TryGetValue(item.GridCell, out var b) || i >= b.n || !ReferenceEquals(b.a[i].item, item)) return;
            int last = --b.n;
            if (i != last) { b.a[i] = b.a[last]; b.a[i].item.GridSlot = i; }
            b.a[last] = default;
            Count--;
            if (b.n == 0) { m_Cells.Remove(item.GridCell); m_Free.Push(b); }
        }

        /// <summary>Yatay uzaklığı radius'u aşmayan kayıtları listeye ekler (listeyi boşaltmaz). Sıra belirli değildir.</summary>
        public void Query(float x, float z, float radius, List<T> result)
        {
            float r2 = radius * radius;
            int x1 = Axis(x + radius), z0 = Axis(z - radius), z1 = Axis(z + radius);
            for (int cx = Axis(x - radius); cx <= x1; cx++)
                for (int cz = z0; cz <= z1; cz++)
                {
                    if (!m_Cells.TryGetValue(Key(cx, cz), out var b)) continue;
                    for (int i = 0; i < b.n; i++)
                    {
                        float dx = b.a[i].x - x, dz = b.a[i].z - z;
                        if (dx * dx + dz * dz <= r2) result.Add(b.a[i].item);
                    }
                }
        }
    }
}
