using DoubleDouble;
using IntervalArithmetic;
using IntervalArithmetic.Algebra;

namespace IntervalArithmeticTest {
    public partial class VectorTests {
        [TestMethod]
        public void DistancesAndNormalizationEncloseTheirRanges() {
            Vector a = Exact(1d, 2d), b = Exact(4d, 6d);
            AssertEncloses(Vector.Distance(a, b), 5d, 5d);
            AssertEncloses(Vector.SquareDistance(a, b), 25d, 25d);
            Vector normalized = Exact(3d, 4d).Normal;
            ddouble three_fifths = 3d / (ddouble)5d, four_fifths = 4d / (ddouble)5d;
            AssertEncloses(normalized[0], three_fifths, three_fifths);
            AssertEncloses(normalized[1], four_fifths, four_fifths);

            Vector shifted = new(Interval.FromBounds(2d, 3d), Point(0d));
            AssertEncloses(Vector.Distance(shifted, Exact(1d, 0d)), 1d, 2d);
            Assert.AreEqual(Interval.Zero, Vector.Distance(shifted, shifted));
            Assert.AreSame(Interval.Invalid, Vector.Distance(a, Vector.Zero(1)));
            Assert.AreSame(Vector.Invalid, new Vector(Interval.FromBounds(-1d, 1d), Interval.Zero).Normal);
            Assert.AreSame(Vector.Invalid, Vector.Zero(3).Normal);
            Assert.AreEqual(Exact(-1d), new Vector(Interval.FromBounds(-3d, -1d)).Normal);
        }

        [TestMethod]
        public void NormalizationStillWorksWhenLengthExceedsTheFiniteRange() {
            ddouble component = ddouble.Rcp(ddouble.Sqrt2);
            foreach (double magnitude in new[] { double.MaxValue, double.Epsilon }) {
                Vector value = Exact(magnitude, magnitude);
                Vector normalized = value.Normal;
                Assert.IsTrue(normalized.IsValid);
                AssertEncloses(normalized[0], component, component);
                AssertEncloses(normalized[1], component, component);
            }
        }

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
