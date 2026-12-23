using IntervalArithmetic;
using IntervalArithmetic.Algebra;

namespace IntervalArithmeticTest {
    public partial class MatrixTests {
        [TestMethod]
        public void SolveAndInvertHandleRowSwapsWithoutMutatingInputs() {
            Matrix coefficients = Exact(new double[,] { { 0d, 2d }, { 1d, 1d } });
            Matrix right = Exact(new double[,] { { 4d, 8d }, { 3d, 8d } });
            Matrix original_coefficients = coefficients.Copy(), original_right = right.Copy();

            AssertEncloses(Matrix.Solve(coefficients, right), new double[,] { { 1d, 4d }, { 2d, 4d } });
            AssertEncloses(coefficients.Inverse, new double[,] { { -0.5d, 1d }, { 0.5d, 0d } });
            Assert.AreEqual(original_coefficients, coefficients);
            Assert.AreEqual(original_right, right);
        }

        [TestMethod]
        public void SolveEnclosesIntervalSolutionsAndRejectsUncertifiedPivots() {
            Matrix coefficient = new Interval[,] { { Interval.FromBounds(2d, 4d) } };
            Matrix right = new Interval[,] { { Interval.FromBounds(8d, 12d) } };
            AssertEncloses(Matrix.Solve(coefficient, right)[0, 0], 2d, 6d);

            Matrix possibly_singular = new Interval[,] { { Interval.FromBounds(-1d, 1d) } };
            Assert.AreSame(Matrix.Invalid, Matrix.Solve(possibly_singular, right));
            Assert.AreSame(Matrix.Invalid, possibly_singular.Inverse);
            Assert.AreSame(Matrix.Invalid, Matrix.Solve(coefficient, Matrix.Identity(2)));

            Matrix singular = Exact(new double[,] { { 1d, 2d }, { 2d, 4d } });
            Assert.AreSame(Matrix.Invalid, singular.Inverse);
        }

        [TestMethod]
        public void TraceAndDeterminantRespectSquareShapeAndPivotBounds() {
            Matrix matrix = Exact(new double[,] {
                { 0d, 2d, 0d, 0d }, { 1d, 1d, 0d, 0d }, { 0d, 0d, 3d, 0d }, { 0d, 0d, 0d, 4d },
            });
            Assert.AreEqual(Point(8d), matrix.Trace);
            AssertEncloses(matrix.Det, -24d, -24d);
            AssertEncloses(Exact(new double[,] { { 1d, 2d }, { 3d, 4d } }).Det, -2d, -2d);
            AssertEncloses(Exact(new double[,] { { 1d, 2d, 3d }, { 0d, 2d, 4d }, { 0d, 0d, 3d } }).Det, 6d, 6d);

            Matrix uncertain = Matrix.Identity(4);
            uncertain[0, 0] = Interval.FromBounds(-1d, 1d);
            AssertEncloses(uncertain.Det, -1d, 1d);

            Matrix rectangular = Matrix.Zero(1, 2);
            Assert.AreSame(Interval.Invalid, rectangular.Trace);
            Assert.AreSame(Interval.Invalid, rectangular.Det);
            Assert.AreSame(Matrix.Invalid, rectangular.Inverse);
        }
    }
}
