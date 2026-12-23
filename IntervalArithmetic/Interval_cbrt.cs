using DoubleDouble;

namespace IntervalArithmetic {
    public partial class Interval {
        /// <summary>Encloses the cube roots of the input interval.</summary>
        public static Interval Cbrt(Interval value) =>
            value.IsValid ? new(CbrtEndpoint(value.Lower, upward: false), CbrtEndpoint(value.Upper, upward: true)) : Invalid;

        private static ddouble CbrtEndpoint(ddouble value, bool upward) =>
            ddouble.IsZero(value) || ddouble.IsInfinity(value) ? value : EndpointRounding.Widen(ddouble.Cbrt(value), upward);
    }
}
