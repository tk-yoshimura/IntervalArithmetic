using DoubleDouble;

namespace IntervalArithmetic {
    public partial class Interval : IComparable, IComparable<Interval>, IEquatable<Interval> {
        /// <summary>Compares the bounds for equality.</summary>
        public bool Equals(Interval? other) => other is not null && Lower.Equals(other.Lower) && Upper.Equals(other.Upper);

        public override bool Equals(object? obj) => obj is Interval other && Equals(other);

        public override int GetHashCode() => HashCode.Combine(Lower, Upper);

        public static bool operator ==(Interval? a, Interval? b) => a is null ? b is null : a.Equals(b);

        public static bool operator !=(Interval? a, Interval? b) => !(a == b);

        public static bool operator <(Interval? a, Interval? b) => a is null ? b is not null : a.CompareTo(b) < 0;

        public static bool operator >(Interval? a, Interval? b) => b < a;

        public static bool operator <=(Interval? a, Interval? b) => a is null || a.CompareTo(b) <= 0;

        public static bool operator >=(Interval? a, Interval? b) => b <= a;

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

        public static Interval MinNumber(Interval a, Interval b) =>
            !a.IsValid ? (b.IsValid ? b : Invalid) : b.IsValid ? Min(a, b) : a;

        public static Interval MaxNumber(Interval a, Interval b) =>
            !a.IsValid ? (b.IsValid ? b : Invalid) : b.IsValid ? Max(a, b) : a;

        public static Interval Clamp(Interval value, Interval min, Interval max) {
            if (!value.IsValid || !min.IsValid || !max.IsValid) {
                return Invalid;
            }
            if (min > max) {
                throw new ArgumentException("The minimum interval must precede or equal the maximum interval.", nameof(min));
            }

            return new(ddouble.Min(ddouble.Max(value.Lower, min.Lower), max.Lower),
                       ddouble.Min(ddouble.Max(value.Upper, min.Upper), max.Upper));
        }

        /// <summary>Selects the interval with the greater maximum absolute endpoint.</summary>
        public static Interval MaxMagnitude(Interval a, Interval b) => SelectMagnitude(a, b, maximum: true, ignore_invalid: false);

        /// <summary>Selects the interval with the lesser maximum absolute endpoint.</summary>
        public static Interval MinMagnitude(Interval a, Interval b) => SelectMagnitude(a, b, maximum: false, ignore_invalid: false);

        public static Interval MaxMagnitudeNumber(Interval a, Interval b) => SelectMagnitude(a, b, maximum: true, ignore_invalid: true);

        public static Interval MinMagnitudeNumber(Interval a, Interval b) => SelectMagnitude(a, b, maximum: false, ignore_invalid: true);

        private static Interval SelectMagnitude(Interval a, Interval b, bool maximum, bool ignore_invalid) {
            bool a_valid = a.IsValid, b_valid = b.IsValid;
            if (!a_valid || !b_valid) {
                return !ignore_invalid ? Invalid : a_valid ? a : b_valid ? b : Invalid;
            }

            ddouble a_magnitude = ddouble.Max(ddouble.Abs(a.Lower), ddouble.Abs(a.Upper));
            ddouble b_magnitude = ddouble.Max(ddouble.Abs(b.Lower), ddouble.Abs(b.Upper));
            int order = a_magnitude.CompareTo(b_magnitude);
            if (order == 0) {
                bool a_negative = ddouble.IsNegative(a.Upper), b_negative = ddouble.IsNegative(b.Upper);
                order = a_negative != b_negative ? (a_negative ? -1 : 1) : a.CompareTo(b);
            }

            return (maximum ? order >= 0 : order <= 0) ? a : b;
        }
    }
}
