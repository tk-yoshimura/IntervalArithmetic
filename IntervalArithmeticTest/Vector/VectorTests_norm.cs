using DoubleDouble;
using IntervalArithmetic;
using IntervalArithmetic.Algebra;

namespace IntervalArithmeticTest {
    public partial class VectorTests {
        [TestMethod]
        public void NormUsesTheClosestAndFarthestMagnitudesOfEachComponent() {
            Vector value = new(Interval.FromBounds(-2d, 3d), Interval.FromBounds(-5d, -4d));
            AssertEncloses(value.SquareNorm, 16d, 34d);
            AssertEncloses(value.Norm, 4d, ddouble.Sqrt(34d));
            Assert.AreEqual(Interval.Zero, Vector.Zero(3).Norm);
            Assert.AreSame(Interval.Invalid, Vector.Invalid.Norm);

            Vector unbounded = new(Interval.FromBounds(2d, ddouble.PositiveInfinity), Interval.Zero);
            Assert.AreEqual(ddouble.PositiveInfinity, unbounded.Norm.Upper);
            Assert.IsLessThanOrEqualTo((ddouble)2d, unbounded.Norm.Lower);
            Assert.IsGreaterThan((ddouble)1.99d, unbounded.Norm.Lower);
        }

        [TestMethod]
        public void NormScalesBeforeSquaringAtExtremeMagnitudes() {
            ddouble huge = ddouble.Parse("1e308");
            Vector large = new(Point(huge), Point(huge));
            Assert.AreEqual(ddouble.PositiveInfinity, large.SquareNorm.Upper);
            AssertEncloses(large.Norm, huge * ddouble.Sqrt2, huge * ddouble.Sqrt2);

            ddouble tiny = double.ScaleB(1d, -1000);
            Vector small = new(Point(tiny), Point(tiny));
            ddouble expected = tiny * ddouble.Sqrt2;
            Interval norm = small.Norm;
            ddouble tolerance = ddouble.Max(4d * double.Epsilon, ddouble.ScaleB(expected, -88));
            AssertEncloses(norm, expected, expected);
            Assert.IsLessThanOrEqualTo(tolerance, expected - norm.Lower);
            Assert.IsLessThanOrEqualTo(tolerance, norm.Upper - expected);
        }
    }
}
