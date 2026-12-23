using DoubleDouble;

namespace IntervalArithmetic.Algebra {
    public sealed partial class Vector {
        /// <summary>Copies the supplied interval elements.</summary>
        public Vector(params Interval[] elements) : this(ConvertElements(elements, static value => value ?? Interval.Invalid), copy: false) { }

        /// <summary>Converts each double-double element using the scalar interval conversion.</summary>
        public Vector(ddouble[] elements) : this(ConvertElements(elements, static value => value), copy: false) { }

        /// <summary>Converts each double element using the scalar interval conversion.</summary>
        public Vector(double[] elements) : this(ConvertElements(elements, static value => value), copy: false) { }

        internal Vector(Interval[] elements, bool copy) => this.elements = copy ? (Interval[])elements.Clone() : elements;

        private static Interval[] ConvertElements<T>(T[] elements, Func<T, Interval> convert) {
            ArgumentNullException.ThrowIfNull(elements);
            Interval[] result = new Interval[elements.Length];
            for (int i = 0; i < result.Length; i++) {
                result[i] = convert(elements[i]);
            }

            return result;
        }

        public static implicit operator Vector(Interval[] elements) => new(elements);

        public static implicit operator Vector(ddouble[] elements) => new(elements);

        public static implicit operator Vector(double[] elements) => new(elements);

        public static implicit operator Interval[](Vector vector) => vector.ToArray();

        public static Vector Zero(int size) => Fill(size, Interval.Zero);

        public static Vector Fill(int size, Interval value) {
            if (size <= 0 || !value.IsValid) {
                return Invalid;
            }

            Interval[] result = new Interval[size];
            Array.Fill(result, value);
            return new(result, copy: false);
        }
    }
}
