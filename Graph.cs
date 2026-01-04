namespace HamiltonianCycle
{
    public class Graph
    {
        private readonly Dictionary<(int, int), int> _edges;
        private readonly List<int> _vertices;

        public Graph()
        {
            _edges = new Dictionary<(int, int), int>();
            _vertices = new List<int>();
        }

        public void AddEdge(int v1, int v2, int weight)
        {
            _edges[(v1, v2)] = weight;
            _edges[(v2, v1)] = weight;

            if (!_vertices.Contains(v1))
                _vertices.Add(v1);
            if (!_vertices.Contains(v2))
                _vertices.Add(v2);
        }

        public int GetWeight(int v1, int v2)
        {
            return _edges.TryGetValue((v1, v2), out int weight) ? weight : 0;
        }

        public bool HasEdge(int v1, int v2)
        {
            return _edges.ContainsKey((v1, v2));
        }

        public List<int> GetVertices()
        {
            return new List<int>(_vertices);
        }

        public List<Edge> GetEdges()
        {
            var edges = new List<Edge>();
            var added = new HashSet<(int, int)>();

            foreach (var kvp in _edges)
            {
                var (v1, v2) = kvp.Key;
                if (!added.Contains((v1, v2)) && !added.Contains((v2, v1)))
                {
                    edges.Add(new Edge(v1, v2, kvp.Value));
                    added.Add((v1, v2));
                }
            }

            return edges;
        }

        public void PrintGraph()
        {
            Console.WriteLine("Граф (вершини: 1-5):");
            Console.WriteLine("Ребра та їх ваги:");
            
            var edges = GetEdges();
            foreach (var edge in edges.OrderBy(e => e.Vertex1).ThenBy(e => e.Vertex2))
            {
                Console.WriteLine($"  {edge.Vertex1}-{edge.Vertex2}: {edge.Weight}");
            }
            Console.WriteLine();
        }

        public void PrintAsciiGraph()
        {
            Console.WriteLine("ASCII-представлення графа:");
            Console.WriteLine();
            Console.WriteLine("     1");
            Console.WriteLine("    /|\\");
            Console.WriteLine("   / | \\");
            Console.WriteLine("  8  |  6");
            Console.WriteLine(" /   3   \\");
            Console.WriteLine("2----2----5");
            Console.WriteLine("| \\     / |");
            Console.WriteLine("|  \\   /  |");
            Console.WriteLine("7   4 5   7");
            Console.WriteLine("|    \\/   |");
            Console.WriteLine("|    /\\   |");
            Console.WriteLine("|  /   \\  |");
            Console.WriteLine("| /     \\ |");
            Console.WriteLine("3----4----4");
            Console.WriteLine(" \\       /");
            Console.WriteLine("  \\     /");
            Console.WriteLine("   5   2");
            Console.WriteLine("    \\ /");
            Console.WriteLine("     5");
            Console.WriteLine();
            
            Console.WriteLine("Легенда:");
            Console.WriteLine("Числа на ребрах - ваги");
            Console.WriteLine("Числа у вершинах - номери вершин");
            Console.WriteLine();
        }

        public void PrintGraphWithHighlightedCycle(List<int> minCycle)
        {
            Console.WriteLine("Граф з виділеним гамільтоновим циклом найменшої ваги:");
            Console.WriteLine("(ребра циклу позначені '***')");
            Console.WriteLine();
            
            var cycleEdges = new HashSet<(int, int)>();
            for (int i = 0; i < minCycle.Count - 1; i++)
            {
                int v1 = minCycle[i];
                int v2 = minCycle[i + 1];
                cycleEdges.Add((Math.Min(v1, v2), Math.Max(v1, v2)));
            }
            
            Console.WriteLine("          1");
            Console.WriteLine("         /|\\");
            Console.WriteLine("        / | \\");
            
            string edge12 = cycleEdges.Contains((1, 2)) ? "***" : "8";
            Console.WriteLine($"       {edge12} | {edge12}");
            
            Console.WriteLine("      /   3   \\");
            
            string edge24 = cycleEdges.Contains((2, 4)) ? "***" : "2";
            Console.WriteLine($"     2----{edge24}----5");
            
            Console.WriteLine("     | \\     / |");
            Console.WriteLine("     |  \\   /  |");
            
            string edge25 = cycleEdges.Contains((2, 5)) ? "***" : "7";
            string edge45 = cycleEdges.Contains((4, 5)) ? "***" : "2";
            Console.WriteLine($"     7   4 {edge25}   {edge25}");
            
            Console.WriteLine("     |    \\/   |");
            Console.WriteLine("     |    /\\   |");
            Console.WriteLine("     |  /   \\  |");
            Console.WriteLine("     | /     \\ |");
            
            string edge34 = cycleEdges.Contains((3, 4)) ? "***" : "4";
            Console.WriteLine($"     3----{edge34}----4");
            
            Console.WriteLine("      \\       /");
            Console.WriteLine("       \\     /");
            
            string edge35 = cycleEdges.Contains((3, 5)) ? "***" : "5";
            Console.WriteLine($"        {edge35}   {edge45}");
            
            Console.WriteLine("         \\ /");
            Console.WriteLine("          5");
            Console.WriteLine();
            
            Console.WriteLine("Легенда:");
            Console.WriteLine("*** - ребра циклу найменшої ваги");
            Console.WriteLine("Числа - ваги інших ребер");
            Console.WriteLine("Числа у вершинах - номери вершин");
            Console.WriteLine();
            
            Console.WriteLine("Деталі циклу найменшої ваги:");
            int totalWeight = 0;
            for (int i = 0; i < minCycle.Count - 1; i++)
            {
                int v1 = minCycle[i];
                int v2 = minCycle[i + 1];
                int weight = GetWeight(v1, v2);
                totalWeight += weight;
                Console.WriteLine($"  {v1}-{v2}: {weight}");
            }
            Console.WriteLine($"  Загальна вага: {totalWeight}");
        }
    }
}