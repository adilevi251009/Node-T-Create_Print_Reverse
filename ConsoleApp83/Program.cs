namespace ConsoleApp83
{
    internal class Program
    {
        static void Main(string[] args)
        {
            PrintList(CreateList());
            Console.WriteLine("=============================================");
            PrintList(ReverseList());
        }

        public static Node<int> CreateList()
        {
            Node<int> first = new Node<int>(8);
            Node<int> last = first;
            for (int i = 0; i < 3; i++)
            {
                last.SetNext(new Node<int>(i));
                last = last.GetNext();
            }
            return first;
        }

        public static void PrintList(Node<int> lst)
        {
            while (lst != null)
            {
                Console.WriteLine(lst);
                lst = lst.GetNext();
            }
        }

        public static Node<int> ReverseList()
        {
            Node<int> lst = null;
            for (int i = 0; i < 5; i++)
            {
                lst = new Node<int>(i, lst);
            }
            return lst;
        }

    }
}
