using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
namespace Statue.WaterSort {
    // Tube arrays are ordered bottom to top; colors are positive integers.
    public sealed class Puzzle {
        public int Capacity { get; }
        private readonly int[][] tubes;
        public int Count => tubes.Length;
        public Puzzle(int capacity, int[][] contents) {
            if (capacity < 2 || capacity > 8 || contents == null || contents.Length < 2 || contents.Length > 16) throw new ArgumentException("Invalid puzzle dimensions");
            if (contents.Any(t => t == null || t.Length > capacity || t.Any(c => c <= 0))) throw new ArgumentException("Invalid tube");
            if (contents.SelectMany(t => t).GroupBy(c=>c).Any(g=>g.Count()!=capacity)) throw new ArgumentException("Each color must total one tube");
            Capacity=capacity; tubes=contents.Select(t=>(int[])t.Clone()).ToArray();
        }
        public int[] Tube(int i) => (int[])tubes[i].Clone();
        public int[][] Snapshot() => tubes.Select(t=>(int[])t.Clone()).ToArray();
        public bool Solved => tubes.All(t=>t.Length==0 || (t.Length==Capacity && t.All(c=>c==t[0])));
        public int PourAmount(int from,int to) {
            if(from<0 || to<0 || from>=Count || to>=Count || from==to) return 0;
            var a=tubes[from]; var b=tubes[to];
            if(a.Length==0 || b.Length==Capacity || (b.Length>0 && b[b.Length-1]!=a[a.Length-1])) return 0;
            int n=1; while(n<a.Length && a[a.Length-1-n]==a[a.Length-1]) n++;
            return Math.Min(n,Capacity-b.Length);
        }
        public Puzzle Pour(int from,int to) {
            int n=PourAmount(from,to); if(n==0) throw new InvalidOperationException("Illegal pour");
            var copy=Snapshot(); var a=tubes[from];
            copy[from]=a.Take(a.Length-n).ToArray(); copy[to]=tubes[to].Concat(a.Skip(a.Length-n)).ToArray();
            return new Puzzle(Capacity,copy);
        }
        public IEnumerable<Move> Moves() {
            for(int i=0;i<Count;i++) for(int k=0;k<Count;k++) if(PourAmount(i,k)>0) yield return new Move(i,k);
        }
        public string Key(bool canonical=false) {
            var keys=tubes.Select(t=>string.Join(",",t));
            if(canonical) keys=keys.OrderBy(x=>x,StringComparer.Ordinal);
            return Capacity+":"+string.Join("|",keys);
        }
    }
    public readonly struct Move {
        public readonly int From,To;
        public Move(int from,int to){From=from;To=to;}
    }
    public enum SolveStatus { Solved, Unsolvable, BudgetExceeded }
    public sealed class SolveResult {
        public SolveStatus Status {get;}
        public IReadOnlyList<Move> Path {get;}
        public int Visited {get;}
        public SolveResult(SolveStatus status, IReadOnlyList<Move> path,int visited){Status=status;Path=path;Visited=visited;}
    }
    public static class Solver {
        private const int DefaultMaxStates = 20000;

        private sealed class Node
        {
            public Puzzle State;
            public Node Parent;
            public Move Move;
        }

        public static SolveResult Solve(Puzzle initial, int maxStates = DefaultMaxStates) =>
            Search(initial, maxStates, CancellationToken.None);

        public static Task<SolveResult> SolveAsync(
            Puzzle initial, int maxStates = DefaultMaxStates, CancellationToken cancellationToken = default) =>
            Task.Run(() => Search(initial, maxStates, cancellationToken), cancellationToken);

        // Every pour has unit cost, and tube permutations have equivalent legal moves.
        private static SolveResult Search(Puzzle initial, int maxStates, CancellationToken cancellationToken)
        {
            if (initial == null) throw new ArgumentNullException(nameof(initial));
            if (maxStates < 1) throw new ArgumentOutOfRangeException(nameof(maxStates));
            cancellationToken.ThrowIfCancellationRequested();
            if (initial.Solved) return new SolveResult(SolveStatus.Solved, Array.Empty<Move>(), 1);

            var queue = new Queue<Node>();
            queue.Enqueue(new Node { State = initial });
            var seen = new HashSet<string> { initial.Key(true) };

            while (queue.Count > 0)
            {
                cancellationToken.ThrowIfCancellationRequested();
                var node = queue.Dequeue();
                foreach (var move in node.State.Moves())
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    var next = node.State.Pour(move.From, move.To);
                    var key = next.Key(true);
                    if (seen.Contains(key)) continue;
                    if (seen.Count == maxStates)
                        return new SolveResult(SolveStatus.BudgetExceeded, Array.Empty<Move>(), seen.Count);

                    seen.Add(key);
                    var child = new Node { State = next, Parent = node, Move = move };
                    if (next.Solved) return new SolveResult(SolveStatus.Solved, PathTo(child), seen.Count);
                    queue.Enqueue(child);
                }
            }

            return new SolveResult(SolveStatus.Unsolvable, Array.Empty<Move>(), seen.Count);
        }

        private static IReadOnlyList<Move> PathTo(Node node)
        {
            var path = new List<Move>();
            for (var current = node; current.Parent != null; current = current.Parent)
                path.Add(current.Move);

            path.Reverse();
            return path.AsReadOnly();
        }
    }
}
