using DoubleDouble;

namespace IntervalArithmetic.Algebra {
    public sealed partial class Matrix {
        /// <summary>Encloses the eigenvalues of finite symmetric realizations in ascending order.</summary>
        /// <returns>An invalid vector for inputs outside the supported real symmetric domain.</returns>
        public static Vector EigenValues(Matrix matrix) => EigenValueVectors(matrix, include_vectors: false).Values;

        /// <summary>Encloses ordered eigenvalues and corresponding normalized real eigenvectors.</summary>
        /// <remarks>Opposite entries denote the same value. Unseparated eigenvectors may have bounds [-1, 1].</remarks>
        public static (Vector Values, Vector[] Vectors) EigenValueVectors(Matrix matrix) =>
            EigenValueVectors(matrix, include_vectors: true);

        private static (Vector Values, Vector[] Vectors) EigenValueVectors(Matrix matrix, bool include_vectors) {
            if (!matrix.IsFinite || !matrix.IsSymmetric) {
                return (Vector.Invalid, []);
            }

            int exponent = matrix.FiniteExponent();
            Matrix scaled = exponent == 0 ? matrix : ScaleB(matrix, -exponent);
            Matrix basis = JacobiBasis(scaled);
            Matrix transformed = basis.IsIdentity ? scaled : basis.T * scaled * basis;
            if (!transformed.IsFinite) {
                return (Vector.Invalid, []);
            }

            Interval[] diagonal = transformed.Diagonals;
            ddouble radius = OffDiagonalNormBound(transformed);
            if (!ddouble.IsFinite(radius)) {
                return (Vector.Invalid, []);
            }

            // Weyl's bound applies to the sorted diagonal plus the symmetric off-diagonal remainder.
            ddouble[] lowers = diagonal.Select(static entry => entry.Lower).Order().ToArray();
            ddouble[] uppers = diagonal.Select(static entry => entry.Upper).Order().ToArray();
            Interval perturbation = Interval.FromBounds(-radius, radius);
            Interval[] values = new Interval[diagonal.Length];
            Vector[] vectors = include_vectors ? new Vector[values.Length] : [];
            int[] order = include_vectors ? [.. Enumerable.Range(0, values.Length).OrderBy(index => diagonal[index].Midpoint)] : [];
            for (int i = 0; i < values.Length; i++) {
                Interval value = Interval.FromBounds(lowers[i], uppers[i]) + perturbation;
                values[i] = Interval.ScaleB(value, exponent);
                if (include_vectors) {
                    vectors[i] = EigenvectorBound(basis, diagonal, order[i], value, radius);
                }
            }
            return (new(values, copy: false), vectors);
        }

        private static Matrix JacobiBasis(Matrix matrix) {
            int size = matrix.Rows;
            ddouble[,] estimate = new ddouble[size, size];
            for (int i = 0; i < size; i++) {
                for (int j = 0; j <= i; j++) {
                    estimate[i, j] = estimate[j, i] = matrix.elements[i, j].Midpoint;
                }
            }

            Matrix basis = Identity(size);
            ddouble tolerance = ddouble.ScaleB(1d, -96);
            const int max_sweeps = 20;
            for (int sweep = 0; sweep < max_sweeps; sweep++) {
                bool rotated = false;
                for (int i = 0; i < size - 1; i++) {
                    for (int j = i + 1; j < size; j++) {
                        ddouble entry = estimate[i, j];
                        if (ddouble.Abs(entry) <= tolerance) {
                            continue;
                        }

                        ddouble twice = ddouble.ScaleB(entry, 1), delta = estimate[i, i] - estimate[j, j];
                        ddouble length = ddouble.Hypot(delta, twice);
                        ddouble tangent = twice / (delta + (delta >= 0d ? length : -length));
                        ddouble half = tangent / (1d + ddouble.Hypot(1d, tangent));
                        // This rational parametrization defines an exactly orthogonal rotation for any finite half angle.
                        Interval h = Interval.FromExact(half), square = Interval.Square(h);
                        Interval denominator = Interval.One + square;
                        Interval cosine = (Interval.One - square) / denominator;
                        Interval sine = Interval.ScaleB(h, 1) / denominator;
                        for (int k = 0; k < size; k++) {
                            RotateBasis(basis, k, i, j, cosine, sine);
                        }

                        // The point estimate chooses subsequent rotations. The bounds use the interval basis separately.
                        estimate[i, i] += entry * tangent;
                        estimate[j, j] -= entry * tangent;
                        estimate[i, j] = estimate[j, i] = 0d;
                        ddouble c = cosine.Midpoint, s = sine.Midpoint;
                        for (int k = 0; k < size; k++) {
                            if (k == i || k == j) {
                                continue;
                            }
                            ddouble a = estimate[k, i], b = estimate[k, j];
                            estimate[k, i] = estimate[i, k] = c * a + s * b;
                            estimate[k, j] = estimate[j, k] = c * b - s * a;
                        }
                        rotated = true;
                    }
                }
                if (!rotated) {
                    break;
                }
            }
            return basis;
        }

        private static ddouble OffDiagonalNormBound(Matrix matrix) {
            ddouble bound = 0d;
            for (int i = 0; i < matrix.Rows; i++) {
                Interval row_sum = Interval.Zero;
                for (int j = 0; j < matrix.Columns; j++) {
                    if (i != j) {
                        row_sum += Interval.Abs(matrix.elements[i, j]);
                    }
                }
                bound = ddouble.Max(bound, row_sum.Upper);
            }
            return bound;
        }

        private static Vector EigenvectorBound(Matrix basis, Interval[] diagonal, int index, Interval eigenvalue, ddouble radius) {
            ddouble gap = ddouble.PositiveInfinity;
            for (int j = 0; j < diagonal.Length; j++) {
                if (j != index) {
                    gap = ddouble.Min(gap, Interval.Abs(diagonal[j] - eigenvalue).Lower);
                }
            }

            if (gap <= radius) {
                return Vector.Fill(basis.Rows, Interval.FromBounds(-1d, 1d));
            }

            // In the rotated coordinates the off-axis norm is at most radius/gap.
            // Choose the eigenvector sign to make its component along this axis nonnegative.
            ddouble error = ddouble.IsInfinity(gap) ? 0d :
                Interval.ScaleB(Interval.FromExact(radius) / Interval.FromExact(gap), 1).Upper;
            Interval[] entries = new Interval[basis.Rows];
            Interval error_interval = Interval.FromBounds(-error, error);
            for (int i = 0; i < entries.Length; i++) {
                entries[i] = UnitComponent(basis.elements[i, index] + error_interval);
            }
            return new(entries, copy: false);
        }

    }
}
