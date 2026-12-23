using IntervalArithmetic;
using IntervalArithmetic.Algebra;

namespace IntervalArithmeticTest {
    public partial class VectorTests {
        [TestMethod]
        public void SlicesReturnCopiesAndPreserveIndexOrder() {
            Vector vector = Exact(1d, 2d, 3d, 4d);
            Vector slice = vector[1..^1];
            Assert.AreEqual(Exact(2d, 3d), slice);
            slice[0] = Point(9d);
            Assert.AreEqual(Point(2d), vector.Y);

            IEnumerable<int> indexes = new[] { 3, 0, 3 }.Where(static i => i >= 0);
            Assert.AreEqual(Exact(4d, 1d, 4d), vector[indexes]);
            Assert.AreSame(Vector.Invalid, vector[^0..]);
            Assert.AreSame(Vector.Invalid, vector[new[] { 0, 4 }]);
            Assert.AreSame(Interval.Invalid, slice.Z);
        }

        [TestMethod]
        public void SliceAssignmentValidatesBeforeWritingAndHandlesSelfAssignment() {
            Vector vector = Exact(1d, 2d, 3d, 4d);
            vector[new[] { 3, 2, 1, 0 }] = vector;
            Assert.AreEqual(Exact(4d, 3d, 2d, 1d), vector);
            vector[1..^1] = Exact(5d, 6d);
            vector.W = Point(7d);
            Vector original = vector.Copy();
            Assert.AreEqual(Exact(4d, 5d, 6d, 7d), original);
            Assert.ThrowsExactly<ArgumentException>(() => vector[0..2] = Exact(0d));
            Assert.ThrowsExactly<ArgumentException>(() => vector[new[] { 0, 4 }] = Vector.Zero(2));
            Assert.AreEqual(original, vector);
        }
    }
}
