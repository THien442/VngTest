using System;
using System.Collections.Generic;

namespace CarMatch.Core
{
    public readonly struct BoardError
    {
        public readonly int row, col;
        public readonly string message;

        public BoardError(int row, int col, string message)
        {
            this.row = row;
            this.col = col;
            this.message = message;
        }

        public override string ToString() =>
            row < 0 ? message : col < 0 ? $"Row {row}: {message}" : $"Row {row}, col {col}: {message}";
    }

    public sealed class LevelDataException : Exception
    {
        public readonly IReadOnlyList<BoardError> errors;

        public LevelDataException(IReadOnlyList<BoardError> errors)
            : base("Invalid level data:\n" + string.Join("\n", errors))
        {
            this.errors = errors;
        }
    }
}
