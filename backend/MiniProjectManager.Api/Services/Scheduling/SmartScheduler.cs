namespace MiniProjectManager.Api.Services.Scheduling
{
    public class SmartScheduler
    {
        public IReadOnlyList<string> RecommendOrder(IEnumerable<TaskInput> tasks)
        {
            // Topological sort with secondary sort by due date, then estimated hours
            var nameToTask = tasks.ToDictionary(t => t.Title, StringComparer.OrdinalIgnoreCase);
            var indegree = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            var graph = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);

            foreach (var t in tasks)
            {
                indegree[t.Title] = 0;
                graph[t.Title] = new List<string>();
            }

            foreach (var t in tasks)
            {
                foreach (var dep in t.Dependencies)
                {
                    if (!graph.ContainsKey(dep)) continue; // ignore unknown deps
                    graph[dep].Add(t.Title);
                    indegree[t.Title]++;
                }
            }

            var ready = new List<string>(indegree.Where(kv => kv.Value == 0).Select(kv => kv.Key));

            int Compare(string a, string b)
            {
                var ta = nameToTask[a];
                var tb = nameToTask[b];
                int dateCmp = Nullable.Compare(ta.DueDate, tb.DueDate);
                if (dateCmp != 0) return dateCmp;
                int hoursCmp = ta.EstimatedHours.CompareTo(tb.EstimatedHours);
                if (hoursCmp != 0) return hoursCmp;
                return string.Compare(a, b, StringComparison.OrdinalIgnoreCase);
            }

            ready.Sort(Compare);
            var result = new List<string>();

            while (ready.Count > 0)
            {
                var next = ready[0];
                ready.RemoveAt(0);
                result.Add(next);

                foreach (var neigh in graph[next])
                {
                    indegree[neigh]--;
                    if (indegree[neigh] == 0)
                    {
                        ready.Add(neigh);
                    }
                }
                ready.Sort(Compare);
            }

            return result;
        }
    }

    public record TaskInput(string Title, int EstimatedHours, DateTime? DueDate, IReadOnlyList<string> Dependencies);
}


