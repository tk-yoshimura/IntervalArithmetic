using DoubleDouble;

namespace IntervalArithmetic.Algebra {
    public sealed partial class Matrix {
        public static Matrix HConcat() => Invalid;

        public static Matrix VConcat() => Invalid;

        public static Matrix HConcat(params Matrix[] matrices) => ConcatLine(matrices, horizontal: true);

        public static Matrix VConcat(params Matrix[] matrices) => ConcatLine(matrices, horizontal: false);

        public static Matrix HConcat(params Vector[] vectors) =>
            HConcat(Array.ConvertAll(vectors, static vector => vector?.Vertical ?? Invalid));

        public static Matrix VConcat(params Vector[] vectors) =>
            VConcat(Array.ConvertAll(vectors, static vector => vector?.Horizontal ?? Invalid));

        private static Matrix ConcatLine(Matrix[] matrices, bool horizontal) {
            Matrix[,] blocks = new Matrix[horizontal ? 1 : matrices.Length, horizontal ? matrices.Length : 1];
            for (int i = 0; i < matrices.Length; i++) {
                blocks[horizontal ? 0 : i, horizontal ? i : 0] = matrices[i];
            }
            return Concat(blocks);
        }

        /// <summary>Concatenates a grid of matrices, column vectors, and scalar intervals.</summary>
        public static Matrix Concat(object[,] blocks) {
            Matrix[,] matrices = new Matrix[blocks.GetLength(0), blocks.GetLength(1)];
            int row_start = blocks.GetLowerBound(0), column_start = blocks.GetLowerBound(1);
            for (int i = 0; i < matrices.GetLength(0); i++) {
                for (int j = 0; j < matrices.GetLength(1); j++) {
                    matrices[i, j] = blocks[i + row_start, j + column_start] switch {
                        Matrix matrix => matrix,
                        Vector vector => vector.Vertical,
                        Interval value => Fill(1, value),
                        ddouble value => Fill(1, value),
                        double value => Fill(1, value),
                        float value => Fill(1, (double)value),
                        int value => Fill(1, Interval.FromExact(value)),
                        long value => Fill(1, Interval.FromExact(value)),
                        string value when Interval.TryParse(value, out Interval interval) => Fill(1, interval),
                        _ => Invalid,
                    };
                }
            }
            return Concat(matrices);
        }

        /// <summary>Concatenates a grid of rectangular blocks with matching shared dimensions.</summary>
        public static Matrix Concat(Matrix[,] blocks) {
            int block_rows = blocks.GetLength(0), block_columns = blocks.GetLength(1);
            if (block_rows == 0 || block_columns == 0) {
                return Invalid;
            }

            int row_start = blocks.GetLowerBound(0), column_start = blocks.GetLowerBound(1);
            int[] heights = new int[block_rows], widths = new int[block_columns];
            long rows = 0, columns = 0;
            for (int i = 0; i < block_rows; i++) {
                for (int j = 0; j < block_columns; j++) {
                    Matrix block = blocks[row_start + i, column_start + j];
                    if (block is null || !block.IsValid) {
                        return Invalid;
                    }
                    if (j == 0) {
                        rows += heights[i] = block.Rows;
                    }
                    if (i == 0) {
                        columns += widths[j] = block.Columns;
                    }
                    if (block.Shape != (heights[i], widths[j])) {
                        return Invalid;
                    }
                }
            }
            if (rows > int.MaxValue || columns > int.MaxValue || rows * columns > Array.MaxLength) {
                return Invalid;
            }

            Interval[,] result = new Interval[(int)rows, (int)columns];
            int row_offset = 0;
            for (int i = 0; i < block_rows; i++) {
                int column_offset = 0;
                for (int j = 0; j < block_columns; j++) {
                    Matrix block = blocks[row_start + i, column_start + j];
                    for (int row = 0; row < block.Rows; row++) {
                        Array.Copy(block.elements, row * block.Columns, result,
                            (row_offset + row) * result.GetLength(1) + column_offset, block.Columns);
                    }
                    column_offset += widths[j];
                }
                row_offset += heights[i];
            }
            return new(result, copy: false);
        }
    }
}
