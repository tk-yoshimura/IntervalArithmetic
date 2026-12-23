using DoubleDouble;
using System.Numerics;

namespace IntervalArithmetic {
    public partial class Interval : IRootFunctions<Interval> {
        /// <summary>Encloses the real root of the given degree across the interval.</summary>
        public static Interval RootN(Interval value, int n) {
            if (!value.IsValid || n == 0 || ((n & 1) == 0 && value.Lower < 0d) ||
                (n < 0 && value.Lower <= 0d && value.Upper >= 0d)) {
                return Invalid;
            }

            return n switch {
                1 => value,
                2 => Sqrt(value),
                3 => Cbrt(value),
                -1 => Rcp(value),
                _ when n > 0 => new(RootEndpoint(value.Lower, n, upward: false), RootEndpoint(value.Upper, n, upward: true)),
                _ => Rcp(new(RootEndpoint(value.Lower, -(long)n, upward: false), RootEndpoint(value.Upper, -(long)n, upward: true))),
            };
        }

        /// <summary>Encloses the Euclidean length of points in the coordinate intervals.</summary>
        public static Interval Hypot(Interval x, Interval y) {
            if (!x.IsValid || !y.IsValid) {
                return Invalid;
            }

            var a = AbsBounds(x.Lower, x.Upper);
            var b = AbsBounds(y.Lower, y.Upper);
            return new(HypotEndpoint(a.Lower, b.Lower, upward: false), HypotEndpoint(a.Upper, b.Upper, upward: true));
        }

        private static ddouble RootEndpoint(ddouble value, long degree, bool upward) {
            if (ddouble.IsZero(value) || ddouble.IsInfinity(value) || ddouble.Abs(value) == 1d) {
                return value;
            }

            // Taking the magnitude in long also supports the reciprocal root of degree int.MinValue.
            ddouble result = degree <= int.MaxValue ? ddouble.RootN(value, (int)degree) : ddouble.Pow(value, (ddouble)1d / degree);
            return EndpointRounding.Widen(result, upward);
        }

        private static ddouble HypotEndpoint(ddouble x, ddouble y, bool upward) {
            if (ddouble.IsZero(x) || ddouble.IsInfinity(y)) {
                return y;
            }
            if (ddouble.IsZero(y) || ddouble.IsInfinity(x)) {
                return x;
            }

            int exponent = int.Max(ddouble.ILogB(x), ddouble.ILogB(y));
            ddouble length = ddouble.Hypot(ddouble.ScaleB(x, -exponent), ddouble.ScaleB(y, -exponent));
            return EndpointRounding.ScaleB(EndpointRounding.Widen(length, upward), exponent, upward);
        }
    }
}
