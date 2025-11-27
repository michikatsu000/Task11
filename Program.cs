using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task11
{
    internal class Program
    {
        public class MyVector<T>
        {
            private T[] elementsData;
            private int count;
            private int CapacityIncrement;
            //Конструкторы
            //1
            public MyVector(int capac, int CapacityIncrement)
            {
                if (capac < 0) throw new Exception(nameof(capac));
                this.elementsData = new T[capac];
                this.count = 0;
                this.CapacityIncrement =capac;
            }
            //2
            public MyVector(int capac) : this(capac, 0) { }
            //3
            public MyVector() : this(10, 0) { }
            //4
            public MyVector(T[] a)
            {
                if (a == null) throw new Exception(nameof(a));
                elementsData = new T[a.Length];
                Array.Copy(a, elementsData, a.Length);
                count = a.Length;
                CapacityIncrement = 0;
            }
            //вспомогательные методы 
            private void EnsureCapacity(int minCapacity)
            {
                if (minCapacity <= elementsData.Length) return;
                int newCapacity = elementsData.Length;
                if (CapacityIncrement > 0)
                    newCapacity += CapacityIncrement;
                else newCapacity *= 2;
                if (newCapacity < minCapacity) newCapacity = minCapacity;
                Array.Resize(ref elementsData, newCapacity);
            }
            private void CheckIndex(int index)
            {
                if (index < 0 || index >= count)
                    throw new ArgumentOutOfRangeException(nameof(index));
            }
            //5
            public void Add(T e)
            {
                EnsureCapacity(count + 1);
                elementsData[count++] = e;
            }
            //6

            public void AddAll(T[] a)
            {
                if (a == null) throw new ArgumentNullException(nameof(a));
                EnsureCapacity(count + a.Length);
                Array.Copy(a, 0, elementsData, count, a.Length);
                count += a.Length;
            }
            //7

            public void Clear()
            {
                Array.Clear(elementsData, 0, count);
                count = 0;
            }
            //8
            public int IndexOf(object o)
            {
                if (o == null)
                {
                    for (int i = 0; i < count; i++)
                        if (elementsData[i] == null)
                            return i;
                }
                else
                {
                    EqualityComparer<T> comparer = EqualityComparer<T>.Default;
                    for (int i = 0; i < count; i++)
                        if (comparer.Equals(elementsData[i], (T)o))
                            return i;
                }
                return -1;
            }
            public bool Contains(object o)
            {
                return IndexOf(o) >= 0;
            }

            //9
            public bool ContainsAll(T[] a)
            {
                if (a == null) throw new ArgumentNullException(nameof(a));
                foreach (T item in a)
                    if (!Contains(item)) return false;
                return true;
            }
            //10
            public bool IsEmpty() => count == 0;
            //11
            public T Remove(int index)
            {
                CheckIndex(index);
                T oldValue = elementsData[index];
                int numMoved = count - index - 1;
                if (numMoved > 0) Array.Copy(elementsData, index + 1, elementsData, index, numMoved);
                elementsData[--count] = default;
                return oldValue;

            }
            public void RemoveAt(int index)
            {
                Remove(index);


            }
            public bool Remove(object o)
            {
                int index = IndexOf(o);
                if (index < 0) return false;
                RemoveAt(index);
                return true;
            }
            //12
            public void RemoveAll(T[] a)
            {
                if (a == null) throw new Exception(nameof(a));
                foreach (T item in a)
                    Remove(item);
            }
            //13
            public void RetainAll(T[] a)
            {
                if (a == null) throw new Exception($"{nameof(a)}");
                HashSet<T> retainset = new HashSet<T>(a);
                int newSize = 0;
                for (int i = 0; i < count; i++)
                {
                    if (retainset.Contains(elementsData[i]))
                        elementsData[newSize++] = elementsData[i];
                }
                for (int i = newSize; i < count; i++)
                    elementsData[i] = default;
                count = newSize;
            }
            //14
            public int Size() => count;
            //15
            public T[] ToArray()
            {
                T[] result = new T[count];
                Array.Copy(elementsData, result, count);
                return result;
            }
            //16
            public T[] ToArray(T[] a)
            {
                if (a == null || a.Length < count)
                    return ToArray();
                Array.Copy(elementsData, a, count);
                if (a.Length > count)
                    a[count] = default;
                return a;
            }
            //17
            public void Add(int index, T e)
            {
                if (index < 0 || index > count)
                    throw new ArgumentOutOfRangeException(nameof(index));
                EnsureCapacity(count + 1);
                Array.Copy(elementsData, index, elementsData, index + 1, count - index);
                elementsData[index] = e;
                count++;
            }
            //18
            public void AddAll(int index, T[] a)
            {
                if (a == null) throw new ArgumentNullException(nameof(a));
                if (index < 0 || index > count)
                    throw new ArgumentOutOfRangeException(nameof(index));

                EnsureCapacity(count + a.Length);
                Array.Copy(elementsData, index, elementsData, index + a.Length, count - index);
                Array.Copy(a, 0, elementsData, index, a.Length);
                count += a.Length;
            }
            //19
            public T Get(int index)
            {
                CheckIndex(index);
                return elementsData[index];
            }
            //20
            public int IndexOff(object o)
            {
                EqualityComparer<T> comparer = EqualityComparer<T>.Default;
                for (int i = 0; i < count; i++)
                    if (comparer.Equals(elementsData[i], (T)o))
                        return i;
                return -1;
            }
            //21
            public int LastIndexOf(object o)
            {
                EqualityComparer<T> comparer = EqualityComparer<T>.Default;
                for (int i = count - 1; i >= 0; i--)
                    if (comparer.Equals(elementsData[i], (T)o))
                        return i;
                return -1;
            }
            //22
            public T Removee(int index)
            {
                CheckIndex(index);
                T oldValue = elementsData[index];
                int numMoved = count - index - 1;
                if (numMoved > 0)
                    Array.Copy(elementsData, index + 1, elementsData, index, numMoved);
                elementsData[--count] = default;
                return oldValue;
            }
            //23
            public void Set(int index, T e)
            {
                CheckIndex(index);
                elementsData[index] = e;
            }
            //24
            public MyVector<T> SubList(int fromIndex, int toIndex)
            {
                if (fromIndex < 0 || toIndex > count || fromIndex > toIndex)
                    throw new ArgumentOutOfRangeException();
                int length = toIndex - fromIndex;
                T[] subArray = new T[length];
                Array.Copy(elementsData, fromIndex, subArray, 0, length);
                return new MyVector<T>(subArray);
            }
            //25
            public T FirstElement()
            {
                if (IsEmpty()) throw new InvalidOperationException("Vector is empty");
                return elementsData[0];
            }
            //26
            public T LastElement()
            {
                if (IsEmpty()) throw new InvalidOperationException("Vector is empty");
                return elementsData[count - 1];
            }
            //27
            public void RemoveElementAt(int pos)
            {
                RemoveAt(pos);
            }
            //28
            public void RemoveRange(int begin, int end)
            {
                if (begin < 0 || end > count || begin > end)
                    throw new ArgumentOutOfRangeException();
                int numMoved = count - end;
                Array.Copy(elementsData, end, elementsData, begin, numMoved);
                for (int i = count - (end - begin); i < count; i++)
                    elementsData[i] = default;
                count -= (end - begin);
            }
            public override string ToString()
            {
                return "[" + string.Join(", ", ToArray()) + "]";
            }
        }
        public static bool IsCorrectIPv4(string s)
        {
            string[] parts = s.Split('.');
            if (parts.Length != 4) return false;
            foreach (var p in parts)
            {
                if (p.Length == 0) return false;
                if (p.Length > 1 && p[0] == '0') return false;
                foreach (char c in p)
                {
                    if (!char.IsDigit(c)) return false;
                }
                int n = int.Parse(p);
                if (n < 0 || n > 255) return false;
            }
            return true;
        }
      public static  bool IsSeparated(string line, int start, int end)
        {
            if (start > 0)
            {
                char prevChar = line[start - 1];
                if (char.IsLetterOrDigit(prevChar) || prevChar == '.') return false;
            }
            if (end + 1 < line.Length)
            {
                char nextChar = line[end + 1];
                if (char.IsLetterOrDigit(nextChar)|| nextChar=='.')  return false;
            }
         
     return true;
        }
        public static void ExtractIPs(string line, MyVector<string> results)
        { 
        int n=line.Length;
            for (int i = 0; i < n; i++)
            {

                if (!char.IsDigit(line[i])) continue;
                int j = i;
                while (j < n && (char.IsDigit(line[j]) || line[j] == '.'))
                    j++;
                string candidate = line.Substring(i, j - i);
                if (IsCorrectIPv4(candidate)&&IsSeparated(line,i,j-1))
                    results.Add(candidate);
                i = j - 1;
            }
        }

        static void Main(string[] args)
        {
            MyVector<string> lines=new MyVector<string>();
            MyVector<string>ips=new MyVector<string>();
            foreach (var line in File.ReadAllLines("input.txt"))
            lines.Add(line);
            for (int i = 0; i < lines.Size(); i++)
            { 
                ExtractIPs(lines.Get(i), ips); 
            }
            File.WriteAllLines("output.txt", ips.ToArray());
            }
        }
    }

