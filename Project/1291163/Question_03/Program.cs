using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Question_03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            for (int i = 0; i < 20; i++)
            {
                if (i % 2 != 0)
                {
                    Run(i);
                }
            }

            Console.ReadKey();
        }
        static async Task<long> OddNumber(int n)
        {
            int fact = 1;
            await Task.Run(() =>
            {
                for (int i = 1; i < n; i++)
                {
                    fact = fact * i;
                }
            });
            return fact;
        }

        static void Run(int n)
        {
            Task.Run(() =>
            {
                return OddNumber(n);
            }).ContinueWith(t =>
            {
                Console.WriteLine($"{n}!={t.Result}");
            });
        }

    }
}
