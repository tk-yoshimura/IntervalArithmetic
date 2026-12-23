using DoubleDouble;

namespace IntervalArithmetic {
    public partial class Interval {
        /// <summary>Encloses the arcsine in radians of an interval within [-1, 1].</summary>
        public static Interval Asin(Interval value) => IsInUnitDomain(value)
            ? new(AsinEndpoint(value.Lower, upward: false), AsinEndpoint(value.Upper, upward: true))
            : Invalid;

        /// <summary>Encloses the arccosine in radians of an interval within [-1, 1].</summary>
        public static Interval Acos(Interval value) => IsInUnitDomain(value)
            ? new(AcosEndpoint(value.Upper, upward: false), AcosEndpoint(value.Lower, upward: true))
            : Invalid;

        public static Interval AsinPi(Interval value) => AngleInPi(Asin(value), -0.5d, 0.5d);

        public static Interval AcosPi(Interval value) => AngleInPi(Acos(value), 0d, 1d);

        private static bool IsInUnitDomain(Interval value) => value.IsValid && value.Lower >= -1d && value.Upper <= 1d;

        private static ddouble AsinEndpoint(ddouble value, bool upward) {
            if (ddouble.IsZero(value)) {
                return value;
            }

            ddouble magnitude = ddouble.Abs(value);
            if (magnitude < 0.5d) {
                return EndpointRounding.Widen(ddouble.Asin(value), upward);
            }

            ddouble result = ddouble.ScaleB(ddouble.Pi, -1) - AcosNearOne(magnitude);
            return EndpointRounding.Widen(value < 0d ? -result : result, upward);
        }

        private static ddouble AcosEndpoint(ddouble value, bool upward) {
            if (value == 1d) {
                return 0d;
            }

            ddouble result = value >= 0.5d ? AcosNearOne(value)
                : value <= -0.5d ? ddouble.Pi - AcosNearOne(-value)
                : ddouble.Acos(value);
            return EndpointRounding.Widen(result, upward);
        }

        private static ddouble AcosNearOne(ddouble value) {
            // Take the square root before halving so a subnormal distance from one survives.
            ddouble sine = ddouble.Sqrt(1d - value) * ddouble.ScaleB(ddouble.Sqrt2, -1);
            return ddouble.ScaleB(ddouble.Asin(sine), 1);
        }
    }
}
