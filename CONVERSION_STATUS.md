# Conversion status

## Inventory verified against source tree

- Java source files in source repository: **126**
- Corresponding C# source files in this repository: **126**
- IPA Java source files converted: **55** (including the alternate IPA17 solution)
- Standalone Java practice programs converted: **71**
- Original question text files found: **56**
- IPA folders available in source: **IPA1–IPA46 and IPA48–IPA55**; IPA47 is absent.

## Question references and licensing

The original source repository has no visible licence file. To avoid republishing its question statements verbatim without a stated reuse licence, the matching .txt files in this repository contain direct links to the original question files. The original Java repository has not been modified.

## Conversion

The Java files were translated into C# and grouped in matching IPA folders or the Practice folder. A per-file Scanner compatibility helper supports common Java input patterns. Common array, string, formatting, and collection APIs were translated to their C# equivalents.

Targeted fixes were also made for identified issues, including:
- IPA8: sum all rooms for the month and return the second-highest-bill Hotel object.
- IPA10, IPA11 and IPA13: align method return types and object handling with the question requirements.
- IPA41: share the input reader across withdrawal/deposit operations and update balances.
- IPA50: replace Java timestamp/exception APIs with C# equivalents.
- IPA52: correct the second-highest-salary boundary logic and department output.
- Practice programs: fix Java-only collection, character, array-copy, and stream API usages identified during review.

## Validation status

- A .NET 8 library project is included: TCS-IPA-CSharp.csproj.
- A GitHub Actions build workflow is included: .github/workflows/build.yml.
- The workflow is active, but no workflow run result is currently available in the repository. Therefore, a successful full-repository compile has **not** been verified.
- The conversion should be treated as a broad first pass until the build workflow runs successfully and each assessment solution is checked against its sample input/output.


CI validation branch created to run the .NET 8 build workflow against the current conversion.
