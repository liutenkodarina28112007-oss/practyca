using System;
using System.Collections;
using System.Collections.Generic;

namespace GamingStatsList
{
    // ---------- 1. Type of data stored in the list ----------

    // Component 1: Game Genre - enumeration type
    public enum GameGenre
    {
        RPG,
        Shooter,
        Strategy,
        Puzzle,
        Adventure,
        Sports,
        Racing,
        Simulation
    }

    // The data type stored in each node (Gaming Statistics).
    // Components are implemented as automatic properties with organized access.
    public class GamingStat
    {
        public GameGenre Genre { get; set; }      // Component 1: Game Genre
        public int PlayTimeHours { get; set; }    // Component 2: Play Time Hours
        public bool Completed { get; set; }        // Component 3: Completed

        public GamingStat(GameGenre genre, int playTimeHours, bool completed)
        {
            Genre = genre;
            PlayTimeHours = playTimeHours;
            Completed = completed;
        }

        public override string ToString()
        {
            return $"Genre: {Genre,-10} | PlayTime: {PlayTimeHours,4} h | Completed: {(Completed ? "yes" : "no")}";
        }
    }

    // ---------- 2. Type of list nodes ----------

    public class Node
    {
        public GamingStat Value { get; set; }
        public Node? Prev { get; set; }
        public Node? Next { get; set; }

        public Node(GamingStat value)
        {
            Value = value;
            Prev = null;
            Next = null;
        }
    }

    // ---------- 3. Abstract data type: doubly-linked list ----------

    public class DoublyLinkedList : IEnumerable<GamingStat>
    {
        // Field of value: references to the first and last elements.
        private Node? _head;
        private Node? _tail;
        private int _count;

        // Iteration cursor (used by GetInitial / GetNext methods).
        private Node? _cursor;

        // (d) property (reading) - length of the list (number of nodes)
        public int Length => _count;

        // (a) add an element to the beginning of the list
        public void AddFirst(GamingStat value)
        {
            Node node = new Node(value);
            if (_head == null)
            {
                _head = _tail = node;
            }
            else
            {
                node.Next = _head;
                _head.Prev = node;
                _head = node;
            }
            _count++;
        }

        // helper used for filling demo data at the tail
        public void AddLast(GamingStat value)
        {
            Node node = new Node(value);
            if (_tail == null)
            {
                _head = _tail = node;
            }
            else
            {
                node.Prev = _tail;
                _tail.Next = node;
                _tail = node;
            }
            _count++;
        }

        // (b) remove an element from the middle of the list (by index)
        public void RemoveAt(int index)
        {
            Node target = GetNode(index);

            if (target.Prev != null)
                target.Prev.Next = target.Next;
            else
                _head = target.Next; // removing the head

            if (target.Next != null)
                target.Next.Prev = target.Prev;
            else
                _tail = target.Prev; // removing the tail

            target.Prev = null;
            target.Next = null;
            _count--;
        }

        // (c) reading/changing indexer by node number (0-based)
        public GamingStat this[int index]
        {
            get => GetNode(index).Value;
            set => GetNode(index).Value = value;
        }

        // Helper: get node by index with bounds checking.
        private Node GetNode(int index)
        {
            if (index < 0 || index >= _count)
                throw new IndexOutOfRangeException(
                    $"Index {index} is out of range [0..{_count - 1}].");

            Node current;
            // Walk from the closer end for efficiency.
            if (index < _count / 2)
            {
                current = _head!;
                for (int i = 0; i < index; i++)
                    current = current.Next!;
            }
            else
            {
                current = _tail!;
                for (int i = _count - 1; i > index; i--)
                    current = current.Prev!;
            }
            return current;
        }

        // (e) list iteration methods, starting from the first.

        // method of getting the initial value
        public GamingStat? GetInitial()
        {
            _cursor = _head;
            return _cursor?.Value;
        }

        // method of getting the next value
        public GamingStat? GetNext()
        {
            if (_cursor != null)
                _cursor = _cursor.Next;
            return _cursor?.Value;
        }

        // Standard enumerator support (foreach), built on the same idea.
        public IEnumerator<GamingStat> GetEnumerator()
        {
            Node? current = _head;
            while (current != null)
            {
                yield return current.Value;
                current = current.Next;
            }
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        // (f) cocktail shaker sort by PlayTimeHours in descending order.
        public void CocktailSortByPlayTimeDescending()
        {
            if (_count < 2)
                return;

            bool swapped = true;
            Node? left = _head;
            Node? right = _tail;

            while (swapped)
            {
                swapped = false;

                // forward pass: bubble the smallest towards the right
                for (Node? cur = left; cur != null && cur != right; cur = cur.Next)
                {
                    if (cur.Next != null &&
                        cur.Value.PlayTimeHours < cur.Next.Value.PlayTimeHours)
                    {
                        SwapValues(cur, cur.Next);
                        swapped = true;
                    }
                }
                // the right boundary item is now in place
                right = right?.Prev;

                if (!swapped)
                    break;

                swapped = false;

                // backward pass: bubble the largest towards the left
                for (Node? cur = right; cur != null && cur != left; cur = cur.Prev)
                {
                    if (cur.Prev != null &&
                        cur.Prev.Value.PlayTimeHours < cur.Value.PlayTimeHours)
                    {
                        SwapValues(cur.Prev, cur);
                        swapped = true;
                    }
                }
                // the left boundary item is now in place
                left = left?.Next;
            }
        }

        private static void SwapValues(Node a, Node b)
        {
            GamingStat tmp = a.Value;
            a.Value = b.Value;
            b.Value = tmp;
        }

        // (g) search according to the task:
        // Completed RPG games with more than 50 hours of play time.
        public List<GamingStat> SearchCompletedRpgOver50Hours()
        {
            List<GamingStat> result = new List<GamingStat>();
            for (Node? cur = _head; cur != null; cur = cur.Next)
            {
                GamingStat s = cur.Value;
                if (s.Completed && s.Genre == GameGenre.RPG && s.PlayTimeHours > 50)
                    result.Add(s);
            }
            return result;
        }
    }

    // ---------- Demonstration ----------

    internal class Program
    {
        static void Main()
        {
            var list = new DoublyLinkedList();

            // Fill the list with demo data.
            list.AddLast(new GamingStat(GameGenre.Shooter, 30, true));
            list.AddLast(new GamingStat(GameGenre.RPG, 120, true));     // matches search
            list.AddLast(new GamingStat(GameGenre.RPG, 45, true));
            list.AddLast(new GamingStat(GameGenre.Strategy, 80, false));
            list.AddLast(new GamingStat(GameGenre.RPG, 75, false));
            list.AddLast(new GamingStat(GameGenre.RPG, 60, true));      // matches search
            list.AddLast(new GamingStat(GameGenre.Puzzle, 10, true));

            // (a) add to the beginning
            list.AddFirst(new GamingStat(GameGenre.RPG, 200, true));    // matches search

            PrintList("Initial list (after AddFirst):", list);

            // (d) length property
            Console.WriteLine($"List length: {list.Length}\n");

            // (c) indexer read / write
            Console.WriteLine($"Element at index 2 (read): {list[2]}");
            list[2] = new GamingStat(GameGenre.Racing, 15, false);
            Console.WriteLine($"Element at index 2 (after change): {list[2]}\n");

            // (b) remove from the middle
            list.RemoveAt(3);
            PrintList("After removing element at index 3:", list);

            // (e) iteration using GetInitial / GetNext
            Console.WriteLine("Iteration via GetInitial / GetNext:");
            for (var item = list.GetInitial(); item != null; item = list.GetNext())
                Console.WriteLine("  " + item);
            Console.WriteLine();

            // (f) cocktail shaker sort by PlayTimeHours descending
            list.CocktailSortByPlayTimeDescending();
            PrintList("After cocktail sort by PlayTime (descending):", list);

            // (g) search: completed RPG games with more than 50 hours
            Console.WriteLine("Search result - completed RPG games with > 50 hours:");
            var found = list.SearchCompletedRpgOver50Hours();
            if (found.Count == 0)
                Console.WriteLine("  (nothing found)");
            else
                foreach (var s in found)
                    Console.WriteLine("  " + s);
        }

        static void PrintList(string title, DoublyLinkedList list)
        {
            Console.WriteLine(title);
            int i = 0;
            foreach (var item in list) // uses IEnumerable implementation
                Console.WriteLine($"  [{i++}] {item}");
            Console.WriteLine();
        }
    }
}
