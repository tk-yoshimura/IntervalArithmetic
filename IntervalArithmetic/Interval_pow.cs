using DoubleDouble;

namespace IntervalArithmetic {
    public partial class Interval {
        /// <summary>Encloses the squares of the input interval.</summary>
        public static Interval Square(Interval value) => Pow(value, 2);

        /// <summary>Encloses the cubes of the input interval.</summary>
        public static Interval Cube(Interval value) => Pow(value, 3);

        /// <summary>Encloses the input interval raised to an integer power.</summary>
        /// <returns>Invalid if the input is invalid or contains zero with a negative exponent.</returns>
        public static Interval Pow(Interval value, long exponent) {
            if (!value.IsValid) {
                return Invalid;
            }
            if (exponent == 0) {
                return new(1d, 1d);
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
