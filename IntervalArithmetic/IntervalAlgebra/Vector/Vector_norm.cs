using DoubleDouble;
using System.Diagnostics;
using static IntervalArithmetic.Algebra.EntryArithmetic;

namespace IntervalArithmetic.Algebra {
    public sealed partial class Vector {
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        private const int no_finite_exponent = int.MinValue + 1;

        /// <summary>Encloses the unit vectors in the directions of the input vector.</summary>
        /// <returns>Invalid if the norm cannot be bounded away from zero.</returns>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public Vector Normal {
            get {
                if (!IsValid) {
                    return Invalid;
                }
                if (Dim == 1) {
                    return elements[0].Lower > 0d ? new(Interval.One)
                        : elements[0].Upper < 0d ? new(Interval.MinusOne) : Invalid;
                }

                int exponent = ScalingExponent;
                Interval length = Interval.Sqrt(SumSquares(-exponent));
                if (!(length.Lower > 0d)) {
                    return Invalid;
                }

                Interval[] result = new Interval[Dim];
                for (int i = 0; i < result.Length; i++) {
                    Interval component = DivideEntries(Interval.ScaleB(elements[i], -exponent), length);
                    result[i] = Interval.FromBounds(ddouble.Max(-1d, component.Lower), ddouble.Min(1d, component.Upper));
                }
                return new(result, copy: false);
            }
        }

        /// <summary>Encloses the Euclidean distance between two vectors.</summary>
        public static Interval Distance(Vector left, Vector right) =>
            ReferenceEquals(left, right) && left.IsValid ? Interval.Zero : (left - right).Norm;

        /// <summary>Encloses the squared Euclidean distance between two vectors.</summary>
        public static Interval SquareDistance(Vector left, Vector right) =>
            ReferenceEquals(left, right) && left.IsValid ? Interval.Zero : (left - right).SquareNorm;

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

                // Scale before squaring so finite norms can survive extreme component magnitudes.
                int exponent = ScalingExponent;
                return Interval.ScaleB(Interval.Sqrt(SumSquares(-exponent)), exponent);
            }
        }

        /// <summary>The largest binary exponent of a finite nonzero bound, or Int32.MinValue + 1 if none exists.</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public int MaxExponent {
            get {
                ddouble magnitude = 0d;
                foreach (Interval value in elements) {
                    ddouble lower = ddouble.Abs(value.Lower), upper = ddouble.Abs(value.Upper);
                    if (ddouble.IsFinite(lower)) {
                        magnitude = ddouble.Max(magnitude, lower);
                    }
                    if (ddouble.IsFinite(upper)) {
                        magnitude = ddouble.Max(magnitude, upper);
                    }
                }
                return magnitude == 0d ? no_finite_exponent : ddouble.ILogB(magnitude);
            }
        }

        /// <summary>Scales every component by the given power of two.</summary>
        public static Vector ScaleB(Vector vector, int exponent) => Func(value => Interval.ScaleB(value, exponent), vector);

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        private int ScalingExponent {
            get {
                int exponent = MaxExponent;
                return exponent == no_finite_exponent ? 0 : exponent;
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
