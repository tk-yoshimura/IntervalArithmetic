using IntervalArithmetic;
using IntervalArithmetic.Algebra;

namespace IntervalArithmeticTest {
    public partial class MatrixTests {
        [TestMethod]
        public void LuCarriesPriorMultipliersAcrossPivotSwaps() {
            Matrix matrix = Exact(new double[,] { { 4, 1, 2 }, { 2, 1, 2 }, { 1, 3, 3 } });
            Matrix original = matrix.Copy();
            (Matrix p, Matrix l, Matrix u) = Matrix.LU(matrix);
            Assert.AreEqual(Exact(new double[,] { { 1, 0, 0 }, { 0, 0, 1 }, { 0, 1, 0 } }), p);
            AssertEncloses(l * u, new double[,] { { 4, 1, 2 }, { 1, 3, 3 }, { 2, 1, 2 } });
            Assert.AreEqual(Interval.Zero, u[2, 1]);
            Assert.AreEqual(Interval.One, l[2, 2]);
            Assert.AreEqual(original, matrix);
        }

        [TestMethod]
        public void LuOnlyRequiresNonzeroPivotsForElimination() {
            Matrix uncertain = new Interval[,] {
                { Interval.FromBounds(-1d, 1d), Point(2d) },
                { Interval.FromBounds(-1d, 1d), Point(3d) },
            };
            Assert.AreEqual((Matrix.Invalid, Matrix.Invalid, Matrix.Invalid), Matrix.LU(uncertain));
            Assert.AreEqual((Matrix.Identity(2), Matrix.Identity(2), Matrix.Zero(2)), Matrix.LU(Matrix.Zero(2)));
            Assert.AreEqual((Matrix.Invalid, Matrix.Invalid, Matrix.Invalid), Matrix.LU(Matrix.Zero(2, 3)));
        }
    }
}
