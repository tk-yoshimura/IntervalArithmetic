using DoubleDouble;
using System.Diagnostics;

namespace IntervalArithmetic.Algebra {
    public sealed partial class Matrix {
        /// <summary>Encloses the Frobenius norm.</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public Interval Norm {
            get {
                if (!IsValid) {
                    return Interval.Invalid;
                }
                if (elements.Length == 1) {
                    return Interval.Abs(elements[0, 0]);
                }

                int exponent = FiniteExponent();
                return Interval.ScaleB(Interval.Sqrt(SumEntries(-exponent, square: true)), exponent);
            }
        }

        /// <summary>Encloses the squared Frobenius norm.</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public Interval SquareNorm => IsValid ? SumEntries(0, square: true) : Interval.Invalid;

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public Interval Sum => IsValid ? SumEntries(0, square: false) : Interval.Invalid;

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public Interval Mean {
            get {
                if (!IsValid) {
                    return Interval.Invalid;
                }
                int exponent = FiniteExponent();
                Interval average = SumEntries(-exponent, square: false) / Interval.FromExact(elements.Length);
                return Interval.ScaleB(average, exponent);
            }
        }

        /// <summary>Scales every entry by the given power of two.</summary>
        public static Matrix ScaleB(Matrix matrix, int exponent) => Func(value => Interval.ScaleB(value, exponent), matrix);

        private int FiniteExponent() {
            ddouble maximum = 0d;
            foreach (Interval value in elements) {
                ddouble lower = value.Lower, upper = value.Upper;
                if (ddouble.IsFinite(lower)) {
                    maximum = ddouble.Max(maximum, ddouble.Abs(lower));
                }
                if (ddouble.IsFinite(upper)) {
                    maximum = ddouble.Max(maximum, ddouble.Abs(upper));
                }
            }
            return maximum == 0d ? 0 : ddouble.ILogB(maximum);
        }

        private Interval SumEntries(int exponent, bool square) {
            Interval result = Interval.Zero;
            foreach (Interval value in elements) {
                if (!Interval.IsZero(value)) {
                    Interval scaled = exponent == 0 ? value : Interval.ScaleB(value, exponent);
                    result += square ? Interval.Square(scaled) : scaled;
                }
            }
            return result;
        }
    }
}
