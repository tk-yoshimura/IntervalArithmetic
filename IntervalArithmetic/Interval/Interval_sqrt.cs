using DoubleDouble;

namespace IntervalArithmetic {
    public partial class Interval {
        /// <summary>Encloses the square roots of a nonnegative interval.</summary>
        /// <returns>Invalid if the interval is invalid or contains negative values.</returns>
        public static Interval Sqrt(Interval value) {
            if (!value.IsValid || value.Lower < 0d) {
                return Invalid;
            }

            ddouble lower = ddouble.IsZero(value.Lower) ? value.Lower : EndpointRounding.Widen(ddouble.Sqrt(value.Lower), upward: false);
            ddouble upper = ddouble.IsZero(value.Upper) || ddouble.IsPositiveInfinity(value.Upper)
                ? value.Upper
                : EndpointRounding.Widen(ddouble.Sqrt(value.Upper), upward: true);
            return new(lower, upper);
        }
    }
}
