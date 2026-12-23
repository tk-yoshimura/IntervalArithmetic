namespace IntervalArithmetic.Algebra {
    public sealed partial class Vector {
        /// <summary>Creates flattened Cartesian coordinates with x varying fastest.</summary>
        public static (Vector X, Vector Y) MeshGrid(Vector x, Vector y) {
            Vector[] grid = CreateMeshGrid(x, y);
            return (grid[0], grid[1]);
        }

        /// <summary>Creates flattened Cartesian coordinates with x varying fastest and z varying slowest.</summary>
        public static (Vector X, Vector Y, Vector Z) MeshGrid(Vector x, Vector y, Vector z) {
            Vector[] grid = CreateMeshGrid(x, y, z);
            return (grid[0], grid[1], grid[2]);
        }

        /// <summary>Creates flattened Cartesian coordinates with x varying fastest and w varying slowest.</summary>
        public static (Vector X, Vector Y, Vector Z, Vector W) MeshGrid(Vector x, Vector y, Vector z, Vector w) {
            Vector[] grid = CreateMeshGrid(x, y, z, w);
            return (grid[0], grid[1], grid[2], grid[3]);
        }

        private static Vector[] CreateMeshGrid(params Vector[] axes) {
            Vector[] result = new Vector[axes.Length];
            int length = 1;
            foreach (Vector axis in axes) {
                if (axis is null || !axis.IsValid || axis.Dim > Array.MaxLength / length) {
                    Array.Fill(result, Invalid);
                    return result;
                }
                length *= axis.Dim;
            }

            int repeat = 1;
            for (int i = 0; i < axes.Length; i++) {
                Interval[] values = new Interval[length];
                for (int offset = 0; offset < values.Length;) {
                    foreach (Interval value in axes[i].elements) {
                        values.AsSpan(offset, repeat).Fill(value);
                        offset += repeat;
                    }
                }
                result[i] = new(values, copy: false);
                repeat *= axes[i].Dim;
            }
            return result;
        }
    }
}
