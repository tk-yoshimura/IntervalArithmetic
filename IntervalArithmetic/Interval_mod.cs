using DoubleDouble;

namespace IntervalArithmetic {
    public partial class Interval {
        /// <summary>Encloses the remainders from truncating division.</summary>
        /// <returns>Invalid if either operand is invalid or the divisor contains zero.</returns>
        public static Interval operator %(Interval a, Interval b) {
            if (!a.IsValid || !b.IsValid || (b.Lower <= 0d && b.Upper >= 0d)) {
                return Invalid;
            }

            (ddouble min_divisor, ddouble max_divisor) = AbsBounds(b.Lower, b.Upper);
            if (ddouble.Max(-a.Lower, a.Upper) < min_divisor) {
                return a;
            }
            if (IsPoint(a) && IsPoint(b) && a.Lower == (double)a.Lower && b.Lower == (double)b.Lower) {
                ddouble remainder = (double)a.Lower % (double)b.Lower;
                return new(remainder, remainder);
            }
            if (a.Lower >= 0d) {
                return RemainderNonnegative(a.Lower, a.Upper, min_divisor, max_divisor);
            }
            if (a.Upper <= 0d) {
                return -RemainderNonnegative(-a.Upper, -a.Lower, min_divisor, max_divisor);
            }

            return new(-ddouble.Min(-a.Lower, max_divisor), ddouble.Min(a.Upper, max_divisor));
        }

        private static Interval RemainderNonnegative(ddouble lower, ddouble upper, ddouble min_divisor, ddouble max_divisor) {
            ddouble min_quotient = ddouble.Floor(EndpointRounding.Divide(lower, max_divisor, upward: false));
            ddouble max_quotient = ddouble.Floor(EndpointRounding.Divide(upper, min_divisor, upward: true));
            ddouble limit = ddouble.Min(upper, max_divisor);

            // Across a quotient discontinuity, the remainder can approach the divisor's magnitude.
            if (min_quotient != max_quotient || !ddouble.IsFinite(max_quotient)) {
                return new(0d, limit);
            }

            ddouble max_product = EndpointRounding.Multiply(max_quotient, max_divisor, upward: true);
            ddouble min_product = EndpointRounding.Multiply(min_quotient, min_divisor, upward: false);
            return new(ddouble.Max(0d, EndpointRounding.Add(lower, -max_product, upward: false)),
                       ddouble.Min(limit, EndpointRounding.Add(upper, -min_product, upward: true)));
        }
    }
}
