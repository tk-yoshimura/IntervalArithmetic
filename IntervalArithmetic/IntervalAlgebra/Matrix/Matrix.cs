using System.Collections;
using System.Diagnostics;

namespace IntervalArithmetic.Algebra {
    /// <summary>A rectangular matrix with interval elements.</summary>
    [DebuggerDisplay("{ToString(),nq}")]
    public sealed partial class Matrix : IEquatable<Matrix>, IEnumerable<(int Row, int Column, Interval Value)> {
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        private readonly Interval[,] elements;

        /// <summary>An invalid matrix with no rows or columns.</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public static Matrix Invalid { get; } = new(new Interval[0, 0], copy: false);

        public int Rows => elements.GetLength(0);

        public int Columns => elements.GetLength(1);

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public (int Rows, int Columns) Shape => (Rows, Columns);

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public bool IsSquare => Rows > 0 && Rows == Columns;

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public bool IsValid {
            get {
                if (Rows == 0 || Columns == 0) {
                    return false;
                }

                foreach (Interval value in elements) {
                    if (!value.IsValid) {
                        return false;
                    }
                }

                return true;
            }
        }

        public Interval this[int row, int column] {
            get => elements[row, column];
            set => elements[row, column] = value ?? Interval.Invalid;
        }

        public Interval this[Index row, Index column] {
            get => this[row.GetOffset(Rows), column.GetOffset(Columns)];
            set => this[row.GetOffset(Rows), column.GetOffset(Columns)] = value;
        }

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public Matrix T => Transpose(this);

        public static Matrix Transpose(Matrix matrix) => matrix.IsValid ? matrix.TransposeValid() : Invalid;

        private Matrix TransposeValid() {
            Interval[,] result = new Interval[Columns, Rows];
            for (int i = 0; i < Rows; i++) {
                for (int j = 0; j < Columns; j++) {
                    result[j, i] = elements[i, j];
                }
            }

            return new(result, copy: false);
        }

        public Interval[,] ToArray() => (Interval[,])elements.Clone();

        public Matrix Copy() => new(elements, copy: true);

        public IEnumerator<(int Row, int Column, Interval Value)> GetEnumerator() {
            for (int i = 0; i < Rows; i++) {
                for (int j = 0; j < Columns; j++) {
                    yield return (i, j, elements[i, j]);
                }
            }
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        public bool Equals(Matrix? other) {
            if (ReferenceEquals(this, other)) {
                return true;
            }
            if (other is null || Shape != other.Shape) {
                return false;
            }

            for (int i = 0; i < Rows; i++) {
                for (int j = 0; j < Columns; j++) {
                    if (elements[i, j] != other.elements[i, j]) {
                        return false;
                    }
                }
            }

            return true;
        }

        public override bool Equals(object? obj) => obj is Matrix other && Equals(other);

        public override int GetHashCode() {
            HashCode hash = new();
            hash.Add(Shape);
            foreach (Interval value in elements) {
                hash.Add(value);
            }

            return hash.ToHashCode();
        }

        public static bool operator ==(Matrix? left, Matrix? right) => left is null ? right is null : left.Equals(right);

        public static bool operator !=(Matrix? left, Matrix? right) => !(left == right);
    }
}
