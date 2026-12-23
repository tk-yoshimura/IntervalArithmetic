namespace IntervalArithmetic.Algebra {
    public sealed partial class Vector {
        public static implicit operator Vector((Func<Interval, Interval> Function, Vector Input) map) =>
            Func(map.Function, map.Input);

        public static implicit operator Vector((Func<Interval, Interval, Interval> Function, (Vector First, Vector Second) Inputs) map) =>
            Func(map.Function, map.Inputs.First, map.Inputs.Second);

        public static implicit operator Vector((Func<Interval, Interval, Interval, Interval> Function, (Vector First, Vector Second, Vector Third) Inputs) map) =>
            Func(map.Function, map.Inputs.First, map.Inputs.Second, map.Inputs.Third);

        public static implicit operator Vector((Func<Interval, Interval, Interval, Interval, Interval> Function, (Vector First, Vector Second, Vector Third, Vector Fourth) Inputs) map) =>
            Func(map.Function, map.Inputs.First, map.Inputs.Second, map.Inputs.Third, map.Inputs.Fourth);

        /// <summary>Applies a function to each element of a valid vector.</summary>
        public static Vector Func(Func<Interval, Interval> function, Vector vector) {
            if (!vector.IsValid) {
                return Invalid;
            }

            Interval[] result = new Interval[vector.Dim];
            for (int i = 0; i < result.Length; i++) {
                result[i] = function(vector.elements[i]) ?? Interval.Invalid;
            }
            return new(result, copy: false);
        }

        /// <summary>Applies a function to corresponding elements of two valid vectors.</summary>
        public static Vector Func(Func<Interval, Interval, Interval> function, Vector first, Vector second) =>
            Zip(first, second, (a, b) => function(a, b) ?? Interval.Invalid);

        /// <summary>Applies a function to corresponding elements of three valid vectors.</summary>
        public static Vector Func(Func<Interval, Interval, Interval, Interval> function, Vector first, Vector second, Vector third) {
            if (first.Dim != second.Dim || first.Dim != third.Dim || !first.IsValid || !second.IsValid || !third.IsValid) {
                return Invalid;
            }

            Interval[] result = new Interval[first.Dim];
            for (int i = 0; i < result.Length; i++) {
                result[i] = function(first.elements[i], second.elements[i], third.elements[i]) ?? Interval.Invalid;
            }
            return new(result, copy: false);
        }

        /// <summary>Applies a function to corresponding elements of four valid vectors.</summary>
        public static Vector Func(Func<Interval, Interval, Interval, Interval, Interval> function, Vector first, Vector second, Vector third, Vector fourth) {
            if (first.Dim != second.Dim || first.Dim != third.Dim || first.Dim != fourth.Dim ||
                !first.IsValid || !second.IsValid || !third.IsValid || !fourth.IsValid) {
                return Invalid;
            }

            Interval[] result = new Interval[first.Dim];
            for (int i = 0; i < result.Length; i++) {
                result[i] = function(first.elements[i], second.elements[i], third.elements[i], fourth.elements[i]) ?? Interval.Invalid;
            }
            return new(result, copy: false);
        }
    }
}
