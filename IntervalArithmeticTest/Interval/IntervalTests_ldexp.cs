using DoubleDouble;
using IntervalArithmetic;

namespace IntervalArithmeticTest {
    public partial class IntervalTests {
        [TestMethod]
        public void ScaleBHandlesExactScalingAndRoundsUnderflowOutward() {
            AssertBounds(Interval.ScaleB(Interval.FromBounds(-3d, 2d), 4), -48d, 32d);
            AssertBounds(Interval.ScaleB(Interval.FromBounds(ddouble.NegativeInfinity, 1d), -1), ddouble.NegativeInfinity, 0.5d);
            AssertBounds(Interval.ScaleB(Point(double.Epsilon), -1), 0d, double.Epsilon);
            AssertBounds(Interval.ScaleB(Point(-double.Epsilon), long.MinValue), -double.Epsilon, 0d);
            AssertBounds(Interval.ScaleB(Point(ddouble.One + double.Epsilon), -1), 0.5d, (ddouble)0.5d + double.Epsilon);
            AssertBounds(Interval.ScaleB(Interval.MaxValue, 1), ddouble.MaxValue, ddouble.PositiveInfinity);
            AssertBounds(Interval.ScaleB(Interval.MinValue, long.MaxValue), ddouble.NegativeInfinity, ddouble.MinValue);
            AssertBounds(Interval.ScaleB(Interval.Zero, long.MaxValue), 0d, 0d);
            AssertInvalid(Interval.ScaleB(Interval.Invalid, 0));
        }
    }
}
