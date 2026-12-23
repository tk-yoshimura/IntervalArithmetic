using DoubleDouble;
using System.Diagnostics;

namespace IntervalArithmetic.Algebra {
    public sealed partial class Vector {
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public bool IsZero => All(this, Interval.IsZero);

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public bool IsFinite => All(this, Interval.IsFinite);

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public bool IsInfinity => IsValid && Any(this, Interval.IsInfinity);

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public Interval Sum => Dim > 0 ? elements.Sum() : Interval.Invalid;

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public Interval Mean {
            get {
                if (!IsValid) {
                    return Interval.Invalid;
                }
                if (Dim == 1) {
                    return elements[0];
                }

                int exponent = ScalingExponent;
                Interval sum = Interval.Zero;
                ddouble minimum = ddouble.PositiveInfinity, maximum = ddouble.NegativeInfinity;
                foreach (Interval value in elements) {
                    sum += Interval.ScaleB(value, -exponent);
                    minimum = ddouble.Min(minimum, value.Lower);
                    maximum = ddouble.Max(maximum, value.Upper);
                }
                Interval mean = Interval.ScaleB(sum / Interval.FromExact(Dim), exponent);
                return Interval.FromBounds(ddouble.Max(minimum, mean.Lower), ddouble.Min(maximum, mean.Upper));
            }
        }

        /// <summary>Encloses the minimum component over all realizations of the vector.</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public Interval Min => Extrema(maximum: false);

        /// <summary>Encloses the maximum component over all realizations of the vector.</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public Interval Max => Extrema(maximum: true);

        private Interval Extrema(bool maximum) {
            if (!IsValid) {
                return Interval.Invalid;
            }

            (ddouble lower, ddouble upper) = elements[0].Bounds;
            for (int i = 1; i < Dim; i++) {
                (ddouble lo, ddouble hi) = elements[i].Bounds;
                lower = maximum ? ddouble.Max(lower, lo) : ddouble.Min(lower, lo);
                upper = maximum ? ddouble.Max(upper, hi) : ddouble.Min(upper, hi);
            }
            return Interval.FromBounds(lower, upper);
        }

        public static bool Any(Vector vector, Func<Interval, bool> predicate) {
            foreach (Interval value in vector.elements) {
                if (predicate(value)) {
                    return true;
                }
            }
            return false;
        }

        /// <summary>Returns whether the vector is nonempty and every component satisfies the predicate.</summary>
        public static bool All(Vector vector, Func<Interval, bool> predicate) {
            foreach (Interval value in vector.elements) {
                if (!predicate(value)) {
                    return false;
                }
            }
            return vector.Dim > 0;
        }

        public static long Count(Vector vector, Func<Interval, bool> predicate) {
            long count = 0;
            foreach (Interval value in vector.elements) {
                if (predicate(value)) {
                    count++;
                }
            }
            return count;
        }
    }
}
