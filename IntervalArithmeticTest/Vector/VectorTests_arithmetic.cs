using IntervalArithmetic;
using IntervalArithmetic.Algebra;

namespace IntervalArithmeticTest {
    public partial class VectorTests {
        [TestMethod]
        public void ElementwiseAndScalarOperatorsRespectOperandOrder() {
            Vector a = Exact(2d, -2d, 8d), b = Exact(1d, 2d, 4d);
            Interval scalar = Point(2d);

            Assert.AreEqual(Exact(3d, 0d, 12d), a + b);
            Assert.AreEqual(Exact(1d, -4d, 4d), a - b);
            Assert.AreEqual(Exact(-2d, 2d, -8d), -a);
            Assert.AreEqual(Exact(4d, 0d, 10d), scalar + a);
            Assert.AreEqual(Exact(0d, 4d, -6d), scalar - a);
            Assert.AreEqual(Exact(0d, -4d, 6d), a - scalar);
            AssertEncloses(scalar * a, 4d, -4d, 16d);
            AssertEncloses(a * b, 2d, -4d, 32d);
            AssertEncloses(a / b, 2d, -1d, 2d);
            AssertEncloses(a / scalar, 1d, -1d, 4d);
            AssertEncloses(scalar / a, 1d, -1d, 0.25d);
        }

        [TestMethod]
        public void DotEnclosesProductsOfMixedSignIntervals() {
            Vector a = new(Interval.FromBounds(-2d, 3d), Interval.FromBounds(4d, 5d));
            Vector b = new(Interval.FromBounds(-1d, 2d), Interval.FromBounds(1d, 2d));

            AssertEncloses(Vector.Dot(a, b), 0d, 16d);
            AssertEncloses(Vector.Dot(a, a), 16d, 34d);
            Assert.AreEqual(a.SquareNorm, Vector.Dot(a, a));
        }

        [TestMethod]
        public void InvalidOperandsAndZeroDivisorsPropagate() {
            Vector a = Exact(1d, 2d), b = Exact(3d);
            Assert.AreSame(Vector.Invalid, a + b);
            Assert.AreSame(Vector.Invalid, a * b);
            Assert.AreSame(Vector.Invalid, a + Vector.Invalid);
            Assert.AreSame(Interval.Invalid, Vector.Dot(a, b));
            Assert.AreSame(Interval.Invalid, Vector.Dot(a, Vector.Invalid));

            Vector divisor = new(Interval.FromBounds(-1d, 1d), Interval.One);
            Vector result = a / divisor;
            Assert.IsFalse(result.IsValid);
            Assert.AreEqual(2, result.Dim);
            Assert.AreSame(Interval.Invalid, result[0]);
            Assert.AreEqual(Point(2d), result[1]);
        }
    }
}
