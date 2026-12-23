using DoubleDouble;
using System.Diagnostics;

namespace IntervalArithmetic {
    /// <summary>A closed real interval with double-double bounds.</summary>
    /// <remarks>Computed bounds may include a floating-point roundoff allowance.</remarks>
    [DebuggerDisplay("{ToString(),nq}")]
    public partial class Interval {
        /// <summary>An invalid interval with NaN at both bounds.</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public static Interval Invalid { get; } = new(ddouble.NaN, ddouble.NaN);

        [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public ddouble Lower { get; }
        [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public ddouble Upper { get; }

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public (ddouble Lower, ddouble Upper) Bounds => (Lower, Upper);

        /// <summary>Whether the bounds define a nonempty real interval.</summary>
        public bool IsValid => AreValidBounds(Lower, Upper);

        private static bool AreValidBounds(ddouble lower, ddouble upper) =>
            lower <= upper && !ddouble.IsPositiveInfinity(lower) && !ddouble.IsNegativeInfinity(upper);

        /// <summary>The rounded midpoint, or NaN if the interval is invalid or unbounded.</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public ddouble Midpoint {
            get {
                if (!(Lower <= Upper) || !ddouble.IsFinite(Lower) || !ddouble.IsFinite(Upper)) {
                    return ddouble.NaN;
                }
                if (Lower == Upper) {
                    return Lower;
                }

                ddouble sum = Lower + Upper;
                return ddouble.IsFinite(sum)
                    ? ddouble.ScaleB(sum, -1)
                    : ddouble.ScaleB(Lower, -1) + ddouble.ScaleB(Upper, -1);
            }
        }

        /// <summary>The absolute error around the rounded midpoint, positive infinity if unbounded, or NaN if invalid.</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public ddouble Error => GetError(Midpoint);

        /// <summary>Computes the midpoint and its absolute error together.</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public (ddouble Midpoint, ddouble Error) MidpointError {
            get {
                ddouble midpoint = Midpoint;
                return (midpoint, GetError(midpoint));
            }
        }

        private ddouble GetError(ddouble midpoint) {
            if (ddouble.IsNaN(midpoint)) {
                return IsValid ? ddouble.PositiveInfinity : ddouble.NaN;
            }

            return ddouble.Max(EndpointRounding.Add(midpoint, -Lower, upward: true),
                               EndpointRounding.Add(Upper, -midpoint, upward: true));
        }
    }
}
