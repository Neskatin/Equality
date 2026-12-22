using SecureHive.Equality;

var first = new PackageManifest
{
    Id = "SecureHive.Equality",
    Version = "1.0.0",
    Tags = ["source-generator", "equality"],
    Maintainers = ["SecureHive", "Community"],
    Score = 9.991,
    Revision = 1,
    Metadata = new("local"),
};

var sameForBusinessRules = new PackageManifest
{
    Id = "securehive.equality",
    Version = "1.0.0",
    Tags = ["source-generator", "equality"],
    Maintainers = ["SecureHive", "Community"],
    Score = 9.992,
    Revision = 42,
    Metadata = first.Metadata,
};

var different = new PackageManifest
{
    Id = "SecureHive.Equality",
    Version = "1.0.0",
    Tags = ["equality", "source-generator"],
    Maintainers = ["SecureHive", "Community"],
    Score = 9.991,
    Revision = 1,
    Metadata = new("local"),
};

Print("Generated Equals", first.Equals(sameForBusinessRules));
Print("Generated ==", first == sameForBusinessRules);
Print("Nested comparer", PackageManifest.EqualityComparer.Default.Equals(first, sameForBusinessRules));
Print("Different tag order", first.Equals(different));

Console.WriteLine();
Console.WriteLine("Inequalities:");
foreach (var inequality in PackageManifest.EqualityComparer.Default.Inequalities(first, different))
{
    Console.WriteLine($"- {inequality}");
}

Console.WriteLine();
Console.WriteLine("Records:");

var packageId = new PackageIdentity(
    "SecureHive.Equality",
    ["Source-Generator", "Equality"],
    Revision: 1);
var samePackageId = new PackageIdentity(
    "securehive.equality",
    ["source-generator", "equality"],
    Revision: 2);
var differentPackageId = samePackageId with { Tags = ["equality", "source-generator"] };

Print("Record generated ==", packageId == samePackageId);
Print("Record ignored revision", packageId.Equals(samePackageId));
Print("Record tag order", packageId == differentPackageId);

var score = new PackageScore("SecureHive.Equality", 9.991, Revision: 1);
var sameScore = new PackageScore("securehive.equality", 9.992, Revision: 2);
var differentScore = sameScore with { Score = 9.95 };

Print("Record struct generated ==", score == sameScore);
Print("Record struct precision", score == differentScore);

static void Print(string label, bool value)
{
    Console.WriteLine($"{label,-27}: {value}");
}

[Equatable]
public partial class PackageManifest
{
    [StringEquality(StringComparison.OrdinalIgnoreCase)]
    public required string Id { get; init; }

    public required string Version { get; init; }

    [OrderedEquality(StringComparison.OrdinalIgnoreCase)]
    public required string[] Tags { get; init; }

    [OrderedEquality(StringComparison.OrdinalIgnoreCase)]
    public required string[] Maintainers { get; init; }

    [PrecisionEquality(0.01)]
    public double Score { get; init; }

    [ReferenceEquality]
    public required PackageMetadata Metadata { get; init; }

    [IgnoreEquality]
    public int Revision { get; init; }
}

public sealed class PackageMetadata(string source)
{
    public string Source { get; } = source;

    public override string ToString() => Source;
}

[Equatable]
public sealed partial record PackageIdentity(
    [property: StringEquality(StringComparison.OrdinalIgnoreCase)] string Id,
    [property: OrderedEquality(StringComparison.OrdinalIgnoreCase)] string[] Tags,
    [property: IgnoreEquality] int Revision);

[Equatable]
public readonly partial record struct PackageScore(
    [property: StringEquality(StringComparison.OrdinalIgnoreCase)] string Id,
    [property: PrecisionEquality(0.01)] double Score,
    [property: IgnoreEquality] int Revision);
