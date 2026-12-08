using System;
using System.Collections.Generic;

namespace Statue.WaterSort
{
    public sealed class PuzzleSession
    {
        private readonly Stack<(Puzzle Before, Move Move)> history = new Stack<(Puzzle, Move)>();

        public Puzzle Initial { get; }
        public Puzzle Current { get; private set; }
        public int MoveCount => history.Count;
        public Move LastMove => history.Peek().Move;

        public PuzzleSession(Puzzle initial)
        {
            Initial = initial ?? throw new ArgumentNullException(nameof(initial));
            Current = initial;
        }

        public bool TryPour(int from, int to)
        {
            if (Current.Solved || Current.PourAmount(from, to) == 0)
                return false;

            var next = Current.Pour(from, to);
            history.Push((Current, new Move(from, to)));
            Current = next;
            return true;
        }

        public bool Undo()
        {
            if (history.Count == 0)
                return false;

            Current = history.Pop().Before;
            return true;
        }

        public void Restart()
        {
            history.Clear();
            Current = Initial;
        }

        internal int[] ExportMoves()
        {
            var moves = new int[history.Count * 2];
            int end = moves.Length;
            foreach (var entry in history)
            {
                moves[--end] = entry.Move.To;
                moves[--end] = entry.Move.From;
            }

            return moves;
        }
    }

    [Serializable]
    public sealed class SavedPuzzle
    {
        public string levelId;
        public int contentVersion;
        public int[] moves;

        public static SavedPuzzle Capture(string levelId, int contentVersion, PuzzleSession session) => new SavedPuzzle
        {
            levelId = levelId,
            contentVersion = contentVersion,
            moves = session.ExportMoves()
        };

        public PuzzleSession Restore(Puzzle initial)
        {
            if (moves == null || moves.Length % 2 != 0)
                return null;

            var session = new PuzzleSession(initial);
            for (int i = 0; i < moves.Length; i += 2)
            {
                if (!session.TryPour(moves[i], moves[i + 1]))
                    return null;
            }

            return session;
        }
    }
}
