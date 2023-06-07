using System;
using System.Collections;
using System.Collections.Generic;

namespace Abg.Bindings
{
    public class ListObservable<T> : IList<T>, IReadOnlyList<T>, IList, ICollectionObservable
    {
        private readonly List<T> internalCollection;

        public ListObservable()
        {
            internalCollection = new List<T>();
        }

        public ListObservable(IEnumerable<T> initializeWithCollection)
        {
            internalCollection = new List<T>(initializeWithCollection);
        }

        public IEnumerator<T> GetEnumerator()
        {
            return internalCollection.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public void Add(T item)
        {
            internalCollection.Add(item);
            OnChanged?.Invoke();
        }

        public int Add(object value)
        {
            internalCollection.Add((T)value);
            OnChanged?.Invoke();
            return internalCollection.Count;
        }

        public bool Contains(object value)
        {
            return internalCollection.Contains((T)value);
        }

        public int IndexOf(object value)
        {
            return internalCollection.IndexOf((T)value);
        }

        public void Insert(int index, object value)
        {
            internalCollection.Insert(index, (T)value);
            OnChanged?.Invoke();
        }

        public void Remove(object value)
        {
            var indexToRemove = internalCollection.IndexOf((T)value);
            if (indexToRemove < 0) return;
            internalCollection.RemoveAt(indexToRemove);
            OnChanged?.Invoke();
        }

        public void Clear()
        {
            if (internalCollection.Count == 0) return;
            internalCollection.Clear();
            OnChanged?.Invoke();
        }

        public bool Contains(T item)
        {
            return internalCollection.Contains(item);
        }

        public void CopyTo(T[] array, int arrayIndex)
        {
            internalCollection.CopyTo(array, arrayIndex);
        }

        public bool Remove(T item)
        {
            var indexToRemove = internalCollection.IndexOf(item);
            if (indexToRemove < 0) return false;
            internalCollection.RemoveAt(indexToRemove);
            OnChanged?.Invoke();
            return true;
        }

        public void CopyTo(Array array, int index)
        {
            internalCollection.CopyTo((T[])array, index);
        }

        public int Count => internalCollection.Count;

        public bool IsSynchronized => false;

        public object SyncRoot { get; } = new object();

        public bool IsReadOnly => false;

        object IList.this[int index]
        {
            get => internalCollection[index];
            set => internalCollection[index] = (T)value;
        }

        public int IndexOf(T item)
        {
            return internalCollection.IndexOf(item);
        }

        public void Sort(Comparison<T> comparison)
        {
            if (internalCollection.Count < 2) return;
            internalCollection.Sort(comparison);
            OnChanged?.Invoke();
        }

        public void Insert(int index, T item)
        {
            internalCollection.Insert(index, item);
            OnChanged?.Invoke();
        }

        public void RemoveAt(int index)
        {
            if (index < 0 || index >= internalCollection.Count) throw new IndexOutOfRangeException();
            OnChanged?.Invoke();
        }

        public bool IsFixedSize => false;

        public Updater Update()
        {
            return new Updater(this);
        }

        public T this[int index]
        {
            get => internalCollection[index];
            set => internalCollection[index] = value;
        }

        public event Action OnChanged;

        public struct Updater : IDisposable
        {
            private readonly ListObservable<T> list;
            private bool hasChanges;

            internal Updater(ListObservable<T> list)
            {
                this.list = list;
                hasChanges = false;
            }

            public void Clear()
            {
                hasChanges = hasChanges || list.internalCollection.Count > 0;
                list.internalCollection.Clear();
            }

            public void Add(T value)
            {
                list.internalCollection.Add(value);
                hasChanges = true;
            }

            public void Remove(T value)
            {
                list.internalCollection.Remove(value);
                hasChanges = true;
            }

            public void RemoveAt(int index)
            {
                list.internalCollection.RemoveAt(index);
                hasChanges = true;
            }

            public void Insert(int index, T value)
            {
                list.internalCollection.Insert(index, value);
                hasChanges = true;
            }

            public void Dispose()
            {
                if (hasChanges)
                    list.OnChanged?.Invoke();
            }
        }
    }
}