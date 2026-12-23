using IntervalArithmetic;
using IntervalArithmetic.Algebra;

namespace IntervalArithmeticTest {
    public partial class MatrixTests {
        [TestMethod]
        public void ThinSvdEnclosesRectangularFactorsAndSingularValues() {
            double[,] entries = { { 3, 0 }, { 4, 0 }, { 0, 2 } };
            Matrix matrix = Exact(entries);
            (Matrix u, Vector s, Matrix v) = Matrix.SVD(matrix);
            Assert.AreEqual((3, 2), u.Shape);
            Assert.AreEqual((2, 2), v.Shape);
            AssertEncloses(s[0], 5d, 5d);
            AssertEncloses(s[1], 2d, 2d);
            Assert.AreEqual(s, Matrix.SingularValues(matrix));
            AssertEncloses(u * Matrix.FromDiagonals(s.ToArray()) * v.T, entries);
            AssertEncloses(u.T * u, new double[,] { { 1, 0 }, { 0, 1 } });
            AssertEncloses(v.T * v, new double[,] { { 1, 0 }, { 0, 1 } });
        }

        [TestMethod]
        public void SingularValuesRespectZeroRankAndIntervalUncertainty() {
            Matrix zero = Matrix.Zero(2, 3);
            (Matrix u, Vector s, Matrix v) = Matrix.SVD(zero);
            Assert.AreEqual(Vector.Zero(2), s);
            Assert.AreEqual((2, 2), u.Shape);
            Assert.AreEqual((3, 2), v.Shape);

            Matrix uncertain = new Interval[,] { { Interval.FromBounds(-2d, 3d) } };
            Interval singular = Matrix.SingularValues(uncertain)[0];
            Assert.AreEqual(0d, singular.Lower);
            Assert.IsGreaterThanOrEqualTo(3d, singular.Upper);
            Assert.AreEqual((Matrix.Invalid, Vector.Invalid, Matrix.Invalid), Matrix.SVD(Matrix.Invalid));
        }
    }
}
