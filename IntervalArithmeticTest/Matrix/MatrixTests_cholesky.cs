using IntervalArithmetic;
using IntervalArithmetic.Algebra;

namespace IntervalArithmeticTest {
    public partial class MatrixTests {
        [TestMethod]
        public void CholeskySupportsFactorizationSolveAndInverse() {
            Matrix matrix = Exact(new double[,] { { 4, 2 }, { 2, 2 } });
            Matrix lower = Matrix.Cholesky(matrix);
            AssertEncloses(lower, new double[,] { { 2, 0 }, { 1, 1 } });
            AssertEncloses(lower * lower.T, new double[,] { { 4, 2 }, { 2, 2 } });
            AssertEncloses(Matrix.InversePositiveSymmetric(matrix), new double[,] { { 0.5, -0.5 }, { -0.5, 1 } });
            Vector solution = Matrix.SolvePositiveSymmetric(matrix, new Vector(Point(8d), Point(6d)));
            AssertEncloses(solution[0], 1d, 1d);
            AssertEncloses(solution[1], 2d, 2d);
            Assert.AreSame(Vector.Invalid, Matrix.SolvePositiveSymmetric(matrix, Vector.Zero(1)));
        }

        [TestMethod]
        public void CholeskyRejectsNonpositivePivotsAndRespectsSymmetryCheck() {
            Assert.AreSame(Matrix.Invalid, Matrix.Cholesky(Exact(new double[,] { { 1, 2 }, { 2, 1 } })));
            Matrix nonsymmetric = Exact(new double[,] { { 4, 99 }, { 2, 2 } });
            Assert.AreSame(Matrix.Invalid, Matrix.Cholesky(nonsymmetric));
            AssertEncloses(Matrix.Cholesky(nonsymmetric, check_symmetry: false), new double[,] { { 2, 0 }, { 1, 1 } });
            Matrix uncertain = new Interval[,] { { Interval.FromBounds(0d, 1d) } };
            Assert.AreSame(Matrix.Invalid, Matrix.Cholesky(uncertain));
        }
    }
}
