namespace IntervalArithmetic {
    public partial class Interval {
        /// <summary>Multiplies an interval by two raised to the given exponent.</summary>
        public static Interval ScaleB(Interval value, int exponent) => ScaleB(value, (long)exponent);

        /// <summary>Multiplies an interval by two raised to the given exponent.</summary>
        public static Interval ScaleB(Interval value, long exponent) {
            if (!value.IsValid) {
                return Invalid;
            }
            if (exponent == 0) {
                return value;
            }

            // Beyond this range every nonzero finite binary64 component overflows or underflows.
            int scale = (int)long.Clamp(exponent, -4096L, 4096L);
            return new(EndpointRounding.ScaleB(value.Lower, scale, upward: false),
                       EndpointRounding.ScaleB(value.Upper, scale, upward: true));
        }
    }
}
