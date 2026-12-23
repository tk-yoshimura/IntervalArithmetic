using DoubleDouble;

namespace IntervalArithmetic {
    public partial class Interval {
        /// <summary>Encloses the minimum over all pairs of values from the two intervals.</summary>
        public static Interval Min(Interval a, Interval b) =>
            a.IsValid && b.IsValid ? new(ddouble.Min(a.Lower, b.Lower), ddouble.Min(a.Upper, b.Upper)) : Invalid;

        /// <summary>Encloses the maximum over all pairs of values from the two intervals.</summary>
        public static Interval Max(Interval a, Interval b) =>
            a.IsValid && b.IsValid ? new(ddouble.Max(a.Lower, b.Lower), ddouble.Max(a.Upper, b.Upper)) : Invalid;
    }
}
