using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
namespace MyList
{
    public class MyLinkedList<T> : IList<T>, IComparable<MyLinkedList<T>>, ICloneable
    {
        private class Node
        {
            public T Value;
            public Node Next;
            public Node(T value) { Value = value; Next = null; }
        }
        private Node head;
        private int count;
        public MyLinkedList() { head = null; count = 0; }
        public T this[int index]
        {
            get
            {
                if (index < 0 || index >= count) throw new ArgumentOutOfRangeException(nameof(index));
                int c = 0;
                Node i = head;
                while (i != null)
                {
                    if (c == index) return i.Value;
                    i = i.Next;
                    c += 1;
                }
                throw new ArgumentOutOfRangeException(nameof(index));
            }
            set
            {
                if (index < 0 || index >= count) throw new ArgumentOutOfRangeException(nameof(index));
                int c = 0;
                Node i = head;
                while (i != null)
                {
                    if (c == index)
                    {
                        i.Value = value;
                        return;
                    }
                    i = i.Next;
                    c += 1;
                }
            }
        }
        public int Count => count;
        public bool IsReadOnly => false;
        public void Add(T item)
        {
            Node elem = new Node(item);
            if (head == null)
            {
                head = elem;
            }
            else
            {
                Node i = head;
                while (i.Next != null)
                {
                    i = i.Next;
                }
                i.Next = elem;
            }
            count++;
        }
        public void Clear()
        {
            head = null;
            count = 0;
        }
        public bool Contains(T item)
        {
            return IndexOf(item) >= 0;
        }
        public void CopyTo(T[] array, int arrayIndex)
        {
            if (array == null) throw new ArgumentNullException(nameof(array));
            if (arrayIndex < 0) throw new ArgumentOutOfRangeException(nameof(arrayIndex));
            if (array.Length < Count + arrayIndex) throw new ArgumentException(nameof(array)); ;
            var i = head;
            while (i != null)
            {
                array[arrayIndex++] = i.Value;
                i = i.Next;
            }
        }
        public IEnumerator<T> GetEnumerator()
        {
            var i = head;
            while (i != null)
            {
                yield return i.Value;
                i = i.Next;
            }
        }
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
        public int IndexOf(T item)
        {
            var i = head;
            int c = 0;
            var cmp = EqualityComparer<T>.Default;
            while (i != null)
            {
                if (cmp.Equals(i.Value, item)) return c;
                i = i.Next;
                c++;
            }
            return -1;
        }
        public void Insert(int index, T item)
        {
            if (index < 0 || index >= count) throw new ArgumentOutOfRangeException(nameof(index));
            var node = new Node(item);
            if (index == 0)
            {
                node.Next = head;
                head = node;
            }
            else
            {
                var i = head;
                for (int j = 0; j < index - 1; j++) i = i.Next;
                node.Next = i.Next;
                i.Next = node;
            }
            count++;
        }
        public bool Remove(T item)
        {
            if (head == null) return false;
            if (EqualityComparer<T>.Default.Equals(head.Value, item))
            {
                head = head.Next;
                count--;
                return true;
            }
            Node i = head;
            while (i.Next != null && !EqualityComparer<T>.Default.Equals(i.Next.Value, item))
            {
                i = i.Next;
            }
            if (i.Next != null)
            {
                i.Next = i.Next.Next;
                count--;
                return true;
            }
            return false;
        }
        public void RemoveAt(int index)
        {
            if (index < 0 || index >= count) throw new ArgumentOutOfRangeException(nameof(index));
            if (index == 0)
            {
                head = head.Next;
            }
            else
            {
                var i = head;
                for (int j = 0; j < index - 1; j++) i = i.Next;
                i.Next = i.Next.Next;
            }
            count--;
        }
        public void Print()
        {
            var i = head;
            while (i != null)
            {
                Console.WriteLine(i.Value);
                i = i.Next;
            }
        }
        public int CompareTo(MyLinkedList<T> list)
        {
            if (list == null) return 1;
            return this.count.CompareTo(list.count);
        }
        public object Clone()
        {
            var clone = new MyLinkedList<T>();
            var i = head;
            while (i != null)
            {
                clone.Add(i.Value);
                i = i.Next;
            }
            return clone;
        }
        public MyLinkedList<T> CloneTyped()
        {
            return (MyLinkedList<T>)this.Clone();
        }
        public void Sort(IComparer<T> comparer)
        {
            if (comparer == null) throw new  ArgumentNullException(nameof(comparer));
            if (count <= 1) return;
            Node? sorted = null;
            var i = head;
            while (i != null)
            {
                var next = i.Next;
                if (sorted == null || comparer.Compare(i.Value, sorted.Value) < 0)
                {
                    i.Next = sorted;
                    sorted = i;
                }
                else
                {
                    var s = sorted;
                    while (s.Next != null && comparer.Compare(s.Next.Value, i.Value) < 0)
                    {
                        s = s.Next;
                    }
                    i.Next = s.Next;
                    s.Next = i;
                }
                i = next;
            }
            head = sorted;
        }
    }
}
