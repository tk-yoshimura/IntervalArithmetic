using static IntervalArithmetic.Algebra.EntryArithmetic;

namespace IntervalArithmetic.Algebra {
    public sealed partial class Matrix {
        /// <summary>Multiplies a matrix by a column vector.</summary>
        public static Vector operator *(Matrix matrix, Vector vector) {
            if (matrix.Columns != vector.Dim || !matrix.IsValid || !vector.IsValid) {
                return Vector.Invalid;
            }

            Interval[] result = new Interval[matrix.Rows];
            for (int i = 0; i < result.Length; i++) {
                Interval sum = Interval.Zero;
                for (int j = 0; j < vector.Dim; j++) {
                    sum = AddProduct(sum, matrix.elements[i, j], vector[j]);
                }

                result[i] = sum;
            }

            return new(result, copy: false);
        }

        /// <summary>Multiplies a row vector by a matrix.</summary>
        public static Vector operator *(Vector vector, Matrix matrix) {
            if (vector.Dim != matrix.Rows || !vector.IsValid || !matrix.IsValid) {
                return Vector.Invalid;
            }

            Interval[] result = new Interval[matrix.Columns];
            Array.Fill(result, Interval.Zero);
            for (int i = 0; i < vector.Dim; i++) {
                Interval value = vector[i];
                for (int j = 0; j < result.Length; j++) {
                    result[j] = AddProduct(result[j], value, matrix.elements[i, j]);
                }
            }

            return new(result, copy: false);
        }
    }
}
