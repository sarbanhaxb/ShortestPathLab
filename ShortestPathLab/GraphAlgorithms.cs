
using System;
using System.Collections.Generic;

namespace ShortestPathLab
{
    public class GraphAlgorithms
    {
        public const int N = 5;
        public const int INF = 1_000_000;

        public int[,] Weights { get; } = new int[N, N];
        public int[,] Distances { get; private set; }
        private int[,] next = new int[N, N];

        public GraphAlgorithms()
        {
            for (int i = 0; i < N; i++)
                for (int j = 0; j < N; j++)
                    Weights[i, j] = i == j ? 0 : INF;

            AddEdge(0, 1, 4);
            AddEdge(0, 2, 2);
            AddEdge(1, 2, 1);
            AddEdge(1, 3, 3);
            AddEdge(1, 4, 5);
            AddEdge(2, 3, 8);
            AddEdge(3, 4, 2);

            Calculate();
        }

        private void AddEdge(int a, int b, int weight)
        {
            Weights[a, b] = weight;
            Weights[b, a] = weight;
        }

        public void Calculate()
        {
            var dist = (int[,])Weights.Clone();

            for (int i = 0; i < N; i++)
                for (int j = 0; j < N; j++)
                    next[i, j] =
                        Weights[i, j] < INF ? j : -1;

            // Последовательные min-plus произведения.
            // После каждого шага учитываем пути,
            // содержащие большее число рёбер.
            for (int step = 2; step < N; step++)
            {
                var updated = (int[,])dist.Clone();
                var updatedNext = (int[,])next.Clone();

                for (int i = 0; i < N; i++)
                {
                    for (int j = 0; j < N; j++)
                    {
                        for (int k = 0; k < N; k++)
                        {
                            if (dist[i, k] == INF ||
                                Weights[k, j] == INF)
                                continue;

                            int candidate =
                                dist[i, k] + Weights[k, j];

                            if (candidate < updated[i, j])
                            {
                                updated[i, j] = candidate;
                                updatedNext[i, j] =
                                    next[i, k];
                            }
                        }
                    }
                }

                dist = updated;
                next = updatedNext;
            }

            Distances = dist;
        }

        public List<int> GetPath(int start, int end)
        {
            var path = new List<int>();

            if (next[start, end] == -1)
                return path;

            int current = start;
            path.Add(current);

            while (current != end)
            {
                current = next[current, end];

                if (current == -1 || path.Count > N)
                    return new List<int>();

                path.Add(current);
            }

            return path;
        }
    }
}
