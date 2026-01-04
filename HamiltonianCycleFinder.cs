namespace HamiltonianCycle
{
    public class HamiltonianCycleFinder
    {
        private readonly Graph _graph;
        private readonly List<int> _vertices;
        private readonly List<List<int>> _allCycles;
        private readonly List<int> _cycleWeights;

        public HamiltonianCycleFinder(Graph graph)
        {
            _graph = graph;
            _vertices = graph.GetVertices().OrderBy(v => v).ToList();
            _allCycles = new List<List<int>>();
            _cycleWeights = new List<int>();
        }

        public void FindAllHamiltonianCycles()
        {
            _allCycles.Clear();
            _cycleWeights.Clear();

            List<int> path = new List<int> { 1 };
            bool[] visited = new bool[_vertices.Max() + 1];
            visited[1] = true;

            FindCyclesRecursive(1, path, visited);
        }

        private void FindCyclesRecursive(int currentVertex, List<int> path, bool[] visited)
        {
            if (path.Count == _vertices.Count)
            {
                if (_graph.HasEdge(currentVertex, 1))
                {
                    List<int> cycle = new List<int>(path);
                    cycle.Add(1);
                    
                    int weight = CalculateCycleWeight(cycle);
                    
                    _allCycles.Add(cycle);
                    _cycleWeights.Add(weight);
                }
                return;
            }

            foreach (var vertex in _vertices)
            {
                if (!visited[vertex] && _graph.HasEdge(currentVertex, vertex))
                {
                    visited[vertex] = true;
                    path.Add(vertex);
                    
                    FindCyclesRecursive(vertex, path, visited);
                    
                    path.RemoveAt(path.Count - 1);
                    visited[vertex] = false;
                }
            }
        }

        private int CalculateCycleWeight(List<int> cycle)
        {
            int weight = 0;
            for (int i = 0; i < cycle.Count - 1; i++)
            {
                weight += _graph.GetWeight(cycle[i], cycle[i + 1]);
            }
            return weight;
        }

        public List<(List<int> Cycle, int Weight)> GetAllCycles()
        {
            var result = new List<(List<int>, int)>();
            for (int i = 0; i < _allCycles.Count; i++)
            {
                result.Add((_allCycles[i], _cycleWeights[i]));
            }
            return result;
        }

        public (List<int> Cycle, int Weight) GetMinWeightCycle()
        {
            if (_cycleWeights.Count == 0)
                return (new List<int>(), 0);

            int minIndex = 0;
            for (int i = 1; i < _cycleWeights.Count; i++)
            {
                if (_cycleWeights[i] < _cycleWeights[minIndex])
                {
                    minIndex = i;
                }
            }

            return (_allCycles[minIndex], _cycleWeights[minIndex]);
        }

        public void PrintAllCycles()
        {
            Console.WriteLine("Всі гамільтонові цикли:");
            Console.WriteLine("======================");

            var cycles = GetAllCycles();
            for (int i = 0; i < cycles.Count; i++)
            {
                Console.WriteLine($"Цикл {i + 1}: {FormatCycle(cycles[i].Cycle)}");
                Console.WriteLine($"  Вага: {cycles[i].Weight}");
                Console.WriteLine();
            }
        }

        private string FormatCycle(List<int> cycle)
        {
            return string.Join(" → ", cycle);
        }
    }
}