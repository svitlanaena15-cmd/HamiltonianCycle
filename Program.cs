namespace HamiltonianCycle
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            
            Console.WriteLine("==========================================");
            Console.WriteLine("  Знаходження гамільтонового циклу");
            Console.WriteLine("  Граф з варіанту 7");
            Console.WriteLine("==========================================");
            Console.WriteLine();

            Graph graph = new Graph();

            graph.AddEdge(1, 2, 8);
            graph.AddEdge(1, 3, 3);
            graph.AddEdge(1, 4, 7);
            graph.AddEdge(1, 5, 6);
            graph.AddEdge(2, 4, 2);
            graph.AddEdge(2, 5, 7);
            graph.AddEdge(3, 4, 4);
            graph.AddEdge(3, 5, 5);
            graph.AddEdge(4, 5, 2);

            graph.PrintGraph();
            graph.PrintAsciiGraph();

            HamiltonianCycleFinder finder = new HamiltonianCycleFinder(graph);
            finder.FindAllHamiltonianCycles();

            finder.PrintAllCycles();

            var minCycle = finder.GetMinWeightCycle();

            Console.WriteLine("\n==========================================");
            Console.WriteLine("Граф з виділеним циклом найменшої ваги:");
            Console.WriteLine("==========================================");
            graph.PrintGraphWithHighlightedCycle(minCycle.Cycle);


            Console.WriteLine("==========================================");
            Console.WriteLine("Гамільтонів цикл найменшої ваги:");
            Console.WriteLine($"Цикл: {FormatCycle(minCycle.Cycle)}");
            Console.WriteLine($"Вага: {minCycle.Weight}");
            Console.WriteLine("==========================================");
            Console.WriteLine("Світлана Єна 7 варіант F2-25-1-ПІ");
            Console.WriteLine("==========================================");
            Console.WriteLine();

            Console.WriteLine("Натисніть будь-яку клавішу для виходу...");
            Console.ReadKey();
        }

        static string FormatCycle(List<int> cycle)
        {
            return string.Join(" → ", cycle);
        }
    }
}