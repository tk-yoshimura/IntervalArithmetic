namespace IntervalArithmetic {
    public partial class Interval {
        /// <summary>Encloses the reciprocals of the input interval.</summary>
        /// <returns>Invalid if the input interval is invalid or contains zero.</returns>
        public static Interval Rcp(Interval value) => value.IsValid ? Divide(1d, 1d, value.Lower, value.Upper) : Invalid;
    }
}
