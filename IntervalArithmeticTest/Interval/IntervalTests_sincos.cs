using DoubleDouble;
using IntervalArithmetic;
using System.Numerics;

namespace IntervalArithmeticTest {
    public partial class IntervalTests {
        [TestMethod]
        public void InvalidInputsPropagateThroughTrigonometricFunctions() {
            AssertInvalid(Interval.Sin(Interval.Invalid));
            AssertInvalid(Interval.Cos(Interval.Invalid));
            AssertInvalid(Interval.Tan(Interval.Invalid));
        }

        [TestMethod]
        public void SineIncludesInteriorExtremaAndEndpointValues() {
            ddouble sixth = ddouble.Pi / 6d;
            AssertBounds(Interval.Sin(Point(0d)), 0d, 0d);
            AssertEncloses(Interval.Sin(Interval.FromBounds(0d, sixth)), 0d, 0.5d);
            AssertEncloses(Interval.Sin(Interval.FromBounds(sixth, 5d * sixth)), 0.5d, 1d);
            AssertEncloses(Interval.Sin(Interval.FromBounds(-5d * sixth, -sixth)), -1d, -0.5d);
            Assert.AreEqual(ddouble.One, Interval.Sin(Point(ddouble.ScaleB(ddouble.Pi, -1))).Upper);
        }

        [TestMethod]
        public void CosineIncludesInteriorExtremaAndEndpointValues() {
            ddouble third = ddouble.Pi / 3d;
            AssertBounds(Interval.Cos(Point(0d)), 1d, 1d);
            AssertEncloses(Interval.Cos(Interval.FromBounds(-third, third)), 0.5d, 1d);
            AssertEncloses(Interval.Cos(Interval.FromBounds(2d * third, 4d * third)), -1d, -0.5d);
            AssertEncloses(Interval.Cos(Interval.FromBounds(-2d * third, -third)), -0.5d, 0.5d);
        }

        [TestMethod]
        public void TrigonometricRangesHandlePeriodsAndUnboundedPhases() {
            Interval period = Interval.FromBounds(0d, 3d * ddouble.Pi);
            Interval unbounded = Interval.FromBounds(ddouble.NegativeInfinity, 1d);
            Interval large_point = Point(ddouble.MaxValue);

            foreach (Interval input in new[] { period, unbounded, large_point }) {
                AssertBounds(Interval.Sin(input), -1d, 1d);
                AssertBounds(Interval.Cos(input), -1d, 1d);
                AssertInvalid(Interval.Tan(input));
            }

            ddouble base_angle = ddouble.ScaleB(ddouble.Pi, 60);
            ddouble quarter = ddouble.ScaleB(ddouble.Pi, -2);
            Interval translated = Interval.Sin(Interval.FromBounds(base_angle + quarter, base_angle + 3d * quarter));
            Assert.AreEqual(ddouble.One, translated.Upper);
            Assert.IsLessThanOrEqualTo(ddouble.ScaleB(ddouble.Sqrt2, -1), translated.Lower);
            Assert.IsGreaterThan((ddouble)0.7d, translated.Lower);
        }

        [TestMethod]
        public void TangentIsIncreasingOnEitherSideOfAPole() {
            ddouble sixth = ddouble.Pi / 6d;
            ddouble sqrt3 = ddouble.Sqrt(3d);
            AssertBounds(Interval.Tan(Point(0d)), 0d, 0d);
            AssertEncloses(Interval.Tan(Interval.FromBounds(sixth, 2d * sixth)), sqrt3 / 3d, sqrt3);
            AssertEncloses(Interval.Tan(Interval.FromBounds(4d * sixth, 5d * sixth)), -sqrt3, -sqrt3 / 3d);

            ddouble half_pi = ddouble.ScaleB(ddouble.Pi, -1);
            double delta = double.ScaleB(1d, -45);
            Interval before = Interval.Tan(Interval.FromBounds(half_pi - 2d * delta, half_pi - delta));
            Interval after = Interval.Tan(Interval.FromBounds(half_pi + delta, half_pi + 2d * delta));
            Assert.IsGreaterThan(ddouble.Zero, before.Lower);
            Assert.IsLessThan(ddouble.PositiveInfinity, before.Upper);
            Assert.IsGreaterThan(ddouble.NegativeInfinity, after.Lower);
            Assert.IsLessThan(ddouble.Zero, after.Upper);
        }

        [TestMethod]
        public void TangentIsInvalidAtInteriorAndEndpointPoles() {
            ddouble half_pi = ddouble.ScaleB(ddouble.Pi, -1);
            double delta = double.ScaleB(1d, -45);
            AssertInvalid(Interval.Tan(Interval.FromBounds(half_pi - delta, half_pi + delta)));
            AssertInvalid(Interval.Tan(Interval.FromBounds(-half_pi, 0d)));
            AssertInvalid(Interval.Tan(Point(half_pi)));
            AssertInvalid(TanPi(Interval.FromBounds(0d, 0.5d)));

            static T TanPi<T>(T value) where T : ITrigonometricFunctions<T> => T.TanPi(value);
        }

        [TestMethod]
        public void GenericTrigonometricPairsAndAngleConversionsUseTheirUnits() {
            ddouble diagonal = ddouble.ScaleB(ddouble.Sqrt2, -1);
            var radians = Pair(Point(ddouble.ScaleB(ddouble.Pi, -2)));
            AssertEncloses(radians.Sin, diagonal, diagonal);
            AssertEncloses(radians.Cos, diagonal, diagonal);

            var phased = PairPi(Interval.FromBounds(0.25d, 0.75d));
            AssertEncloses(phased.SinPi, diagonal, 1d);
            AssertEncloses(phased.CosPi, -diagonal, diagonal);
            var large_phase = PairPi(Point((ddouble)double.ScaleB(1d, 1023) + 0.5d));
            AssertBounds(large_phase.SinPi, 1d, 1d);
            AssertBounds(large_phase.CosPi, 0d, 0d);

            var angles = ConvertAngles(Point(180d), Interval.Pi);
            AssertEncloses(angles.Radians, ddouble.Pi, ddouble.Pi);
            AssertEncloses(angles.Degrees, 180d, 180d);
            AssertEncloses(Interval.TanPi(Interval.FromBounds(0d, 0.25d)), 0d, 1d);

            static (T Sin, T Cos) Pair<T>(T value) where T : ITrigonometricFunctions<T> => T.SinCos(value);

            static (T SinPi, T CosPi) PairPi<T>(T value) where T : ITrigonometricFunctions<T> => T.SinCosPi(value);

            static (T Radians, T Degrees) ConvertAngles<T>(T degrees, T radians) where T : ITrigonometricFunctions<T> =>
                (T.DegreesToRadians(degrees), T.RadiansToDegrees(radians));
        }
    }
}
