# Change Log - SecureHive.Equality

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](http://keepachangelog.com/)
and this project adheres to [Semantic Versioning](http://semver.org/).

## [Unreleased]

## [2.0.0] - 2026-12-27

### Added

- `SecureHive.Equality` is now marked as compatible with trimming and Native AOT.

### Changed

- **Breaking:** `SecureHive.Equality` now targets .NET 11 instead of .NET Standard 2.0.
- `SecureHive.Equality` now includes the source generator, so a single package reference is enough.

### Removed

- **Breaking:** The separate `SecureHive.Equality.Generator` package is no longer published. Remove its reference when upgrading.

## [1.0.0] - 2026-12-22

### Added

- Initial public release of `SecureHive.Equality`, an attribute-driven equality source generation library for C#.
- Added `[Equatable]` support for partial classes, structs, records, and record structs.
- Added generated `Equals`, `GetHashCode`, and equality operators for non-record types.
- Added a generated nested `EqualityComparer` with `Default`, `Equals`, `GetHashCode`, and `Inequalities` APIs.
- Added default public property equality, with `Explicit = true` mode for opt-in member comparison.
- Added member-level equality attributes:
  - `[DefaultEquality]`
  - `[IgnoreEquality]`
  - `[StringEquality]`
  - `[PrecisionEquality]`
  - `[ReferenceEquality]`
  - `[CustomEquality]`
  - `[OrderedEquality]`
  - `[UnorderedEquality]`
  - `[SetEquality]`
- Added support for custom sequence comparers and string comparison modes on ordered, unordered, and set-style sequence equality.
- Added inequality reporting with `Inequality`, `MemberPath`, and `MemberPathSegment`.
- Added a console sample showing generated equality for classes, records, ignored members, sequence comparison, string comparison, precision comparison, reference comparison, nested comparers, and inequality reporting.
