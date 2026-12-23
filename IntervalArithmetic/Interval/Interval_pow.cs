using DoubleDouble;
using System.Numerics;

namespace IntervalArithmetic {
    public partial class Interval : IPowerFunctions<Interval> {
        /// <summary>Encloses the squares of the input interval.</summary>
        public static Interval Square(Interval value) => Pow(value, 2);

        /// <summary>Encloses the cubes of the input interval.</summary>
        public static Interval Cube(Interval value) => Pow(value, 3);

        /// <summary>Encloses the real powers of the bases and exponents in the input intervals.</summary>
        /// <returns>Invalid for negative bases with noninteger exponents, or zero with a negative exponent.</returns>
        public static Interval Pow(Interval value, Interval exponent) {
            if (!value.IsValid || !exponent.IsValid || (value.Lower <= 0d && value.Upper >= 0d && exponent.Lower < 0d)) {
                return Invalid;
            }

            bool integer_exponent = IsInteger(exponent);
            if (integer_exponent && exponent.Lower >= long.MinValue && exponent.Lower <= long.MaxValue) {
                return Pow(value, (long)exponent.Lower);
            }
            if (value.Lower >= 0d) {
                return PowNonnegative(value, exponent);
            }
            if (!integer_exponent) {
                return Invalid;
            }
            if (IsEvenInteger(exponent)) {
                return PowNonnegative(Abs(value), exponent);
            }
            if (value.Upper <= 0d) {
                return -PowNonnegative(Abs(value), exponent);
            }

            // An odd positive integer power preserves sign on both sides of zero.
            Interval negative = PowNonnegative(new(0d, -value.Lower), exponent);
            Interval positive = PowNonnegative(new(0d, value.Upper), exponent);
            return new(-negative.Upper, positive.Upper);
        }

        private static Interval PowNonnegative(Interval value, Interval exponent) {
            if (ddouble.IsZero(value.Upper)) {
                return ddouble.IsZero(exponent.Lower) ? new(0d, 1d) : Zero;
            }

            Interval logarithm = ddouble.IsZero(value.Lower)
                ? new(ddouble.NegativeInfinity, LogEndpoint(value.Upper, ddouble.Log, ddouble.Log1p, upward: true))
                : Log(value);
            return Exp(logarithm * exponent);
        }

        /// <summary>Encloses the input interval raised to an integer power.</summary>
        /// <returns>Invalid if the input is invalid or contains zero with a negative exponent.</returns>
        public static Interval Pow(Interval value, long exponent) {
            if (!value.IsValid) {
                return Invalid;
            }
            if (exponent == 0) {
                return One;
            }
            if (exponent == 1) {
                return value;
            }

            bool reciprocal = exponent < 0;
            (ddouble lower, ddouble upper) = value.Bounds;
            if (reciprocal && lower <= 0d && upper >= 0d) {
                return Invalid;
            }
            if ((exponent & 1L) == 0) {
                (lower, upper) = AbsBounds(lower, upper);
            }
            if (reciprocal) {
                (lower, upper) = (upper, lower);
            }

            ulong power = reciprocal ? (ulong)(-(exponent + 1)) + 1ul : (ulong)exponent;
            return new(PowEndpoint(lower, power, reciprocal, upward: false),
                       PowEndpoint(upper, power, reciprocal, upward: true));
        }

        private static ddouble PowEndpoint(ddouble value, ulong exponent, bool reciprocal, bool upward) {
            if (value < 0d) {
                return -PowEndpoint(-value, exponent, reciprocal, !upward);
            }
            if (value == 1d) {
                return value;
            }
            if (reciprocal) {
                // Invert before squaring to keep negative powers near underflow representable.
                value = EndpointRounding.Divide(1d, value, upward);
            }
            if (ddouble.IsZero(value) || ddouble.IsInfinity(value)) {
                return value;
            }

            ddouble result = 1d;
            while (exponent > 1ul) {
                if ((exponent & 1ul) != 0) {
                    result = result == 1d ? value : EndpointRounding.Multiply(result, value, upward);
                }

                value = EndpointRounding.Multiply(value, value, upward);
                exponent >>= 1;
            }

            return result == 1d ? value : EndpointRounding.Multiply(result, value, upward);
        }
    }
}
