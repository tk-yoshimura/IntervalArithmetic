using DoubleDouble;

namespace IntervalArithmetic {
    public static class IntervalEnumerableExpand {
        /// <summary>Encloses the sum of the intervals. An empty sequence has sum zero.</summary>
        public static Interval Sum(this IEnumerable<Interval?>? source) => Aggregate(source, average: false);

        /// <summary>Encloses the arithmetic mean. An empty sequence returns <see cref="Interval.Invalid"/>.</summary>
        public static Interval Average(this IEnumerable<Interval?>? source) => Aggregate(source, average: true);

        private static Interval Aggregate(IEnumerable<Interval?>? source, bool average) {
            if (source is null) {
                return Interval.Invalid;
            }

            ddouble lower = 0d, upper = 0d;
            ddouble minimum = ddouble.PositiveInfinity, maximum = ddouble.NegativeInfinity;
            long count = 0;

            foreach (Interval? value in source) {
                if (value is null || !value.IsValid) {
                    return Interval.Invalid;
                }

                lower = EndpointRounding.Add(lower, value.Lower, upward: false);
                upper = EndpointRounding.Add(upper, value.Upper, upward: true);

                if (average) {
                    if (count == long.MaxValue) {
                        return Interval.Invalid;
                    }

                    minimum = ddouble.Min(minimum, value.Lower);
                    maximum = ddouble.Max(maximum, value.Upper);
                    count++;
                }
            }

            if (average) {
                if (count == 0) {
                    return Interval.Invalid;
                }
                if (count > 1) {
                    ddouble divisor = count;
                    // The mean stays within the input range even if its sum overflows.
                    lower = ddouble.Max(minimum, EndpointRounding.Divide(lower, divisor, upward: false));
                    upper = ddouble.Min(maximum, EndpointRounding.Divide(upper, divisor, upward: true));
                }
            }

            return Interval.FromBounds(lower, upper);
        }
    }
}
