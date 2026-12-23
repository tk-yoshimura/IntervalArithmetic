using DoubleDouble;

namespace IntervalArithmetic {
    public partial class Interval {
        /// <summary>Encloses the input rounded toward negative infinity.</summary>
        public static Interval Floor(Interval value) => MapRounding(value, ddouble.Floor);

        /// <summary>Encloses the input rounded toward positive infinity.</summary>
        public static Interval Ceiling(Interval value) => MapRounding(value, ddouble.Ceiling);

        /// <summary>Encloses the input rounded toward zero.</summary>
        public static Interval Truncate(Interval value) => MapRounding(value, ddouble.Truncate);

        /// <summary>Encloses the input rounded to the nearest integer, with ties rounded to even.</summary>
        public static Interval Round(Interval value) => MapRounding(value, ddouble.Round);

        private static Interval MapRounding(Interval value, Func<ddouble, ddouble> round) => value.IsValid
            ? new(ddouble.IsFinite(value.Lower) ? round(value.Lower) : value.Lower,
                  ddouble.IsFinite(value.Upper) ? round(value.Upper) : value.Upper)
            : Invalid;
    }
}
