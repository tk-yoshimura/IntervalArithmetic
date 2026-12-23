using System.Diagnostics;

namespace IntervalArithmetic {
    public partial class Interval : ISpanFormattable {
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        private const string invalid_text = "Invalid";

        public override string ToString() => ToString(null, null);

        public string ToString(string? format) => ToString(format, null);

        /// <summary>Formats the interval as [lower, upper] using the endpoint format.</summary>
        public string ToString(string? format, IFormatProvider? formatProvider) {
            if (!IsValid) {
                return invalid_text;
            }

            Span<char> buffer = stackalloc char[128];
            if (TryFormatBounds(buffer, out int written, format, formatProvider)) {
                return new string(buffer[..written]);
            }

            return $"[{Lower.ToString(format, formatProvider)}, {Upper.ToString(format, formatProvider)}]";
        }

        public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format = default, IFormatProvider? provider = null) {
            if (IsValid) {
                return TryFormatBounds(destination, out charsWritten, format, provider);
            }

            bool copied = invalid_text.AsSpan().TryCopyTo(destination);
            charsWritten = copied ? invalid_text.Length : 0;
            return copied;
        }

        private bool TryFormatBounds(Span<char> destination, out int written, ReadOnlySpan<char> format, IFormatProvider? provider) {
            // Reserve space for the two brackets and the comma-space separator.
            written = 0;
            if (destination.Length < 4 ||
                !Lower.TryFormat(destination[1..^3], out int lower_length, format, provider) ||
                !Upper.TryFormat(destination[(lower_length + 3)..^1], out int upper_length, format, provider)) {
                return false;
            }

            destination[0] = '[';
            destination[lower_length + 1] = ',';
            destination[lower_length + 2] = ' ';
            destination[lower_length + upper_length + 3] = ']';
            written = lower_length + upper_length + 4;
            return true;
        }
    }
}
