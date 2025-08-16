using System;

namespace Assignment_6._1._1

    //  Node class
    public class House
{
    public string Address { get; set; }
    public int HouseNumber { get; set; }
    public string Type { get; set; }
    public House Next { get; set; }       // link to the next House node (null if last)


    public House(string address, int number, string type)
    {
        Address = address;
        HouseNumber = number;
        Type = type;
        Next = null; // new node doesn’t point to anything yet
    }
}

//  Linked list manager
public class HouseLinkedList
{
    private House head; // first node in the list (null if list is empty)


    public HouseLinkedList()
    {
        head = null;
    }

    //  Add a new house at the end of the list
    public void AddHouse(string address, int number, string type)
    {
        // Create the new node
        House newHouse = new House(address, number, type);

        // If the list is empty, this node becomes the head
        if (head == null)
        {
            head = newHouse;
            return;
        }

        // Otherwise, walk to the last node (whose Next is null)
        House current = head;
        while (current.Next != null)
        {
            current = current.Next;
        }

        // Link the last node to the new node
        current.Next = newHouse;
    }

    //  Search for a house by its number; return the node or null
    public House SearchHouse(int number)
    {
        House current = head; // start at the head

        // Walk the chain until we either find it or hit the end
        while (current != null)
        {
            if (current.HouseNumber == number)
            {
                return current; 
            }
            current = current.Next; // move to next node
        }

        return null; 
    }

    // 
    public void DisplayAll()
    {
        if (head == null)
        {
            Console.WriteLine("List is empty.");
            return;
        }

        House current = head;
        while (current != null)
        {
            Console.WriteLine($"#{current.HouseNumber} | {current.Address} | {current.Type}");
            current = current.Next;
        }
    }
}

internal class Program
{
    static void Main(string[] args)
    {
        // 
        HouseLinkedList houses = new HouseLinkedList();

        // sample data
        houses.AddHouse("123 Main St", 101, "Ranch");
        houses.AddHouse("456 Oak Ave", 102, "Colonial");
        houses.AddHouse("789 Pine Rd", 103, "Townhouse");

        Console.WriteLine("All houses:");
        houses.DisplayAll();

        // Let user search by number
        Console.WriteLine("\nEnter a house number to search:");
        if (int.TryParse(Console.ReadLine(), out int searchNumber))
        {
            House found = houses.SearchHouse(searchNumber);
            if (found != null)
            {
                Console.WriteLine("\nHouse found:");
                Console.WriteLine($"Number:  {found.HouseNumber}");
                Console.WriteLine($"Address: {found.Address}");
                Console.WriteLine($"Type:    {found.Type}");

            }
        }
    }
}
