using DoubleDouble;
using IntervalArithmetic;

namespace IntervalArithmeticTest {
    public partial class IntervalTests {
        [TestMethod]
        public void RoundingMapsBothBoundsAndPreservesInfiniteLimits() {
            Interval value = Interval.FromBounds(-1.75d, 2.25d);

            AssertBounds(Interval.Floor(value), -2d, 2d);
            AssertBounds(Interval.Ceiling(value), -1d, 3d);
            AssertBounds(Interval.Truncate(value), -1d, 2d);
            AssertBounds(Interval.Round(value), -2d, 2d);
            AssertBounds(Interval.Round(Interval.FromBounds(-2.5d, 3.5d)), -2d, 4d);
            AssertBounds(Interval.Floor(Interval.FromBounds(ddouble.NegativeInfinity, 1.25d)), ddouble.NegativeInfinity, 1d);
            AssertInvalid(Interval.Round(Interval.Invalid));
        }
    }
}
