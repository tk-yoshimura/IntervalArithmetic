using DoubleDouble;

namespace IntervalArithmetic {
    /// <summary>A closed real interval with double-double bounds.</summary>
    /// <remarks>Multiplication and division widen their bounds using a floating-point roundoff allowance.</remarks>
    public class Interval {
        private static readonly double minimum_error = double.ScaleB(1d, -1000);

        public ddouble Lower { get; }
        public ddouble Upper { get; }

        public (ddouble Lower, ddouble Upper) Bounds => (Lower, Upper);

        /// <summary>The rounded midpoint, or NaN if the interval is unbounded.</summary>
        public ddouble Midpoint {
            get {
                if (!ddouble.IsFinite(Lower) || !ddouble.IsFinite(Upper)) {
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

        /// <summary>The absolute error around the rounded midpoint, or positive infinity if unbounded.</summary>
        public ddouble Error => GetError(Midpoint);

        /// <summary>Computes the midpoint and its absolute error together.</summary>
        public (ddouble Midpoint, ddouble Error) MidpointError {
            get {
                ddouble midpoint = Midpoint;
                return (midpoint, GetError(midpoint));
            }
        }

        private ddouble GetError(ddouble midpoint) {
            if (ddouble.IsNaN(midpoint)) {
                return ddouble.PositiveInfinity;
            }

            return ddouble.Max(EndpointRounding.Add(midpoint, -Lower, upward: true),
                               EndpointRounding.Add(Upper, -midpoint, upward: true));
        }

        /// <summary>Stores bounds that the caller has already validated.</summary>
        protected Interval(ddouble lower, ddouble upper) {
            Lower = lower;
            Upper = upper;
        }

        /// <summary>Creates an interval from its exact lower and upper bounds.</summary>
        public static Interval FromBounds(ddouble lower, ddouble upper) {
            if (!(lower <= upper) || ddouble.IsPositiveInfinity(lower) || ddouble.IsNegativeInfinity(upper)) {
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

        public static Interval operator +(Interval value) => value;

        public static Interval operator -(Interval value) => new(-value.Upper, -value.Lower);

        public static Interval operator +(Interval a, Interval b) =>
            new(EndpointRounding.Add(a.Lower, b.Lower, upward: false), EndpointRounding.Add(a.Upper, b.Upper, upward: true));

        public static Interval operator -(Interval a, Interval b) =>
            new(EndpointRounding.Add(a.Lower, -b.Upper, upward: false), EndpointRounding.Add(a.Upper, -b.Lower, upward: true));

        public static Interval operator *(Interval a, Interval b) {
            if (a.Lower >= 0d) {
                return MultiplyNonnegative(a.Lower, a.Upper, b.Lower, b.Upper);
            }
            if (a.Upper <= 0d) {
                return MultiplyNonnegative(-a.Upper, -a.Lower, -b.Upper, -b.Lower);
            }
            if (b.Lower >= 0d) {
                return MultiplyNonnegative(b.Lower, b.Upper, a.Lower, a.Upper);
            }
            if (b.Upper <= 0d) {
                return MultiplyNonnegative(-b.Upper, -b.Lower, -a.Upper, -a.Lower);
            }

            return new(ddouble.Min(EndpointRounding.Multiply(a.Lower, b.Upper, upward: false),
                                   EndpointRounding.Multiply(a.Upper, b.Lower, upward: false)),
                       ddouble.Max(EndpointRounding.Multiply(a.Lower, b.Lower, upward: true),
                                   EndpointRounding.Multiply(a.Upper, b.Upper, upward: true)));
        }

        private static Interval MultiplyNonnegative(ddouble lower, ddouble upper, ddouble b_lower, ddouble b_upper) {
            ddouble lower_factor = b_lower < 0d ? upper : lower;
            ddouble upper_factor = b_upper > 0d ? upper : lower;
            return new(EndpointRounding.Multiply(lower_factor, b_lower, upward: false),
                       EndpointRounding.Multiply(upper_factor, b_upper, upward: true));
        }

        /// <exception cref="DivideByZeroException">The divisor interval contains zero.</exception>
        public static Interval operator /(Interval a, Interval b) {
            ddouble a_lower = a.Lower, a_upper = a.Upper;
            ddouble b_lower = b.Lower, b_upper = b.Upper;
            if (b_lower <= 0d && b_upper >= 0d) {
                throw new DivideByZeroException("The divisor interval contains zero.");
            }
            if (b_upper < 0d) {
                (a_lower, a_upper) = (-a_upper, -a_lower);
                (b_lower, b_upper) = (-b_upper, -b_lower);
            }

            ddouble lower_divisor = a_lower < 0d ? b_lower : b_upper;
            ddouble upper_divisor = a_upper > 0d ? b_lower : b_upper;
            return new(EndpointRounding.Divide(a_lower, lower_divisor, upward: false),
                       EndpointRounding.Divide(a_upper, upper_divisor, upward: true));
        }
    }
}
