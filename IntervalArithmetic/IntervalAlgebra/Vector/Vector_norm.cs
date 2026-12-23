using System.Diagnostics;

namespace IntervalArithmetic.Algebra {
    public sealed partial class Vector {
        /// <summary>Encloses the squared Euclidean norm.</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public Interval SquareNorm => IsValid ? SumSquares(0) : Interval.Invalid;

        /// <summary>Encloses the Euclidean norm.</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public Interval Norm {
            get {
                if (!IsValid) {
                    return Interval.Invalid;
                }
                if (Dim == 1) {
                    return Interval.Abs(elements[0]);
                }

                double magnitude = 0d;
                foreach (Interval value in elements) {
                    double lower = double.Abs((double)value.Lower), upper = double.Abs((double)value.Upper);
                    if (double.IsFinite(lower)) {
                        magnitude = double.Max(magnitude, lower);
                    }
                    if (double.IsFinite(upper)) {
                        magnitude = double.Max(magnitude, upper);
                    }
                }

                // Scale before squaring so finite norms can survive extreme component magnitudes.
                int exponent = magnitude == 0d ? 0 : double.ILogB(magnitude);
                return Interval.ScaleB(Interval.Sqrt(SumSquares(-exponent)), exponent);
            }
        }

        private Interval SumSquares(int exponent) {
            Interval sum = Interval.Zero;
            foreach (Interval value in elements) {
                if (!Interval.IsZero(value)) {
                    sum += Interval.Square(exponent == 0 ? value : Interval.ScaleB(value, exponent));
                }
            }

            return sum;
        }
    }
}
