namespace DU_Deque
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var d = new Deque<int>();
            d.AddLast(1);
            d.AddLast(2);
            d.AddFirst(0);
            d.AddLast(3);

            Console.WriteLine("First: " + d.PeekFirst());
            Console.WriteLine("Last: " + d.PeekLast());

            Console.WriteLine("RemoveFirst: " + d.RemoveFirst());
            Console.WriteLine("RemoveLast: " + d.RemoveLast());

            d[0] = 99;
            Console.WriteLine("Index[0] = " + d[0]);

            Console.WriteLine("Contains 2: " + d.Contains(2));

            int[] arr = new int[5];
            d.CopyTo(arr, 1);

            Console.WriteLine("Array after CopyTo:");
            foreach (var x in arr) Console.WriteLine(x);

            Console.WriteLine("Foreach:");
            foreach (var x in d) Console.WriteLine(x);
        }
    }
    
}
