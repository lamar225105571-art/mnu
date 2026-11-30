using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
        }
    }

    class Item
    {
        public int Id { get; set; }
        public string Description { get; set; }
        public string Name { get; set; }
        public string Location { get; set; }

        public Item(int id, string Description, string Name, string Location)
        {
            this.Id = id;
            this.Description = Description;
            this.Name = Name;
            this.Location = Location;
        }
    }

    class Node
    {
        public Item Data;
        public Node Next;

        public Node(Item data)
        {
            Data = data;
            Next = null;
        }
    }

    class LinkedList
    {
        public Node Head;
        public Node Tail;
        
        public int Count;

        public void AddFirst(Item value)
        {
            Node newnode = new Node(value);
            if (Head == null)
            {
                Head = Tail = newnode;
            }

            else {
                newnode.Next = Head;
            Head = newnode;
            
            }
            Count++;
        }

        public void AddLast(Item value)
        {
            Node newnode = new Node(value);
            if (Tail == null) 
            {
                Head=Tail=newnode;
            }
            else
            {
                 newnode.Next = Tail;
                 Tail = newnode;
                
            }
               Count++;
        }

        public Node GetItemByName(string name)
        {
            Node current = Head;
            Node NotFound = null;
            while (current != null)
            {
                if (current.Data.Name == name)
                {
                    return current;
                }
                current = current.Next;
            }
            return NotFound;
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

        public Node UpDateDescriptionByName(string name,string des)
        {
            Node current = Head;
            Node NotFound = null;
            while (current != null)
            {
                if (current.Data.Name == name)
                {
                    current.Data.Description = des;
                    return current;
                }
                current = current.Next;
            }
            return NotFound;
        }

        public Node UpDateLocation(string name, string location)
        {
            Node current = Head;
            Node NotFound = null;
            while (current != null)
            {
                if (current.Data.Name == name)
                {
                    current.Data.Location = location;
                    return current;
                }
                current = current.Next;
            }
            return NotFound;
        }

        public void DisplayItem()
        {
            Node current = Head;
            while (current != null)
            {
                Console.Write(current.Data.Description);
                Console.Write(current.Data.Location);
                Console.Write(current.Data.Name);
                Console.Write(current.Data.Id);
                current = current.Next;
            }
            
        }
    }
}
