using DoubleDouble;
using System.Runtime.CompilerServices;

namespace IntervalArithmetic {
    internal static class EndpointRounding {
        private const double minimum_roundoff = 4d * double.Epsilon;
        private static readonly double relative_roundoff = double.ScaleB(1d, -100);
        private static readonly double large_numerator = double.ScaleB(1d, 1023);

        internal static (ddouble Lower, ddouble Upper) EncloseCenterError(ddouble center, ddouble error) {
            double center_high = (double)center, error_high = (double)error;
            double lower_high = center_high - error_high, upper_high = center_high + error_high;
            if (!double.IsFinite(lower_high) || !double.IsFinite(upper_high)) {
                return (Add(center, -error, upward: false), Add(center, error, upward: true));
            }

            double center_low = (double)(center - center_high), error_low = (double)(error - error_high);
            return (RoundFiniteSum(center_high, center_low, -error_high, -error_low, lower_high, upward: false),
                    RoundFiniteSum(center_high, center_low, error_high, error_low, upper_high, upward: true));
        }

        internal static ddouble Add(ddouble a, ddouble b, bool upward) {
            double a_high = (double)a, b_high = (double)b;
            double high = a_high + b_high;
            if (double.IsInfinity(high)) {
                if (double.IsInfinity(a_high) || double.IsInfinity(b_high)) {
                    return high;
                }

                ddouble half = Add(ddouble.ScaleB(a, -1), ddouble.ScaleB(b, -1), upward);
                return LimitOverflow(ddouble.ScaleB(half, 1), upward);
            }

            // Subtracting each high component recovers the low component exactly.
            double a_low = (double)(a - a_high), b_low = (double)(b - b_high);
            return RoundFiniteSum(a_high, a_low, b_high, b_low, high, upward);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static ddouble RoundFiniteSum(double a_high, double a_low, double b_high, double b_low, double high, bool upward) {
            double high_error = double.Abs(a_high) >= double.Abs(b_high)
                ? b_high - (high - a_high)
                : a_high - (high - b_high);
            double low_sum = a_low + b_low;
            double tail = high_error + low_sum;
            double residual = SumError(a_low, b_low, low_sum) + SumError(high_error, low_sum, tail);

            if (upward && residual > 0d) {
                tail = double.BitIncrement(tail);
            }
            if (!upward && residual < 0d) {
                tail = double.BitDecrement(tail);
            }

            return LimitOverflow((ddouble)high + tail, upward);
        }

        internal static ddouble Multiply(ddouble a, ddouble b, bool upward) {
            if (ddouble.IsZero(a) || ddouble.IsZero(b)) {
                return 0d;
            }

            ddouble product = a * b;
            if (ddouble.IsFinite(product)) {
                return Widen(product, upward);
            }
            if (ddouble.IsInfinity(a) || ddouble.IsInfinity(b)) {
                return product;
            }

            int a_exponent = ddouble.ILogB(a), b_exponent = ddouble.ILogB(b);
            ddouble scaled_product = ddouble.ScaleB(a, -a_exponent) * ddouble.ScaleB(b, -b_exponent);
            return WidenScaled(scaled_product, a_exponent + b_exponent, upward);
        }

        internal static ddouble Divide(ddouble a, ddouble b, bool upward) {
            if (ddouble.IsZero(a) || ddouble.IsInfinity(a) || ddouble.IsInfinity(b)) {
                return a / b;
            }

            // The quotient correction evaluates a remainder at the numerator's scale.
            double magnitude = double.Abs((double)a);
            if (magnitude >= (double)ddouble.Epsilon && magnitude < large_numerator) {
                ddouble quotient = a / b;
                if (ddouble.IsFinite(quotient)) {
                    return Widen(quotient, upward);
                }
            }

            int a_exponent = ddouble.ILogB(a), b_exponent = ddouble.ILogB(b);
            ddouble scaled_quotient = ddouble.ScaleB(a, -a_exponent) / ddouble.ScaleB(b, -b_exponent);
            return WidenScaled(scaled_quotient, a_exponent - b_exponent, upward);
        }

        internal static ddouble ScaleB(ddouble value, int exponent, bool upward) {
            if (!ddouble.IsFinite(value) || ddouble.IsZero(value) || exponent == 0) {
                return value;
            }
            if (exponent > 0) {
                return LimitOverflow(ddouble.ScaleB(value, exponent), upward);
            }

            // Scaling down can round either component independently in the subnormal range.
            double high = (double)value, low = (double)(value - high);
            ddouble scaled = Add(ScaleDown(high, exponent, upward), ScaleDown(low, exponent, upward), upward);
            return ddouble.IsNegative(value) ? ddouble.Min(0d, scaled) : ddouble.Max(0d, scaled);
        }

        private static double ScaleDown(double value, int exponent, bool upward) {
            double scaled = double.ScaleB(value, exponent);
            double recovered = double.ScaleB(scaled, -exponent);
            if (upward && recovered < value) {
                return double.BitIncrement(scaled);
            }
            if (!upward && recovered > value) {
                return double.BitDecrement(scaled);
            }

            return scaled;
        }

        private static double SumError(double a, double b, double sum) {
            double part = sum - a;
            return (a - (sum - part)) + (b - part);
        }

        internal static ddouble Widen(ddouble value, bool upward) {
            // A small allowance covers typical double-double roundoff and the loss of subnormal bits.
            double error = double.Max(minimum_roundoff, double.Abs((double)value) * relative_roundoff);
            ddouble bound = value + (upward ? error : -error);
            return ddouble.IsNegative(value) ? ddouble.Min(0d, bound) : ddouble.Max(0d, bound);
        }

        private static ddouble WidenScaled(ddouble value, int exponent, bool upward) {
            ddouble scaled = ddouble.ScaleB(value, exponent);
            return ddouble.IsFinite(scaled) ? Widen(scaled, upward) : LimitOverflow(ddouble.ScaleB(Widen(value, upward), exponent), upward);
        }

        internal static ddouble LimitOverflow(ddouble value, bool upward) {
            if (upward && ddouble.IsNegativeInfinity(value)) {
                return ddouble.MinValue;
            }
            if (!upward && ddouble.IsPositiveInfinity(value)) {
                return ddouble.MaxValue;
            }

            return value;
        }
    }
}
