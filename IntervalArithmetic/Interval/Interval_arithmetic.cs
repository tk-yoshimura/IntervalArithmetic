using DoubleDouble;

namespace IntervalArithmetic {
    public partial class Interval {
        public static Interval operator +(Interval value) => value.IsValid ? value : Invalid;

        public static Interval operator -(Interval value) => value.IsValid ? new(-value.Upper, -value.Lower) : Invalid;

        public static Interval operator ++(Interval value) => value + One;

        public static Interval operator --(Interval value) => value - One;

        public static Interval operator +(Interval a, Interval b) =>
            a.IsValid && b.IsValid
                ? new(EndpointRounding.Add(a.Lower, b.Lower, upward: false), EndpointRounding.Add(a.Upper, b.Upper, upward: true))
                : Invalid;

        public static Interval operator -(Interval a, Interval b) =>
            a.IsValid && b.IsValid
                ? new(EndpointRounding.Add(a.Lower, -b.Upper, upward: false), EndpointRounding.Add(a.Upper, -b.Lower, upward: true))
                : Invalid;

        public static Interval operator *(Interval a, Interval b) {
            if (!a.IsValid || !b.IsValid) {
                return Invalid;
            }
            if (a.Lower >= 0d) {
                return MultiplyNonnegative(a.Lower, a.Upper, b.Lower, b.Upper);
            }
            if (a.Upper <= 0d) {
                return MultiplyNonnegative(-a.Upper, -a.Lower, -b.Upper, -b.Lower);
            }
            if (b.Lower >= 0d) {
                return MultiplyNonnegative(b.Lower, b.Upper, a.Lower, a.Upper);
            }
            if (b.Upper <= 0d) {
                return MultiplyNonnegative(-b.Upper, -b.Lower, -a.Upper, -a.Lower);
            }

            return new(ddouble.Min(EndpointRounding.Multiply(a.Lower, b.Upper, upward: false),
                                   EndpointRounding.Multiply(a.Upper, b.Lower, upward: false)),
                       ddouble.Max(EndpointRounding.Multiply(a.Lower, b.Lower, upward: true),
                                   EndpointRounding.Multiply(a.Upper, b.Upper, upward: true)));
        }

        private static Interval MultiplyNonnegative(ddouble lower, ddouble upper, ddouble b_lower, ddouble b_upper) {
            ddouble lower_factor = b_lower < 0d ? upper : lower;
            ddouble upper_factor = b_upper > 0d ? upper : lower;
            return new(EndpointRounding.Multiply(lower_factor, b_lower, upward: false),
                       EndpointRounding.Multiply(upper_factor, b_upper, upward: true));
        }

        /// <returns>Invalid if either operand is invalid or the divisor contains zero.</returns>
        public static Interval operator /(Interval a, Interval b) =>
            a.IsValid && b.IsValid ? Divide(a.Lower, a.Upper, b.Lower, b.Upper) : Invalid;

        private static Interval Divide(ddouble a_lower, ddouble a_upper, ddouble b_lower, ddouble b_upper) {
            if (b_lower <= 0d && b_upper >= 0d) {
                return Invalid;
            }
            if (b_upper < 0d) {
                (a_lower, a_upper) = (-a_upper, -a_lower);
                (b_lower, b_upper) = (-b_upper, -b_lower);
            }

            ddouble lower_divisor = a_lower < 0d ? b_lower : b_upper;
            ddouble upper_divisor = a_upper > 0d ? b_lower : b_upper;
            return new(EndpointRounding.Divide(a_lower, lower_divisor, upward: false),
                       EndpointRounding.Divide(a_upper, upper_divisor, upward: true));
        }
    }
}
