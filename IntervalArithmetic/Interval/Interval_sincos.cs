using DoubleDouble;

namespace IntervalArithmetic {
    public partial class Interval {
        /// <summary>Encloses the sine of an interval in radians.</summary>
        public static Interval Sin(Interval value) => SinCos(value, ddouble.SinPi, -0.5d, 0.5d, 0d);

        /// <summary>Encloses the cosine of an interval in radians.</summary>
        public static Interval Cos(Interval value) => SinCos(value, ddouble.CosPi, 1d, 0d, 1d);

        /// <summary>Encloses the tangent of an interval in radians.</summary>
        /// <remarks>Returns the whole real line when the phase bounds contain a pole.</remarks>
        public static Interval Tan(Interval value) {
            if (!value.IsValid) {
                return Invalid;
            }
            if (ddouble.IsZero(value.Lower) && ddouble.IsZero(value.Upper)) {
                return value;
            }

            (ddouble lower, ddouble upper) = TrigonometricPhases(value);
            if (upper - lower >= 1d || ContainsPhase(lower, upper, 0.5d, period_exponent: 0)) {
                return new(ddouble.NegativeInfinity, ddouble.PositiveInfinity);
            }

            // Tangent is increasing between consecutive poles.
            ddouble a = ddouble.TanPi(lower), b = ddouble.TanPi(upper);
            if (!ddouble.IsFinite(a) || !ddouble.IsFinite(b) || a > b) {
                return new(ddouble.NegativeInfinity, ddouble.PositiveInfinity);
            }

            return new(EndpointRounding.Widen(a, upward: false), EndpointRounding.Widen(b, upward: true));
        }

        private static Interval SinCos(Interval value, Func<ddouble, ddouble> function, double minimum_phase, double maximum_phase, double at_zero) {
            if (!value.IsValid) {
                return Invalid;
            }
            if (ddouble.IsZero(value.Lower) && ddouble.IsZero(value.Upper)) {
                return new(at_zero, at_zero);
            }

            (ddouble lower, ddouble upper) = TrigonometricPhases(value);
            if (upper - lower >= 2d) {
                return new(-1d, 1d);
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

        private static (ddouble Lower, ddouble Upper) TrigonometricPhases(Interval value) =>
            (EndpointRounding.Multiply(value.Lower, ddouble.RcpPi, upward: false),
             EndpointRounding.Multiply(value.Upper, ddouble.RcpPi, upward: true));

        private static bool ContainsPhase(ddouble lower, ddouble upper, double phase, int period_exponent) {
            // In units of pi, extrema repeat every two units and tangent poles every one.
            ddouble first = ddouble.ScaleB(EndpointRounding.Add(lower, -phase, upward: false), -period_exponent);
            ddouble last = ddouble.ScaleB(EndpointRounding.Add(upper, -phase, upward: true), -period_exponent);
            return ddouble.Ceiling(first) <= ddouble.Floor(last);
        }
    }
}
