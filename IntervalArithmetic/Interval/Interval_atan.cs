using DoubleDouble;

namespace IntervalArithmetic {
    public partial class Interval {
        /// <summary>Encloses the arctangent of the interval in radians.</summary>
        public static Interval Atan(Interval value) => value.IsValid
            ? new(AtanEndpoint(value.Lower, upward: false), AtanEndpoint(value.Upper, upward: true))
            : Invalid;

        public static Interval AtanPi(Interval value) => AngleInPi(Atan(value), -0.5d, 0.5d);

        public static Interval Atan2Pi(Interval y, Interval x) => AngleInPi(Atan2(y, x), -1d, 1d);

        /// <summary>Encloses the polar angle in radians for coordinates in the given intervals.</summary>
        /// <remarks>A rectangle containing the origin is invalid. A rectangle meeting the negative real axis can span the branch cut.</remarks>
        public static Interval Atan2(Interval y, Interval x) {
            if (!x.IsValid || !y.IsValid) {
                return Invalid;
            }
            bool y_contains_zero = y.Lower <= 0d && y.Upper >= 0d;
            if (x.Lower <= 0d && x.Upper >= 0d && y_contains_zero) {
                return Invalid;
            }
            if (IsPoint(x) && IsPoint(y)) {
                ddouble angle = Atan2Corner(y.Lower, x.Lower);
                return ddouble.IsZero(y.Lower) && ddouble.IsZero(angle) ? new(angle, angle)
                    : new(EndpointRounding.Widen(angle, upward: false), EndpointRounding.Widen(angle, upward: true));
            }
            if (x.Lower < 0d && y_contains_zero) {
                return new(EndpointRounding.Widen(-ddouble.Pi, upward: false), EndpointRounding.Widen(ddouble.Pi, upward: true));
            }

            var ll = Atan2CornerBounds(y.Lower, x.Lower);
            var lu = Atan2CornerBounds(y.Lower, x.Upper);
            var ul = Atan2CornerBounds(y.Upper, x.Lower);
            var uu = Atan2CornerBounds(y.Upper, x.Upper);
            ddouble lower = ddouble.Min(ll.Lower, lu.Lower, ul.Lower, uu.Lower);
            ddouble upper = ddouble.Max(ll.Upper, lu.Upper, ul.Upper, uu.Upper);
            return new(EndpointRounding.Widen(lower, upward: false), EndpointRounding.Widen(upper, upward: true));
        }

        private static ddouble AtanEndpoint(ddouble value, bool upward) =>
            ddouble.IsZero(value) ? value : EndpointRounding.Widen(ddouble.Atan(value), upward);

        private static (ddouble Lower, ddouble Upper) Atan2CornerBounds(ddouble y, ddouble x) {
            if (ddouble.IsInfinity(y) && ddouble.IsInfinity(x)) {
                // Either coordinate can dominate at an unbounded corner.
                ddouble vertical = Atan2Corner(y, 1d);
                ddouble horizontal = Atan2Corner(ddouble.Sign(y), x);
                return (ddouble.Min(vertical, horizontal), ddouble.Max(vertical, horizontal));
            }

            ddouble angle = Atan2Corner(y, x);
            return (angle, angle);
        }

        private static ddouble Atan2Corner(ddouble y, ddouble x) {
            if (ddouble.IsInfinity(y)) {
                return ddouble.ScaleB(ddouble.Sign(y) * ddouble.Pi, -1);
            }
            if (ddouble.IsInfinity(x)) {
                ddouble angle = x < 0d ? ddouble.Pi : ddouble.Zero;
                return ddouble.IsNegative(y) ? -angle : angle;
            }
            if (ddouble.IsZero(x) || ddouble.IsZero(y)) {
                return ddouble.Atan2(y, x);
            }

            // Scaling both coordinates together keeps the quotient calculation away from overflow.
            int exponent = int.Max(ddouble.ILogB(y), ddouble.ILogB(x));
            return ddouble.Atan2(ddouble.ScaleB(y, -exponent), ddouble.ScaleB(x, -exponent));
        }
    }
}
