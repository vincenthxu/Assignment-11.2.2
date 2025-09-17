using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_11._2._2
{
    public class Node<T>
    {
        public T? Value { get; set; }
        public Node<T>? Next { get; set; } = null;
        public Node(T value)
        {
            Value = value;
            Next = null;
        }
    }
}
