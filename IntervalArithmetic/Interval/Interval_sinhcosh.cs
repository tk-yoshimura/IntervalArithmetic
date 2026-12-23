using DoubleDouble;
using System.Diagnostics;
using System.Numerics;

namespace IntervalArithmetic {
    public partial class Interval : IHyperbolicFunctions<Interval> {
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        private static readonly ddouble exp_two_over_two = ddouble.ScaleB(ddouble.E * ddouble.E, -1);

        /// <summary>Encloses the hyperbolic sine of the interval.</summary>
        public static Interval Sinh(Interval value) => value.IsValid
            ? new(SinhEndpoint(value.Lower, upward: false), SinhEndpoint(value.Upper, upward: true))
            : Invalid;

        /// <summary>Encloses the hyperbolic cosine, with a minimum of one at zero.</summary>
        public static Interval Cosh(Interval value) {
            if (!value.IsValid) {
                return Invalid;
            }

            (ddouble lower, ddouble upper) = AbsBounds(value.Lower, value.Upper);
            return new(CoshEndpoint(lower, upward: false), CoshEndpoint(upper, upward: true));
        }

        /// <summary>Encloses the hyperbolic tangent of the interval.</summary>
        public static Interval Tanh(Interval value) => value.IsValid
            ? new(TanhEndpoint(value.Lower, upward: false), TanhEndpoint(value.Upper, upward: true))
            : Invalid;

        private static ddouble SinhEndpoint(ddouble value, bool upward) {
            if (ddouble.IsZero(value) || ddouble.IsInfinity(value)) {
                return value;
            }

            ddouble magnitude = ddouble.Abs(value);
            if (magnitude < 709d) {
                return EndpointRounding.Widen(ddouble.Sinh(value), upward);
            }

            return value < 0d ? -LargeHyperbolicEndpoint(magnitude, !upward) : LargeHyperbolicEndpoint(magnitude, upward);
        }

        private static ddouble CoshEndpoint(ddouble magnitude, bool upward) {
            if (ddouble.IsZero(magnitude)) {
                return 1d;
            }
            if (ddouble.IsPositiveInfinity(magnitude)) {
                return magnitude;
            }

            return magnitude < 709d ? ddouble.Max(1d, EndpointRounding.Widen(ddouble.Cosh(magnitude), upward))
                : LargeHyperbolicEndpoint(magnitude, upward);
        }

        private static ddouble TanhEndpoint(ddouble value, bool upward) {
            if (ddouble.IsZero(value)) {
                return value;
            }
            if (ddouble.IsInfinity(value)) {
                return ddouble.Sign(value);
            }

            ddouble result = EndpointRounding.Widen(ddouble.Tanh(value), upward);
            return ddouble.Clamp(result, -1d, 1d);
        }

        private static ddouble LargeHyperbolicEndpoint(ddouble magnitude, bool upward) {
            if (magnitude >= 711d) {
                return upward ? ddouble.PositiveInfinity : ddouble.MaxValue;
            }

            // Exp(-magnitude) is below the rounding allowance here. Shift the growing exponential before evaluating it.
            return EndpointRounding.Multiply(ExpEndpoint(magnitude - 2d, upward), exp_two_over_two, upward);
        }
    }
}
