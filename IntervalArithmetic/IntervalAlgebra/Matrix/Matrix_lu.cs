namespace IntervalArithmetic.Algebra {
    public sealed partial class Matrix {
        /// <summary>Encloses a row-pivoted LU factorization with P*A=L*U.</summary>
        /// <returns>Invalid factors if an elimination step requires a pivot that may be zero.</returns>
        public static (Matrix P, Matrix L, Matrix U) LU(Matrix matrix) {
            if (!matrix.IsSquare || !matrix.IsFinite) {
                return (Invalid, Invalid, Invalid);
            }

            int size = matrix.Rows;
            int[] permutation = Enumerable.Range(0, size).ToArray();
            Interval[,] factors = matrix.ToArray();
            if (!Eliminate(factors, null, out _, permutation)) {
                return (Invalid, Invalid, Invalid);
            }

            Matrix p = Zero(size), l = Identity(size), u = Zero(size);
            for (int i = 0; i < size; i++) {
                p.elements[i, permutation[i]] = Interval.One;
                for (int j = 0; j < size; j++) {
                    if (!Interval.IsFinite(factors[i, j])) {
                        return (Invalid, Invalid, Invalid);
                    }
                    if (j < i) {
                        l.elements[i, j] = factors[i, j];
                    }
                    else {
                        u.elements[i, j] = factors[i, j];
                    }
                }
            }
            return (p, l, u);
        }
    }
}
