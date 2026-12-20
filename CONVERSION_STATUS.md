# Conversion status

## Inventory verified against source tree

- Java source files in source repository: **126**
- Corresponding C# source files in this repository: **126**
- IPA Java source files converted: **55** (including the alternate IPA17 solution)
- Standalone Java practice programs converted: **71**
- Original question text files found: **56**
- IPA folders available in source: **IPA01–IPA09, IPA10–IPA46 and IPA48–IPA55**; IPA47 is absent.

## Question references and licensing

The original source repository has no visible licence file. To avoid republishing its question statements verbatim without a stated reuse licence, the matching .txt files in this repository contain direct links to the original question files. The original Java repository has not been modified.

## Conversion

The Java files were translated into C# and grouped in matching IPA folders or the Practice folder. A per-file Scanner compatibility helper supports common Java input patterns. Common array, string, formatting, and collection APIs were translated to their C# equivalents.

Targeted fixes were also made for identified issues, including:
- IPA8: sum all rooms for the month and return the second-highest-bill Hotel object.
- IPA23: return the matching Institution object and assign its calculated grade before printing.
- IPA10, IPA11 and IPA13: align method return types and object handling with the question requirements.
- IPA41: share the input reader across withdrawal/deposit operations and update balances.
- IPA50: replace Java timestamp/exception APIs with C# equivalents.
- IPA52: correct the second-highest-salary boundary logic and department output.
- Practice programs: fix Java-only collection, character, array-copy, and stream API usages identified during review.
- Practice/avg.cs: return `-1` for a missing search value and handle missing lower/upper bounds correctly.
- IPA18: correct the VSWR setter so it accepts and assigns a value.

## Validation status

- A .NET 8 library project is included: TCS-IPA-CSharp.csproj.
- A GitHub Actions build workflow is included: .github/workflows/build.yml.
- GitHub Actions run [#53](https://github.com/vivekashyap49/.cs/actions/runs/50593674829) completed successfully on 20 December 2026 using .NET 8: **0 warnings and 0 errors**.
- The CI workflow ran sample regression tests for IPA08, IPA10, IPA11, IPA12, IPA13 and IPA23; **all seven sample scenarios passed across six IPA solutions**.
- The full collection compiles together, and the selected sample tests check representative object, filtering, sorting, aggregation and grade-update behaviour. The remaining IPA and standalone programs have not all been independently tested against every sample and edge case.
- The temporary CI-validation pull request #1 was closed after the workflow was moved to and verified on `main`.
