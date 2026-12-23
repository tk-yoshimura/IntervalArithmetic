using static IntervalArithmetic.Algebra.EntryArithmetic;

namespace IntervalArithmetic.Algebra {
    public sealed partial class Vector {
        public static Vector operator +(Vector vector) => vector.IsValid ? vector.Copy() : Invalid;

        public static Vector operator -(Vector vector) => vector * Interval.MinusOne;

        public static Vector operator +(Vector left, Vector right) => Zip(left, right, static (a, b) => a + b);

        public static Vector operator -(Vector left, Vector right) => Zip(left, right, static (a, b) => a - b);

        /// <summary>Multiplies the vectors element by element.</summary>
        public static Vector operator *(Vector left, Vector right) => Zip(left, right, MultiplyEntries);

        /// <summary>Divides the vectors element by element.</summary>
        public static Vector operator /(Vector left, Vector right) => Zip(left, right, DivideEntries);

        public static Vector operator +(Vector vector, Interval scalar) => Map(vector, scalar, static (x, s) => x + s);

        public static Vector operator +(Interval scalar, Vector vector) => vector + scalar;

        public static Vector operator -(Vector vector, Interval scalar) => Map(vector, scalar, static (x, s) => x - s);

        public static Vector operator -(Interval scalar, Vector vector) => Map(vector, scalar, static (x, s) => s - x);

        public static Vector operator *(Vector vector, Interval scalar) => Map(vector, scalar, MultiplyEntries);

        public static Vector operator *(Interval scalar, Vector vector) => vector * scalar;

        public static Vector operator /(Vector vector, Interval scalar) => Map(vector, scalar, DivideEntries);

        public static Vector operator /(Interval scalar, Vector vector) => Map(vector, scalar, static (x, s) => DivideEntries(s, x));

        /// <summary>Encloses the inner product of two vectors of the same dimension.</summary>
        public static Interval Dot(Vector left, Vector right) {
            if (ReferenceEquals(left, right)) {
                return left.SquareNorm;
            }
            if (left.Dim != right.Dim || !left.IsValid || !right.IsValid) {
                return Interval.Invalid;
            }

            Interval sum = Interval.Zero;
            for (int i = 0; i < left.Dim; i++) {
                sum = AddProduct(sum, left.elements[i], right.elements[i]);
            }

            return sum;
        }

        private static Vector Zip(Vector left, Vector right, Func<Interval, Interval, Interval> operation) {
            if (left.Dim != right.Dim || !left.IsValid || !right.IsValid) {
                return Invalid;
            }

            Interval[] result = new Interval[left.Dim];
            for (int i = 0; i < result.Length; i++) {
                result[i] = operation(left.elements[i], right.elements[i]);
            }

            return new(result, copy: false);
        }

        private static Vector Map(Vector vector, Interval scalar, Func<Interval, Interval, Interval> operation) {
            if (!vector.IsValid || !scalar.IsValid) {
                return Invalid;
            }

            Interval[] result = new Interval[vector.Dim];
            for (int i = 0; i < result.Length; i++) {
                result[i] = operation(vector.elements[i], scalar);
            }

            return new(result, copy: false);
        }
    }
}
