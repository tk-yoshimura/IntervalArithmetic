using DoubleDouble;
using IntervalArithmetic;
using System.Numerics;

namespace IntervalArithmeticTest {
    public partial class IntervalTests {
        [TestMethod]
        public void GenericMathSupportsArithmeticAndOrdering() {
            AssertBounds(IncrementThenDecrement(Point(5d)), 5d, 5d);
            AssertBounds(Remainder(Point(17d), Point(5d)), 2d, 2d);
            AssertBounds(Remainder(Point(-17d), Point(5d)), -2d, -2d);
            AssertEncloses(Remainder(Interval.FromBounds(11d, 12d), Point(5d)), 1d, 2d);
            AssertBounds(Remainder(Interval.FromBounds(-6d, 7d), Interval.FromBounds(4d, 5d)), -5d, 5d);
            AssertInvalid(Remainder(Point(17d), Interval.FromBounds(-1d, 1d)));
            Assert.IsTrue(IsOrdered(Interval.FromBounds(1d, 3d), Point(2d)));
            Assert.IsFalse(IsOrdered(Interval.FromBounds(1d, 3d), Interval.FromBounds(1d, 3d)));

            static T IncrementThenDecrement<T>(T value) where T : INumber<T> {
                ++value;
                return --value;
            }

            static T Remainder<T>(T a, T b) where T : INumber<T> => a % b;

            static bool IsOrdered<T>(T a, T b) where T : INumber<T> => a < b && a <= b && b > a && b >= a;
        }

        [TestMethod]
        public void GenericMathClassifiesPointsAndRanges() {
            Interval mixed = Interval.FromBounds(-1d, 1d);
            Interval unbounded = Interval.FromBounds(ddouble.NegativeInfinity, 1d);

            Assert.IsTrue(IsEvenInteger(Point(4d)));
            Assert.IsFalse(IsEvenInteger(Interval.FromBounds(2d, 4d)));
            Assert.IsTrue(Interval.IsOddInteger(Point(-3d)));
            Assert.IsTrue(Interval.IsZero(Interval.Zero));
            Assert.IsTrue(Interval.IsNormal(Interval.FromBounds(1d, 2d)));
            Assert.IsFalse(Interval.IsNormal(mixed));
            Assert.IsTrue(Interval.IsSubnormal(Interval.FromBounds(double.Epsilon, 2d * double.Epsilon)));
            Assert.IsTrue(Interval.IsNegativeInfinity(unbounded));
            Assert.IsFalse(Interval.IsPositiveInfinity(unbounded));
            Assert.IsTrue(Interval.IsInfinity(unbounded));
            Assert.IsFalse(Interval.IsFinite(unbounded));
            Assert.IsTrue(Interval.IsNaN(Interval.Invalid));
            Assert.AreEqual(0, Interval.Sign(mixed));
            Assert.AreEqual(-1, Interval.Sign(Point(-2d)));
            Assert.ThrowsExactly<ArithmeticException>(() => Interval.Sign(Interval.Invalid));

            static bool IsEvenInteger<T>(T value) where T : INumber<T> => T.IsEvenInteger(value);
        }

        [TestMethod]
        public void GenericMathUsesIntervalAwareSelection() {
            Interval mixed = Interval.FromBounds(-5d, 2d);
            Interval positive = Interval.FromBounds(1d, 4d);

            Assert.AreSame(mixed, MaxMagnitude(mixed, positive));
            Assert.AreSame(positive, Interval.MinMagnitude(mixed, positive));
            AssertInvalid(Interval.MaxMagnitude(Interval.Invalid, positive));
            Assert.AreSame(positive, Interval.MaxMagnitudeNumber(Interval.Invalid, positive));
            Assert.AreSame(positive, Interval.MinNumber(positive, Interval.Invalid));
            AssertBounds(Interval.CopySign(positive, mixed), -4d, 4d);
            AssertBounds(Interval.Clamp(mixed, Point(0d), Point(1d)), 0d, 1d);
            AssertInvalid(Interval.Clamp(mixed, Point(1d), Point(0d)));

            static T MaxMagnitude<T>(T a, T b) where T : INumber<T> => T.MaxMagnitude(a, b);
        }
    }
}
