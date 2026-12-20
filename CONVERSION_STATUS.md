# Conversion status

## Inventory

- 126 Java source files were found in the source repository.
- 126 corresponding C# source files have been added here.
- 56 question text files were found. Because the source repository does not specify a reuse licence, each corresponding `.txt` file in this repository links to the original question file rather than reproducing its full wording.
- Available IPA folders: IPA1–IPA46 and IPA48–IPA55. IPA47 is absent from the source repository.
- 71 standalone Java practice files have been converted under `Practice/`.
- The alternate IPA17 Java solution is included as `IPA17/IPA17_AnotherSolution.cs`.

## Conversion approach

The C# files preserve the original algorithms and class structures as a first-pass language conversion. A small per-file `Scanner` compatibility class supports the common Java `nextInt`, `nextDouble`, `nextBoolean`, and `nextLine` input pattern. Array helpers translate common `Arrays.copyOf` and `Arrays.toString` usage.

## Validation status

A .NET 8 project and GitHub Actions build workflow are included. The repository has not yet been certified as fully compiling or as passing every original sample input. The CI build will expose syntax and type-conversion issues that require follow-up fixes. Some source Java solutions also contain logic that conflicts with their own question text; those need individual review before being treated as assessment-ready.

## Source

Original repository: https://github.com/Arijit-SE/Java-Solutions-TCS-IPA-Questions

The original repository does not contain a visible licence file. Original question wording remains linked to its source location.
