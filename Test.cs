using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
namespace List
{
    public class Tests<T>
    {
        public string Test(IList<T> list)
        {
            list.Add((T)Convert.ChangeType(5, typeof(T)));
            list.Add((T)Convert.ChangeType(6, typeof(T)));
            list.Add((T)Convert.ChangeType(7, typeof(T)));
            list.Insert(2, (T)Convert.ChangeType(100, typeof(T)));
            list.Insert(3, (T)Convert.ChangeType(300, typeof(T)));
            list.RemoveAt(2);
            list.Add((T)Convert.ChangeType(90, typeof(T)));
            list.Insert(1, (T)Convert.ChangeType(80, typeof(T)));
            list.Remove((T)Convert.ChangeType(1, typeof(T)));
            using (var sw = new StringWriter())
            {
                var oldOut = Console.Out;
                Console.SetOut(sw);
                foreach (var x in list)
                    Console.WriteLine(x);
                Console.SetOut(oldOut);
                return sw.ToString();
            }
        }
        public bool TestIComparable(MyLinkedList<T> listA, MyLinkedList<T> listB)
        {
            listA.Add((T)Convert.ChangeType(1, typeof(T)));
            listA.Add((T)Convert.ChangeType(2, typeof(T))); 
            listB.Add((T)Convert.ChangeType(10, typeof(T)));
            return listA.CompareTo(listB) > 0;
        }
        public bool TestClone()
        {
            var a = new MyLinkedList<int>();
            a.Add(1);
            a.Add(2);
            a.Add(3);
            var clone = a.CloneTyped();
            clone.RemoveAt(0);     
            clone.Insert(0, 999); 
            var expected = new List<int> { 1, 2, 3 };
            var actual = new List<int>();
            foreach (var x in a) actual.Add(x);
            if (expected.Count != actual.Count) return false;
            for (int i = 0; i < expected.Count; i++)
                if (!EqualityComparer<int>.Default.Equals(expected[i], actual[i])) return false;
            return true;
        }
    }
}
