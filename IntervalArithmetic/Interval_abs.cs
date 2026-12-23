using DoubleDouble;

namespace IntervalArithmetic {
    public partial class Interval {
        /// <summary>Encloses the absolute values of the input interval.</summary>
        public static Interval Abs(Interval value) {
            if (!value.IsValid) {
                return Invalid;
            }

            (ddouble lower, ddouble upper) = AbsBounds(value.Lower, value.Upper);
            return new(lower, upper);
        }

        private static (ddouble Lower, ddouble Upper) AbsBounds(ddouble lower, ddouble upper) {
            if (lower >= 0d) {
                return (ddouble.Abs(lower), ddouble.Abs(upper));
            }
            if (upper <= 0d) {
                return (-upper, -lower);
            }

            return (0d, ddouble.Max(-lower, upper));
        }
    }
}
