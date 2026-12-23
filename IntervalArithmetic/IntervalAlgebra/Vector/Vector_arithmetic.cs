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

        /// <summary>Encloses the cross product of two three-dimensional vectors.</summary>
        public static Vector Cross(Vector left, Vector right) {
            if (left.Dim != 3 || right.Dim != 3 || !left.IsValid || !right.IsValid) {
                return Invalid;
            }
            if (ReferenceEquals(left, right)) {
                return Zero(3);
            }

            return new(
                SubtractProduct(MultiplyEntries(left.Y, right.Z), left.Z, right.Y),
                SubtractProduct(MultiplyEntries(left.Z, right.X), left.X, right.Z),
                SubtractProduct(MultiplyEntries(left.X, right.Y), left.Y, right.X));
        }

        /// <summary>Evaluates an interval polynomial with coefficients in ascending degree order.</summary>
        public static Interval Polynomial(Interval x, Vector coefficients) =>
            x.IsValid && coefficients.IsValid ? EvaluatePolynomial(x, coefficients.elements) : Interval.Invalid;

        /// <summary>Evaluates an interval polynomial at each component of a vector.</summary>
        public static Vector Polynomial(Vector x, Vector coefficients) {
            if (!x.IsValid || !coefficients.IsValid) {
                return Invalid;
            }

            Interval[] result = new Interval[x.Dim];
            for (int i = 0; i < result.Length; i++) {
                result[i] = EvaluatePolynomial(x.elements[i], coefficients.elements);
            }
            return new(result, copy: false);
        }

        private static Interval EvaluatePolynomial(Interval x, Interval[] coefficients) {
            Interval result = coefficients[^1];
            for (int i = coefficients.Length - 2; i >= 0; i--) {
                result = AddProduct(coefficients[i], x, result);
            }
            return result;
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
