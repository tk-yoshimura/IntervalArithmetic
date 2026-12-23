using DoubleDouble;

namespace IntervalArithmetic {
    public partial class Interval : IComparable, IComparable<Interval>, IEquatable<Interval> {
        /// <summary>Compares the bounds for equality.</summary>
        public bool Equals(Interval? other) => other is not null && Lower.Equals(other.Lower) && Upper.Equals(other.Upper);

        public override bool Equals(object? obj) => obj is Interval other && Equals(other);

        public override int GetHashCode() => HashCode.Combine(Lower, Upper);

        public static bool operator ==(Interval? a, Interval? b) => a is null ? b is null : a.Equals(b);

        public static bool operator !=(Interval? a, Interval? b) => !(a == b);

        /// <summary>Sorts by lower bound, then by upper bound.</summary>
        public int CompareTo(Interval? other) {
            if (other is null) {
                return 1;
            }

            int lower_order = Lower.CompareTo(other.Lower);
            return lower_order != 0 ? lower_order : Upper.CompareTo(other.Upper);
        }

        int IComparable.CompareTo(object? obj) => obj switch {
            null => 1,
            Interval other => CompareTo(other),
            _ => throw new ArgumentException("The object must be an Interval.", nameof(obj)),
        };

        /// <summary>Encloses the minimum over all pairs of values from the two intervals.</summary>
        public static Interval Min(Interval a, Interval b) =>
            a.IsValid && b.IsValid ? new(ddouble.Min(a.Lower, b.Lower), ddouble.Min(a.Upper, b.Upper)) : Invalid;

        /// <summary>Encloses the maximum over all pairs of values from the two intervals.</summary>
        public static Interval Max(Interval a, Interval b) =>
            a.IsValid && b.IsValid ? new(ddouble.Max(a.Lower, b.Lower), ddouble.Max(a.Upper, b.Upper)) : Invalid;
    }
}
