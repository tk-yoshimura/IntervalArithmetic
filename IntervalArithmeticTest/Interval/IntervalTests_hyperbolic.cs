using DoubleDouble;
using IntervalArithmetic;
using System.Numerics;

namespace IntervalArithmeticTest {
    public partial class IntervalTests {
        [TestMethod]
        public void HyperbolicFunctionsHandleTheMinimumAndLargeFiniteArguments() {
            ddouble reciprocal_e = ddouble.Rcp(ddouble.E);
            ddouble sinh_one = ddouble.ScaleB(ddouble.E - reciprocal_e, -1);
            ddouble cosh_one = ddouble.ScaleB(ddouble.E + reciprocal_e, -1);

            AssertEncloses(Interval.Sinh(Interval.FromBounds(0d, 1d)), 0d, sinh_one);
            AssertEncloses(Interval.Cosh(Interval.FromBounds(-1d, 0.5d)), 1d, cosh_one);
            AssertBounds(Interval.Tanh(Interval.FromBounds(ddouble.NegativeInfinity, ddouble.PositiveInfinity)), -1d, 1d);

            ddouble large = ddouble.Exp(708d) * ddouble.ScaleB(ddouble.E * ddouble.E, -1);
            AssertEncloses(Interval.Sinh(Point(-710d)), -large, -large);
            AssertEncloses(Interval.Cosh(Point(710d)), large, large);
            AssertBounds(Interval.Cosh(Point(1000d)), ddouble.MaxValue, ddouble.PositiveInfinity);
        }

        [TestMethod]
        public void InverseHyperbolicFunctionsHandleDomainBoundariesAndLargeValues() {
            AssertEncloses(Interval.Asinh(Interval.FromBounds(0d, 1d)), 0d, ddouble.Log(1d + ddouble.Sqrt2));
            AssertEncloses(Interval.Acosh(Interval.FromBounds(1d, 2d)), 0d, ddouble.Log(2d + ddouble.Sqrt(3d)));

            ddouble atanh_half = ddouble.ScaleB(ddouble.Log(3d), -1);
            AssertEncloses(Interval.Atanh(Interval.FromBounds(-0.5d, 0.5d)), -atanh_half, atanh_half);

            ddouble large = ddouble.Log(ddouble.MaxValue) + ddouble.Ln2;
            AssertEncloses(Interval.Acosh(Interval.MaxValue), large, large);
            AssertEncloses(Interval.Asinh(Interval.MinValue), -large, -large);
            AssertInvalid(Interval.Acosh(Interval.FromBounds(0d, 2d)));
            AssertInvalid(Interval.Atanh(Interval.FromBounds(0d, 1d)));
            AssertInvalid(Interval.Asinh(Interval.Invalid));
        }

        [TestMethod]
        public void GenericHyperbolicFunctionsRespectTheInverseDomains() {
            var at_zero = Hyperbolic(Interval.Zero);
            AssertBounds(at_zero.Sinh, 0d, 0d);
            AssertBounds(at_zero.Cosh, 1d, 1d);
            AssertBounds(at_zero.Tanh, 0d, 0d);

            var invalid = InverseHyperbolic(Point(0d));
            AssertBounds(invalid.Asinh, 0d, 0d);
            AssertInvalid(invalid.Acosh);
            AssertBounds(invalid.Atanh, 0d, 0d);
            AssertInvalid(InverseHyperbolic(Interval.One).Atanh);

            static (T Sinh, T Cosh, T Tanh) Hyperbolic<T>(T value) where T : IHyperbolicFunctions<T> =>
                (T.Sinh(value), T.Cosh(value), T.Tanh(value));

            static (T Asinh, T Acosh, T Atanh) InverseHyperbolic<T>(T value) where T : IHyperbolicFunctions<T> =>
                (T.Asinh(value), T.Acosh(value), T.Atanh(value));
        }
    }
}
