using IntervalArithmetic.Algebra;

namespace IntervalArithmeticTest {
    public partial class MatrixTests {
        [TestMethod]
        public void SlicesReturnIndependentCopiesInSelectionOrder() {
            Matrix matrix = Exact(new double[,] { { 1, 2, 3 }, { 4, 5, 6 }, { 7, 8, 9 } });
            Matrix block = matrix[1..^0, ..^1];
            Assert.AreEqual(Exact(new double[,] { { 4, 5 }, { 7, 8 } }), block);
            block[0, 0] = Point(-4d);
            Assert.AreEqual(Point(4d), matrix[1, 0]);

            Assert.AreEqual(Exact(new double[,] { { 9, 7 }, { 3, 1 }, { 9, 7 } }),
                matrix[new[] { 2, 0, 2 }, new[] { 2, 0 }]);
            Assert.AreEqual(new Vector(Point(8d), Point(9d)), matrix[^1, 1..]);
            Assert.AreEqual(new Vector(Point(3d), Point(6d)), matrix[..^1, ^1]);
            Assert.AreEqual(new Vector(Point(7d), Point(8d), Point(9d)), matrix.Horizontal(2));
            Assert.AreEqual(new Vector(Point(2d), Point(5d), Point(8d)), matrix.Verticals[1]);
            CollectionAssert.AreEqual(new[] { Point(1d), Point(5d), Point(9d) }, matrix.Diagonals);
            CollectionAssert.AreEqual(Enumerable.Range(1, 9).Select(value => Point(value)).ToArray(), Matrix.Flatten(matrix).ToArray());
            Assert.AreSame(Matrix.Invalid, matrix[1..1, ..]);
            Assert.AreSame(Matrix.Invalid, matrix[.., new[] { 0, 3 }]);
            Assert.AreSame(Vector.Invalid, matrix[^0, ..]);
        }

        [TestMethod]
        public void SliceAssignmentChecksShapeAndHandlesSelfAssignment() {
            Matrix matrix = Exact(new double[,] { { 1, 2 }, { 3, 4 } });
            matrix[new[] { 1, 0 }, ..] = matrix;
            Assert.AreEqual(Exact(new double[,] { { 3, 4 }, { 1, 2 } }), matrix);

            matrix[0, ..] = new Vector(Point(5d), Point(6d));
            matrix[1.., ^1] = new Vector(Point(7d));
            Assert.AreEqual(Exact(new double[,] { { 5, 6 }, { 1, 7 } }), matrix);
            Matrix original = matrix.Copy();
            Assert.ThrowsExactly<ArgumentException>(() => matrix[.., ..] = Matrix.Identity(1));
            Assert.ThrowsExactly<ArgumentException>(() => matrix[new[] { 0, 2 }, ..] = Matrix.Identity(2));
            Assert.AreEqual(original, matrix);
        }
    }
}
