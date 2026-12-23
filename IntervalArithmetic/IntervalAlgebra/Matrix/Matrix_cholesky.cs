using static IntervalArithmetic.Algebra.EntryArithmetic;

namespace IntervalArithmetic.Algebra {
    public sealed partial class Matrix {
        /// <summary>Encloses the lower Cholesky factor for symmetric positive definite realizations.</summary>
        /// <remarks>When the symmetry check is disabled, the lower triangle defines the symmetric matrix.</remarks>
        /// <returns>Invalid if the input or an interval pivot fails the positivity checks.</returns>
        public static Matrix Cholesky(Matrix matrix, bool check_symmetry = true) {
            if (!matrix.IsSquare || !matrix.IsFinite || (check_symmetry && !matrix.IsSymmetric)) {
                return Invalid;
            }

            Matrix lower = Zero(matrix.Rows);
            int exponent = matrix.FiniteExponent() & ~1;
            for (int i = 0; i < lower.Rows; i++) {
                for (int j = 0; j <= i; j++) {
                    Interval value = Interval.ScaleB(matrix.elements[i, j], -exponent);
                    for (int k = 0; k < j; k++) {
                        value = i == j
                            ? value - Interval.Square(lower.elements[i, k])
                            : SubtractProduct(value, lower.elements[i, k], lower.elements[j, k]);
                    }
                    if (i == j && !(value.Lower > 0d)) {
                        return Invalid;
                    }
                    Interval entry = i == j ? Interval.Sqrt(value) : DivideEntries(value, lower.elements[j, j]);
                    if (!Interval.IsFinite(entry)) {
                        return Invalid;
                    }
                    lower.elements[i, j] = entry;
                }
            }
            Matrix result = exponent == 0 ? lower : ScaleB(lower, exponent / 2);
            return result.IsFinite ? result : Invalid;
        }

        public static Matrix InversePositiveSymmetric(Matrix matrix, bool check_symmetry = true) =>
            SolvePositiveSymmetric(matrix, Identity(matrix.Size), check_symmetry);

        public static Vector SolvePositiveSymmetric(Matrix matrix, Vector right, bool check_symmetry = true) {
            Matrix result = SolvePositiveSymmetric(matrix, right.Vertical, check_symmetry);
            return result.Vertical(0);
        }

        public static Matrix SolvePositiveSymmetric(Matrix matrix, Matrix right, bool check_symmetry = true) {
            if (!matrix.IsSquare || matrix.Rows != right.Rows || !right.IsFinite) {
                return Invalid;
            }

            Matrix lower = Cholesky(matrix, check_symmetry);
            if (!lower.IsValid) {
                return Invalid;
            }

            Matrix result = right.Copy();
            for (int j = 0; j < result.Columns; j++) {
                for (int i = 0; i < result.Rows; i++) {
                    Interval value = result.elements[i, j];
                    for (int k = 0; k < i; k++) {
                        value = SubtractProduct(value, lower.elements[i, k], result.elements[k, j]);
                    }
                    result.elements[i, j] = DivideEntries(value, lower.elements[i, i]);
                }
                for (int i = result.Rows - 1; i >= 0; i--) {
                    Interval value = result.elements[i, j];
                    for (int k = i + 1; k < result.Rows; k++) {
                        value = SubtractProduct(value, lower.elements[k, i], result.elements[k, j]);
                    }
                    result.elements[i, j] = DivideEntries(value, lower.elements[i, i]);
                }
            }
            return result.IsValid ? result : Invalid;
        }
    }
}
