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
        public static Interval FromBounds(ddouble lower, ddouble upper) {
            if (!AreValidBounds(lower, upper)) {
                throw new ArgumentException("Bounds must define a nonempty real interval.");
            }

            return new(lower, upper);
        }

        /// <summary>Creates a zero-width interval at the supplied finite value.</summary>
        public static Interval FromExact(ddouble value) {
            if (!ddouble.IsFinite(value)) {
                throw new ArgumentOutOfRangeException(nameof(value), "The value must be finite.");
            }

            return new(value, value);
        }

        /// <summary>Encloses the center plus or minus the nonnegative absolute error.</summary>
        public static Interval FromCenterError(ddouble center, ddouble error) {
            if (!ddouble.IsFinite(center)) {
                throw new ArgumentOutOfRangeException(nameof(center), "The center must be finite.");
            }
            if (!(error >= 0d)) {
                throw new ArgumentOutOfRangeException(nameof(error), "The error must be nonnegative.");
            }

            (ddouble lower, ddouble upper) = EndpointRounding.EncloseCenterError(center, error);
            return new(lower, upper);
        }

        public static implicit operator Interval(ddouble value) {
            if (!ddouble.IsFinite(value)) {
                throw new ArgumentOutOfRangeException(nameof(value), "The value must be finite.");
            }

            ddouble error = ddouble.Max(minimum_error, ddouble.Abs(ddouble.ScaleB(value, -100)));
            (ddouble lower, ddouble upper) = EndpointRounding.EncloseCenterError(value, error);
            return new(lower, upper);
        }

        public static implicit operator Interval(double value) {
            if (!double.IsFinite(value)) {
                throw new ArgumentOutOfRangeException(nameof(value), "The value must be finite.");
            }

            double error = double.Max(minimum_error, double.Abs(double.ScaleB(value, -50)));
            (ddouble lower, ddouble upper) = EndpointRounding.EncloseCenterError(value, error);
            return new(lower, upper);
        }
    }
}
