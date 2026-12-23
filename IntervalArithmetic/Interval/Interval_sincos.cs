using DoubleDouble;
using System.Diagnostics;
using System.Numerics;

namespace IntervalArithmetic {
    public partial class Interval : ITrigonometricFunctions<Interval> {
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        private static readonly ddouble radians_per_degree = ddouble.Pi / 180d;
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        private static readonly ddouble degrees_per_radian = 180d * ddouble.RcpPi;

        /// <summary>Encloses the sine of an interval in radians.</summary>
        public static Interval Sin(Interval value) => SinCosPart(value, pi_units: false, cosine: false);

        /// <summary>Encloses the cosine of an interval in radians.</summary>
        public static Interval Cos(Interval value) => SinCosPart(value, pi_units: false, cosine: true);

        public static Interval SinPi(Interval value) => SinCosPart(value, pi_units: true, cosine: false);

        public static Interval CosPi(Interval value) => SinCosPart(value, pi_units: true, cosine: true);

        public static (Interval Sin, Interval Cos) SinCos(Interval value) => SinCosPair(value, pi_units: false);

        public static (Interval SinPi, Interval CosPi) SinCosPi(Interval value) => SinCosPair(value, pi_units: true);

        /// <summary>Encloses the tangent of an interval in radians.</summary>
        /// <returns>Invalid when the phase bounds contain a pole.</returns>
        public static Interval Tan(Interval value) => TanInterval(value, pi_units: false);

        /// <summary>Encloses tan(pi times x), with poles at half-integers.</summary>
        public static Interval TanPi(Interval value) => TanInterval(value, pi_units: true);

        public static Interval DegreesToRadians(Interval value) => ScaleAngle(value, radians_per_degree);

        public static Interval RadiansToDegrees(Interval value) => ScaleAngle(value, degrees_per_radian);

        private static Interval TanInterval(Interval value, bool pi_units) {
            if (!value.IsValid) {
                return Invalid;
            }
            if (IsZero(value)) {
                return value;
            }

            (ddouble lower, ddouble upper) = ReducePhases(value, pi_units, period: 1d);
            if (ContainsPhase(lower, upper, 0.5d, period_exponent: 0)) {
                return Invalid;
            }
            if (lower == upper && ddouble.IsInteger(lower)) {
                return Zero;
            }

            // Tangent is increasing between consecutive poles.
            ddouble a = ddouble.TanPi(lower), b = ddouble.TanPi(upper);
            if (!(a <= b)) {
                return Invalid;
            }

            return new(ddouble.IsFinite(a) ? EndpointRounding.Widen(a, upward: false) : EndpointRounding.LimitOverflow(a, upward: false),
                       ddouble.IsFinite(b) ? EndpointRounding.Widen(b, upward: true) : EndpointRounding.LimitOverflow(b, upward: true));
        }

        private static Interval SinCosPart(Interval value, bool pi_units, bool cosine) {
            if (!value.IsValid) {
                return Invalid;
            }

            (ddouble lower, ddouble upper) = ReducePhases(value, pi_units, period: 2d);
            return cosine ? EncloseSinCos(lower, upper, ddouble.CosPi, 1d, 0d)
                : EncloseSinCos(lower, upper, ddouble.SinPi, -0.5d, 0.5d);
        }

        private static (Interval Sin, Interval Cos) SinCosPair(Interval value, bool pi_units) {
            if (!value.IsValid) {
                return (Invalid, Invalid);
            }

            (ddouble lower, ddouble upper) = ReducePhases(value, pi_units, period: 2d);
            return (EncloseSinCos(lower, upper, ddouble.SinPi, -0.5d, 0.5d), EncloseSinCos(lower, upper, ddouble.CosPi, 1d, 0d));
        }

        private static Interval EncloseSinCos(ddouble lower, ddouble upper, Func<ddouble, ddouble> function, double minimum_phase, double maximum_phase) {
            if (upper - lower >= 2d) {
                return new(-1d, 1d);
            }
            if (lower == upper && ddouble.IsInteger(ddouble.ScaleB(lower, 1))) {
                ddouble exact = function(lower);
                return new(exact, exact);
            }

            bool has_minimum = ContainsPhase(lower, upper, minimum_phase, period_exponent: 1);
            bool has_maximum = ContainsPhase(lower, upper, maximum_phase, period_exponent: 1);
            if (has_minimum && has_maximum) {
                return new(-1d, 1d);
            }

            ddouble a = function(lower), b = function(upper);
            ddouble result_lower = has_minimum ? -1d : ddouble.Max(-1d, EndpointRounding.Widen(ddouble.Min(a, b), upward: false));
            ddouble result_upper = has_maximum ? 1d : ddouble.Min(1d, EndpointRounding.Widen(ddouble.Max(a, b), upward: true));
            return new(result_lower, result_upper);
        }

        private static (ddouble Lower, ddouble Upper) ReducePhases(Interval value, bool pi_units, double period) {
            if (!IsFinite(value)) {
                return (0d, period);
            }

            (ddouble lower, ddouble upper) = value.Bounds;
            if (!pi_units) {
                lower = EndpointRounding.Multiply(lower, ddouble.RcpPi, upward: false);
                upper = EndpointRounding.Multiply(upper, ddouble.RcpPi, upward: true);
            }

            ddouble width = EndpointRounding.Add(upper, -lower, upward: true);
            if (width >= period) {
                return (0d, period);
            }

            // Reduce both binary64 components to retain the phase of very large arguments in units of pi.
            double high = (double)lower, low = (double)(lower - high);
            ddouble phase = (ddouble)(high % period) + (low % period);
            return (phase, EndpointRounding.Add(phase, width, upward: true));
        }

        private static Interval ScaleAngle(Interval value, ddouble factor) => value.IsValid
            ? new(EndpointRounding.Multiply(value.Lower, factor, upward: false), EndpointRounding.Multiply(value.Upper, factor, upward: true))
            : Invalid;

        private static Interval AngleInPi(Interval value, double lower_limit, double upper_limit) {
            Interval scaled = ScaleAngle(value, ddouble.RcpPi);
            return scaled.IsValid ? new(ddouble.Clamp(scaled.Lower, lower_limit, upper_limit), ddouble.Clamp(scaled.Upper, lower_limit, upper_limit))
                : Invalid;
        }

        private static bool ContainsPhase(ddouble lower, ddouble upper, double phase, int period_exponent) {
            // In units of pi, extrema repeat every two units and tangent poles every one.
            ddouble first = ddouble.ScaleB(EndpointRounding.Add(lower, -phase, upward: false), -period_exponent);
            ddouble last = ddouble.ScaleB(EndpointRounding.Add(upper, -phase, upward: true), -period_exponent);
            return ddouble.Ceiling(first) <= ddouble.Floor(last);
        }
    }
}
