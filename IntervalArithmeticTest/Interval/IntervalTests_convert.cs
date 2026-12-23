using DoubleDouble;
using IntervalArithmetic;
using System.Numerics;

namespace IntervalArithmeticTest {
    public partial class IntervalTests {
        [TestMethod]
        public void GenericConversionsFromNumbersRespectTheirRepresentations() {
            AssertBounds(CreateChecked<Interval, int>(42), 42d, 42d);
            AssertBounds(CreateChecked<Interval, ulong>(ulong.MaxValue), (ddouble)ulong.MaxValue, (ddouble)ulong.MaxValue);
            Assert.AreEqual((Interval)1.25d, CreateChecked<Interval, double>(1.25d));
            Assert.AreEqual((Interval)ddouble.Pi, CreateChecked<Interval, ddouble>(ddouble.Pi));
            AssertInvalid(CreateChecked<Interval, double>(double.NaN));
            AssertInvalid(CreateChecked<Interval, double>(double.PositiveInfinity));
            AssertInvalid(Interval.CreateChecked(ddouble.NegativeInfinity));
            AssertInvalid(CreateChecked<Interval, Complex>(Complex.ImaginaryOne));
            Assert.AreSame(Interval.MaxValue, CreateSaturating<Interval, double>(double.PositiveInfinity));
            Assert.AreSame(Interval.MinValue, CreateTruncating<Interval, double>(double.NegativeInfinity));
        }

        [TestMethod]
        public void GenericConversionsToNumbersRequireAPointInterval() {
            Assert.AreEqual(17, CreateChecked<int, Interval>(Point(17d)));
            Assert.AreEqual(ddouble.Pi, CreateChecked<ddouble, Interval>(Interval.Pi));
            Assert.AreEqual(ulong.MaxValue, CreateChecked<ulong, Interval>(Point(ulong.MaxValue)));
            Assert.AreEqual(int.MaxValue, CreateSaturating<int, Interval>(Interval.MaxValue));
            Assert.AreEqual(3, CreateTruncating<int, Interval>(Point(3.75d)));
            Assert.ThrowsExactly<OverflowException>(() => CreateChecked<int, Interval>(Interval.MaxValue));
            Assert.ThrowsExactly<NotSupportedException>(() => CreateChecked<double, Interval>(Interval.FromBounds(1d, 2d)));
        }

        private static TTarget CreateChecked<TTarget, TSource>(TSource value)
            where TTarget : INumberBase<TTarget>
            where TSource : INumberBase<TSource> => TTarget.CreateChecked(value);

        private static TTarget CreateSaturating<TTarget, TSource>(TSource value)
            where TTarget : INumberBase<TTarget>
            where TSource : INumberBase<TSource> => TTarget.CreateSaturating(value);

        private static TTarget CreateTruncating<TTarget, TSource>(TSource value)
            where TTarget : INumberBase<TTarget>
            where TSource : INumberBase<TSource> => TTarget.CreateTruncating(value);
    }
}
