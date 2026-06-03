using System.Collections.Concurrent;

namespace Linq_set_Functions
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] numbers1 = { 1, 2, 3, 4, 4, 5, 6, 6 };
            int[] numbers2 = { 3, 4, 5 };

            //unique 
            var DistinctNumbers = numbers1.Distinct();
            Print(DistinctNumbers);
            //combined  
            var CombinedNumbers = numbers1.Union(numbers2);
            Print(CombinedNumbers);
            //common - intersect
            var CommonNumbers = numbers1.Intersect(numbers2);
            Print(CommonNumbers);
            //different
            var differentNumbers = numbers1.Except(numbers2);
            Print(differentNumbers);
        }

        static void Print(IEnumerable<int> result)
        {
            Console.WriteLine();
            foreach(var r in result)
            {
                Console.Write(r+" ");
            }
            Console.WriteLine();
        }
    }
}
