using DoubleDouble;
using System.Numerics;

namespace IntervalArithmetic {
    public partial class Interval : ILogarithmicFunctions<Interval> {
        /// <summary>Encloses the natural logarithm of a strictly positive interval.</summary>
        public static Interval Log(Interval value) => LogInterval(value, ddouble.Log, ddouble.Log1p);

        /// <summary>Encloses the base-two logarithm of a strictly positive interval.</summary>
        public static Interval Log2(Interval value) => LogInterval(value, ddouble.Log2, ddouble.Log2P1);

        /// <summary>Encloses the base-ten logarithm of a strictly positive interval.</summary>
        public static Interval Log10(Interval value) => LogInterval(value, ddouble.Log10, ddouble.Log10P1);

        /// <summary>Encloses the logarithm for positive values and positive bases that exclude one.</summary>
        public static Interval Log(Interval value, Interval newBase) {
            if (!value.IsValid || !newBase.IsValid || value.Lower <= 0d || newBase.Lower <= 0d ||
                (newBase.Lower <= 1d && newBase.Upper >= 1d)) {
                return Invalid;
            }

            Interval numerator = Log(value), denominator = Log(newBase);
            if (IsZero(numerator)) {
                return Zero;
            }

            // The base excludes one, but its logarithm can round outward to zero near underflow.
            if (denominator.Lower <= 0d && denominator.Upper >= 0d) {
                return new(ddouble.NegativeInfinity, ddouble.PositiveInfinity);
            }

            return numerator / denominator;
        }

        /// <summary>Encloses log(1 + x) for an interval strictly above minus one.</summary>
        public static Interval LogP1(Interval value) => LogOnePlus(value, ddouble.Log1p);

        public static Interval Log1p(Interval value) => LogP1(value);

        /// <summary>Encloses log2(1 + x) for an interval strictly above minus one.</summary>
        public static Interval Log2P1(Interval value) => LogOnePlus(value, ddouble.Log2P1);

        /// <summary>Encloses log10(1 + x) for an interval strictly above minus one.</summary>
        public static Interval Log10P1(Interval value) => LogOnePlus(value, ddouble.Log10P1);

        private static Interval LogOnePlus(Interval value, Func<ddouble, ddouble> log1p) {
            if (!value.IsValid || value.Lower <= -1d) {
                return Invalid;
            }

            return new(Log1pEndpoint(value.Lower, log1p, upward: false), Log1pEndpoint(value.Upper, log1p, upward: true));
        }

        private static ddouble Log1pEndpoint(ddouble value, Func<ddouble, ddouble> log1p, bool upward) =>
            ddouble.IsZero(value) || ddouble.IsPositiveInfinity(value) ? value : EndpointRounding.Widen(log1p(value), upward);

        private static Interval LogInterval(Interval value, Func<ddouble, ddouble> log, Func<ddouble, ddouble> log1p) {
            if (!value.IsValid || value.Lower <= 0d) {
                return Invalid;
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
