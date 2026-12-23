using DoubleDouble;
using IntervalArithmetic;

namespace IntervalArithmeticTest {
    public partial class IntervalTests {
        [TestMethod]
        public void AbsoluteValueAndExtremaSelectExactBounds() {
            Interval negative = Interval.FromBounds(-4d, -2d);
            Interval mixed = Interval.FromBounds(-3d, 5d);

            AssertBounds(Interval.Abs(negative), 2d, 4d);
            AssertBounds(Interval.Abs(mixed), 0d, 5d);
            AssertBounds(Interval.Min(negative, mixed), -4d, -2d);
            AssertBounds(Interval.Max(negative, mixed), -3d, 5d);
        }

        [TestMethod]
        public void PowersAndReciprocalsHandleSignsAndExtremeExponents() {
            Interval negative = Interval.FromBounds(-4d, -2d);
            Interval mixed = Interval.FromBounds(-3d, 2d);

            AssertEncloses(Interval.Rcp(negative), -0.5d, -0.25d);
            AssertEncloses(Interval.Square(mixed), 0d, 9d);
            AssertEncloses(Interval.Cube(mixed), -27d, 8d);
            AssertEncloses(Interval.Pow(negative, -2), 0.0625d, 0.25d);
            AssertEncloses(Interval.Pow(negative, -3), -0.125d, -0.015625d);
            AssertBounds(Interval.Pow(mixed, 0), 1d, 1d);
            AssertBounds(Interval.Pow(Point(-1d), long.MinValue), 1d, 1d);
            AssertBounds(Interval.Pow(Point(ddouble.MaxValue), 2), ddouble.MaxValue, ddouble.PositiveInfinity);

            Interval tiny = Interval.Pow(Point(2d), -1024);
            ddouble exact = double.ScaleB(1d, -1024);
            Assert.IsLessThanOrEqualTo(exact, tiny.Lower);
            Assert.IsGreaterThanOrEqualTo(exact, tiny.Upper);
            Assert.IsGreaterThan(ddouble.Zero, tiny.Lower);

            AssertInvalid(Interval.Rcp(mixed));
            AssertInvalid(Interval.Pow(mixed, -2));
        }

        [TestMethod]
        public void InvalidInputsPropagateThroughBasicFunctions() {
            Interval invalid = Interval.Invalid;
            Interval one = Point(1d);

            AssertInvalid(Interval.Abs(invalid));
            AssertInvalid(Interval.Min(invalid, one));
            AssertInvalid(Interval.Max(one, invalid));
            AssertInvalid(Interval.Rcp(invalid));
            AssertInvalid(Interval.Pow(invalid, 0));
            AssertInvalid(Interval.Square(invalid));
            AssertInvalid(Interval.Cube(invalid));
            AssertInvalid(Interval.Sqrt(invalid));
            AssertInvalid(Interval.Cbrt(invalid));
            AssertInvalid(Interval.Exp(invalid));
            AssertInvalid(Interval.Log(invalid));
            AssertInvalid(Interval.Log2(invalid));
            AssertInvalid(Interval.Log10(invalid));
        }

        [TestMethod]
        public void RootsHandleDomainBoundariesAndInfiniteBounds() {
            AssertEncloses(Interval.Sqrt(Interval.FromBounds(0d, 9d)), 0d, 3d);
            AssertEncloses(Interval.Cbrt(Interval.FromBounds(-8d, 27d)), -2d, 3d);
            AssertBounds(Interval.Sqrt(Interval.FromBounds(0d, ddouble.PositiveInfinity)), 0d, ddouble.PositiveInfinity);
            AssertBounds(Interval.Cbrt(Interval.FromBounds(ddouble.NegativeInfinity, ddouble.PositiveInfinity)),
                         ddouble.NegativeInfinity, ddouble.PositiveInfinity);
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Interval.Sqrt(Interval.FromBounds(-1d, 1d)));
        }

        [TestMethod]
        public void ExponentialAndLogarithmsEncloseKnownValues() {
            AssertEncloses(Interval.Exp(Interval.FromBounds(0d, 1d)), 1d, ddouble.E);
            AssertEncloses(Interval.Log(Interval.FromBounds(1d, ddouble.E)), 0d, 1d);
            AssertEncloses(Interval.Log2(Interval.FromBounds(0.5d, 4d)), -1d, 2d);
            AssertEncloses(Interval.Log10(Interval.FromBounds(1d, 100d)), 0d, 2d);
            AssertBounds(Interval.Exp(Point(1000d)), ddouble.MaxValue, ddouble.PositiveInfinity);
            AssertBounds(Interval.Exp(Interval.FromBounds(ddouble.NegativeInfinity, 0d)), 0d, 1d);
            AssertBounds(Interval.Log(Interval.FromBounds(1d, ddouble.PositiveInfinity)), 0d, ddouble.PositiveInfinity);

            ddouble delta = double.ScaleB(1d, -110);
            Interval near_one = Interval.Log(Point(1d - delta));
            Assert.IsLessThanOrEqualTo(-delta, near_one.Lower);
            Assert.IsGreaterThanOrEqualTo(-delta, near_one.Upper);
            Assert.IsLessThan(ddouble.Zero, near_one.Upper);

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Interval.Log(Interval.FromBounds(0d, 1d)));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Interval.Log2(Point(-1d)));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Interval.Log10(Point(0d)));
        }
    }
}
