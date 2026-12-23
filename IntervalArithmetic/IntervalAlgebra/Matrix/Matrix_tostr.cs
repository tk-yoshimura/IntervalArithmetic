using System.Text;

namespace IntervalArithmetic.Algebra {
    public sealed partial class Matrix : IFormattable {
        public override string ToString() => ToString(null, null);

        public string ToString(string? format, IFormatProvider? formatProvider) {
            if (!IsValid) {
                return "Invalid";
            }

            StringBuilder text = new("[");
            for (int i = 0; i < Rows; i++) {
                if (i > 0) {
                    text.Append(", ");
                }
                text.Append('[');
                for (int j = 0; j < Columns; j++) {
                    if (j > 0) {
                        text.Append(", ");
                    }
                    text.Append(elements[i, j].ToString(format, formatProvider));
                }
                text.Append(']');
            }

            return text.Append(']').ToString();
        }
    }
}
