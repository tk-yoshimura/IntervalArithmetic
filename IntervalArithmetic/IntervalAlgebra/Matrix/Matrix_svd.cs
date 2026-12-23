using DoubleDouble;
using static IntervalArithmetic.Algebra.EntryArithmetic;

namespace IntervalArithmetic.Algebra {
    public sealed partial class Matrix {
        /// <summary>Encloses the singular values of a finite rectangular matrix in descending order.</summary>
        public static Vector SingularValues(Matrix matrix) => SingularDecomposition(matrix, include_vectors: false).S;

        /// <summary>Encloses a thin singular value decomposition A=U*diag(S)*V.T.</summary>
        /// <remarks>Unseparated or zero singular values may give singular vector component bounds [-1, 1].</remarks>
        public static (Matrix U, Vector S, Matrix V) SVD(Matrix matrix) => SingularDecomposition(matrix, include_vectors: true);

        private static (Matrix U, Vector S, Matrix V) SingularDecomposition(Matrix matrix, bool include_vectors) {
            long order = (long)matrix.Rows + matrix.Columns;
            if (!matrix.IsFinite || order > int.MaxValue || order * order > Array.MaxLength) {
                return (Invalid, Vector.Invalid, Invalid);
            }

            // The largest min(rows, columns) eigenvalues of this symmetric matrix are the singular values.
            Matrix dilation = Zero((int)order);
            for (int i = 0; i < matrix.Rows; i++) {
                for (int j = 0; j < matrix.Columns; j++) {
                    dilation.elements[i, matrix.Rows + j] = dilation.elements[matrix.Rows + j, i] = matrix.elements[i, j];
                }
            }

            (Vector eigenvalues, Vector[] eigenvectors) = EigenValueVectors(dilation, include_vectors);
            if (!eigenvalues.IsValid) {
                return (Invalid, Vector.Invalid, Invalid);
            }

            int count = int.Min(matrix.Rows, matrix.Columns);
            Interval[] singular_values = new Interval[count];
            Matrix u = include_vectors ? Zero(matrix.Rows, count) : Invalid;
            Matrix v = include_vectors ? Zero(matrix.Columns, count) : Invalid;
            Interval sqrt_two = Interval.Sqrt(Interval.FromExact(2d)), unit = Interval.FromBounds(-1d, 1d);
            for (int i = 0; i < count; i++) {
                int index = eigenvalues.Dim - 1 - i;
                Interval value = eigenvalues[index];
                singular_values[i] = Interval.FromBounds(ddouble.Max(0d, value.Lower), ddouble.Max(0d, value.Upper));
                if (include_vectors) {
                    Vector eigenvector = eigenvectors[index];
                    bool positive = value.Lower > 0d;
                    for (int j = 0; j < matrix.Rows; j++) {
                        u.elements[j, i] = positive ? UnitComponent(MultiplyEntries(eigenvector[j], sqrt_two)) : unit;
                    }
                    for (int j = 0; j < matrix.Columns; j++) {
                        v.elements[j, i] = positive ? UnitComponent(MultiplyEntries(eigenvector[matrix.Rows + j], sqrt_two)) : unit;
                    }
                }
            }
            return (u, new(singular_values, copy: false), v);
        }
    }
}
