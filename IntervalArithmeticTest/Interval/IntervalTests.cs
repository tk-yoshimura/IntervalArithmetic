using DoubleDouble;
using IntervalArithmetic;

namespace IntervalArithmeticTest {
    [TestClass]
    public partial class IntervalTests {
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
        public void IsValidDistinguishesInvalidAndUnboundedIntervals() {
            Assert.IsTrue(Point(0d).IsValid);
            Assert.IsTrue(Interval.FromBounds(ddouble.NegativeInfinity, ddouble.PositiveInfinity).IsValid);
            Assert.IsFalse(new UncheckedInterval(2d, 1d).IsValid);
            Assert.IsFalse(new UncheckedInterval(ddouble.PositiveInfinity, ddouble.PositiveInfinity).IsValid);

            AssertInvalid(Interval.Invalid);
            AssertMidpointError(Interval.Invalid, ddouble.NaN, ddouble.NaN);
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

        private sealed class UncheckedInterval(ddouble lower, ddouble upper) : Interval(lower, upper);
    }
}
