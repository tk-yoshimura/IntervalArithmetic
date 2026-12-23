using DoubleDouble;
using IntervalArithmetic;

namespace IntervalArithmeticTest {
    public partial class IntervalTests {
        [TestMethod]
        public void SumAndAverageEncloseTheAggregatedBounds() {
            Interval[] values = [Interval.FromBounds(-2d, 3d), Interval.FromBounds(2d, 4d), Point(3d)];

            AssertBounds(values.Sum(), 3d, 10d);
            AssertEncloses(values.Average(), 1d, (ddouble)10d / 3d);

            Interval unbounded = Interval.FromBounds(2d, ddouble.PositiveInfinity);
            AssertBounds(new[] { unbounded, Point(2d) }.Sum(), 4d, ddouble.PositiveInfinity);
            AssertBounds(new[] { unbounded, Point(2d) }.Average(), 2d, ddouble.PositiveInfinity);
        }

        [TestMethod]
        public void AggregationHandlesEmptySingletonAndInvalidSequences() {
            Interval[] empty = [];
            AssertBounds(empty.Sum(), 0d, 0d);
            AssertInvalid(empty.Average());

            Interval[] singleton = [Point(ddouble.Pi)];
            AssertBounds(singleton.Sum(), ddouble.Pi, ddouble.Pi);
            AssertBounds(singleton.Average(), ddouble.Pi, ddouble.Pi);

            Interval[] invalid = [Point(1d), Interval.Invalid];
            AssertInvalid(invalid.Sum());
            AssertInvalid(invalid.Average());
            AssertInvalid(IntervalEnumerableExpand.Sum(null));
            AssertInvalid(IntervalEnumerableExpand.Average(null));

            Interval?[] null_element = [Point(1d), null];
            AssertInvalid(null_element.Sum());
            AssertInvalid(null_element.Average());
        }

        [TestMethod]
        public void AverageEnumeratesOnceAndStaysWithinTheInputRange() {
            int enumerations = 0;

            AssertEncloses(Values().Average(), 2d, 3d);
            Assert.AreEqual(1, enumerations);

            Interval max = Point(ddouble.MaxValue);
            Interval[] large = [max, max];
            AssertBounds(large.Sum(), ddouble.MaxValue, ddouble.PositiveInfinity);
            AssertBounds(large.Average(), ddouble.MaxValue, ddouble.MaxValue);

            IEnumerable<Interval> Values() {
                enumerations++;
                yield return Interval.FromBounds(1d, 2d);
                yield return Interval.FromBounds(3d, 4d);
            }
        }
    }
}
