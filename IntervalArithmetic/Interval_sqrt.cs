using DoubleDouble;

namespace IntervalArithmetic {
    public partial class Interval {
        /// <summary>Encloses the square roots of a nonnegative interval.</summary>
        /// <exception cref="ArgumentOutOfRangeException">The interval contains negative values.</exception>
        public static Interval Sqrt(Interval value) {
            if (!value.IsValid) {
                return Invalid;
            }
            if (value.Lower < 0d) {
                throw new ArgumentOutOfRangeException(nameof(value), "Square root requires a nonnegative interval.");
            }

            ddouble lower = ddouble.IsZero(value.Lower) ? value.Lower : EndpointRounding.Widen(ddouble.Sqrt(value.Lower), upward: false);
            ddouble upper = ddouble.IsZero(value.Upper) || ddouble.IsPositiveInfinity(value.Upper)
                ? value.Upper
                : EndpointRounding.Widen(ddouble.Sqrt(value.Upper), upward: true);
            return new(lower, upper);
        }
    }
}
