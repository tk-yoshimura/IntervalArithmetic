using DoubleDouble;
using System.Diagnostics;
using static IntervalArithmetic.Algebra.EntryArithmetic;

namespace IntervalArithmetic.Algebra {
    public sealed partial class Matrix {
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public Matrix Inverse => Invert(this);

        /// <summary>Encloses the inverse of a square matrix using interval elimination.</summary>
        public static Matrix Invert(Matrix matrix) => matrix.IsSquare ? Solve(matrix, Identity(matrix.Rows)) : Invalid;

        /// <summary>Encloses the solutions of A*X=B for a square coefficient matrix.</summary>
        /// <returns>Invalid if the dimensions are incompatible or elimination cannot find a pivot excluding zero.</returns>
        public static Matrix Solve(Matrix coefficients, Matrix right) {
            if (!coefficients.IsSquare || coefficients.Rows != right.Rows || !coefficients.IsValid || !right.IsValid) {
                return Invalid;
            }

            Interval[,] result = right.ToArray();
            return SolveInPlace(coefficients, result) ? new(result, copy: false) : Invalid;
        }

        /// <summary>Encloses the solutions of A*x=b for a square coefficient matrix and a column vector.</summary>
        /// <returns>Invalid if the dimensions are incompatible or elimination cannot find a pivot excluding zero.</returns>
        public static Vector Solve(Matrix coefficients, Vector right) {
            if (!coefficients.IsSquare || coefficients.Rows != right.Dim || !coefficients.IsValid || !right.IsValid) {
                return Vector.Invalid;
            }

            Interval[,] column = new Interval[right.Dim, 1];
            for (int i = 0; i < right.Dim; i++) {
                column[i, 0] = right[i];
            }
            if (!SolveInPlace(coefficients, column)) {
                return Vector.Invalid;
            }

            Interval[] result = new Interval[right.Dim];
            for (int i = 0; i < result.Length; i++) {
                result[i] = column[i, 0];
            }

            return new(result, copy: false);
        }

        private static bool SolveInPlace(Matrix coefficients, Interval[,] result) {
            Interval[,] left = coefficients.ToArray();
            if (!Eliminate(left, result, out _)) {
                return false;
            }

            int right_columns = result.GetLength(1);
            for (int i = coefficients.Rows - 1; i >= 0; i--) {
                for (int j = 0; j < right_columns; j++) {
                    Interval value = result[i, j];
                    for (int k = i + 1; k < coefficients.Columns; k++) {
                        value = SubtractProduct(value, left[i, k], result[k, j]);
                    }

                    result[i, j] = DivideEntries(value, left[i, i]);
                }
            }

            return true;
        }

        private static bool Eliminate(Interval[,] left, Interval[,]? right, out int sign, int[]? permutation = null) {
            int size = left.GetLength(0), right_columns = right?.GetLength(1) ?? 0;
            sign = 1;
            for (int column = 0; column < size; column++) {
                int pivot_row = -1;
                ddouble best_magnitude = 0d;
                bool zero_below = true;
                for (int row = column; row < size; row++) {
                    Interval candidate = left[row, column];
                    if (row > column && !Interval.IsZero(candidate)) {
                        zero_below = false;
                    }

                    // Select by the guaranteed distance from zero, rather than by the midpoint.
                    ddouble magnitude = candidate.Lower > 0d ? candidate.Lower : -candidate.Upper;
                    if (magnitude > best_magnitude) {
                        best_magnitude = magnitude;
                        pivot_row = row;
                    }
                }
                if (pivot_row < 0) {
                    if (permutation is not null && zero_below) {
                        // LU does not divide by a pivot when the entries below it already vanish.
                        continue;
                    }
                    if (zero_below && Interval.IsZero(left[column, column])) {
                        sign = 0;
                    }
                    return false;
                }

                if (pivot_row != column) {
                    SwapRows(left, column, pivot_row, size);
                    if (right is not null) {
                        SwapRows(right, column, pivot_row, right_columns);
                    }
                    if (permutation is not null) {
                        (permutation[column], permutation[pivot_row]) = (permutation[pivot_row], permutation[column]);
                    }
                    sign = -sign;
                }

                Interval pivot = left[column, column];
                for (int row = column + 1; row < size; row++) {
                    Interval entry = left[row, column];
                    if (Interval.IsZero(entry)) {
                        continue;
                    }

                    Interval factor = DivideEntries(entry, pivot);
                    left[row, column] = permutation is null ? Interval.Zero : factor;
                    for (int j = column + 1; j < size; j++) {
                        left[row, j] = SubtractProduct(left[row, j], factor, left[column, j]);
                    }
                    if (right is not null) {
                        for (int j = 0; j < right_columns; j++) {
                            right[row, j] = SubtractProduct(right[row, j], factor, right[column, j]);
                        }
                    }
                }
            }

            return true;
        }

        private static void SwapRows(Interval[,] values, int first, int second, int columns) {
            for (int j = 0; j < columns; j++) {
                (values[first, j], values[second, j]) = (values[second, j], values[first, j]);
            }
        }

        private static Interval SubtractProduct(Interval value, Interval a, Interval b) =>
            Interval.IsZero(a) || Interval.IsZero(b) ? value : value - MultiplyEntries(a, b);
    }
}
