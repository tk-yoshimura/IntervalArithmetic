using System.Text;

namespace IntervalArithmetic.Algebra {
    public sealed partial class Vector : IFormattable {
        public override string ToString() => ToString(null, null);

        public string ToString(string? format) => ToString(format, null);

        public string ToString(string? format, IFormatProvider? formatProvider) {
            if (!IsValid) {
                return "Invalid";
            }

            StringBuilder text = new("[");
            for (int i = 0; i < Dim; i++) {
                if (i > 0) {
                    text.Append(", ");
                }
                text.Append(elements[i].ToString(format, formatProvider));
            }

            return text.Append(']').ToString();
        }
    }
}
