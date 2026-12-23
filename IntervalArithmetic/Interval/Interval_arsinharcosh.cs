using DoubleDouble;
using System.Diagnostics;

namespace IntervalArithmetic {
    public partial class Interval {
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        private static readonly double inverse_hyperbolic_log_threshold = double.ScaleB(1d, 64);

        /// <summary>Encloses the inverse hyperbolic sine of the interval.</summary>
        public static Interval Asinh(Interval value) => value.IsValid
            ? new(AsinhEndpoint(value.Lower, upward: false), AsinhEndpoint(value.Upper, upward: true))
            : Invalid;

        /// <summary>Encloses the inverse hyperbolic cosine of an interval at or above one.</summary>
        public static Interval Acosh(Interval value) {
            if (!value.IsValid || value.Lower < 1d) {
                return Invalid;
            }

            return new(AcoshEndpoint(value.Lower, upward: false), AcoshEndpoint(value.Upper, upward: true));
        }

        /// <summary>Encloses the inverse hyperbolic tangent of an interval strictly within (-1, 1).</summary>
        public static Interval Atanh(Interval value) {
            if (!value.IsValid || value.Lower <= -1d || value.Upper >= 1d) {
                return Invalid;
            }

            return new(AtanhEndpoint(value.Lower, upward: false), AtanhEndpoint(value.Upper, upward: true));
        }

        private static ddouble AsinhEndpoint(ddouble value, bool upward) {
            if (ddouble.IsZero(value) || ddouble.IsInfinity(value)) {
                return value;
            }

            ddouble magnitude = ddouble.Abs(value);
            ddouble result;
            if (magnitude < inverse_hyperbolic_log_threshold) {
                ddouble square = magnitude * magnitude;
                // Rationalize sqrt(1 + x²) - 1 to preserve small inputs.
                result = ddouble.Log1p(magnitude + square / (ddouble.Sqrt(1d + square) + 1d));
            }
            else {
                result = ddouble.Log(magnitude) + ddouble.Ln2;
            }

            return EndpointRounding.Widen(value < 0d ? -result : result, upward);
        }

        private static ddouble AcoshEndpoint(ddouble value, bool upward) {
            if (value == 1d) {
                return 0d;
            }
            if (ddouble.IsPositiveInfinity(value)) {
                return value;
            }

            // Factoring x² - 1 preserves the distance from one; the large-value form avoids squaring x.
            ddouble delta = value - 1d;
            ddouble result = value < inverse_hyperbolic_log_threshold ? ddouble.Log1p(delta + ddouble.Sqrt(delta * (value + 1d)))
                : ddouble.Log(value) + ddouble.Ln2;
            return EndpointRounding.Widen(result, upward);
        }

        private static ddouble AtanhEndpoint(ddouble value, bool upward) =>
            ddouble.IsZero(value) ? value : EndpointRounding.Widen(ddouble.Atanh(value), upward);
    }
}
