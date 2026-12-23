using System.Diagnostics;
using static IntervalArithmetic.Algebra.EntryArithmetic;

namespace IntervalArithmetic.Algebra {
    public sealed partial class Matrix {
        /// <summary>The sum of the diagonal of a valid square matrix.</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public Interval Trace {
            get {
                if (!IsSquare || !IsValid) {
                    return Interval.Invalid;
                }

                Interval sum = Interval.Zero;
                for (int i = 0; i < Rows; i++) {
                    sum += elements[i, i];
                }

                return sum;
            }
        }

        /// <summary>An enclosure of the determinant of a valid square matrix.</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public Interval Det {
            get {
                if (!IsSquare || !IsValid) {
                    return Interval.Invalid;
                }
                if (Rows == 1) {
                    return elements[0, 0];
                }
                if (Rows == 2) {
                    return Det2x2(0, 1, 0, 1);
                }
                if (Rows == 3) {
                    return MultiplyEntries(elements[0, 0], Det2x2(1, 2, 1, 2))
                         - MultiplyEntries(elements[0, 1], Det2x2(1, 2, 0, 2))
                         + MultiplyEntries(elements[0, 2], Det2x2(1, 2, 0, 1));
                }

                Interval[,] triangular = ToArray();
                if (!Eliminate(triangular, null, out int sign)) {
                    return sign == 0 ? Interval.Zero : DeterminantBound();
                }

                Interval determinant = sign > 0 ? Interval.One : Interval.MinusOne;
                for (int i = 0; i < Rows; i++) {
                    determinant = MultiplyEntries(determinant, triangular[i, i]);
                }

                return determinant;
            }
        }

        private Interval Det2x2(int row_a, int row_b, int col_a, int col_b) =>
            MultiplyEntries(elements[row_a, col_a], elements[row_b, col_b]) -
            MultiplyEntries(elements[row_a, col_b], elements[row_b, col_a]);

        private Interval DeterminantBound() {
            // Hadamard's bound still applies when interval elimination cannot certify a pivot.
            Interval bound = Interval.One;
            for (int i = 0; i < Rows; i++) {
                Interval norm = Interval.Zero;
                for (int j = 0; j < Columns; j++) {
                    norm += Interval.Abs(elements[i, j]);
                }

                bound = MultiplyEntries(bound, norm);
            }

            return Interval.FromBounds(-bound.Upper, bound.Upper);
        }
    }
}
