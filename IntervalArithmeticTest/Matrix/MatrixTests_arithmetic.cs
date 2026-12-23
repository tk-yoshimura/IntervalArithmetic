using IntervalArithmetic;
using IntervalArithmetic.Algebra;

namespace IntervalArithmeticTest {
    public partial class MatrixTests {
        [TestMethod]
        public void MatrixProductsEncloseRectangularAndMixedSignResults() {
            Matrix a = Exact(new double[,] { { 1, 2, 3 }, { 4, 5, 6 } });
            Matrix b = Exact(new double[,] { { 2, 1 }, { 0, 3 }, { -1, 4 } });
            AssertEncloses(a * b, new double[,] { { -1, 19 }, { 2, 43 } });

            Matrix left = new Interval[,] { { Interval.FromBounds(-2d, 3d), Interval.FromBounds(4d, 5d) } };
            Matrix right = new Interval[,] { { Interval.FromBounds(-1d, 2d) }, { Interval.FromBounds(1d, 2d) } };
            Matrix product = left * right;
            Assert.AreEqual((1, 1), product.Shape);
            AssertEncloses(product[0, 0], 0d, 16d);
        }

        [TestMethod]
        public void ElementwiseAndScalarOperationsFollowTheOperandOrder() {
            Matrix a = Exact(new double[,] { { 2d, -2d }, { 4d, 8d } });
            Matrix b = Exact(new double[,] { { 1d, 2d }, { 2d, 4d } });
            Interval scalar = Point(2d);

            Assert.AreEqual(Exact(new double[,] { { 3d, 0d }, { 6d, 12d } }), a + b);
            Assert.AreEqual(Exact(new double[,] { { 1d, -4d }, { 2d, 4d } }), a - b);
            Assert.AreEqual(Exact(new double[,] { { 0d, 4d }, { -2d, -6d } }), scalar - a);
            Assert.AreEqual(Exact(new double[,] { { 0d, -4d }, { 2d, 6d } }), a - scalar);
            AssertEncloses(scalar * a, new double[,] { { 4d, -4d }, { 8d, 16d } });
            AssertEncloses(a / scalar, new double[,] { { 1d, -1d }, { 2d, 4d } });
            AssertEncloses(scalar / a, new double[,] { { 1d, -1d }, { 0.5d, 0.25d } });
            AssertEncloses(Matrix.ElementwiseMul(a, b), new double[,] { { 2d, -4d }, { 8d, 32d } });
            AssertEncloses(Matrix.ElementwiseDiv(a, b), new double[,] { { 2d, -1d }, { 2d, 2d } });
        }

        [TestMethod]
        public void ShapeErrorsAndZeroDivisorsHaveInvalidResults() {
            Matrix rectangular = Exact(new double[,] { { 1d, 2d } });
            Matrix column = rectangular.T;
            Assert.AreSame(Matrix.Invalid, rectangular + column);
            Assert.AreSame(Matrix.Invalid, rectangular * rectangular);
            Assert.AreSame(Matrix.Invalid, Matrix.ElementwiseMul(rectangular, column));
            Assert.AreSame(Matrix.Invalid, rectangular + Matrix.Invalid);

            Matrix divisor = new Interval[,] { { Interval.FromBounds(-1d, 1d), Interval.One } };
            Matrix quotient = Matrix.ElementwiseDiv(rectangular, divisor);
            Assert.IsFalse(quotient.IsValid);
            Assert.AreEqual(rectangular.Shape, quotient.Shape);
            Assert.AreSame(Interval.Invalid, quotient[0, 0]);
            Assert.AreEqual(Point(2d), quotient[0, 1]);
        }
    }
}
