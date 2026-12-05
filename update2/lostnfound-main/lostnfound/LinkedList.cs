using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Text;

namespace lostnfound
{
    public class LinkedList
    {
        public Node Head;
        public Node Tail;

        public int Count;


        public void AddLast(Item value)
        {
            Node newnode = new Node(value);
            if (Tail == null)
            {
                Head = Tail = newnode;
            }
            else
            {
                newnode.Next = Tail;
                Tail = newnode;

            }
            Count++;
        }

        

        public bool Remove(int Id)
        {
            if (Head == null)
            {
                Console.Write("empty linked list");
                return false;
            }

            Node current = Head;
            Node prev = null;

            while (current != null)
            {
                if (current.Data.Id == Id)
                {
                    if (prev == null)
                    {
                        Head = current.Next;
                    }
                    else
                    {
                        prev.Next = current.Next;
                    }

                    if (current == Tail)
                    {
                        Tail = prev;
                    }

                    Count--;
                    return true;
                }

                prev = current;
                current = current.Next;
            }

            return false;
        }

        

        public void UpDateInfo(Node target, string type,string desc,string locastion)
        {
            target.Data.Type = type;
            target.Data.Description = desc;
            target.Data.Location = locastion;
        }

        public void DisplayItem()
        {
            Node current = Head;
            while (current != null)
            {
                current = current.Next;
            }

        }
    }
}
