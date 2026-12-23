using static IntervalArithmetic.Algebra.EntryArithmetic;

namespace IntervalArithmetic.Algebra {
    public sealed partial class Matrix {
        public static Matrix operator +(Matrix matrix) => matrix.IsValid ? matrix.Copy() : Invalid;

        public static Matrix operator -(Matrix matrix) => matrix * Interval.MinusOne;

        public static Matrix operator +(Matrix left, Matrix right) => Zip(left, right, static (a, b) => a + b);

        public static Matrix operator -(Matrix left, Matrix right) => Zip(left, right, static (a, b) => a - b);

        public static Matrix ElementwiseMul(Matrix left, Matrix right) => Zip(left, right, MultiplyEntries);

        public static Matrix ElementwiseDiv(Matrix left, Matrix right) => Zip(left, right, DivideEntries);

        public static Matrix operator +(Matrix matrix, Interval scalar) => Map(matrix, scalar, static (x, s) => x + s);

        public static Matrix operator +(Interval scalar, Matrix matrix) => matrix + scalar;

        public static Matrix operator -(Matrix matrix, Interval scalar) => Map(matrix, scalar, static (x, s) => x - s);

        public static Matrix operator -(Interval scalar, Matrix matrix) => Map(matrix, scalar, static (x, s) => s - x);

        public static Matrix operator *(Matrix matrix, Interval scalar) => Map(matrix, scalar, MultiplyEntries);

        public static Matrix operator *(Interval scalar, Matrix matrix) => matrix * scalar;

        public static Matrix operator /(Matrix matrix, Interval scalar) => Map(matrix, scalar, DivideEntries);

        public static Matrix operator /(Interval scalar, Matrix matrix) => Map(matrix, scalar, static (x, s) => DivideEntries(s, x));

        /// <summary>Encloses the matrix product, accumulating each dot product in interval arithmetic.</summary>
        public static Matrix operator *(Matrix left, Matrix right) {
            if (left.Columns != right.Rows || !left.IsValid || !right.IsValid) {
                return Invalid;
            }

            Interval[,] right_transposed = right.TransposeValid().elements;
            Interval[,] result = new Interval[left.Rows, right.Columns];
            for (int i = 0; i < left.Rows; i++) {
                for (int j = 0; j < right.Columns; j++) {
                    Interval sum = Interval.Zero;
                    for (int k = 0; k < left.Columns; k++) {
                        sum = AddProduct(sum, left.elements[i, k], right_transposed[j, k]);
                    }

                    result[i, j] = sum;
                }
            }

            return new(result, copy: false);
        }

        private static Matrix Zip(Matrix left, Matrix right, Func<Interval, Interval, Interval> operation) {
            if (left.Shape != right.Shape || !left.IsValid || !right.IsValid) {
                return Invalid;
            }

            Interval[,] result = new Interval[left.Rows, left.Columns];
            for (int i = 0; i < left.Rows; i++) {
                for (int j = 0; j < left.Columns; j++) {
                    result[i, j] = operation(left.elements[i, j], right.elements[i, j]);
                }
            }

            return new(result, copy: false);
        }

        private static Matrix Map(Matrix matrix, Interval scalar, Func<Interval, Interval, Interval> operation) {
            if (!matrix.IsValid || !scalar.IsValid) {
                return Invalid;
            }

            Interval[,] result = new Interval[matrix.Rows, matrix.Columns];
            for (int i = 0; i < matrix.Rows; i++) {
                for (int j = 0; j < matrix.Columns; j++) {
                    result[i, j] = operation(matrix.elements[i, j], scalar);
                }
            }

            return new(result, copy: false);
        }

    }
}
