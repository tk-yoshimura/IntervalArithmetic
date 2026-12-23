using DoubleDouble;

namespace IntervalArithmetic {
    public partial class Interval {
        /// <summary>Encloses the natural logarithm of a strictly positive interval.</summary>
        public static Interval Log(Interval value) => LogInterval(value, ddouble.Log, ddouble.Log1p);

        /// <summary>Encloses the base-two logarithm of a strictly positive interval.</summary>
        public static Interval Log2(Interval value) => LogInterval(value, ddouble.Log2, ddouble.Log2P1);

        /// <summary>Encloses the base-ten logarithm of a strictly positive interval.</summary>
        public static Interval Log10(Interval value) => LogInterval(value, ddouble.Log10, ddouble.Log10P1);

        private static Interval LogInterval(Interval value, Func<ddouble, ddouble> log, Func<ddouble, ddouble> log1p) {
            if (!value.IsValid) {
                return Invalid;
            }
            if (value.Lower <= 0d) {
                throw new ArgumentOutOfRangeException(nameof(value), "Logarithm requires a strictly positive interval.");
            }

            return new(LogEndpoint(value.Lower, log, log1p, upward: false),
                       LogEndpoint(value.Upper, log, log1p, upward: true));
        }

        private static ddouble LogEndpoint(ddouble value, Func<ddouble, ddouble> log, Func<ddouble, ddouble> log1p, bool upward) {
            if (value == 1d) {
                return 0d;
            }
            if (ddouble.IsPositiveInfinity(value)) {
                return value;
            }

            ddouble result = value >= 0.9375d && value <= 1.0625d ? log1p(value - 1d) : log(value);
            return EndpointRounding.Widen(result, upward);
        }
    }
}
