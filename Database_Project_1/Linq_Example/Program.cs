using System;
using System.Linq;

namespace Linq_Example
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> numbers = new List<int>(){ 1, 2, 3, 4, 5, 6, 7 };

            //linq = language intergrated query 

            //query syntax 

            //Console.WriteLine("Result Query \n");
            //var resultQuery2 = from num in numbers where num > 2 select num; //here we are usig sql like syntax 
            //PrintResult(resultQuery2);


            //Console.WriteLine("Using method Syntax\n");

            //Console.WriteLine("Result using select\n");

            //var resultSelect = numbers.Select(n => n * 0);
            //PrintResult(resultSelect);

            //var result = numbers.Where(n => n > 3); //condition 
            //PrintResult(result);


            Console.WriteLine("Even using the Method Query Syntax \n");
            var resultMethod = numbers.Where(n => n % 2 == 0);
            PrintResult(resultMethod);

            Console.WriteLine("\nQuery syntax\n");
            var resultQuery = from n in numbers where n % 2 == 0 select n;
            PrintResult(resultQuery);
           
        }

        static void PrintResult(IEnumerable<int> result)
        {
            foreach (var r in result)
            {
                Console.WriteLine(r);
            }
        }
    }
}
