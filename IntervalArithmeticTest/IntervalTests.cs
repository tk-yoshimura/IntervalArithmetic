using DoubleDouble;
using IntervalArithmetic;

namespace IntervalArithmeticTest {
    [TestClass]
    public class IntervalTests {
        [TestMethod]
        public void FactoriesPreserveExactBoundsAndValidateInputs() {
            AssertBounds(Interval.FromBounds(2d, 5d), 2d, 5d);
            AssertBounds(Interval.FromCenterError(2d, 3d), -1d, 5d);
            AssertBounds(Interval.FromCenterError(2d, 0d), 2d, 2d);
            AssertBounds(Interval.FromCenterError(0d, ddouble.PositiveInfinity), ddouble.NegativeInfinity, ddouble.PositiveInfinity);

            Assert.ThrowsExactly<ArgumentException>(() => Interval.FromBounds(2d, 1d));
            Assert.ThrowsExactly<ArgumentException>(() => Interval.FromBounds(ddouble.NaN, 1d));
            Assert.ThrowsExactly<ArgumentException>(() => Interval.FromBounds(ddouble.PositiveInfinity, ddouble.PositiveInfinity));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Interval.FromCenterError(1d, -1d));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Interval.FromCenterError(1d, ddouble.NaN));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Interval.FromCenterError(ddouble.PositiveInfinity, 1d));

            AssertBounds(new UncheckedInterval(2d, 1d), 2d, 1d);
        }

        [TestMethod]
        public void FromExactCreatesAZeroWidthInterval() {
            Interval pi = Interval.FromExact(ddouble.Pi);
            AssertBounds(pi, ddouble.Pi, ddouble.Pi);
            AssertMidpointError(pi, ddouble.Pi, ddouble.Zero);
            AssertBounds(Interval.FromExact(double.Epsilon), double.Epsilon, double.Epsilon);

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Interval.FromExact(ddouble.NaN));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Interval.FromExact(ddouble.NegativeInfinity));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Interval.FromExact(ddouble.PositiveInfinity));
        }

        [TestMethod]
        public void MidpointAndErrorHandleLargeTinyAndUnboundedIntervals() {
            Interval ordinary = Interval.FromBounds(2d, 5d);
            AssertMidpointError(ordinary, 3.5d, 1.5d);

            Interval point = Point(ddouble.MaxValue);
            AssertMidpointError(point, ddouble.MaxValue, ddouble.Zero);

            Interval large = Interval.FromBounds(double.ScaleB(1d, 1023), double.ScaleB(1.5d, 1023));
            AssertMidpointError(large, double.ScaleB(1.25d, 1023), double.ScaleB(1d, 1021));

            Interval wide = Interval.FromBounds(ddouble.MinValue, ddouble.MaxValue);
            AssertMidpointError(wide, ddouble.Zero, ddouble.MaxValue);

            Interval tiny = Interval.FromBounds(0d, double.Epsilon);
            AssertMidpointError(tiny, ddouble.Zero, double.Epsilon);

            Interval unbounded = Interval.FromBounds(0d, ddouble.PositiveInfinity);
            AssertMidpointError(unbounded, ddouble.NaN, ddouble.PositiveInfinity);
        }

        [TestMethod]
        public void ImplicitConversionsUseSourcePrecisionAndMinimumError() {
            ddouble value = -2d;
            Interval fromDDouble = value;
            Interval fromDouble = -2d;
            ddouble ddoubleError = double.ScaleB(1d, -99);
            ddouble doubleError = double.ScaleB(1d, -49);
            double minimumError = double.ScaleB(1d, -1000);

            AssertBounds(fromDDouble, value - ddoubleError, value + ddoubleError);
            AssertBounds(fromDouble, value - doubleError, value + doubleError);
            AssertBounds((ddouble)0d, -minimumError, minimumError);
            AssertBounds(0d, -minimumError, minimumError);

            AssertBounds((Interval)value, value - ddoubleError, value + ddoubleError);
            AssertBounds((Interval)(-2d), value - doubleError, value + doubleError);
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => (Interval)ddouble.NaN);
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => (Interval)double.PositiveInfinity);
        }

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
            Assert.ThrowsExactly<DivideByZeroException>(() => Point(1d) / Interval.FromBounds(-1d, 1d));
            Assert.ThrowsExactly<DivideByZeroException>(() => Point(1d) / Interval.FromBounds(0d, 1d));
            Assert.ThrowsExactly<DivideByZeroException>(() => Point(0d) / Point(0d));
        }

        private static Interval Point(ddouble value) => Interval.FromExact(value);

        private sealed class UncheckedInterval(ddouble lower, ddouble upper) : Interval(lower, upper);

        private static void AssertBounds(Interval interval, ddouble lower, ddouble upper) {
            Assert.AreEqual(lower, interval.Lower);
            Assert.AreEqual(upper, interval.Upper);
            Assert.AreEqual((lower, upper), interval.Bounds);
        }

        private static void AssertMidpointError(Interval interval, ddouble midpoint, ddouble error) {
            Assert.AreEqual(midpoint, interval.Midpoint);
            Assert.AreEqual(error, interval.Error);
            Assert.AreEqual((midpoint, error), interval.MidpointError);
        }

        private static void AssertEncloses(Interval interval, ddouble lower, ddouble upper) {
            Assert.IsLessThanOrEqualTo(lower, interval.Lower);
            Assert.IsGreaterThanOrEqualTo(upper, interval.Upper);
            ddouble tolerance = ddouble.Max(4d * double.Epsilon, ddouble.ScaleB(ddouble.Max(ddouble.Abs(lower), ddouble.Abs(upper)), -96));
            Assert.IsLessThanOrEqualTo(tolerance, lower - interval.Lower);
            Assert.IsLessThanOrEqualTo(tolerance, interval.Upper - upper);
        }
    }
}
