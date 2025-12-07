using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
namespace List
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("Meow");
            var myList = new MyLinkedList<int>();
            var List = new List<int>();
            var tests = new Tests<int>();
            var out1 = tests.Test(myList);
            var out2 = tests.Test(List);
            Console.WriteLine((out1 == out2) ? "OK" : "NO");
            var a = new MyLinkedList<int>();
            var b = new MyLinkedList<int>();
            var comparable = tests.TestIComparable(a, b);
            Console.WriteLine(comparable ? "OK" : "NO");
            var clone = tests.TestClone();
            Console.WriteLine(clone ? "OK" : "NO");
            var s = new MyLinkedList<int>();
            s.Add(5); s.Add(1); s.Add(4); s.Add(2);
            s.Sort(Comparer<int>.Default);
            Console.WriteLine("After sort:");
            s.Print();
        }
    }
}
