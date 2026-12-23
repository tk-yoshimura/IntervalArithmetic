using DoubleDouble;
using IntervalArithmetic;

namespace IntervalArithmeticTest {
    public partial class IntervalTests {
        [TestMethod]
        public void EqualityUsesBothBounds() {
            Interval first = Interval.FromBounds(1d, 2d);
            Interval same = Interval.FromBounds(1d, 2d);
            Interval different = Interval.FromBounds(1d, 3d);
            Interval invalid = new UncheckedInterval(ddouble.NaN, ddouble.NaN);

            Assert.IsTrue(((IEquatable<Interval>)first).Equals(same));
            Assert.IsTrue(first.Equals((object)same));
            Assert.IsTrue(first == same);
            Assert.IsTrue(first != different);
            Assert.IsTrue(first != null);
            Assert.AreEqual(first.GetHashCode(), same.GetHashCode());
            Assert.AreEqual(Interval.Invalid, invalid);
            Assert.AreEqual(Interval.Invalid.GetHashCode(), invalid.GetHashCode());
        }

        [TestMethod]
        public void ComparisonSortsByLowerThenUpperBound() {
            Interval first = Interval.FromBounds(1d, 2d);
            Interval second = Interval.FromBounds(1d, 3d);
            Interval third = Point(2d);
            Interval[] values = [third, second, Interval.Invalid, first];

            Array.Sort(values);

            CollectionAssert.AreEqual(new[] { Interval.Invalid, first, second, third }, values);
            Assert.AreEqual(0, first.CompareTo(Interval.FromBounds(1d, 2d)));
            Assert.IsGreaterThan(0, first.CompareTo(null));
            Assert.IsLessThan(0, ((IComparable)first).CompareTo(second));
            Assert.ThrowsExactly<ArgumentException>(() => ((IComparable)first).CompareTo("[1, 2]"));
        }
    }
}
