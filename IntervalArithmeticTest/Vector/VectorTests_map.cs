using IntervalArithmetic;
using IntervalArithmetic.Algebra;

namespace IntervalArithmeticTest {
    public partial class VectorTests {
        [TestMethod]
        public void FuncAppliesUnaryAndMultiVectorFunctionsElementwise() {
            Vector a = Exact(-1d, 2d), b = Exact(3d, 4d), c = Exact(5d, 6d), d = Exact(7d, 8d);

            Vector absolute = (Interval.Abs, a);
            Vector difference = (static (x, y) => x - y, (a, b));
            Vector three_sum = (static (x, y, z) => x + y + z, (a, b, c));
            Vector four_sum = (static (x, y, z, w) => x + y + z + w, (a, b, c, d));
            Assert.AreEqual(Exact(1d, 2d), absolute);
            Assert.AreEqual(Exact(-4d, -2d), difference);
            Assert.AreEqual(Exact(7d, 12d), three_sum);
            Assert.AreEqual(Exact(14d, 20d), four_sum);
            Assert.AreSame(Vector.Invalid, Vector.Func(static (x, y) => x + y, a, Vector.Zero(3)));
            Assert.AreSame(Vector.Invalid, Vector.Func(static (x, y, z) => x + y + z, a, Vector.Invalid, c));

            Vector roots = Vector.Func(Interval.Sqrt, a);
            Assert.AreSame(Interval.Invalid, roots[0]);
            Assert.IsTrue(roots[1].IsValid);
        }
    }
}
