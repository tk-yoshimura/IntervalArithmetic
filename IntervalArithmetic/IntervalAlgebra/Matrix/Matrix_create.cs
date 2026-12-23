using DoubleDouble;

namespace IntervalArithmetic.Algebra {
    public sealed partial class Matrix {
        /// <summary>Copies the supplied interval elements.</summary>
        public Matrix(Interval[,] elements) : this(ConvertElements(elements, static value => value ?? Interval.Invalid), copy: false) { }

        /// <summary>Converts each double-double element using the scalar interval conversion.</summary>
        public Matrix(ddouble[,] elements) : this(ConvertElements(elements, static value => value), copy: false) { }

        /// <summary>Converts each double element using the scalar interval conversion.</summary>
        public Matrix(double[,] elements) : this(ConvertElements(elements, static value => value), copy: false) { }

        private Matrix(Interval[,] elements, bool copy) => this.elements = copy ? (Interval[,])elements.Clone() : elements;

        private static Interval[,] ConvertElements<T>(T[,] elements, Func<T, Interval> convert) {
            ArgumentNullException.ThrowIfNull(elements);
            int rows = elements.GetLength(0), columns = elements.GetLength(1);
            int first_row = elements.GetLowerBound(0), first_column = elements.GetLowerBound(1);
            Interval[,] result = new Interval[rows, columns];
            for (int i = 0; i < rows; i++) {
                for (int j = 0; j < columns; j++) {
                    result[i, j] = convert(elements[first_row + i, first_column + j]);
                }
            }

            return result;
        }

        public static implicit operator Matrix(Interval[,] elements) => new(elements);

        public static implicit operator Matrix(ddouble[,] elements) => new(elements);

        public static implicit operator Matrix(double[,] elements) => new(elements);

        public static implicit operator Interval[,](Matrix matrix) => matrix.ToArray();

        public static Matrix Zero(int rows, int columns) => Fill(rows, columns, Interval.Zero);

        public static Matrix Zero(int size) => Zero(size, size);

        public static Matrix Fill(int rows, int columns, Interval value) {
            if (rows <= 0 || columns <= 0 || !value.IsValid) {
                return Invalid;
            }

            Interval[,] result = new Interval[rows, columns];
            for (int i = 0; i < rows; i++) {
                for (int j = 0; j < columns; j++) {
                    result[i, j] = value;
                }
            }

            return new(result, copy: false);
        }

        public static Matrix Fill(int size, Interval value) => Fill(size, size, value);

        public static Matrix Identity(int size) {
            Matrix result = Zero(size);
            for (int i = 0; i < result.Rows; i++) {
                result.elements[i, i] = Interval.One;
            }

            return result;
        }

        public static Matrix FromDiagonals(params Interval[] values) {
            Matrix result = Zero(values.Length);
            for (int i = 0; i < values.Length; i++) {
                Interval value = values[i];
                if (value is null || !value.IsValid) {
                    return Invalid;
                }
                result.elements[i, i] = value;
            }
            return result;
        }
    }
}
