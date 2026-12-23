using DoubleDouble;
using static IntervalArithmetic.Algebra.EntryArithmetic;

namespace IntervalArithmetic.Algebra {
    public sealed partial class Matrix {
        /// <summary>Encloses a QR factorization with square Q and upper-trapezoidal R.</summary>
        public static (Matrix Q, Matrix R) QR(Matrix matrix) {
            if (!matrix.IsFinite) {
                return (Invalid, Invalid);
            }

            Matrix q = Identity(matrix.Rows), r = matrix.Copy();
            for (int column = 0; column < int.Min(r.Rows, r.Columns); column++) {
                for (int row = r.Rows - 1; row > column; row--) {
                    Interval a = r.elements[column, column], b = r.elements[row, column];
                    if (Interval.IsZero(b)) {
                        continue;
                    }

                    Interval radius = Interval.Hypot(a, b);
                    if (!Interval.IsFinite(radius)) {
                        return (Invalid, Invalid);
                    }
                    Interval c = RotationComponent(a, radius), s = RotationComponent(b, radius);
                    r.elements[column, column] = radius;
                    r.elements[row, column] = Interval.Zero;
                    for (int j = column + 1; j < r.Columns; j++) {
                        (r.elements[column, j], r.elements[row, j]) = Rotate(r.elements[column, j], r.elements[row, j], c, s);
                    }
                    for (int i = 0; i < q.Rows; i++) {
                        RotateBasis(q, i, column, row, c, s);
                    }
                }
            }
            return r.IsFinite ? (q, r) : (Invalid, Invalid);
        }

        private static Interval RotationComponent(Interval entry, Interval radius) {
            if (radius.Lower == 0d) {
                return Interval.FromBounds(-1d, 1d);
            }
            Interval component = DivideEntries(entry, radius);
            return Interval.FromBounds(ddouble.Max(-1d, component.Lower), ddouble.Min(1d, component.Upper));
        }

        private static (Interval First, Interval Second) Rotate(Interval a, Interval b, Interval cosine, Interval sine) =>
            (AddProduct(MultiplyEntries(cosine, a), sine, b), SubtractProduct(MultiplyEntries(cosine, b), sine, a));

        private static void RotateBasis(Matrix basis, int row, int first, int second, Interval cosine, Interval sine) {
            (Interval a, Interval b) = Rotate(basis.elements[row, first], basis.elements[row, second], cosine, sine);
            basis.elements[row, first] = UnitComponent(a);
            basis.elements[row, second] = UnitComponent(b);
        }

        private static Interval UnitComponent(Interval value) =>
            Interval.FromBounds(ddouble.Max(-1d, value.Lower), ddouble.Min(1d, value.Upper));
    }
}
