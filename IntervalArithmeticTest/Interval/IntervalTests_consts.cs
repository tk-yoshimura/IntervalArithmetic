using DoubleDouble;
using IntervalArithmetic;

namespace IntervalArithmeticTest {
    public partial class IntervalTests {
        [TestMethod]
        public void NumericIdentitiesArePointIntervals() {
            AssertBounds(Interval.Zero, 0d, 0d);
            AssertBounds(Interval.One, 1d, 1d);
            AssertBounds(Interval.MinusOne, -1d, -1d);
            Assert.AreSame(Interval.Zero, Interval.AdditiveIdentity);
            Assert.AreSame(Interval.One, Interval.MultiplicativeIdentity);
            Assert.AreSame(Interval.MinusOne, Interval.NegativeOne);
            Assert.AreEqual(2, Interval.Radix);
        }

        [TestMethod]
        public void ConstantsPreserveTheDoubleDoubleRepresentations() {
            ddouble tau = ddouble.ScaleB(ddouble.Pi, 1);

            AssertBounds(Interval.Pi, ddouble.Pi, ddouble.Pi);
            AssertBounds(Interval.E, ddouble.E, ddouble.E);
            AssertBounds(Interval.Tau, tau, tau);
            AssertBounds(Interval.MinValue, ddouble.MinValue, ddouble.MinValue);
            AssertBounds(Interval.MaxValue, ddouble.MaxValue, ddouble.MaxValue);
        }
    }
}
