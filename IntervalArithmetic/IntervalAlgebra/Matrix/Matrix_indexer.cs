using System.Diagnostics;

namespace IntervalArithmetic.Algebra {
    public sealed partial class Matrix {
        public Matrix this[Range rows, Range columns] {
            get => this[RangeIndices(rows, Rows), RangeIndices(columns, Columns)];
            set => this[RangeIndices(rows, Rows), RangeIndices(columns, Columns)] = value;
        }

        public Matrix this[IEnumerable<int> rows, Range columns] {
            get => this[rows, RangeIndices(columns, Columns)];
            set => this[rows, RangeIndices(columns, Columns)] = value;
        }

        public Matrix this[Range rows, IEnumerable<int> columns] {
            get => this[RangeIndices(rows, Rows), columns];
            set => this[RangeIndices(rows, Rows), columns] = value;
        }

        public Matrix this[IEnumerable<int> rows, IEnumerable<int> columns] {
            get {
                int[] row_indices = Indices(rows), column_indices = Indices(columns);
                if (!ValidIndices(row_indices, Rows) || !ValidIndices(column_indices, Columns)) {
                    return Invalid;
                }

                Interval[,] result = new Interval[row_indices.Length, column_indices.Length];
                for (int i = 0; i < row_indices.Length; i++) {
                    for (int j = 0; j < column_indices.Length; j++) {
                        result[i, j] = elements[row_indices[i], column_indices[j]];
                    }
                }
                return new(result, copy: false);
            }
            set {
                int[] row_indices = Indices(rows), column_indices = Indices(columns);
                if (!ValidIndices(row_indices, Rows) || !ValidIndices(column_indices, Columns) ||
                    value is null || value.Shape != (row_indices.Length, column_indices.Length)) {
                    throw new ArgumentException("The selection and the assigned matrix must have matching nonempty shapes.", nameof(value));
                }

                Interval[,] source = ReferenceEquals(this, value) ? value.ToArray() : value.elements;
                for (int i = 0; i < row_indices.Length; i++) {
                    for (int j = 0; j < column_indices.Length; j++) {
                        elements[row_indices[i], column_indices[j]] = source[i, j];
                    }
                }
            }
        }

        public Vector this[Index row, Range columns] {
            get => ReadLine(row.GetOffset(Rows), columns, horizontal: true);
            set => WriteLine(row.GetOffset(Rows), columns, value, horizontal: true);
        }

        public Vector this[Range rows, Index column] {
            get => ReadLine(column.GetOffset(Columns), rows, horizontal: false);
            set => WriteLine(column.GetOffset(Columns), rows, value, horizontal: false);
        }

        public Vector Horizontal(int row) => ReadLine(row, .., horizontal: true);

        public Vector Vertical(int column) => ReadLine(column, .., horizontal: false);

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public Vector[] Horizontals => Enumerable.Range(0, Rows).Select(Horizontal).ToArray();

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public Vector[] Verticals => Enumerable.Range(0, Columns).Select(Vertical).ToArray();

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public Interval[] Diagonals {
            get {
                Interval[] result = new Interval[int.Min(Rows, Columns)];
                for (int i = 0; i < result.Length; i++) {
                    result[i] = elements[i, i];
                }
                return result;
            }
        }

        public static Vector Flatten(Matrix matrix) {
            if (matrix.elements.Length == 0) {
                return Vector.Invalid;
            }

            Interval[] result = new Interval[matrix.elements.Length];
            int i = 0;
            foreach (Interval value in matrix.elements) {
                result[i++] = value;
            }
            return new(result, copy: false);
        }

        private Vector ReadLine(int index, Range range, bool horizontal) {
            if ((uint)index >= (uint)(horizontal ? Rows : Columns) ||
                !TryGetRange(range, horizontal ? Columns : Rows, out int start, out int length)) {
                return Vector.Invalid;
            }

            Interval[] result = new Interval[length];
            for (int i = 0; i < length; i++) {
                result[i] = horizontal ? elements[index, start + i] : elements[start + i, index];
            }
            return new(result, copy: false);
        }

        private void WriteLine(int index, Range range, Vector value, bool horizontal) {
            if ((uint)index >= (uint)(horizontal ? Rows : Columns) ||
                !TryGetRange(range, horizontal ? Columns : Rows, out int start, out int length) ||
                value is null || value.Dim != length) {
                throw new ArgumentException("The selection and the assigned vector must have matching nonempty lengths.", nameof(value));
            }

            for (int i = 0; i < length; i++) {
                elements[horizontal ? index : start + i, horizontal ? start + i : index] = value[i];
            }
        }

        private static int[] Indices(IEnumerable<int> indices) => indices as int[] ?? indices.ToArray();

        private static bool ValidIndices(int[] indices, int size) {
            foreach (int index in indices) {
                if ((uint)index >= (uint)size) {
                    return false;
                }
            }
            return indices.Length > 0;
        }

        private static int[] RangeIndices(Range range, int size) => TryGetRange(range, size, out int start, out int length)
            ? Enumerable.Range(start, length).ToArray()
            : [];

        private static bool TryGetRange(Range range, int size, out int start, out int length) {
            start = range.Start.GetOffset(size);
            int end = range.End.GetOffset(size);
            length = end - start;
            return start >= 0 && end <= size && end > start;
        }
    }
}
