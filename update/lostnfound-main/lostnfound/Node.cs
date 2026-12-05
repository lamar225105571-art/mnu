using System;
using System.Collections.Generic;
using System.Text;

namespace lostnfound
{
    public class Node
    {
        public Item Data;
        public Node Next;

        public Node(Item data)
        {
            Data = data;
            Next = null;
        }
    }
}
