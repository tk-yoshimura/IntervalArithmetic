using DoubleDouble;
using IntervalArithmetic;
using IntervalArithmetic.Algebra;

namespace IntervalArithmeticTest {
    public partial class VectorTests {
        [TestMethod]
        public void AggregatesOperateOnBoundsAndScaleTheMeanBeforeSumming() {
            Vector vector = new(Interval.FromBounds(-2d, 3d), Interval.FromBounds(2d, 5d));
            AssertEncloses(vector.Sum, 0d, 8d);
            AssertEncloses(vector.Mean, 0d, 4d);
            Assert.AreEqual(Interval.FromBounds(-2d, 3d), vector.Min);
            Assert.AreEqual(Interval.FromBounds(2d, 5d), vector.Max);
            Assert.AreEqual(2, vector.MaxExponent);
            Assert.AreEqual(new Vector(Interval.FromBounds(-1d, 1.5d), Interval.FromBounds(1d, 2.5d)), Vector.ScaleB(vector, -1));

            ddouble large = ddouble.ScaleB(1d, 1023);
            AssertEncloses(Vector.Fill(4, Point(large)).Mean, large, large);
            Assert.AreEqual(Point(double.MaxValue), Vector.Fill(2, Point(double.MaxValue)).Mean);
            Assert.AreSame(Interval.Invalid, Vector.Invalid.Sum);
            Assert.AreSame(Interval.Invalid, Vector.Invalid.Min);
            Assert.AreEqual(int.MinValue + 1, Vector.Zero(2).MaxExponent);
        }

        [TestMethod]
        public void PredicatesAndEnumerationUseTheOriginalIntervals() {
            Vector vector = new(Interval.Zero, Interval.FromBounds(2d, ddouble.PositiveInfinity));
            Assert.AreEqual((1, vector[1]), vector.ElementAt(1));
            Assert.IsTrue(vector.IsInfinity);
            Assert.IsFalse(vector.IsFinite);
            Assert.IsTrue(Vector.Any(vector, Interval.IsZero));
            Assert.IsFalse(Vector.All(vector, Interval.IsZero));
            Assert.AreEqual(1L, Vector.Count(vector, Interval.IsZero));
            Assert.IsTrue(Vector.Zero(3).IsZero);
            Assert.IsFalse(Vector.Invalid.IsZero);
            Assert.IsFalse(Vector.Invalid.IsFinite);
        }
    }
}
