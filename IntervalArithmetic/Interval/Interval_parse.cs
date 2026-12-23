using DoubleDouble;
using System.Buffers;
using System.Globalization;
using System.Text.Unicode;

namespace IntervalArithmetic {
    public partial class Interval {
        public static Interval Parse(string? s, IFormatProvider? provider = null) => Parse(s, NumberStyles.Float, provider);

        public static Interval Parse(string? s, NumberStyles style, IFormatProvider? provider) => Parse(s.AsSpan(), style, provider);

        public static Interval Parse(ReadOnlySpan<char> s, IFormatProvider? provider = null) => Parse(s, NumberStyles.Float, provider);

        public static Interval Parse(ReadOnlySpan<char> s, NumberStyles style, IFormatProvider? provider) {
            TryParse(s, style, provider, out Interval result);
            return result;
        }

        public static Interval Parse(ReadOnlySpan<byte> utf8Text, IFormatProvider? provider) =>
            Parse(utf8Text, NumberStyles.Float, provider);

        public static Interval Parse(ReadOnlySpan<byte> utf8Text, NumberStyles style, IFormatProvider? provider) {
            TryParse(utf8Text, style, provider, out Interval result);
            return result;
        }

        public static bool TryParse(string? s, out Interval result) => TryParse(s, null, out result);

        public static bool TryParse(string? s, IFormatProvider? provider, out Interval result) => TryParse(s, NumberStyles.Float, provider, out result);

        public static bool TryParse(string? s, NumberStyles style, IFormatProvider? provider, out Interval result) =>
            TryParse(s.AsSpan(), style, provider, out result);

        public static bool TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, out Interval result) =>
            TryParse(s, NumberStyles.Float, provider, out result);

        public static bool TryParse(ReadOnlySpan<byte> utf8Text, IFormatProvider? provider, out Interval result) =>
            TryParse(utf8Text, NumberStyles.Float, provider, out result);

        public static bool TryParse(ReadOnlySpan<byte> utf8Text, NumberStyles style, IFormatProvider? provider, out Interval result) {
            Span<char> text = utf8Text.Length <= 256 ? stackalloc char[utf8Text.Length] : new char[utf8Text.Length];
            if (Utf8.ToUtf16(utf8Text, text, out _, out int written, replaceInvalidSequences: false) != OperationStatus.Done) {
                result = Invalid;
                return false;
            }

            return TryParse(text[..written], style, provider, out result);
        }

        /// <summary>Parses [lower, upper], a double-double point value, or Invalid.</summary>
        public static bool TryParse(ReadOnlySpan<char> s, NumberStyles style, IFormatProvider? provider, out Interval result) {
            s = s.Trim();
            result = Invalid;
            if (s.Equals(invalid_text, StringComparison.OrdinalIgnoreCase)) {
                return true;
            }

            if (s.Length >= 2 && s[0] == '[' && s[^1] == ']') {
                ReadOnlySpan<char> bounds = s[1..^1];
                int separator = bounds.IndexOf(',');
                if (separator < 0 ||
                    !TryParseEndpoint(bounds[..separator].Trim(), style, provider, out ddouble lower) ||
                    !TryParseEndpoint(bounds[(separator + 1)..].Trim(), style, provider, out ddouble upper)) {
                    return false;
                }
                if (ddouble.IsNaN(lower) && ddouble.IsNaN(upper)) {
                    return true;
                }
                if (!AreValidBounds(lower, upper)) {
                    return false;
                }

                result = new(lower, upper);
                return true;
            }

            if (!TryParseEndpoint(s, style, provider, out ddouble point) || ddouble.IsInfinity(point)) {
                return false;
            }
            if (!ddouble.IsNaN(point)) {
                result = new(point, point);
            }

            return true;
        }

        private static bool TryParseEndpoint(ReadOnlySpan<char> s, NumberStyles style, IFormatProvider? provider, out ddouble result) {
            if (ddouble.TryParse(s, style, provider, out result)) {
                return true;
            }

            NumberFormatInfo format = NumberFormatInfo.GetInstance(provider);
            if (s.Equals(format.NegativeInfinitySymbol, StringComparison.OrdinalIgnoreCase)) {
                result = ddouble.NegativeInfinity;
            }
            else if (s.Equals(format.PositiveInfinitySymbol, StringComparison.OrdinalIgnoreCase)) {
                result = ddouble.PositiveInfinity;
            }
            else if (s.Equals(format.NaNSymbol, StringComparison.OrdinalIgnoreCase)) {
                result = ddouble.NaN;
            }
            else {
                return false;
            }

            return true;
        }
    }
}
