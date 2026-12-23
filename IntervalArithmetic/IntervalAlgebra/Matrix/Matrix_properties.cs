using System.Diagnostics;

namespace IntervalArithmetic.Algebra {
    public sealed partial class Matrix {
        /// <summary>The order of a square matrix, or zero for any other shape.</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public int Size => IsSquare ? Rows : 0;

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public bool IsFinite => All(this, Interval.IsFinite);

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public bool IsInfinity => IsValid && Any(this, Interval.IsInfinity);

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public bool IsZero => All(this, Interval.IsZero);

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public bool IsDiagonal => HasDiagonal(require_identity: false);

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public bool IsIdentity => HasDiagonal(require_identity: true);

        /// <summary>Whether the matrix is square and corresponding entries have equal bounds.</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public bool IsSymmetric {
            get {
                if (!IsSquare || !IsValid) {
                    return false;
                }
                for (int i = 1; i < Rows; i++) {
                    for (int j = 0; j < i; j++) {
                        if (elements[i, j] != elements[j, i]) {
                            return false;
                        }
                    }
                }
                return true;
            }
        }

        /// <summary>Whether the determinant enclosure certifies nonsingularity.</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public bool IsRegular {
            get {
                Interval determinant = Det;
                return determinant.IsValid && (determinant.Lower > 0d || determinant.Upper < 0d);
            }
        }

        private bool HasDiagonal(bool require_identity) {
            if (!IsSquare || !IsValid) {
                return false;
            }
            for (int i = 0; i < Rows; i++) {
                for (int j = 0; j < Columns; j++) {
                    if (i == j ? require_identity && elements[i, j] != Interval.One : !Interval.IsZero(elements[i, j])) {
                        return false;
                    }
                }
            }
            return true;
        }

        public static bool Any(Matrix matrix, Func<Interval, bool> predicate) {
            foreach (Interval value in matrix.elements) {
                if (predicate(value)) {
                    return true;
                }
            }
            return false;
        }

        public static bool All(Matrix matrix, Func<Interval, bool> predicate) {
            foreach (Interval value in matrix.elements) {
                if (!predicate(value)) {
                    return false;
                }
            }
            return matrix.elements.Length > 0;
        }

        public static long Count(Matrix matrix, Func<Interval, bool> predicate) {
            long count = 0;
            foreach (Interval value in matrix.elements) {
                if (predicate(value)) {
                    count++;
                }
            }
            return count;
        }
    }
}
