# SecureHive.Equality

[![PR Validation](https://github.com/Neskatin/Equality/actions/workflows/pr.yml/badge.svg)](https://github.com/Neskatin/Equality/actions/workflows/pr.yml)
[![Nightly](https://github.com/Neskatin/Equality/actions/workflows/nightly.yml/badge.svg)](https://github.com/Neskatin/Equality/actions/workflows/nightly.yml)
[![Deployment](https://github.com/Neskatin/Equality/actions/workflows/deployment.yml/badge.svg)](https://github.com/Neskatin/Equality/actions/workflows/deployment.yml)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)

SecureHive.Equality is an attribute-driven C# equality source generation library.
Add attributes to your model types and members, and the generator emits equality
code at compile time instead of relying on runtime reflection.

It is useful when equality rules are part of your domain model: case-insensitive
identifiers, ordered or unordered collections, tolerated numeric precision,
ignored technical fields, reference-only members, or custom comparers.

## Packages

Use the runtime attribute package together with the generator package:

```xml

<PackageReference Include="SecureHive.Equality" Version="1.0.0"/>
<PackageReference Include="SecureHive.Equality.Generator" Version="1.0.0"
                  OutputItemType="Analyzer"
                  ReferenceOutputAssembly="false"
                  PrivateAssets="all"/>
```

The runtime package contains the public attributes and inequality reporting
types. The generator package is consumed as a Roslyn analyzer and emits the
equality implementation during compilation.

## Quick Start

Mark a `partial` class, struct, record, or record struct with `[Equatable]`.
Public readable properties are compared by default. Public fields are compared
only when they are explicitly marked with an equality attribute.

```csharp
using SecureHive.Equality;

[Equatable]
public partial class PackageManifest
{
    [StringEquality(StringComparison.OrdinalIgnoreCase)]
    public required string Id { get; init; }

    public required string Version { get; init; }

    [OrderedEquality(StringComparison.OrdinalIgnoreCase)]
    public required string[] Tags { get; init; }

    [PrecisionEquality(0.01)]
    public double Score { get; init; }

    [IgnoreEquality]
    public int Revision { get; init; }
}
```

The generator emits an implementation similar to hand-written equality code:

- `Equals(T? other)`
- `Equals(object? obj)` for non-record types
- `GetHashCode()`
- `==` and `!=` operators for non-record types
- a nested `EqualityComparer` with `Default`, `Equals`, `GetHashCode`, and
  `Inequalities`

```csharp
var left = new PackageManifest
{
    Id = "SecureHive.Equality",
    Version = "1.0.0",
    Tags = ["source-generator", "equality"],
    Score = 9.991,
    Revision = 1,
};

var right = new PackageManifest
{
    Id = "securehive.equality",
    Version = "1.0.0",
    Tags = ["source-generator", "equality"],
    Score = 9.992,
    Revision = 42,
};

Console.WriteLine(left == right); // True
Console.WriteLine(PackageManifest.EqualityComparer.Default.Equals(left, right)); // True
```

## Records

Records are supported, including positional records. For positional parameters,
target attributes at the generated property:

```csharp
using SecureHive.Equality;

[Equatable]
public sealed partial record PackageIdentity(
    [property: StringEquality(StringComparison.OrdinalIgnoreCase)] string Id,
    [property: OrderedEquality(StringComparison.OrdinalIgnoreCase)] string[] Tags,
    [property: IgnoreEquality] int Revision);
```

## Explicit Mode

Use `[Equatable(Explicit = true)]` when only marked members should participate
in equality:

```csharp
using SecureHive.Equality;

[Equatable(Explicit = true)]
public partial class ApiToken
{
    [DefaultEquality]
    public required string Name { get; init; }

    public required string Secret { get; init; }
}
```

`Secret` is ignored because it has no equality attribute.

## Equality Attributes

| Attribute             | Behavior                                                                                         |
|-----------------------|--------------------------------------------------------------------------------------------------|
| `[DefaultEquality]`   | Uses `EqualityComparer<T>.Default`; useful for marking members in explicit mode.                 |
| `[IgnoreEquality]`    | Excludes a property or field from generated equality.                                            |
| `[StringEquality]`    | Uses a specific `StringComparison` for string members.                                           |
| `[PrecisionEquality]` | Treats numeric values as equal when their absolute difference is below the configured precision. |
| `[ReferenceEquality]` | Uses `ReferenceEquals` for the member.                                                           |
| `[CustomEquality]`    | Uses a static comparer member, such as `MyComparer.Default`.                                     |
| `[OrderedEquality]`   | Compares sequences item-by-item in order.                                                        |
| `[UnorderedEquality]` | Compares sequences without requiring the same order, while preserving duplicate counts.          |
| `[SetEquality]`       | Compares sequences as sets, ignoring order and duplicates.                                       |

Sequence attributes can use the default item comparer, a `StringComparison`, or
a custom comparer type/member:

```csharp
[OrderedEquality(StringComparison.OrdinalIgnoreCase)]
public required string[] Tags { get; init; }

[UnorderedEquality(typeof(TagComparer), nameof(TagComparer.Default))]
public required string[] Aliases { get; init; }
```

Custom equality uses the same comparer-member pattern:

```csharp
[CustomEquality(typeof(TagComparer), nameof(TagComparer.Default))]
public required string Tag { get; init; }
```

## Inherited Members

By default, public readable properties inherited from base classes participate
in generated equality. Use `IgnoreInheritedMembers = true` to compare only the
members declared on the annotated type:

```csharp
[Equatable(IgnoreInheritedMembers = true)]
public partial class DerivedPackage : PackageBase
{
    public required string Id { get; init; }
}
```

## Inequality Reporting

The nested comparer can report member-level differences:

```csharp
foreach (var inequality in PackageManifest.EqualityComparer.Default.Inequalities(left, right))
{
    Console.WriteLine(inequality);
}
```

Each `Inequality` includes a `MemberPath`, the left value, and the right value.

## Sample

Run the sample application:

```bash
dotnet run --project samples/SecureHive.Equality.Sample
```

## Development

Requires the .NET SDK pinned in `global.json`. Run all checks (build, test, lint, license) with:

```bash
make check
```

See [CONTRIBUTING.md](CONTRIBUTING.md) and [CHANGELOG.md](CHANGELOG.md).

## License

This project is licensed under the [MIT License](LICENSE).
