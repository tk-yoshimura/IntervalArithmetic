using DoubleDouble;
using IntervalArithmetic;

namespace IntervalArithmeticTest {
    public partial class IntervalTests {
        private static Interval Point(ddouble value) => Interval.FromExact(value);

        private static void AssertInvalid(Interval interval) {
            Assert.AreSame(Interval.Invalid, interval);
            Assert.IsFalse(interval.IsValid);
            AssertBounds(interval, ddouble.NaN, ddouble.NaN);
        }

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
