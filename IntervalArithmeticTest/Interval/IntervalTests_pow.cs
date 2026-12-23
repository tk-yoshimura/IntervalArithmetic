using DoubleDouble;
using IntervalArithmetic;
using System.Numerics;

namespace IntervalArithmeticTest {
    public partial class IntervalTests {
        [TestMethod]
        public void GenericPowerHandlesVariableExponentsAndDomains() {
            AssertEncloses(Power(Interval.FromBounds(2d, 3d), Interval.FromBounds(-1d, 2d)), (ddouble)1d / 3d, 9d);
            AssertEncloses(Power(Interval.FromBounds(-3d, 2d), Point(3d)), -27d, 8d);
            AssertEncloses(Power(Interval.FromBounds(0d, 4d), Point(0.5d)), 0d, 2d);
            AssertBounds(Power(Interval.Zero, Interval.FromBounds(0d, 1d)), 0d, 1d);
            AssertBounds(Power(Interval.MinusOne, Point(ddouble.ScaleB(1d, 64) + 1d)), -1d, -1d);
            AssertInvalid(Power(Interval.FromBounds(-2d, 3d), Point(0.5d)));
            AssertInvalid(Power(Interval.FromBounds(0d, 2d), Point(-0.5d)));

            static T Power<T>(T value, T exponent) where T : IPowerFunctions<T> => T.Pow(value, exponent);
        }
    }
}
