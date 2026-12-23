using IntervalArithmetic;
using IntervalArithmetic.Algebra;

namespace IntervalArithmeticTest {
    public partial class VectorTests {
        [TestMethod]
        public void MatrixVectorProductsUseTheRequestedOrientation() {
            Matrix matrix = new Interval[,] { { Point(1d), Point(2d), Point(3d) }, { Point(4d), Point(5d), Point(6d) } };
            AssertEncloses(matrix * Exact(1d, -2d, 3d), 6d, 12d);
            AssertEncloses(Exact(2d, -1d) * matrix, -2d, -1d, 0d);
            Assert.AreSame(Vector.Invalid, matrix * Exact(1d, 2d));
            Assert.AreSame(Vector.Invalid, Exact(1d, 2d, 3d) * matrix);
            Assert.AreSame(Vector.Invalid, Matrix.Invalid * Exact(1d, 2d, 3d));

            Vector uncertain = new(Interval.FromBounds(-1d, 1d), Interval.FromBounds(2d, 4d));
            Matrix row = new Interval[,] { { Point(2d), Point(-1d) } };
            AssertEncloses((row * uncertain)[0], -6d, 0d);
        }

        [TestMethod]
        public void VectorSolveUsesPivotingAndEnclosesIntervalRightHandSides() {
            Matrix coefficients = new Interval[,] { { Point(0d), Point(2d) }, { Point(1d), Point(1d) } };
            Vector right = Exact(4d, 3d), original = right.Copy();
            Vector result = Matrix.Solve(coefficients, right);
            AssertEncloses(result, 1d, 2d);
            Assert.AreEqual(original, right);
            Assert.AreEqual(Matrix.Solve(coefficients, right.Vertical), result.Vertical);

            Matrix uncertain = new Interval[,] { { Interval.FromBounds(2d, 4d) } };
            Vector range = new(Interval.FromBounds(8d, 12d));
            AssertEncloses(Matrix.Solve(uncertain, range)[0], 2d, 6d);

            Matrix possibly_singular = new Interval[,] { { Interval.FromBounds(-1d, 1d) } };
            Assert.AreSame(Vector.Invalid, Matrix.Solve(possibly_singular, range));
            Assert.AreSame(Vector.Invalid, Matrix.Solve(coefficients, range));
            Assert.AreSame(Vector.Invalid, Matrix.Solve(coefficients, Vector.Invalid));
        }
    }
}
