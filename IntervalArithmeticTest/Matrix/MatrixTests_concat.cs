using IntervalArithmetic.Algebra;

namespace IntervalArithmeticTest {
    public partial class MatrixTests {
        [TestMethod]
        public void ConcatenationPreservesBlockShapesAndVectorOrientation() {
            Matrix block = Exact(new double[,] { { 1, 2 }, { 3, 4 } });
            Vector column = new(Point(5d), Point(6d));
            Matrix joined = Matrix.Concat(new object[,] { { block, column }, { Exact(new double[,] { { 7, 8 } }), Point(9d) } });
            Assert.AreEqual(Exact(new double[,] { { 1, 2, 5 }, { 3, 4, 6 }, { 7, 8, 9 } }), joined);
            block[0, 0] = Point(10d);
            Assert.AreEqual(Point(1d), joined[0, 0]);

            Vector a = new(Point(1d), Point(2d)), b = new(Point(3d), Point(4d));
            Assert.AreEqual(Exact(new double[,] { { 1, 3 }, { 2, 4 } }), Matrix.HConcat(a, b));
            Assert.AreEqual(Exact(new double[,] { { 1, 2 }, { 3, 4 } }), Matrix.VConcat(a, b));
            Assert.AreSame(Matrix.Invalid, Matrix.HConcat(block, Matrix.Identity(3)));
            Assert.AreSame(Matrix.Invalid, Matrix.VConcat(a, Vector.Zero(3)));
            Assert.AreSame(Matrix.Invalid, Matrix.Concat(new object[,] { { new object() } }));
            Assert.AreSame(Matrix.Invalid, Matrix.HConcat());
        }
    }
}
