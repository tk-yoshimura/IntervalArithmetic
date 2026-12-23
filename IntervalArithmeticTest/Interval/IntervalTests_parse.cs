using DoubleDouble;
using IntervalArithmetic;
using System.Globalization;
using System.Numerics;

namespace IntervalArithmeticTest {
    public partial class IntervalTests {
        [TestMethod]
        public void GenericParsingAcceptsPointAndIntervalText() {
            AssertBounds(ParseNumber<Interval>("3.5"), 3.5d, 3.5d);
            AssertBounds(ParseNumber<Interval>(" [ -1.25, 3.5 ] "), -1.25d, 3.5d);
            AssertBounds(Interval.Parse("[1, +inf]"), 1d, ddouble.PositiveInfinity);
            AssertBounds(ParseUtf8<Interval>("[1e-1, 2e-1]"u8), ddouble.Parse("0.1"), ddouble.Parse("0.2"));
            AssertInvalid(ParseNumber<Interval>("Invalid"));
            AssertInvalid(ParseNumber<Interval>("[NaN, NaN]"));

            static T ParseNumber<T>(string value) where T : INumber<T> => T.Parse(value, CultureInfo.InvariantCulture);

            static T ParseUtf8<T>(ReadOnlySpan<byte> value) where T : INumber<T> => T.Parse(value, NumberStyles.Float, CultureInfo.InvariantCulture);
        }

        [TestMethod]
        public void IntervalParsingRejectsMalformedOrReversedBounds() {
            Assert.IsFalse(Interval.TryParse("[2, 1]", out Interval reversed));
            AssertInvalid(reversed);
            Assert.IsFalse(Interval.TryParse("[1, NaN]", out Interval mixed));
            AssertInvalid(mixed);
            Assert.IsFalse(Interval.TryParse("[1, 2, 3]", out _));
            Assert.IsFalse(Interval.TryParse(null, out _));
            AssertInvalid(Interval.Parse("unrecognized"));
            AssertInvalid(Interval.Parse(null));
            AssertInvalid(ParseUtf8Number<Interval>([0xFF]));
            Assert.IsFalse(Interval.TryParse([0xFF], CultureInfo.InvariantCulture, out Interval malformed));
            AssertInvalid(malformed);

            static T ParseUtf8Number<T>(ReadOnlySpan<byte> text) where T : INumber<T> => T.Parse(text, NumberStyles.Float, CultureInfo.InvariantCulture);
        }
    }
}
