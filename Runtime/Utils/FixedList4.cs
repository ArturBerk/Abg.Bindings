using System;
using System.Collections.Generic;

namespace Abg.Bindings
{
    public struct Disposables : IDisposable
    {
        private FixedList4<IDisposable> fastList;
        private List<IDisposable> disposables;

        public void Dispose()
        {
            for (int i = 0; i < fastList.Count; i++)
            {
                fastList[i].Dispose();
            }
            if (disposables == null) return;
            foreach (var d in disposables)
            {
                d.Dispose();
            }
            disposables = null;
        }

        public static Disposables operator +(Disposables disposables, IDisposable d)
        {
            if (disposables.fastList.Count < disposables.fastList.Capacity)
            {
                disposables.fastList.Add(d);
                return disposables;
            }
            
            if (disposables.disposables == null) disposables.disposables = new List<IDisposable>(8);
            disposables.disposables.Add(d);
            return disposables;
        }
        
        public static Disposables operator +(Disposables disposables, (IDisposable d1, IDisposable d2) p)
        {
            disposables += p.d1;
            disposables += p.d2;
            return disposables;
        }
        
        public static Disposables operator +(Disposables disposables, (IDisposable d1, IDisposable d2, IDisposable d3) p)
        {
            disposables += p.d1;
            disposables += p.d2;
            disposables += p.d3;
            return disposables;
        }
    }
    
    internal struct FixedList4<T>
    {
        private T item0;
        private T item1;
        private T item2;
        private T item3;
        private int count;

        public int Count => count;
        public int Capacity => 4;

        public T this[int index]
        {
            get
            {
                switch (index)
                {
                    case 0: return item0;
                    case 1: return item1;
                    case 2: return item2;
                    case 3: return item3;
                }

                throw new IndexOutOfRangeException();
            }
            set
            {
                switch (index)
                {
                    case 0:
                        item0 = value;
                        return;
                    case 1:
                        item1 = value;
                        return;
                    case 2:
                        item2 = value;
                        return;
                    case 3:
                        item3 = value;
                        return;
                }

                throw new IndexOutOfRangeException();
            }
        }

        public void Add(in T value)
        {
            switch (count)
            {
                case 0:
                    item0 = value;
                    ++count;
                    return;
                case 1:
                    item1 = value;
                    ++count;
                    return;
                case 2:
                    item2 = value;
                    ++count;
                    return;
                case 3:
                    item3 = value;
                    ++count;
                    return;
            }

            throw new IndexOutOfRangeException();
        }

        public void Clear()
        {
            count = 0;
        }
    }
}