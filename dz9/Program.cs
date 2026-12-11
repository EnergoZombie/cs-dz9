namespace dz9
{
    internal class Program
    {
        delegate int[] ArrDeg(int[] arr);
        static Action<int[]>? ArrAct;
        static void PrintArr(int[] arr)
        {
            foreach (var item in arr)
            {
                Console.Write($"{item}\t| ");
            }
            Console.WriteLine();
        }

        static bool IsPrime(int n)
        {
            if (n < 2) return false;
            for (int i = 2; i * i <= n; i++) { if (n % i == 0) { return false; } }
            return true;
        }
        static bool IsFibonacci(int n)
        {
            if (n < 0) return false;
            if (n == 0 || n == 1) return true;

            int a = 0;
            int b = 1;
            while (b < n)
            {
                int next = a + b;
                a = b;
                b = next;
            }
            return b == n;
        }

        static int[] EvenMas(int[] arr)
        {
            int[] r = new int[0];
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] % 2 == 0)
                {
                    int[] t = new int[r.Length + 1];
                    for (int j = 0; j < r.Length; j++) { t[j] = r[j]; }
                    t[r.Length] = arr[i];
                    r = t;
                }
            }
            return r;
        }
        static int[] OddMas(int[] arr)
        {
            int[] r = new int[0];
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] % 2 != 0)
                {
                    int[] t = new int[r.Length + 1];
                    for (int j = 0; j < r.Length; j++) { t[j] = r[j]; }
                    t[r.Length] = arr[i];
                    r = t;
                }
            }
            return r;
        }
        static int[] PrimeMas(int[] arr)
        {
            int[] r = new int[0];
            for (int i = 0; i < arr.Length; i++)
            {
                if (IsPrime(arr[i]))
                {
                    int[] t = new int[r.Length + 1];
                    for (int j = 0; j < r.Length; j++) { t[j] = r[j]; }
                    t[r.Length] = arr[i];
                    r = t;
                }
            }
            return r;
        }
        static int[] FibonacciMas(int[] arr)
        {
            int[] r = new int[0];
            for (int i = 0; i < arr.Length; i++)
            {
                if (IsFibonacci(arr[i]))
                {
                    int[] t = new int[r.Length + 1];
                    for (int j = 0; j < r.Length; j++) { t[j] = r[j]; }
                    t[r.Length] = arr[i];
                    r = t;
                }
            }
            return r;
        }


        static void Main(string[] args)
        {
            int[] arr = {0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15};
            ArrDeg[] a = { EvenMas, OddMas, PrimeMas, FibonacciMas };
            ArrAct = PrintArr;
            Console.WriteLine("Original array:");
            ArrAct(arr);
            foreach (var item in a)
            {
                Console.WriteLine("------------------------------------------------------------");
                Console.WriteLine($"{item.Method.Name}:");
                ArrAct(item(arr));
            }
        }
    }
}
