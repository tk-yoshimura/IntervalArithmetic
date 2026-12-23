using System.Collections;
using System.Diagnostics;

namespace IntervalArithmetic.Algebra {
    /// <summary>A vector with interval elements.</summary>
    [DebuggerDisplay("{ToString(),nq}")]
    public sealed partial class Vector : IEquatable<Vector>, ICloneable, IEnumerable<(int Index, Interval Value)> {
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        private readonly Interval[] elements;

        /// <summary>An invalid vector with no elements.</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public static Vector Invalid { get; } = new([], copy: false);

        public int Dim => elements.Length;

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public bool IsValid {
            get {
                if (Dim == 0) {
                    return false;
                }

                foreach (Interval value in elements) {
                    if (!value.IsValid) {
                        return false;
                    }
                }

                return true;
            }
        }

        public Interval this[int index] {
            get => elements[index];
            set => elements[index] = value ?? Interval.Invalid;
        }

        public Interval this[Index index] {
            get => this[index.GetOffset(Dim)];
            set => this[index.GetOffset(Dim)] = value;
        }

        /// <summary>Copies the elements into a row matrix.</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public Matrix Horizontal => ToMatrix(as_row: true);

        /// <summary>Copies the elements into a column matrix.</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public Matrix Vertical => ToMatrix(as_row: false);

        private Matrix ToMatrix(bool as_row) {
            if (!IsValid) {
                return Matrix.Invalid;
            }

            Matrix result = as_row ? Matrix.Zero(1, Dim) : Matrix.Zero(Dim, 1);
            for (int i = 0; i < Dim; i++) {
                result[as_row ? 0 : i, as_row ? i : 0] = elements[i];
            }

            return result;
        }

        public Interval[] ToArray() => (Interval[])elements.Clone();

        public Vector Copy() => new(elements, copy: true);

        public object Clone() => Copy();

        public IEnumerator<(int Index, Interval Value)> GetEnumerator() {
            for (int i = 0; i < Dim; i++) {
                yield return (i, elements[i]);
            }
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        public bool Equals(Vector? other) => ReferenceEquals(this, other) ||
            (other is not null && elements.AsSpan().SequenceEqual(other.elements));

        public override bool Equals(object? obj) => obj is Vector other && Equals(other);

        public override int GetHashCode() {
            HashCode hash = new();
            hash.Add(Dim);
            foreach (Interval value in elements) {
                hash.Add(value);
            }

            return hash.ToHashCode();
        }

        public static bool operator ==(Vector? left, Vector? right) => left is null ? right is null : left.Equals(right);

        public static bool operator !=(Vector? left, Vector? right) => !(left == right);
    }
}
