using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
namespace MyList
{
    public class Tests<T>
    {
        public string Test(IList<T> list, params T[] values)
        {
            foreach (var i in values)
            {
                list.Add(i);
            }
            if (list.Count > 5)
            {
                list.Remove(values[3]);
            }
            using (var sw = new StringWriter())
            {
                var oldOut = Console.Out;
                try
                {
                    Console.SetOut(sw);
                    foreach (var x in list)
                        Console.WriteLine(x);
                }
                finally
                {
                    Console.SetOut(oldOut);
                }
                return sw.ToString();
            }
        }
        public bool TestIComparable(MyLinkedList<T> listA, MyLinkedList<T> listB)
        {
            var item = default(T);
            listA.Add(item);
            listA.Add(item); 
            listB.Add(item);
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
