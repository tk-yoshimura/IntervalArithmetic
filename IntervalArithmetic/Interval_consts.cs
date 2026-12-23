using DoubleDouble;
using System.Diagnostics;

namespace IntervalArithmetic {
    public partial class Interval {
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public static Interval Zero { get; } = FromExact(ddouble.Zero);

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public static Interval One { get; } = FromExact(ddouble.One);

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public static Interval MinusOne { get; } = FromExact(ddouble.MinusOne);

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public static Interval AdditiveIdentity => Zero;

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public static Interval MultiplicativeIdentity => One;

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public static Interval NegativeOne => MinusOne;

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public static int Radix => 2;

        /// <summary>A point interval at the double-double representation of pi.</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public static Interval Pi { get; } = FromExact(ddouble.Pi);

        /// <summary>A point interval at the double-double representation of Euler's number.</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public static Interval E { get; } = FromExact(ddouble.E);

        /// <summary>A point interval at twice the double-double representation of pi.</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public static Interval Tau { get; } = FromExact(ddouble.ScaleB(ddouble.Pi, 1));

        /// <summary>A point interval at the smallest finite endpoint value.</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public static Interval MinValue { get; } = FromExact(ddouble.MinValue);

        /// <summary>A point interval at the largest finite endpoint value.</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public static Interval MaxValue { get; } = FromExact(ddouble.MaxValue);
    }
}
