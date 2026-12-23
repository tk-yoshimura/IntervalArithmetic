using IntervalArithmetic;
using IntervalArithmetic.Algebra;

namespace IntervalArithmeticTest {
    public partial class MatrixTests {
        [TestMethod]
        public void QrEnclosesOrthogonalAndTriangularFactorsForRectangularInputs() {
            double[,] entries = { { 3, 1 }, { 4, 2 }, { 0, 2 } };
            Matrix matrix = Exact(entries);
            (Matrix q, Matrix r) = Matrix.QR(matrix);
            Assert.AreEqual((3, 3), q.Shape);
            Assert.AreEqual((3, 2), r.Shape);
            Assert.AreEqual(Interval.Zero, r[1, 0]);
            Assert.AreEqual(Interval.Zero, r[2, 1]);
            AssertEncloses(q * r, entries);
            AssertEncloses(q.T * q, new double[,] { { 1, 0, 0 }, { 0, 1, 0 }, { 0, 0, 1 } });
            Assert.AreEqual((Matrix.Identity(2), Matrix.Zero(2, 3)), Matrix.QR(Matrix.Zero(2, 3)));
        }

        [TestMethod]
        public void QrEnclosesRotationsWhenTheColumnMayVanish() {
            Interval uncertain = Interval.FromBounds(-1d, 1d);
            Matrix matrix = new Interval[,] { { uncertain }, { uncertain } };
            (Matrix q, Matrix r) = Matrix.QR(matrix);
            Assert.IsTrue(q.IsValid && r.IsValid);
            Assert.AreEqual(Interval.Zero, r[1, 0]);
            Matrix product = q * r;
            Assert.IsLessThanOrEqualTo(-1d, product[0, 0].Lower);
            Assert.IsGreaterThanOrEqualTo(1d, product[1, 0].Upper);
            Assert.AreEqual((Matrix.Invalid, Matrix.Invalid), Matrix.QR(Matrix.Invalid));
        }
    }
}
