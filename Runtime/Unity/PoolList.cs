using System.Collections.Generic;

namespace Abg.Bindings
{
    internal static class PoolList<T>
    {
#if UNITY_2021_1_OR_NEWER
        public static List<T> Get()
        {
            return UnityEngine.Pool.ListPool<T>.Get();
        }

        public static void Release(List<T> list)
        {
             UnityEngine.Pool.ListPool<T>.Release(list);
        }
#else
        private static List<List<T>> pool = new List<List<T>>(32);
        private static int capacity = 16;

        public static List<T> Get()
        {
            if (pool.Count > 0)
            {
                var result = pool[pool.Count - 1];
                pool.RemoveAt(pool.Count - 1);
                return result;
            }

            return new List<T>(128);
        }

        public static void Release(List<T> list)
        {
            if (pool.Count >= capacity || list.Count > 128) return;
            pool.Add(list);
        }

#endif
    }
}