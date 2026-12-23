using DoubleDouble;

namespace IntervalArithmetic {
    public partial class Interval {
        /// <summary>Encloses the natural exponential of the input interval.</summary>
        public static Interval Exp(Interval value) =>
            value.IsValid ? new(ExpEndpoint(value.Lower, upward: false), ExpEndpoint(value.Upper, upward: true)) : Invalid;

        private static ddouble ExpEndpoint(ddouble value, bool upward) {
            if (ddouble.IsNegativeInfinity(value)) {
                return 0d;
            }
            if (ddouble.IsPositiveInfinity(value)) {
                return value;
            }
            if (ddouble.IsZero(value)) {
                return 1d;
            }

            ddouble result = ddouble.Exp(value);
            if (ddouble.IsFinite(result)) {
                return EndpointRounding.Widen(result, upward);
            }
            if (value >= 710d) {
                return upward ? ddouble.PositiveInfinity : ddouble.MaxValue;
            }

            // Evaluate just below the overflow boundary with a smaller intermediate.
            ddouble shifted = EndpointRounding.Widen(ddouble.Exp(value - 1d), upward);
            return EndpointRounding.Multiply(shifted, ddouble.E, upward);
        }
    }
}
