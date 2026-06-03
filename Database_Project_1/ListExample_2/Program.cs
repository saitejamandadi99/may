namespace ListExample_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //List<int> numbers = new List<int>() { 1, 2, 3, 4, 5, 6, 7 };
            //Console.WriteLine("Even using the Method Query Syntax \n");
            //var resultMethod = numbers.Where(n => n % 2 == 0);
            //foreach (var r in resultMethod)
            //{
            //    Console.WriteLine(r);
            //}

            //Console.WriteLine("\nQuery syntax\n");
            //var resultQuery = from n in numbers where n % 2 == 0 select n;
            //foreach (var r in resultQuery)
            //{
            //    Console.WriteLine(r);
            //}


            string[] names = { "Sai", "ajay", "vicky", "shiva", "Siddu" };

            var namesResultQuery = from name in names where name.Contains("a") select name;
            var nameResultMethod = names.Where(name => name.Contains("v"));

            foreach(var name in namesResultQuery)
            {
                Console.Write($"{name} ");
            }
            Console.WriteLine();

            foreach (var name in nameResultMethod)
            {
                Console.Write($"{name} ");
            }
            Console.WriteLine();

            var resultSelectMany = names.SelectMany(x => x);
            foreach(var value in resultSelectMany)
            {
                Console.Write(value + " ");
            }
        }
    }
}
