using DoubleDouble;
using IntervalArithmetic;
using System.Numerics;

namespace IntervalArithmeticTest {
    public partial class IntervalTests {
        [TestMethod]
        public void InverseTrigonometricFunctionsMapMonotonicBounds() {
            ddouble sixth_pi = ddouble.Pi / 6d;
            ddouble quarter_pi = ddouble.ScaleB(ddouble.Pi, -2);
            ddouble half_pi = ddouble.ScaleB(ddouble.Pi, -1);

            AssertEncloses(Interval.Asin(Interval.FromBounds(-0.5d, 0.5d)), -sixth_pi, sixth_pi);
            AssertEncloses(Interval.Acos(Interval.FromBounds(0.5d, 1d)), 0d, ddouble.Pi / 3d);
            AssertEncloses(Interval.Atan(Interval.FromBounds(-1d, 1d)), -quarter_pi, quarter_pi);
            AssertEncloses(Interval.Atan(Interval.FromBounds(ddouble.NegativeInfinity, ddouble.PositiveInfinity)), -half_pi, half_pi);

            ddouble near_one = ddouble.One - double.Epsilon;
            ddouble small_angle = ddouble.Sqrt(2d * double.Epsilon);
            AssertEncloses(Interval.Acos(Point(near_one)), small_angle, small_angle);
            AssertInvalid(Interval.Asin(Interval.FromBounds(-2d, 0d)));
            AssertInvalid(Interval.Acos(Interval.FromBounds(0d, 2d)));
            AssertInvalid(Interval.Atan(Interval.Invalid));
        }

        [TestMethod]
        public void Atan2AccountsForTheBranchCutAndUnboundedCorners() {
            Interval positive = Interval.FromBounds(1d, 2d);
            AssertEncloses(Interval.Atan2(positive, positive), ddouble.Atan(0.5d), ddouble.Atan(2d));
            AssertBounds(Interval.Atan2(Interval.Zero, Interval.One), 0d, 0d);
            AssertEncloses(Interval.Atan2(Point(double.Epsilon), Point(2d * double.Epsilon)), ddouble.Atan(0.5d), ddouble.Atan(0.5d));

            Interval crossing_cut = Interval.Atan2(Interval.FromBounds(-1d, 1d), Interval.FromBounds(-2d, -1d));
            AssertEncloses(crossing_cut, -ddouble.Pi, ddouble.Pi);

            Interval unbounded = Interval.FromBounds(1d, ddouble.PositiveInfinity);
            AssertEncloses(Interval.Atan2(unbounded, unbounded), 0d, ddouble.ScaleB(ddouble.Pi, -1));
            AssertInvalid(Interval.Atan2(Interval.One, Interval.Invalid));
            AssertInvalid(Interval.Atan2(Interval.Zero, Interval.Zero));
        }

        [TestMethod]
        public void GenericInverseTrigonometricFunctionsReturnUnitsOfPi() {
            var angles = InversePi(Interval.One);
            AssertEncloses(angles.Asin, 0.5d, 0.5d);
            AssertBounds(angles.Acos, 0d, 0d);
            AssertEncloses(angles.Atan, 0.25d, 0.25d);
            AssertEncloses(Interval.Atan2Pi(Interval.One, Interval.MinusOne), 0.75d, 0.75d);
            AssertInvalid(Interval.AsinPi(Point(2d)));
            AssertInvalid(Interval.AcosPi(Point(-2d)));

            static (T Asin, T Acos, T Atan) InversePi<T>(T value) where T : ITrigonometricFunctions<T> =>
                (T.AsinPi(value), T.AcosPi(value), T.AtanPi(value));
        }
    }
}
