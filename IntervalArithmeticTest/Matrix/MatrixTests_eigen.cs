using DoubleDouble;
using IntervalArithmetic;
using IntervalArithmetic.Algebra;

namespace IntervalArithmeticTest {
    public partial class MatrixTests {
        [TestMethod]
        public void SymmetricEigenvaluesAndVectorsEncloseARealEigensystem() {
            Matrix matrix = Exact(new double[,] { { 2, 1 }, { 1, 2 } });
            (Vector values, Vector[] vectors) = Matrix.EigenValueVectors(matrix);
            AssertEncloses(values[0], 1d, 1d);
            AssertEncloses(values[1], 3d, 3d);
            ddouble component = ddouble.Rcp(ddouble.Sqrt(2d));
            for (int i = 0; i < vectors.Length; i++) {
                AssertEncloses(Interval.Abs(vectors[i][0]), component, component);
                AssertEncloses(Interval.Abs(vectors[i][1]), component, component);
                Vector residual = matrix * vectors[i] - values[i] * vectors[i];
                for (int j = 0; j < residual.Dim; j++) {
                    AssertEncloses(residual[j], 0d, 0d);
                }
            }
            Assert.AreEqual(values, Matrix.EigenValues(matrix));
        }

        [TestMethod]
        public void SymmetricEigenvalueBoundsCoverUncertainAndRepeatedEigenvalues() {
            Interval off_diagonal = Interval.FromBounds(0.5d, 1.5d);
            Matrix matrix = new Interval[,] { { Point(2d), off_diagonal }, { off_diagonal, Point(2d) } };
            Vector values = Matrix.EigenValues(matrix);
            Assert.IsLessThanOrEqualTo(0.5d, values[0].Lower);
            Assert.IsGreaterThanOrEqualTo(1.5d, values[0].Upper);
            Assert.IsLessThanOrEqualTo(2.5d, values[1].Lower);
            Assert.IsGreaterThanOrEqualTo(3.5d, values[1].Upper);

            (Vector repeated, Vector[] vectors) = Matrix.EigenValueVectors(Matrix.Identity(2));
            Assert.AreEqual(new Vector(Interval.One, Interval.One), repeated);
            Assert.AreEqual(Vector.Fill(2, Interval.FromBounds(-1d, 1d)), vectors[0]);
            Assert.AreSame(Vector.Invalid, Matrix.EigenValues(Exact(new double[,] { { 0, 1 }, { -1, 0 } })));
        }
    }
}
