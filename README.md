# IntervalArithmetic

Interval arithmetic with double-double (`ddouble`) bounds and linear algebra with interval-valued vectors and matrices. 

## Requirement

- .NET 10.0
- [DoubleDouble](https://github.com/tk-yoshimura/DoubleDouble)

## Install

[Download DLL](https://github.com/tk-yoshimura/IntervalArithmetic/releases)\
[Download Nuget](https://www.nuget.org/packages/tyoshimura.intervalarithmetic/)

## Usage

### Interval arithmetic

Use `FromBounds` for explicit endpoints, `FromCenterError` for a value with an absolute error, and `FromExact` for a zero-width interval. Implicit conversions from `double` and `ddouble` add an absolute error of at least 2⁻¹⁰⁰⁰, using relative errors of 2⁻⁵⁰ and 2⁻¹⁰⁰ respectively.

```csharp
using System;
using IntervalArithmetic;

Interval x = Interval.FromBounds(0d, 1d);
Interval y = Interval.FromCenterError(2d, 0.125d);
Interval scale = Interval.FromExact(3d);

Interval result = Interval.Sin(x) + scale * y;
var (lower, upper) = result.Bounds;
var (midpoint, error) = result.MidpointError;

Console.WriteLine($"[{lower}, {upper}]");
Console.WriteLine($"{midpoint} ± {error}");
```

The library supports arithmetic, powers, roots, exponential and logarithmic functions, and trigonometric and hyperbolic functions. Division by an interval containing zero returns `Interval.Invalid`. Check `IsValid` before using a result that may be outside an operation's domain.

### Linear algebra

```csharp
using System;
using IntervalArithmetic;
using IntervalArithmetic.Algebra;

Matrix a = new double[,] { { 2d, 1d }, { 1d, 3d } };
Vector b = new(Interval.FromCenterError(4d, 0.01d), Interval.FromExact(7d));

Vector x = Matrix.Solve(a, b);
if (x.IsValid) {
    Console.WriteLine(x);
}
```

`Matrix.Solve` also accepts a matrix right-hand side. Other operations include inner products, norms, determinants, inverses, LU, QR, Cholesky, symmetric eigendecomposition, and thin SVD.

## Licence

[MIT](LICENSE)

## Author

[T. Yoshimura](https://github.com/tk-yoshimura)
