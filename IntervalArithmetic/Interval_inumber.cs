using DoubleDouble;
using System.Numerics;

namespace IntervalArithmetic {
    public partial class Interval : INumber<Interval>, ISignedNumber<Interval>, IFloatingPointConstants<Interval>, IMinMaxValue<Interval> {
        public static bool IsCanonical(Interval value) => value.IsValid || value.Equals(Invalid);

        public static bool IsComplexNumber(Interval value) => false;

        public static bool IsImaginaryNumber(Interval value) => false;

        public static bool IsRealNumber(Interval value) => value.IsValid;

        public static bool IsNaN(Interval value) => !value.IsValid;

        public static bool IsFinite(Interval value) =>
            value.IsValid && ddouble.IsFinite(value.Lower) && ddouble.IsFinite(value.Upper);

        /// <summary>Returns whether the interval is valid and unbounded in either direction.</summary>
        public static bool IsInfinity(Interval value) =>
            value.IsValid && (ddouble.IsNegativeInfinity(value.Lower) || ddouble.IsPositiveInfinity(value.Upper));

        /// <summary>Returns whether the interval is valid and unbounded below.</summary>
        public static bool IsNegativeInfinity(Interval value) => value.IsValid && ddouble.IsNegativeInfinity(value.Lower);

        /// <summary>Returns whether the interval is valid and unbounded above.</summary>
        public static bool IsPositiveInfinity(Interval value) => value.IsValid && ddouble.IsPositiveInfinity(value.Upper);

        public static bool IsZero(Interval value) => ddouble.IsZero(value.Lower) && ddouble.IsZero(value.Upper);

        public static bool IsPositive(Interval value) => value.IsValid && ddouble.IsPositive(value.Lower);

        public static bool IsNegative(Interval value) => value.IsValid && ddouble.IsNegative(value.Upper);

        public static bool IsInteger(Interval value) => IsPoint(value) && ddouble.IsInteger(value.Lower);

        public static bool IsEvenInteger(Interval value) => IsPoint(value) && ddouble.IsEvenInteger(value.Lower);

        public static bool IsOddInteger(Interval value) => IsPoint(value) && ddouble.IsOddInteger(value.Lower);

        public static bool IsNormal(Interval value) =>
            value.IsValid && (value.Lower > 0d || value.Upper < 0d) && ddouble.IsNormal(value.Lower) && ddouble.IsNormal(value.Upper);

        public static bool IsSubnormal(Interval value) =>
            value.IsValid && (value.Lower > 0d || value.Upper < 0d) && ddouble.IsSubnormal(value.Lower) && ddouble.IsSubnormal(value.Upper);

        /// <summary>Returns the common sign of a strictly positive or negative interval, or zero if it contains zero.</summary>
        public static int Sign(Interval value) {
            if (!value.IsValid) {
                throw new ArithmeticException("An invalid interval has no sign.");
            }
            if (value.Lower > 0d) {
                return 1;
            }
            if (value.Upper < 0d) {
                return -1;
            }

            return 0;
        }

        public static Interval CopySign(Interval value, Interval sign) {
            if (!value.IsValid || !sign.IsValid) {
                return Invalid;
            }

            (ddouble lower, ddouble upper) = AbsBounds(value.Lower, value.Upper);
            if (IsNegative(sign)) {
                return new(-upper, -lower);
            }
            if (IsPositive(sign)) {
                return new(lower, upper);
            }

            return new(-upper, upper);
        }

        private static bool IsPoint(Interval value) => value.Lower == value.Upper && ddouble.IsFinite(value.Lower);
    }
}
