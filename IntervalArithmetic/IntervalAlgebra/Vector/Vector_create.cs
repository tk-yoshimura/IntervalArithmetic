using DoubleDouble;

namespace IntervalArithmetic.Algebra {
    public sealed partial class Vector {
        /// <summary>Copies the supplied interval elements.</summary>
        public Vector(params Interval[] elements) : this(ConvertElements(elements, static value => value ?? Interval.Invalid), copy: false) { }

        /// <summary>Converts each double-double element using the scalar interval conversion.</summary>
        public Vector(ddouble[] elements) : this(ConvertElements(elements, static value => value), copy: false) { }

        /// <summary>Converts each double element using the scalar interval conversion.</summary>
        public Vector(double[] elements) : this(ConvertElements(elements, static value => value), copy: false) { }

        public Vector(IEnumerable<Interval> elements) : this(elements.Select(static value => value ?? Interval.Invalid).ToArray(), copy: false) { }

        public Vector(IEnumerable<ddouble> elements) : this(elements.Select(static value => (Interval)value).ToArray(), copy: false) { }

        public Vector(IEnumerable<double> elements) : this(elements.Select(static value => (Interval)value).ToArray(), copy: false) { }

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

        /// <summary>Copies the midpoints as double-double values. Unbounded or invalid entries give NaN.</summary>
        public static explicit operator ddouble[](Vector vector) => Array.ConvertAll(vector.elements, static value => value.Midpoint);

        /// <summary>Copies the midpoints rounded to double. Unbounded or invalid entries give NaN.</summary>
        public static explicit operator double[](Vector vector) => Array.ConvertAll(vector.elements, static value => (double)value.Midpoint);

        public static Vector Zero(int size) => Fill(size, Interval.Zero);

        public static Vector Fill(int size, Interval value) {
            if (size <= 0 || !value.IsValid) {
                return Invalid;
            }

            Interval[] result = new Interval[size];
            Array.Fill(result, value);
            return new(result, copy: false);
        }

        /// <summary>Creates a vector of exact integers from zero up to but excluding size.</summary>
        public static Vector Arange(int size) => Arange(0, size);

        /// <summary>Creates a vector of exact integers from start up to but excluding stop.</summary>
        public static Vector Arange(int start, int stop) {
            long count = (long)stop - start;
            if (count <= 0 || count > Array.MaxLength) {
                return Invalid;
            }

            Interval[] result = new Interval[(int)count];
            for (int i = 0; i < result.Length; i++) {
                result[i] = Interval.FromExact(start + i);
            }
            return new(result, copy: false);
        }
    }
}
