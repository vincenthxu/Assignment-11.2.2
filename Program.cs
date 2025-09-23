namespace Assignment_11._2._2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int[]> testCases =
                [
                    [ 1, 2, 3, 4, 5 ],
                    [ 1, 2 ],
                    [ ],
                    [ 1 ],
                    [ 5, 4, 1, 2, 3 ],
                    [ 1, 1, 1, 1, 1, 0 ]
                ];

            foreach (var testCase in testCases)
            {
                Node<int>? head = CreateLinkedList(testCase);
                PrintLinkedList(head);

                head = ReverseLinkedListTwo(head);
                PrintLinkedList(head);

                Console.WriteLine();
            }
        }

        static Node<int>? CreateLinkedList(int[] values)
        {
            if (values.Length < 1)
                return null;

            int count = 1;
            var head = new Node<int>(values[0]);
            var current = head;
            while (count < values.Length)
            {
                current.Next = new Node<int>(values[count++]);
                current = current.Next;
            }
            return head;
        }
        static void PrintLinkedList(Node<int>? head)
        {
            Node<int>? curr = head;
            int count = 0;
            while (curr != null)
            {
                Console.Write(curr.Value + (curr.Next != null ? " => " : ""));
                curr = curr.Next;
                count++;
            }
            if (count > 0)
            {
                Console.WriteLine();
            }
            Console.WriteLine($"{count} element{(count != 1 ? "s" : "")} printed.");
        }
        static Node<int>? ReverseLinkedListOne(Node<int>? head)
        {
            Stack<int> stack = new();

            while (head != null)
            {
                stack.Push(head.Value);
                head = head.Next;
            }

            return CreateLinkedList(stack.ToArray());

            //Node<int> reversed = new(stack.Pop());
            //Node<int> current = reversed;

            //while (stack.Count > 0)
            //{
            //    current.Next = new(stack.Pop());
            //    current = current.Next;
            //}

            //return reversed;
        }
        static Node<int>? ReverseLinkedListTwo(Node<int>? head)
        {
            Node<int>? curr = head;
            Node<int>? prev = null;

            while (curr != null)
            {
                Node<int>? next = curr.Next;
                curr.Next = prev;
                prev = curr;
                curr = next;
            }

            return prev;
        }
    }
}
