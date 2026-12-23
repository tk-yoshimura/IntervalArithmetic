using DoubleDouble;

namespace IntervalArithmetic.Algebra {
    internal static class EntryArithmetic {
        internal static Interval MultiplyEntries(Interval a, Interval b) {
            if (a == Interval.One) {
                return b;
            }
            if (b == Interval.One) {
                return a;
            }
            if (a == Interval.MinusOne) {
                return -b;
            }
            if (b == Interval.MinusOne) {
                return -a;
            }

            return a * b;
        }

        internal static Interval DivideEntries(Interval a, Interval b) => b == Interval.One ? a : b == Interval.MinusOne ? -a : a / b;

        internal static Interval AddProduct(Interval sum, Interval a, Interval b) =>
            Interval.IsZero(a) || Interval.IsZero(b) ? sum : sum + MultiplyEntries(a, b);

        internal static Interval SubtractProduct(Interval value, Interval a, Interval b) =>
            Interval.IsZero(a) || Interval.IsZero(b) ? value : value - MultiplyEntries(a, b);

        internal static Interval ConvertScalar(object? scalar) => scalar switch {
            Interval value => value,
            ddouble value => value,
            double value => value,
            float value => (double)value,
            int value => Interval.FromExact(value),
            long value => Interval.FromExact(value),
            string text when Interval.TryParse(text, out Interval value) => value,
            _ => Interval.Invalid,
        };
    }
}
