using IntervalArithmetic;
using IntervalArithmetic.Algebra;

namespace IntervalArithmeticTest {
    public partial class VectorTests {
        [TestMethod]
        public void ConcatAcceptsBothVectorsAndScalarIntervals() {
            Vector a = Exact(1d, 2d), b = Exact(3d, 4d);
            Vector joined = Vector.Concat(a, b);
            Assert.AreEqual(Exact(1d, 2d, 3d, 4d), joined);
            a[1] = Point(8d);
            Assert.AreEqual(Point(2d), joined[1]);

            Interval uncertain = Interval.FromBounds(-1d, 1d);
            Assert.AreEqual(new Vector(Point(9d), Point(3d), Point(4d), uncertain, (Interval)2d), Vector.Concat(9, b, uncertain, 2d));
            Assert.AreSame(Vector.Invalid, Vector.Concat(joined, Vector.Invalid));
            Assert.AreSame(Vector.Invalid, Vector.Concat(new object()));
            Assert.AreSame(Vector.Invalid, Vector.Concat());
        }
    }
}
