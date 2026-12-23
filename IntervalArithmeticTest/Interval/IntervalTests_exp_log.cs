using DoubleDouble;
using IntervalArithmetic;
using System.Numerics;

namespace IntervalArithmeticTest {
    public partial class IntervalTests {
        [TestMethod]
        public void AdditionalExponentialsEncloseFiniteAndSubnormalResults() {
            AssertEncloses(Interval.Exp2(Interval.FromBounds(-2d, 3d)), 0.25d, 8d);
            AssertEncloses(Interval.Exp10(Interval.FromBounds(-2d, 2d)), ddouble.Parse("0.01"), 100d);
            AssertBounds(Interval.Exp2(Interval.Zero), 1d, 1d);
            AssertBounds(Interval.Expm1(Interval.FromBounds(ddouble.NegativeInfinity, 0d)), -1d, 0d);

            Interval subnormal = Interval.Exp10(Point(-309.5d));
            Assert.IsGreaterThan(ddouble.Zero, subnormal.Lower);
            Assert.IsLessThan((ddouble)double.ScaleB(1d, -1022), subnormal.Upper);
        }

        [TestMethod]
        public void Expm1AndLog1pPreserveSmallValues() {
            ddouble tiny = double.ScaleB(1d, -110);

            AssertEncloses(Interval.Expm1(Point(tiny)), tiny, tiny);
            AssertEncloses(Interval.Log1p(Point(tiny)), tiny, tiny);
            AssertEncloses(Interval.Log1p(Interval.FromBounds(-0.5d, 1d)), -ddouble.Ln2, ddouble.Ln2);
            AssertBounds(Interval.Log1p(Interval.Zero), 0d, 0d);
            AssertInvalid(Interval.Log1p(Interval.FromBounds(-1d, 1d)));
            AssertInvalid(Interval.Exp10(Interval.Invalid));
        }

        [TestMethod]
        public void GenericExponentialAndLogarithmicVariantsUseStableEndpoints() {
            ddouble tiny = double.ScaleB(1d, -110);
            var exponential = ExponentialVariants(Point(tiny));
            var logarithm = LogarithmicVariants(Point(tiny));
            AssertEncloses(exponential.Natural, tiny, tiny);
            AssertEncloses(exponential.Binary, tiny * ddouble.Ln2, tiny * ddouble.Ln2);
            AssertEncloses(exponential.Decimal, tiny * (ddouble.Ln2 * ddouble.Lb10), tiny * (ddouble.Ln2 * ddouble.Lb10));
            AssertEncloses(logarithm.Natural, tiny, tiny);
            AssertEncloses(logarithm.Binary, tiny * ddouble.LbE, tiny * ddouble.LbE);
            AssertEncloses(logarithm.Decimal, tiny * ddouble.LbE * ddouble.Lg2, tiny * ddouble.LbE * ddouble.Lg2);

            AssertEncloses(LogWithBase(Interval.FromBounds(1d, 8d), Point(2d)), 0d, 3d);
            AssertEncloses(LogWithBase(Point(4d), Interval.FromBounds(0.25d, 0.5d)), -2d, -1d);
            AssertInvalid(LogWithBase(Point(4d), Interval.FromBounds(0.5d, 2d)));
            AssertInvalid(Interval.Log2P1(Point(-1d)));
            AssertInvalid(Interval.Log10P1(Interval.FromBounds(-2d, 2d)));

            static (T Natural, T Binary, T Decimal) ExponentialVariants<T>(T x) where T : IExponentialFunctions<T> =>
                (T.ExpM1(x), T.Exp2M1(x), T.Exp10M1(x));

            static (T Natural, T Binary, T Decimal) LogarithmicVariants<T>(T x) where T : ILogarithmicFunctions<T> =>
                (T.LogP1(x), T.Log2P1(x), T.Log10P1(x));

            static T LogWithBase<T>(T x, T b) where T : ILogarithmicFunctions<T> => T.Log(x, b);
        }
    }
}
