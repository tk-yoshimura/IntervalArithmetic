using DoubleDouble;
using System.Diagnostics;

namespace IntervalArithmetic {
    public partial class Interval {
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        private static readonly double minimum_error = double.ScaleB(1d, -1000);

        /// <summary>Stores bounds that the caller has already validated.</summary>
        protected Interval(ddouble lower, ddouble upper) {
            Lower = lower;
            Upper = upper;
        }

        /// <summary>Creates an interval from its exact lower and upper bounds.</summary>
        /// <returns>Invalid if the bounds do not define a nonempty real interval.</returns>
        public static Interval FromBounds(ddouble lower, ddouble upper) => AreValidBounds(lower, upper) ? new(lower, upper) : Invalid;

        public static implicit operator Interval((ddouble lower, ddouble upper) x) => FromBounds(x.lower, x.upper);

        public void Deconstruct(out ddouble lower, out ddouble upper) {
            (lower, upper) = (Lower, Upper);
        }

        /// <summary>Creates a zero-width interval at the supplied finite value.</summary>
        /// <returns>Invalid if the value is not finite.</returns>
        public static Interval FromExact(ddouble value) => ddouble.IsFinite(value) ? new(value, value) : Invalid;

        /// <summary>Encloses the center plus or minus the nonnegative absolute error.</summary>
        /// <returns>Invalid if the center is not finite or the error is negative or NaN.</returns>
        public static Interval FromCenterError(ddouble center, ddouble error) {
            if (!ddouble.IsFinite(center) || !(error >= 0d)) {
                return Invalid;
            }

            (ddouble lower, ddouble upper) = EndpointRounding.EncloseCenterError(center, error);
            return new(lower, upper);
        }

        public static implicit operator Interval(ddouble value) {
            if (!ddouble.IsFinite(value)) {
                return Invalid;
            }

            ddouble error = ddouble.Max(minimum_error, ddouble.Abs(ddouble.ScaleB(value, -100)));
            (ddouble lower, ddouble upper) = EndpointRounding.EncloseCenterError(value, error);
            return new(lower, upper);
        }

        public static implicit operator Interval(double value) {
            if (!double.IsFinite(value)) {
                return Invalid;
            }

            double error = double.Max(minimum_error, double.Abs(double.ScaleB(value, -50)));
            (ddouble lower, ddouble upper) = EndpointRounding.EncloseCenterError(value, error);
            return new(lower, upper);
        }
    }
}
