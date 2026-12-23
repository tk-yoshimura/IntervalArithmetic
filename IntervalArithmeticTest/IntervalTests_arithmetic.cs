using DoubleDouble;
using IntervalArithmetic;

namespace IntervalArithmeticTest {
    public partial class IntervalTests {
        [TestMethod]
        public void OperatorsSelectBoundsForMixedSigns() {
            Interval a = Interval.FromBounds(-2d, 3d);
            Interval b = Interval.FromBounds(2d, 4d);
            Interval c = Interval.FromBounds(-4d, -2d);

            AssertBounds(a + b, 0d, 7d);
            AssertBounds(a - b, -6d, 1d);
            AssertEncloses(a * b, -8d, 12d);
            AssertEncloses(b * a, -8d, 12d);
            AssertEncloses(a * c, -12d, 8d);
            AssertEncloses(c * a, -12d, 8d);
            AssertEncloses(a * a, -6d, 9d);
            AssertEncloses(a / b, -1d, 1.5d);
            AssertEncloses(a / c, -1.5d, 1d);
            AssertEncloses(b / c, -2d, -0.5d);
            AssertBounds(-a, -3d, 2d);
        }

        [TestMethod]
        public void RoundingPreservesSmallResidualsAndEnclosesInexactValues() {
            double epsilon = double.Epsilon;
            ddouble aboveOne = (ddouble)1d + epsilon;

            AssertBounds(Point(aboveOne) - Point(1d), epsilon, epsilon);
            AssertEncloses(Point(aboveOne) * Point(aboveOne), (ddouble)1d + 2d * epsilon, (ddouble)1d + 3d * epsilon);

            double third = 1d / 3d;
            double residual = double.ScaleB(third, -54);
            ddouble lower = (ddouble)third + residual;
            ddouble upper = (ddouble)third + double.BitIncrement(residual);
            AssertEncloses(Point(1d) / Point(3d), lower, upper);
            AssertEncloses(Point(epsilon) / Point(3d * epsilon), lower, upper);
        }

        [TestMethod]
        public void RoundingHandlesOverflowAndUnderflow() {
            AssertBounds(Point(ddouble.MaxValue) + Point(ddouble.MaxValue), ddouble.MaxValue, ddouble.PositiveInfinity);
            AssertBounds(Point(ddouble.MaxValue) + Point(double.ScaleB(1d, 917)), ddouble.MaxValue, ddouble.PositiveInfinity);
            AssertBounds(Point(ddouble.MinValue) * Point(2d), ddouble.NegativeInfinity, ddouble.MinValue);
            AssertEncloses(Point(double.Epsilon) / Point(2d), 0d, double.Epsilon);
            AssertEncloses(Point(-double.Epsilon) * Point(0.5d), -double.Epsilon, 0d);
        }

        [TestMethod]
        public void UnboundedIntervalsAndZeroDivisors() {
            Interval unbounded = Interval.FromBounds(ddouble.NegativeInfinity, ddouble.PositiveInfinity);
            Interval positive = Interval.FromBounds(2d, ddouble.PositiveInfinity);

            AssertBounds(Point(0d) * unbounded, 0d, 0d);
            AssertBounds(positive / positive, 0d, ddouble.PositiveInfinity);
            AssertInvalid(Point(1d) / Interval.FromBounds(-1d, 1d));
            AssertInvalid(Point(1d) / Interval.FromBounds(0d, 1d));
            AssertInvalid(Point(1d) / Interval.FromBounds(-1d, 0d));
            AssertInvalid(Point(0d) / Point(0d));
        }

        [TestMethod]
        public void InvalidOperandsPropagateThroughArithmetic() {
            Interval invalid = Interval.Invalid;
            Interval zero = Point(0d), one = Point(1d);

            AssertInvalid(+invalid);
            AssertInvalid(-invalid);
            AssertInvalid(invalid + one);
            AssertInvalid(one - invalid);
            AssertInvalid(zero * invalid);
            AssertInvalid(invalid * zero);
            AssertInvalid(invalid / one);
            AssertInvalid(one / invalid);
        }
    }
}
