namespace IntervalArithmetic.Algebra {
    public sealed partial class Matrix {
        /// <summary>Applies a function to each entry of a valid matrix.</summary>
        public static Matrix Func(Func<Interval, Interval> function, Matrix matrix) {
            if (!matrix.IsValid) {
                return Invalid;
            }

            Interval[,] result = new Interval[matrix.Rows, matrix.Columns];
            for (int i = 0; i < matrix.Rows; i++) {
                for (int j = 0; j < matrix.Columns; j++) {
                    result[i, j] = function(matrix.elements[i, j]) ?? Interval.Invalid;
                }
            }
            return new(result, copy: false);
        }

        /// <summary>Applies a function to corresponding entries of two valid matrices.</summary>
        public static Matrix Func(Func<Interval, Interval, Interval> function, Matrix left, Matrix right) =>
            Zip(left, right, (a, b) => function(a, b) ?? Interval.Invalid);

        /// <summary>Applies a function to each pair of row and column values.</summary>
        public static Matrix Map(Func<Interval, Interval, Interval> function, Vector row_values, Vector column_values) {
            if (!row_values.IsValid || !column_values.IsValid) {
                return Invalid;
            }

            Interval[,] result = new Interval[row_values.Dim, column_values.Dim];
            for (int i = 0; i < row_values.Dim; i++) {
                for (int j = 0; j < column_values.Dim; j++) {
                    result[i, j] = function(row_values[i], column_values[j]) ?? Interval.Invalid;
                }
            }
            return new(result, copy: false);
        }

        public static Matrix DiagonalAdd(Matrix matrix, Interval value) {
            if (!matrix.IsSquare || !matrix.IsValid || !value.IsValid) {
                return Invalid;
            }

            Matrix result = matrix.Copy();
            for (int i = 0; i < result.Rows; i++) {
                result.elements[i, i] += value;
            }
            return result;
        }
    }
}
