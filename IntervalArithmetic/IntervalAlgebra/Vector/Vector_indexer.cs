using System.Diagnostics;

namespace IntervalArithmetic.Algebra {
    public sealed partial class Vector {
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public Interval X {
            get => Dim > 0 ? elements[0] : Interval.Invalid;
            set => this[0] = value;
        }

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public Interval Y {
            get => Dim > 1 ? elements[1] : Interval.Invalid;
            set => this[1] = value;
        }

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public Interval Z {
            get => Dim > 2 ? elements[2] : Interval.Invalid;
            set => this[2] = value;
        }

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public Interval W {
            get => Dim > 3 ? elements[3] : Interval.Invalid;
            set => this[3] = value;
        }

        public Vector this[Range range] {
            get => TryGetRange(range, out int start, out int length)
                ? new(elements.AsSpan(start, length).ToArray(), copy: false)
                : Invalid;
            set {
                if (!TryGetRange(range, out int start, out int length) || value is null || value.Dim != length) {
                    throw new ArgumentException("The selection and the assigned vector must have matching nonempty lengths.", nameof(value));
                }
                value.elements.AsSpan().CopyTo(elements.AsSpan(start, length));
            }
        }

        public Vector this[IEnumerable<int> indices] {
            get {
                int[] indexes = indices as int[] ?? indices.ToArray();
                if (!ValidIndices(indexes)) {
                    return Invalid;
                }

                Interval[] result = new Interval[indexes.Length];
                for (int i = 0; i < result.Length; i++) {
                    result[i] = elements[indexes[i]];
                }
                return new(result, copy: false);
            }
            set {
                int[] indexes = indices as int[] ?? indices.ToArray();
                if (!ValidIndices(indexes) || value is null || value.Dim != indexes.Length) {
                    throw new ArgumentException("The selection and the assigned vector must have matching nonempty lengths.", nameof(value));
                }

                Interval[] source = ReferenceEquals(this, value) ? value.ToArray() : value.elements;
                for (int i = 0; i < indexes.Length; i++) {
                    elements[indexes[i]] = source[i];
                }
            }
        }

        private bool TryGetRange(Range range, out int start, out int length) {
            start = range.Start.GetOffset(Dim);
            int end = range.End.GetOffset(Dim);
            bool valid = start >= 0 && end <= Dim && end > start;
            length = valid ? end - start : 0;
            return valid;
        }

        private bool ValidIndices(int[] indices) {
            foreach (int index in indices) {
                if ((uint)index >= (uint)Dim) {
                    return false;
                }
            }
            return indices.Length > 0;
        }
    }
}
