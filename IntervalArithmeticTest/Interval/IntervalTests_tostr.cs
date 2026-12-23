using DoubleDouble;
using IntervalArithmetic;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;

namespace IntervalArithmeticTest {
    public partial class IntervalTests {
        [TestMethod]
        public void StringFormattingUsesTheEndpointFormat() {
            Interval value = Interval.FromBounds(1.25d, 3.5d);
            Assert.AreEqual("[1.25, 3.5]", value.ToString());
            Assert.AreEqual("Invalid", Interval.Invalid.ToString());

            CultureInfo culture = CultureInfo.InvariantCulture;
            const string format = "E3";
            string expected = $"[{value.Lower.ToString(format, culture)}, {value.Upper.ToString(format, culture)}]";
            Assert.AreEqual(expected, ((IFormattable)value).ToString(format, culture));

            Interval unbounded = Interval.FromBounds(ddouble.NegativeInfinity, ddouble.PositiveInfinity);
            Assert.AreEqual($"[{unbounded.Lower}, {unbounded.Upper}]", unbounded.ToString());
        }

        [TestMethod]
        public void SpanFormattingUsesTheSuppliedBuffer() {
            Interval value = Interval.FromBounds(1.25d, 3.5d);
            string expected = value.ToString("e4");
            Span<char> destination = stackalloc char[expected.Length];

            Assert.IsTrue(((ISpanFormattable)value).TryFormat(destination, out int written, "e4", null));
            Assert.AreEqual(expected.Length, written);
            Assert.AreEqual(expected, destination[..written].ToString());

            Assert.IsFalse(value.TryFormat(destination[..^1], out written, "e4"));
            Assert.AreEqual(0, written);

            Assert.IsTrue(Interval.Invalid.TryFormat(destination, out written));
            Assert.AreEqual("Invalid", destination[..written].ToString());
        }

        [TestMethod]
        public void DebuggerUsesTheStringDisplayAndHidesComputedViews() {
            DebuggerDisplayAttribute? display = typeof(Interval).GetCustomAttribute<DebuggerDisplayAttribute>();
            Assert.AreEqual("{ToString(),nq}", display?.Value);

            DebuggerBrowsableAttribute? midpoint = typeof(Interval).GetProperty(nameof(Interval.Midpoint))?
                .GetCustomAttribute<DebuggerBrowsableAttribute>();
            Assert.AreEqual(DebuggerBrowsableState.Never, midpoint?.State);
        }
    }
}
