using DoubleDouble;
using IntervalArithmetic;
using System.Numerics;

namespace IntervalArithmeticTest {
    public partial class IntervalTests {
        [TestMethod]
        public void GenericRootsHandleOddAndReciprocalDegrees() {
            AssertEncloses(Root(Interval.FromBounds(-32d, 243d), 5), -2d, 3d);
            AssertEncloses(Root(Interval.FromBounds(4d, 16d), -2), 0.25d, 0.5d);
            AssertEncloses(Root(Interval.One, int.MinValue), 1d, 1d);
            AssertInvalid(Root(Interval.One, 0));
            AssertInvalid(Root(Interval.FromBounds(-1d, 1d), 2));
            AssertInvalid(Root(Interval.FromBounds(0d, 1d), -3));

            static T Root<T>(T value, int n) where T : IRootFunctions<T> => T.RootN(value, n);
        }

        [TestMethod]
        public void GenericHypotHandlesZeroCrossingsAndLargeCoordinates() {
            AssertEncloses(Hypot(Interval.FromBounds(-3d, 3d), Interval.FromBounds(0d, 4d)), 0d, 5d);
            ddouble coordinate = ddouble.Parse("1e308");
            ddouble length = coordinate * ddouble.Sqrt2;
            AssertEncloses(Hypot(Point(coordinate), Point(coordinate)), length, length);
            AssertBounds(Hypot(Interval.MaxValue, Interval.MaxValue), ddouble.MaxValue, ddouble.PositiveInfinity);
            AssertInvalid(Hypot(Interval.Invalid, Interval.One));

            static T Hypot<T>(T x, T y) where T : IRootFunctions<T> => T.Hypot(x, y);
        }
    }
}
