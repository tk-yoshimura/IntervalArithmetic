using DoubleDouble;
using IntervalArithmetic;
using IntervalArithmetic.Algebra;

namespace IntervalArithmeticTest {
    [TestClass]
    public partial class VectorTests {
        [TestMethod]
        public void ConstructionAndCopiesOwnTheirElements() {
            Interval[] source = [Point(1d), Interval.FromBounds(-2d, 3d)];
            Vector vector = source;
            source[0] = Point(7d);

            Assert.AreEqual(2, vector.Dim);
            Assert.IsTrue(vector.IsValid);
            Assert.AreEqual(Point(1d), vector[0]);
            Assert.AreEqual(Interval.FromBounds(-2d, 3d), vector[^1]);
            Assert.AreEqual(vector, vector.Copy());
            Assert.AreEqual(vector.GetHashCode(), vector.Copy().GetHashCode());

            Interval[] copy = vector;
            copy[0] = Point(8d);
            Assert.AreEqual(Point(1d), vector[0]);
            vector[^1] = Point(4d);
            Assert.AreEqual(Point(4d), vector[1]);
            Assert.AreEqual((1, 2), vector.Horizontal.Shape);
            Assert.AreEqual((2, 1), vector.Vertical.Shape);
            Assert.AreEqual(vector[1], vector.Horizontal[0, 1]);
            Assert.AreEqual(vector[1], vector.Vertical[1, 0]);
        }

        [TestMethod]
        public void NumericArraysUseTheCorrespondingIntervalConversion() {
            double value = 2d;
            ddouble precise = value;
            Vector from_double = new double[] { value };
            Vector from_ddouble = new ddouble[] { precise };

            Assert.AreEqual((Interval)value, from_double[0]);
            Assert.AreEqual((Interval)precise, from_ddouble[0]);
            Assert.IsGreaterThan(from_ddouble[0].Error, from_double[0].Error);
            Assert.AreEqual(Exact(0d, 0d), Vector.Zero(2));
            Assert.AreEqual(Exact(3d, 3d), Vector.Fill(2, Point(3d)));
            Assert.AreSame(Vector.Invalid, Vector.Zero(0));
        }

        private static Interval Point(ddouble value) => Interval.FromExact(value);

        private static Vector Exact(params double[] values) => new(Array.ConvertAll(values, static value => Point(value)));

        private static void AssertEncloses(Interval actual, ddouble lower, ddouble upper) {
            Assert.IsTrue(actual.IsValid);
            Assert.IsLessThanOrEqualTo(lower, actual.Lower);
            Assert.IsGreaterThanOrEqualTo(upper, actual.Upper);
            ddouble tolerance = ddouble.ScaleB(ddouble.Max(1d, ddouble.Abs(lower), ddouble.Abs(upper)), -88);
            Assert.IsLessThanOrEqualTo(tolerance, lower - actual.Lower);
            Assert.IsLessThanOrEqualTo(tolerance, actual.Upper - upper);
        }

        private static void AssertEncloses(Vector actual, params double[] expected) {
            Assert.IsTrue(actual.IsValid);
            Assert.AreEqual(expected.Length, actual.Dim);
            for (int i = 0; i < actual.Dim; i++) {
                AssertEncloses(actual[i], expected[i], expected[i]);
            }
        }
    }
}
