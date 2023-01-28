using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Abg.Bindings
{
    internal static class Extensions
    {
        public static bool TryGetAncestor<T>(this VisualElement ve, out T bindingEditor) where T : class
        {
            bindingEditor = ve.GetFirstAncestorOfType<T>();
            if (bindingEditor == null)
            {
                Debug.LogError($"Ancestor of type {typeof(T)} not found");
                return false;
            }

            return true;
        }
        
        public static bool IsAncestorOf(this Transform expectedAncestor, Transform expectedDescendant)
        {
            while (expectedDescendant != null)
            {
                if (ReferenceEquals(expectedDescendant, expectedAncestor)) return true;
                expectedDescendant = expectedDescendant.parent;
            }

            return false;
        }
        
        public static bool IsDescendantOf(this Transform expectedDescendant, Transform expectedAncestor)
        {
            while (expectedDescendant != null)
            {
                if (ReferenceEquals(expectedDescendant, expectedAncestor)) return true;
                expectedDescendant = expectedDescendant.parent;
            }

            return false;
        }
        
        public static IEnumerable<Transform> Children(this Transform t)
        {
            for (int i = t.childCount - 1; i >= 0; i--)
            {
                yield return t.GetChild(i);
            }
        }
        
        public static void GetTopLevelComponentsInChildren<T>(this Transform transform, List<T> components)
        {
            for (int i = 0; i < transform.childCount; i++)
            {
                var child = transform.GetChild(i);
                
                var childTask = child.GetComponent<T>();
                if (childTask != null)
                {
                    components.Add(childTask);
                }
                else
                {
                    GetTopLevelComponentsInChildren(child, components);
                }
            }
        }

        public static T[] Concat<T>(this IList<T> array1, IList<T> array2)
        {
            var newArray = new T[array1.Count + array2.Count];
            if (array1.Count > 0)
            {
                array1.CopyTo(newArray, 0);
            }
            if (array2.Count > 0)
            {
                array2.CopyTo(newArray, array1.Count);
            }
            return newArray;
        }

        public static bool IsContains<T>(this T[] array, T value)
        {
            if (array == null) return false;
            foreach (var v in array)
            {
                if (EqualityComparer<T>.Default.Equals(v, value)) return true;
            }

            return false;
        }

        public static bool IsContainsReference<T>(this T[] array, T value) where T : class
        {
            if (array == null) return false;
            foreach (var v in array)
            {
                if (ReferenceEquals(v, value)) return true;
            }

            return false;
        }

        public static T[] Add<T>(this T[] array, T value)
        {
            if (array == null) array = new T[1];
            else Array.Resize(ref array, array.Length + 1);
            array[array.Length - 1] = value;
            return array;
        }
        
        public static T[] Add<T>(this T[] array, IList<T> values)
        {
            var currentLength = 0;
            if (array == null)
            {
                array = new T[values.Count];
            }
            else
            {
                currentLength = array.Length;
                Array.Resize(ref array, array.Length + values.Count);
            }
            for (int i = 0; i < values.Count; i++)
            {
                array[currentLength + i] = values[i];
            }
            return array;
        }

        public static ref T First<T>(this T[] array)
        {
            return ref array[0];
        }

        public static ref T Last<T>(this T[] array)
        {
            return ref array[array.Length - 1];
        }

        public static T[] Insert<T>(this T[] array, int index, T value)
        {
            if (array == null) array = new T[index + 1];
            else if (array.Length <= index) Array.Resize(ref array, index + 1);
            else Array.Resize(ref array, array.Length + 1);

            if (array.Length > index + 1)
            {
                Array.Copy(array, index, array, index + 1, array.Length - index - 1);
            }

            array[index] = value;
            return array;
        }

        public static T[] RemoveAt<T>(this T[] array, int index)
        {
            if (array == null) return array;
            if (index < 0) return array;
            if (index < array.Length - 1)
            {
                Array.Copy(array, index + 1, array, index, array.Length - (index + 1));
            }
            Array.Resize(ref array, array.Length - 1);
            return array;
        }

        public static T[] Remove<T>(this T[] array, T value)
        {
            if (array == null) return array;
            var index = Array.IndexOf(array, value);
            if (index < 0) return array;
            if (index < array.Length - 1)
            {
                Array.Copy(array, index + 1, array, index, array.Length - (index + 1));
            }
            Array.Resize(ref array, array.Length - 1);
            return array;
        }

        public static T[] RemoveWhere<T>(this T[] array, Predicate<T> predicate)
        {
            if (array == null) return array;
            var index = -1;
            for (var i = 0; i < array.Length; i++)
            {
                ref var v = ref array[i];
                if (predicate(v))
                {
                    index = i;
                    break;
                }
            }

            if (index < 0) return array;
            if (index < array.Length - 1)
            {
                Array.Copy(array, index + 1, array, index, array.Length - (index + 1));
            }
            Array.Resize(ref array, array.Length - 1);
            return array;
        }

        public static T[] Safe<T>(this T[] array)
        {
            return array ?? Array.Empty<T>();
        }

        public static void AddList<T>(this IList<T> array1, IList<T> array2)
        {
            for (int i = 0; i < array2.Count; i++)
            {
                array1.Add(array2[i]);
            }
        }

        public static IEnumerable<T> ToEnumerable<T>(this T value)
        {
            yield return value;
        }
    }
}