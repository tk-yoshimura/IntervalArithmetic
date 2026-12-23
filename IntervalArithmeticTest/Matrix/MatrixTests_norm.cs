using DoubleDouble;
using IntervalArithmetic;
using IntervalArithmetic.Algebra;

namespace IntervalArithmeticTest {
    public partial class MatrixTests {
        [TestMethod]
        public void FrobeniusNormAndAggregatesEncloseEntries() {
            Matrix matrix = new Interval[,] { { Interval.FromBounds(-2d, 1d), Point(3d) }, { Point(4d), Interval.Zero } };
            AssertEncloses(matrix.SquareNorm, 25d, 29d);
            AssertEncloses(matrix.Norm, 5d, ddouble.Sqrt(29d));
            AssertEncloses(matrix.Sum, 5d, 8d);
            AssertEncloses(matrix.Mean, 1.25d, 2d);
            AssertEncloses(Matrix.ScaleB(matrix, -1)[0, 0], -1d, 0.5d);

            foreach (int exponent in new[] { -800, 1000 }) {
                ddouble scale = ddouble.ScaleB(1d, exponent);
                Matrix scaled = Matrix.ScaleB(Exact(new double[,] { { 3, 4 } }), exponent);
                AssertEncloses(scaled.Norm, 5d * scale, 5d * scale);
            }
            Interval large = Point(ddouble.ScaleB(1d, 1023));
            AssertEncloses(Matrix.Fill(3, large).Mean, large.Lower, large.Upper);
            Assert.AreSame(Interval.Invalid, Matrix.Invalid.Norm);
        }

        [TestMethod]
        public void ExplicitPredicatesAndMappingRespectMatrixShape() {
            Matrix diagonal = Matrix.FromDiagonals(Point(3d), Interval.FromBounds(4d, 5d));
            Assert.IsTrue(diagonal.IsDiagonal && diagonal.IsRegular && diagonal.IsFinite && diagonal.IsSymmetric);
            Assert.IsFalse(diagonal.IsIdentity);
            Assert.IsTrue(Matrix.Identity(3).IsIdentity);
            Assert.IsTrue(Matrix.Zero(1, 3).IsZero);
            Assert.IsFalse(Matrix.Invalid.IsZero);
            Assert.AreEqual((0, 1, Point(0d)), diagonal.ElementAt(1));
            Assert.AreEqual(2L, Matrix.Count(diagonal, Interval.IsZero));
            Assert.AreEqual(diagonal, Matrix.Func(Interval.Abs, diagonal));
            Assert.AreEqual(diagonal + diagonal, Matrix.Func(static (a, b) => a + b, diagonal, diagonal));
            Assert.AreEqual(Matrix.FromDiagonals(Point(4d), Interval.FromBounds(5d, 6d)), Matrix.DiagonalAdd(diagonal, Interval.One));
            Matrix mapped = Matrix.Map(static (a, b) => a * b, new Vector(Point(1d), Point(2d)), new Vector(Point(2d), Point(3d)));
            AssertEncloses(mapped, new double[,] { { 2, 3 }, { 4, 6 } });
        }
    }
}
