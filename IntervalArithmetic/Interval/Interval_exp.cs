using DoubleDouble;
using System.Diagnostics;
using System.Numerics;

namespace IntervalArithmetic {
    public partial class Interval : IExponentialFunctions<Interval> {
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        private static readonly ddouble ln_ten = ddouble.Ln2 * ddouble.Lb10;

        /// <summary>Encloses the natural exponential of the input interval.</summary>
        public static Interval Exp(Interval value) =>
            value.IsValid ? new(ExpEndpoint(value.Lower, upward: false), ExpEndpoint(value.Upper, upward: true)) : Invalid;

        /// <summary>Encloses two raised to the input interval.</summary>
        public static Interval Exp2(Interval value) => ExpWithLogBase(value, ddouble.Ln2);

        /// <summary>Encloses ten raised to the input interval.</summary>
        public static Interval Exp10(Interval value) => ExpWithLogBase(value, ln_ten);

        /// <summary>Encloses exp(x) minus one, preserving small values near zero.</summary>
        public static Interval ExpM1(Interval value) => value.IsValid
            ? new(Expm1Endpoint(value.Lower, upward: false), Expm1Endpoint(value.Upper, upward: true))
            : Invalid;

        public static Interval Expm1(Interval value) => ExpM1(value);

        /// <summary>Encloses 2^x minus one, preserving small values near zero.</summary>
        public static Interval Exp2M1(Interval value) => ExpWithLogBase(value, ddouble.Ln2, subtract_one: true);

        /// <summary>Encloses 10^x minus one, preserving small values near zero.</summary>
        public static Interval Exp10M1(Interval value) => ExpWithLogBase(value, ln_ten, subtract_one: true);

        private static Interval ExpWithLogBase(Interval value, ddouble log_base, bool subtract_one = false) {
            if (!value.IsValid) {
                return Invalid;
            }

            ddouble lower = EndpointRounding.Multiply(value.Lower, log_base, upward: false);
            ddouble upper = EndpointRounding.Multiply(value.Upper, log_base, upward: true);
            return subtract_one ? new(Expm1Endpoint(lower, upward: false), Expm1Endpoint(upper, upward: true))
                : new(ExpEndpoint(lower, upward: false), ExpEndpoint(upper, upward: true));
        }

        private static ddouble Expm1Endpoint(ddouble value, bool upward) {
            if (ddouble.IsZero(value)) {
                return value;
            }
            if (ddouble.IsNegativeInfinity(value)) {
                return -1d;
            }
            if (value >= 709d) {
                return EndpointRounding.Add(ExpEndpoint(value, upward), -1d, upward);
            }

            return ddouble.Max(-1d, EndpointRounding.Widen(ddouble.Expm1(value), upward));
        }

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
