using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_11._2._2
{
    public class LinkedList<T>
    {
        public Node<T> Head { get; set; }
        public LinkedList()
        {
            Head = null;
        }
    }
}
