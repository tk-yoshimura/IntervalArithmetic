namespace IntervalArithmetic.Algebra {
    public sealed partial class Vector {
        public static implicit operator Vector((Interval x, Interval y) value) =>
            new(value.x, value.y);

        public void Deconstruct(out Interval x, out Interval y) {
            if (Dim != 2) {
                x = y = Interval.Invalid;
                return;
            }
            (x, y) = (elements[0], elements[1]);
        }

        public static implicit operator Vector((Interval x, Interval y, Interval z) value) =>
            new(value.x, value.y, value.z);

        public void Deconstruct(out Interval x, out Interval y, out Interval z) {
            if (Dim != 3) {
                x = y = z = Interval.Invalid;
                return;
            }
            (x, y, z) = (elements[0], elements[1], elements[2]);
        }

        public static implicit operator Vector((Interval x, Interval y, Interval z, Interval w) value) =>
            new(value.x, value.y, value.z, value.w);

        public void Deconstruct(out Interval x, out Interval y, out Interval z, out Interval w) {
            if (Dim != 4) {
                x = y = z = w = Interval.Invalid;
                return;
            }
            (x, y, z, w) = (elements[0], elements[1], elements[2], elements[3]);
        }

        public static implicit operator Vector((Interval e0, Interval e1, Interval e2, Interval e3, Interval e4) value) =>
            new(value.e0, value.e1, value.e2, value.e3, value.e4);

        public void Deconstruct(out Interval e0, out Interval e1, out Interval e2, out Interval e3, out Interval e4) {
            if (Dim != 5) {
                e0 = e1 = e2 = e3 = e4 = Interval.Invalid;
                return;
            }
            (e0, e1, e2, e3, e4) = (elements[0], elements[1], elements[2], elements[3], elements[4]);
        }

        public static implicit operator Vector((Interval e0, Interval e1, Interval e2, Interval e3, Interval e4, Interval e5) value) =>
            new(value.e0, value.e1, value.e2, value.e3, value.e4, value.e5);

        public void Deconstruct(out Interval e0, out Interval e1, out Interval e2, out Interval e3, out Interval e4, out Interval e5) {
            if (Dim != 6) {
                e0 = e1 = e2 = e3 = e4 = e5 = Interval.Invalid;
                return;
            }
            (e0, e1, e2, e3, e4, e5) = (elements[0], elements[1], elements[2], elements[3], elements[4], elements[5]);
        }

        public static implicit operator Vector((Interval e0, Interval e1, Interval e2, Interval e3, Interval e4, Interval e5, Interval e6) value) =>
            new(value.e0, value.e1, value.e2, value.e3, value.e4, value.e5, value.e6);

        public void Deconstruct(out Interval e0, out Interval e1, out Interval e2, out Interval e3, out Interval e4, out Interval e5, out Interval e6) {
            if (Dim != 7) {
                e0 = e1 = e2 = e3 = e4 = e5 = e6 = Interval.Invalid;
                return;
            }
            (e0, e1, e2, e3, e4, e5, e6) = (elements[0], elements[1], elements[2], elements[3], elements[4], elements[5], elements[6]);
        }

        public static implicit operator Vector((Interval e0, Interval e1, Interval e2, Interval e3, Interval e4, Interval e5, Interval e6, Interval e7) value) =>
            new(value.e0, value.e1, value.e2, value.e3, value.e4, value.e5, value.e6, value.e7);

        public void Deconstruct(out Interval e0, out Interval e1, out Interval e2, out Interval e3, out Interval e4, out Interval e5, out Interval e6, out Interval e7) {
            if (Dim != 8) {
                e0 = e1 = e2 = e3 = e4 = e5 = e6 = e7 = Interval.Invalid;
                return;
            }
            (e0, e1, e2, e3, e4, e5, e6, e7) = (elements[0], elements[1], elements[2], elements[3], elements[4], elements[5], elements[6], elements[7]);
        }
    }
}
