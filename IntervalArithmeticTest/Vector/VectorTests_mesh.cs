using IntervalArithmetic;
using IntervalArithmetic.Algebra;

namespace IntervalArithmeticTest {
    public partial class VectorTests {
        [TestMethod]
        public void MeshGridFollowsAlgebraCartesianOrderInEveryArity() {
            Vector x = Exact(1d, 2d), y = Exact(3d, 4d), z = Exact(5d, 6d), w = Exact(7d, 8d);
            Assert.AreEqual((Exact(1d, 2d, 1d, 2d), Exact(3d, 3d, 4d, 4d)), Vector.MeshGrid(x, y));
            Assert.AreEqual((
                Exact(1d, 2d, 1d, 2d, 1d, 2d, 1d, 2d),
                Exact(3d, 3d, 4d, 4d, 3d, 3d, 4d, 4d),
                Exact(5d, 5d, 5d, 5d, 6d, 6d, 6d, 6d)), Vector.MeshGrid(x, y, z));

            (Vector xx, Vector yy, Vector zz, Vector ww) = Vector.MeshGrid(x, y, z, w);
            Assert.AreEqual(16, ww.Dim);
            for (int i = 0; i < ww.Dim; i++) {
                Assert.AreEqual((x[i % 2], y[i / 2 % 2], z[i / 4 % 2], w[i / 8]), (xx[i], yy[i], zz[i], ww[i]));
            }
        }

        [TestMethod]
        public void MeshGridRejectsInvalidOrOversizedAxesBeforeAllocation() {
            Vector a = Exact(1d, 2d), large = Vector.Fill(50_000, Interval.One);
            Assert.AreEqual((Vector.Invalid, Vector.Invalid), Vector.MeshGrid(a, Vector.Invalid));
            Assert.AreEqual((Vector.Invalid, Vector.Invalid), Vector.MeshGrid(large, large));
        }
    }
}
