using DoubleDouble;
using IntervalArithmetic;
using IntervalArithmetic.Algebra;

namespace IntervalArithmeticTest {
    [TestClass]
    public partial class MatrixTests {
        [TestMethod]
        public void ConstructionAndCopiesOwnTheirElements() {
            Interval[,] values = { { Point(1d), Interval.FromBounds(-1d, 2d) }, { Point(3d), Point(4d) } };
            Matrix matrix = values;
            values[0, 0] = Point(9d);

            Assert.AreEqual((2, 2), matrix.Shape);
            Assert.IsTrue(matrix.IsValid);
            Assert.AreEqual(Point(1d), matrix[0, 0]);
            Assert.AreEqual(Point(4d), matrix[^1, ^1]);
            Assert.AreEqual(matrix, matrix.Copy());
            Assert.AreEqual(matrix.GetHashCode(), matrix.Copy().GetHashCode());

            Interval[,] copy = matrix;
            copy[0, 0] = Point(6d);
            Assert.AreEqual(Point(1d), matrix[0, 0]);
            matrix[^1, ^1] = Point(5d);
            Assert.AreEqual(Point(5d), matrix[1, 1]);
        }

        [TestMethod]
        public void NumericArraysUseTheCorrespondingIntervalConversion() {
            double value = 2d;
            ddouble precise = 2d;
            Matrix from_double = new double[,] { { value } };
            Matrix from_ddouble = new ddouble[,] { { precise } };

            Assert.AreEqual((Interval)value, from_double[0, 0]);
            Assert.AreEqual((Interval)precise, from_ddouble[0, 0]);
            Assert.IsGreaterThan(from_ddouble[0, 0].Error, from_double[0, 0].Error);
        }

        [TestMethod]
        public void TransposeFillAndIdentityPreserveShapes() {
            Matrix matrix = Exact(new double[,] { { 1, 2, 3 }, { 4, 5, 6 } });
            Assert.AreEqual(Exact(new double[,] { { 1, 4 }, { 2, 5 }, { 3, 6 } }), matrix.T);
            Assert.AreEqual(matrix, matrix.T.T);
            Assert.AreEqual(matrix, Matrix.Identity(2) * matrix);
            Assert.AreEqual(matrix, matrix * Matrix.Identity(3));
            Assert.AreEqual(Exact(new double[,] { { 0, 0, 0 }, { 0, 0, 0 } }), Matrix.Zero(2, 3));
            Assert.AreEqual(Exact(new double[,] { { 7, 7 } }), Matrix.Fill(1, 2, Point(7d)));
            Assert.AreSame(Matrix.Invalid, Matrix.Identity(0));
        }

        private static Interval Point(ddouble value) => Interval.FromExact(value);

        private static Matrix Exact(double[,] values) {
            Interval[,] elements = new Interval[values.GetLength(0), values.GetLength(1)];
            for (int i = 0; i < elements.GetLength(0); i++) {
                for (int j = 0; j < elements.GetLength(1); j++) {
                    elements[i, j] = Point(values[i, j]);
                }
            }

            return new(elements);
        }

        private static void AssertEncloses(Interval actual, ddouble lower, ddouble upper) {
            Assert.IsTrue(actual.IsValid);
            Assert.IsLessThanOrEqualTo(lower, actual.Lower);
            Assert.IsGreaterThanOrEqualTo(upper, actual.Upper);
            ddouble scale = ddouble.Max(1d, ddouble.Abs(lower), ddouble.Abs(upper));
            ddouble tolerance = ddouble.ScaleB(scale, -88);
            Assert.IsLessThanOrEqualTo(tolerance, lower - actual.Lower);
            Assert.IsLessThanOrEqualTo(tolerance, actual.Upper - upper);
        }

        private static void AssertEncloses(Matrix actual, double[,] expected) {
            Assert.IsTrue(actual.IsValid);
            Assert.AreEqual((expected.GetLength(0), expected.GetLength(1)), actual.Shape);
            for (int i = 0; i < actual.Rows; i++) {
                for (int j = 0; j < actual.Columns; j++) {
                    AssertEncloses(actual[i, j], expected[i, j], expected[i, j]);
                }
            }
        }
    }
}
