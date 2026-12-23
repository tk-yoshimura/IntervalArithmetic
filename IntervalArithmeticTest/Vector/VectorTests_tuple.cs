using DoubleDouble;
using IntervalArithmetic;
using IntervalArithmetic.Algebra;

namespace IntervalArithmeticTest {
    public partial class VectorTests {
        [TestMethod]
        public void TupleConversionsAndDeconstructionPreserveIntervalComponents() {
            Interval a = Point(1d), b = Interval.FromBounds(2d, 3d), c = Point(4d), d = Point(5d);
            Vector pair = (a, b), triple = (a, b, c), quadruple = (a, b, c, d);
            Vector five = (a, b, c, d, a), six = (a, b, c, d, a, b);
            Vector seven = (a, b, c, d, a, b, c), eight = (a, b, c, d, a, b, c, d);
            (Interval x, Interval y) = pair;
            var (_, _, z) = triple;
            var (_, _, _, w) = quadruple;
            var (_, _, _, _, fifth) = five;
            var (_, _, _, _, _, sixth) = six;
            var (_, _, _, _, _, _, seventh) = seven;
            var (_, _, _, _, _, _, _, eighth) = eight;
            Assert.AreEqual((a, b, c, d, a, b, c, d), (x, y, z, w, fifth, sixth, seventh, eighth));

            var (missing_x, missing_y) = triple;
            Assert.AreSame(Interval.Invalid, missing_x);
            Assert.AreSame(Interval.Invalid, missing_y);

            Vector numeric = (1d, 2d);
            Assert.AreEqual(new Vector((Interval)1d, (Interval)2d), numeric);
        }

        [TestMethod]
        public void RangesSequencesAndMidpointsUseTheirDocumentedRepresentations() {
            Assert.AreEqual(Exact(0d, 1d, 2d), Vector.Arange(3));
            Assert.AreEqual(Exact(-2d, -1d, 0d, 1d), Vector.Arange(-2, 2));
            Assert.AreSame(Vector.Invalid, Vector.Arange(2, 2));
            Assert.AreSame(Vector.Invalid, Vector.Arange(int.MinValue, int.MaxValue));

            Interval uncertain = Interval.FromBounds(2d, 4d);
            IEnumerable<Interval> sequence = Enumerable.Repeat(uncertain, 2);
            Vector vector = new(sequence);
            Assert.AreEqual(new Vector(uncertain, uncertain), vector);
            CollectionAssert.AreEqual(new ddouble[] { 3d, 3d }, (ddouble[])vector);
            CollectionAssert.AreEqual(new double[] { 3d, 3d }, (double[])vector);
            CollectionAssert.AreEqual(new[] { uncertain, uncertain }, vector.ToArray());
            Assert.AreEqual((Interval)2d, new Vector(Enumerable.Repeat(2d, 1)).X);
            Assert.AreEqual((Interval)(ddouble)2d, new Vector(Enumerable.Repeat((ddouble)2d, 1)).X);
            Assert.AreEqual(vector, (Vector)vector.Clone());
        }
    }
}
