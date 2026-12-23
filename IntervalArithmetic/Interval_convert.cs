using DoubleDouble;
using System.Numerics;

namespace IntervalArithmetic {
    public partial class Interval {
        private enum Conversion { Checked, Saturating, Truncating }

        static bool INumberBase<Interval>.TryConvertFromChecked<TOther>(TOther value, out Interval result) =>
            TryConvertFrom(value, Conversion.Checked, out result);

        static bool INumberBase<Interval>.TryConvertFromSaturating<TOther>(TOther value, out Interval result) =>
            TryConvertFrom(value, Conversion.Saturating, out result);

        static bool INumberBase<Interval>.TryConvertFromTruncating<TOther>(TOther value, out Interval result) =>
            TryConvertFrom(value, Conversion.Truncating, out result);

        static bool INumberBase<Interval>.TryConvertToChecked<TOther>(Interval value, out TOther result) =>
            TryConvertTo(value, Conversion.Checked, out result);

        static bool INumberBase<Interval>.TryConvertToSaturating<TOther>(Interval value, out TOther result) =>
            TryConvertTo(value, Conversion.Saturating, out result);

        static bool INumberBase<Interval>.TryConvertToTruncating<TOther>(Interval value, out TOther result) =>
            TryConvertTo(value, Conversion.Truncating, out result);

        private static bool TryConvertFrom<TOther>(TOther value, Conversion conversion, out Interval result) where TOther : INumberBase<TOther> {
            ddouble? integer = value switch {
                sbyte v => (ddouble)(int)v,
                byte v => (ddouble)(uint)v,
                short v => (ddouble)(int)v,
                ushort v => (ddouble)(uint)v,
                char v => (ddouble)(uint)v,
                int v => (ddouble)v,
                uint v => (ddouble)v,
                long v => (ddouble)v,
                ulong v => (ddouble)v,
                nint v => (ddouble)(long)v,
                nuint v => (ddouble)(ulong)v,
                _ => (ddouble?)null,
            };
            if (integer is ddouble exact) {
                result = new(exact, exact);
                return true;
            }

            try {
                if (value is double v) {
                    result = double.IsFinite(v) ? (Interval)v : ConvertNonfinite(v, conversion);
                    return true;
                }
                if (value is float f) {
                    result = float.IsFinite(f) ? (Interval)(double)f : ConvertNonfinite((double)f, conversion);
                    return true;
                }
                if (value is Half h) {
                    double scalar = (double)h;
                    result = double.IsFinite(scalar) ? (Interval)scalar : ConvertNonfinite(scalar, conversion);
                    return true;
                }

                ddouble point = value switch {
                    Int128 signed => ddouble.ScaleB((ddouble)(long)(signed >> 64), 64) + unchecked((ulong)signed),
                    UInt128 unsigned => ddouble.ScaleB((ddouble)(ulong)(unsigned >> 64), 64) + unchecked((ulong)unsigned),
                    _ => ConvertNumeric<ddouble, TOther>(value, conversion),
                };
                result = ddouble.IsFinite(point) ? (Interval)point : ConvertNonfinite(point, conversion);
                return true;
            }
            catch (NotSupportedException) {
                result = Invalid;
                return false;
            }
        }

        private static Interval ConvertNonfinite(ddouble value, Conversion conversion) {
            if (ddouble.IsNaN(value)) {
                return Invalid;
            }
            if (conversion == Conversion.Checked) {
                throw new OverflowException("An infinite value cannot form a point interval.");
            }

            return ddouble.IsNegative(value) ? MinValue : MaxValue;
        }

        private static bool TryConvertTo<TOther>(Interval value, Conversion conversion, out TOther result) where TOther : INumberBase<TOther> {
            result = default!;
            if (!IsPoint(value)) {
                return false;
            }

            ddouble point = value.Lower;
            try {
                if (typeof(TOther) == typeof(Half)) {
                    result = ConvertNumeric<TOther, double>((double)point, conversion);
                }
                else if (typeof(TOther) == typeof(byte) || typeof(TOther) == typeof(sbyte) ||
                         typeof(TOther) == typeof(short) || typeof(TOther) == typeof(ushort) ||
                         typeof(TOther) == typeof(char) || typeof(TOther) == typeof(uint) ||
                         typeof(TOther) == typeof(ulong) || typeof(TOther) == typeof(nint) || typeof(TOther) == typeof(nuint)) {
                    decimal integer = ConvertNumeric<decimal, ddouble>(ddouble.Truncate(point), conversion);
                    result = ConvertNumeric<TOther, decimal>(integer, conversion);
                }
                else {
                    result = ConvertNumeric<TOther, ddouble>(point, conversion);
                }

                return true;
            }
            catch (NotSupportedException) {
                return false;
            }
        }

        private static TTarget ConvertNumeric<TTarget, TSource>(TSource value, Conversion conversion)
            where TTarget : INumberBase<TTarget>
            where TSource : INumberBase<TSource> => conversion switch {
                Conversion.Checked => TTarget.CreateChecked(value),
                Conversion.Saturating => TTarget.CreateSaturating(value),
                _ => TTarget.CreateTruncating(value),
            };
    }
}
