using static IntervalArithmetic.Algebra.EntryArithmetic;

namespace IntervalArithmetic.Algebra {
    public sealed partial class Vector {
        public static Vector Concat() => Invalid;

        /// <summary>Concatenates vectors into a new vector.</summary>
        public static Vector Concat(params Vector[] blocks) {
            long length = 0;
            foreach (Vector block in blocks) {
                if (block is null || !block.IsValid) {
                    return Invalid;
                }
                length += block.Dim;
                if (length > Array.MaxLength) {
                    return Invalid;
                }
            }
            if (length == 0) {
                return Invalid;
            }

            Interval[] result = new Interval[(int)length];
            int offset = 0;
            foreach (Vector block in blocks) {
                block.elements.CopyTo(result, offset);
                offset += block.Dim;
            }
            return new(result, copy: false);
        }

        /// <summary>Concatenates vectors and scalar values into a new vector.</summary>
        public static Vector Concat(params object?[] blocks) {
            List<Interval> result = new();
            foreach (object? block in blocks) {
                if (block is Vector vector) {
                    if (!vector.IsValid || vector.Dim > Array.MaxLength - result.Count) {
                        return Invalid;
                    }
                    result.AddRange(vector.elements);
                }
                else {
                    Interval value = ConvertScalar(block);
                    if (!value.IsValid || result.Count == Array.MaxLength) {
                        return Invalid;
                    }
                    result.Add(value);
                }
            }
            return result.Count > 0 ? new(result.ToArray(), copy: false) : Invalid;
        }
    }
}
