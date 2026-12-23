using IntervalArithmetic;
using IntervalArithmetic.Algebra;

namespace IntervalArithmeticTest {
    public partial class VectorTests {
        [TestMethod]
        public void CrossEnclosesThreeDimensionalProducts() {
            Vector a = Exact(1d, 2d, 3d), b = Exact(-3d, 4d, 5d);
            AssertEncloses(Vector.Cross(a, b), -2d, -14d, 10d);
            AssertEncloses(Vector.Cross(b, a), 2d, 14d, -10d);

            Vector uncertain = new(Interval.FromBounds(-1d, 1d), Interval.FromBounds(-3d, -2d), Interval.FromBounds(4d, 6d));
            Vector cross = Vector.Cross(Exact(1d, 0d, 0d), uncertain);
            Assert.AreEqual(Interval.Zero, cross[0]);
            AssertEncloses(cross[1], -6d, -4d);
            AssertEncloses(cross[2], -3d, -2d);
            Assert.AreEqual(Vector.Zero(3), Vector.Cross(uncertain, uncertain));
            Assert.AreSame(Vector.Invalid, Vector.Cross(a, Vector.Zero(1)));
            Assert.AreSame(Vector.Invalid, Vector.Cross(Vector.Zero(4), b));
        }

        [TestMethod]
        public void PolynomialUsesAscendingIntervalCoefficients() {
            Vector coefficients = Exact(1d, 2d, 3d);
            AssertEncloses(Vector.Polynomial(Exact(-1d, 2d), coefficients), 2d, 17d);
            AssertEncloses(Vector.Polynomial(Interval.FromBounds(1d, 2d), coefficients), 6d, 17d);
            Vector uncertain = new(Interval.FromBounds(2d, 3d), Point(1d));
            AssertEncloses(Vector.Polynomial(Point(-1d), uncertain), 1d, 2d);
            Assert.AreSame(Interval.Invalid, Vector.Polynomial(Point(2d), Vector.Invalid));
            Assert.AreSame(Vector.Invalid, Vector.Polynomial(Vector.Invalid, coefficients));
        }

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
