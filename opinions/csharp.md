---
targets: [net11.0, csharp-15]
last-reviewed: 2026-12-23
sources:
  [
    andrew-lock,
    dotnet-blog,
    jetbrains-dotnet,
    jon-skeet,
    mark-seemann,
    meziantou,
    milan-jovanovic,
    ms-learn,
    stephen-toub,
  ]
---

# C#

Target C# 15, which ships with .NET 11. Use a new feature where it replaces an older idiom, not everywhere it compiles.

## Opinions

### Extension members

**Use extension blocks instead of static classes of `this`-parameter methods.** A C# 14 extension block declares the receiver once for every member in it. It also allows extension properties and operators, which the `this`-parameter syntax can't express.

Before (C# 13 and earlier):

```csharp
public static class OrderExtensions
{
    public static bool IsOpen(this Order order) => order.ClosedAt is null;

    public static decimal Total(this Order order) => order.Lines.Sum(l => l.Price);
}
```

After (C# 14):

```csharp
public static class OrderExtensions
{
    extension(Order order)
    {
        public bool IsOpen => order.ClosedAt is null;

        public decimal Total => order.Lines.Sum(l => l.Price);
    }
}
```

- **Use an extension member for a pure query or transform over a type you don't own.** For a type you own, write an instance method. The exception is a domain entity you keep as plain data, with validation, formatting, and mapping outside it.
- **Use a property when the member states a fact about the instance.** `IsEmpty` and `WordCount` read naturally as properties and awkwardly as calls.
- **Convert a method to a property only while you're already changing its callers.** The conversion breaks every call site.

([.NET Blog: Introducing C# 14](https://devblogs.microsoft.com/dotnet/introducing-csharp-14/), [Microsoft Learn: What's new in C# 14](https://learn.microsoft.com/dotnet/csharp/whats-new/csharp-14), [.NET Blog: C# 14 - Exploring extension members](https://devblogs.microsoft.com/dotnet/csharp-exploring-extension-members/), [Microsoft Learn: Extension methods design guidelines](https://learn.microsoft.com/dotnet/standard/design-guidelines/extension-methods), [dotnet/csharplang: Extension members](https://github.com/dotnet/csharplang/blob/main/proposals/csharp-14.0/extensions.md))

### The `field` keyword

**When an accessor needs validation, normalisation, or lazy logic, use the `field` keyword instead of a hand-written backing field.** Declare an explicit field only when code outside the accessors uses it. Without a named field, no other member can write the value and skip the accessor.

Before:

```csharp
public sealed class Sensor
{
    private string _name = "";

    public string Name
    {
        get => _name;
        set => _name = value.Trim();
    }
}
```

After:

```csharp
public sealed class Sensor
{
    public string Name
    {
        get;
        set => field = value.Trim();
    } = "";
}
```

([.NET Blog: Introducing C# 14](https://devblogs.microsoft.com/dotnet/introducing-csharp-14/), [dotnet/csharplang: `field` keyword in properties](https://github.com/dotnet/csharplang/blob/main/proposals/csharp-14.0/field-keyword.md))

### Null-conditional assignment

**Use null-conditional assignment (`obj?.Property = value`) instead of an `if (obj is not null)` guard.** The right-hand side runs only when the receiver isn't null, so the rewrite behaves exactly like the guard.

Before:

```csharp
if (customer is not null)
{
    customer.LastSeen = DateTimeOffset.UtcNow;
}
```

After:

```csharp
customer?.LastSeen = DateTimeOffset.UtcNow;
```

([.NET Blog: Introducing C# 14](https://devblogs.microsoft.com/dotnet/introducing-csharp-14/), [dotnet/csharplang: Null-conditional assignment](https://github.com/dotnet/csharplang/blob/main/proposals/csharp-14.0/null-conditional-assignment.md))

### Pattern matching

**Check for null with `is null` and `is not null`, and use a switch expression when each branch produces a value.** An overloaded `==` or `!=` can't change the result of an `is` pattern. A switch expression with property, relational, and type patterns replaces an `if`/`else` chain with one table. The compiler reports [CS8509](https://learn.microsoft.com/dotnet/csharp/language-reference/compiler-messages/pattern-matching-warnings) when "The switch expression does not handle all possible values of its input type". ([Microsoft Learn: Pattern matching errors and warnings](https://learn.microsoft.com/dotnet/csharp/language-reference/compiler-messages/pattern-matching-warnings))

```csharp
public static decimal DiscountFor(Customer customer) => customer switch
{
    { Tier: Tier.Gold, YearsActive: >= 5 } => 0.20m,
    { Tier: Tier.Gold } => 0.10m,
    { Tier: Tier.Silver } => 0.05m,
    _ => 0m,
};
```

Arms match from top to bottom, so put the most specific first. Keep a two-way `if` as an `if`.

([Microsoft Learn: Pattern matching](https://learn.microsoft.com/dotnet/csharp/fundamentals/functional/pattern-matching))

### Unions and closed hierarchies

**Model a fixed set of alternatives as a `union` when the case types are unrelated or aren't yours, and as a `closed` class when you own the base type. Switch over either without a discard arm.** The compiler knows every case, so when you add one, [CS8509](https://learn.microsoft.com/dotnet/csharp/language-reference/compiler-messages/pattern-matching-warnings) reports each switch that doesn't handle it. A throwing `_` arm suppresses that warning: after you add a type, "all your existing code continues to compile", and the arm throws at run time. [IDE0072](https://learn.microsoft.com/dotnet/fundamentals/code-analysis/style-rules/ide0072) suggests adding a `_` arm, so [templates/.editorconfig](../templates/.editorconfig) sets its severity to `silent`.

```csharp
public sealed record Product(int Id, string Name);
public sealed record ProductNotFound(string Sku);
public readonly union ProductLookup(Product, ProductNotFound);

public closed record PaymentResult;
public sealed record Paid(string Reference) : PaymentResult;
public sealed record Declined(string Reason) : PaymentResult;

public static class Describe
{
    public static string Lookup(ProductLookup lookup) => lookup switch
    {
        Product product => $"Found {product.Name}",
        ProductNotFound missing => $"No product with SKU {missing.Sku}",
        null => "No lookup result",
    };

    public static string Payment(PaymentResult result) => result switch
    {
        Paid paid => $"Paid, reference {paid.Reference}",
        Declined declined => $"Declined: {declined.Reason}",
    };
}
```

The `null` arm matches `default(ProductLookup)`. A union is a struct, so its default value holds no case, and "the null pattern checks whether Value is null". Without that arm, the switch compiles without a warning, and a default value throws `SwitchExpressionException`. Write the `null` arm, not `_`, so CS8509 still reports a new case. ([Microsoft Learn: Union types](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/union))

([.NET Blog: Announcing .NET 11](https://devblogs.microsoft.com/dotnet/announcing-dotnet-11/), [Lock: .NET (OK, C#) finally gets union types](https://andrewlock.net/exploring-the-dotnet-11-preview-2-dotnet-gets-union-types/), [Lock: Closed class hierarchies](https://andrewlock.net/exploring-the-dotnet-11-preview-4-closed-class-hierarchies/))

- **When an abstract base type restricts derivation with an empty `private protected` or `internal` constructor, replace `abstract` and that constructor with `closed`.** The constructor stops another assembly deriving from the type, but the compiler still reports CS8509 on a switch without `_`. A closed class is implicitly abstract, so `closed` breaks the build on a base type that code instantiates. On a public type in a shipped library, it's a breaking change. ([Lock: Closed class hierarchies](https://andrewlock.net/exploring-the-dotnet-11-preview-4-closed-class-hierarchies/))
- **Seal each derived type, or mark it `closed` too.** "Derivation isn't transitive: a non-closed descendant of a closed class can still be derived from in other assemblies." Don't add `abstract` or `sealed` to the closed class itself, because the compiler rejects both. ([Microsoft Learn: What's new in C# 15](https://learn.microsoft.com/dotnet/csharp/whats-new/csharp-15))
- **Give each expected failure its own case type, not one `Error` type with a code.** In a generic `union Result<T>(T, Error)`, a new failure is only a new string, so the arm that matches `Error` already covers it and the build stays clean. With a record per failure, such as `union ReserveBookingError(ApartmentNotFound, Overlap)`, CS8509 reports the missing arm. ([Jovanović: C# 15 Union Types vs the Result Pattern in a Use Case](https://milanjovanovic.tech/blog/csharp-union-types-vs-result-pattern))
- **Read a union with a switch expression, not a `switch` statement or an `if` chain.** CS8509 covers only the expression. Jovanović left a case out of the other two forms, and both compiled with no warnings. ([Jovanović: C# 15 Union Types vs the Result Pattern in a Use Case](https://milanjovanovic.tech/blog/csharp-union-types-vs-result-pattern))
- **Map a union to an HTTP result in the endpoint, and never return it directly.** ASP.NET Core 11 "serializes the case it holds and returns 200 OK, even for an error". ([Jovanović: C# 15 Union Types vs the Result Pattern in a Use Case](https://milanjovanovic.tech/blog/csharp-union-types-vs-result-pattern))
- **If two cases of a union have the same JSON shape, configure a classifier.** System.Text.Json serializes C# unions in .NET 11, and deserialization can't tell such cases apart without one. ASP.NET Core supports unions only in JSON bodies, "not to route, query, header, or form binding". ([.NET Blog: Announcing .NET 11](https://devblogs.microsoft.com/dotnet/announcing-dotnet-11/))

### Collection expressions

**Create and combine collections with collection expressions (`[...]`), not a constructor with an initializer or a `Concat().ToArray()` chain.** One syntax covers arrays, `List<T>`, spans, and immutable collections. The compiler picks the cheapest construction for the target type, and the spread element `..` replaces allocating concatenation.

Before:

```csharp
var ids = new List<int> { 1, 2, 3 };
int[] merged = first.Concat(second).ToArray();
```

After:

```csharp
List<int> ids = [1, 2, 3];
int[] merged = [.. first, .. second];
```

The target type must be explicit: `List<int> ids = [...]`, not `var ids = [...]`. The second form fails with [CS9176](https://learn.microsoft.com/dotnet/csharp/language-reference/compiler-messages/array-declaration-errors#invalid-collection-initializer), "There is no target type for the collection expression". ([Lock: Introducing collection expressions in C# 12](https://andrewlock.net/behind-the-scenes-of-collection-expressions-part-1-introducing-collection-expressions-in-csharp12/))

To pass a capacity or a comparer, put a `with(...)` element first, as in `HashSet<string> names = [with(StringComparer.OrdinalIgnoreCase), "Alice", "ALICE"];`. It calls the collection's constructor or factory method with those arguments, so a comparer is no longer a reason to go back to `new`.

([Microsoft Learn: Collection expressions](https://learn.microsoft.com/dotnet/csharp/language-reference/operators/collection-expressions), [Microsoft Learn: What's new in C# 15](https://learn.microsoft.com/dotnet/csharp/whats-new/csharp-15))

### Records

**Keep a record to the data it's constructed from: no derived state, and no collection members.** The generated members behave as the syntax suggests only when every property is a constructor parameter stored unchanged. Catch these two cases in review:

- **A property initialized from a parameter goes stale under `with`.** `with` doesn't re-run the constructor. It lowers to roughly `var copy = original.<Clone>$(); copy.Value = 3;`, and the copy constructor copies every field _before_ the assignments run. A property computed at construction keeps its old value when `with` changes the parameter it came from. ([Skeet: Unexpected inconsistency in records](https://codeblog.jonskeet.uk/2025/07/19/unexpected-inconsistency-in-records/), [Skeet: Records and the `with` operator, redux](https://codeblog.jonskeet.uk/2025/07/29/records-and-the-with-operator-redux/))

  ```csharp
  // Wrong: Even is computed once, at construction
  public sealed record Number(int Value)
  {
      public bool Even { get; } = (Value & 1) == 0;
  }

  Number n3 = new Number(2) with { Value = 3 };  // Number { Value = 3, Even = True }

  // Right: derived on read, so it always follows Value
  public sealed record Number(int Value)
  {
      public bool Even => (Value & 1) == 0;
  }
  ```

- **A collection member breaks value equality.** The generated `Equals` compares members with `EqualityComparer<T>.Default`. `ImmutableList<T>` doesn't override `Equals`, so it compares by reference, and two records with identical contents aren't equal. Use a collection member only when you want reference equality, such as instances shared within one object graph. Otherwise, keep the collection outside the record, or document that the collection member compares by reference. ([Skeet: Records and Collections](https://codeblog.jonskeet.uk/2025/03/27/records-and-collections/))

### Sealed classes

**Seal every class and record that isn't designed for inheritance, public ones included.** A type is designed for inheritance when it's `abstract` or `closed`, or has a `virtual` member. Sealing records the decision not to extend the type by inheritance, and you can undo it: "While sealing an unsealed class is a breaking change, unsealing a sealed class isn't." ([Seemann: Pendulum swing: sealed by default](https://blog.ploeh.dk/2021/03/08/pendulum-swing-sealed-by-default/))

Sealing also lets the JIT turn virtual calls into direct calls and check a type in one comparison. On .NET 6, Meziantou measured an `is` check at 1.66 ns against an unsealed type and 0.15 ns against a sealed one. The .NET runtime team has "adopted a general policy that all non-public types that can be sealed should be". ([Meziantou: Performance benefits of sealed class in .NET](https://www.meziantou.net/performance-benefits-of-sealed-class.htm), [Toub: Performance Improvements in .NET 6](https://devblogs.microsoft.com/dotnet/performance-improvements-in-net-6/))

```csharp
// The default: nothing is meant to derive from it.
public sealed class Basket
{
    private readonly List<decimal> _prices = [];

    public decimal Total => _prices.Sum();

    public void Add(decimal price) => _prices.Add(price);
}

// Designed for inheritance: abstract, with the member a derived type supplies.
public abstract class Shape
{
    public abstract double Area { get; }
}

public sealed class Circle(double radius) : Shape
{
    public override double Area => Math.PI * radius * radius;
}
```

[templates/.editorconfig](../templates/.editorconfig) enforces the rule. [CA1852](https://learn.microsoft.com/dotnet/fundamentals/code-analysis/quality-rules/ca1852) and [MA0053](https://github.com/meziantou/Meziantou.Analyzer/blob/3.0.357/docs/Rules/MA0053.md) report an unsealed non-public class, and `MA0053.public_class_should_be_sealed = true` extends MA0053 to public classes and records. On SDK 11.0.100 with Meziantou.Analyzer 3.0.357, MA0053 doesn't report a public class that's abstract, has a `virtual` member, or derives from `Exception`. CA1852 still reports a non-public class that has a `virtual` member when nothing in its assembly derives from it, so seal that one too. ([Meziantou: Performance benefits of sealed class in .NET](https://www.meziantou.net/performance-benefits-of-sealed-class.htm))

- **In a published library, seal a public class in the release that adds it.** A later release can't: "DISALLOWED: Sealing a type that was previously unsealed". ([Microsoft Learn: Change rules for compatibility](https://learn.microsoft.com/dotnet/core/compatibility/library-change-rules))
- **When an EF Core entity uses lazy-loading proxies, leave it unsealed.** A proxy lazy-loads a navigation that "must be `virtual` and on a class that can be inherited from". Those `virtual` navigations make a public entity a type designed for inheritance, so MA0053 doesn't report it. ([Microsoft Learn: Lazy loading of related data](https://learn.microsoft.com/ef/core/querying/related-data/lazy))

### Nullable reference types

**Enable nullable reference types in every project, and make nullable warnings errors.** Set `<Nullable>enable</Nullable>` and `<WarningsAsErrors>nullable</WarningsAsErrors>` in `Directory.Build.props`.

- Never use `#nullable disable` in new code.
- Use the null-forgiving operator `!` only where flow analysis can't see the value, such as a property a serializer or test setup fills in. Justify every `!` in review.
- Keep `ArgumentNullException.ThrowIfNull` at public API boundaries. Annotations exist only at compile time, so they don't stop unannotated or reflection-based callers.

([Microsoft Learn: Nullable reference types](https://learn.microsoft.com/dotnet/csharp/nullable-references))

### Analyzers

**Set the built-in analyzers to `latest-recommended`, enforce code style in the build, and add Meziantou.Analyzer.** In `Directory.Build.props`:

```xml
<PropertyGroup>
  <AnalysisLevel>latest-recommended</AnalysisLevel>
  <EnforceCodeStyleInBuild>true</EnforceCodeStyleInBuild>
</PropertyGroup>
```

- **`latest-recommended`:** Picks up new rules with each SDK, without the noise of `all`.
- **`EnforceCodeStyleInBuild`:** Reports `.editorconfig` style rules (`IDExxxx`) in the build, not only in the IDE, so CI and editors agree.
- **Meziantou.Analyzer:** Adds correctness rules the SDK lacks, such as culture-sensitive string operations, `CancellationToken` forwarding, and async mistakes. Add other analyzers alongside it for rules it doesn't cover. Skip StyleCop if `dotnet format` already enforces your formatting.

Fix each diagnostic, or suppress it with a written justification. Never lower severity across the board.

([Microsoft Learn: Code analysis overview](https://learn.microsoft.com/dotnet/fundamentals/code-analysis/overview), [Meziantou: The Roslyn analyzers I use](https://www.meziantou.net/the-roslyn-analyzers-i-use.htm), [Meziantou: Meziantou.Analyzer](https://github.com/meziantou/Meziantou.Analyzer))

### Smaller opinions

- **Take `Span<T>` and `ReadOnlySpan<T>` parameters in new APIs.** C# 14's implicit span conversions let callers pass arrays without an allocation. In .NET 10, span overloads win overload resolution in more cases, which is a breaking change. ([Microsoft Learn: What's new in C# 14](https://learn.microsoft.com/dotnet/csharp/whats-new/csharp-14), [Microsoft Learn: Breaking changes in .NET 10](https://learn.microsoft.com/dotnet/core/compatibility/10)) To add a span overload when no shipped overload takes a type that converts to it, such as beside a lone `IEnumerable<T>` overload, give it `[OverloadResolutionPriority(1)]`, as [library-compatibility.md](library-compatibility.md) describes. Without it, a C# 13 caller that passes an array gets an ambiguous call. A caller on C# 12 or earlier gets one even with the attribute, because the compiler honours it only from C# 13. Leave the attribute off when any shipped overload takes such a type, such as `T[]`, `Span<T>`, or `string` beside `ReadOnlySpan<char>`. The new overload makes no call with that type ambiguous, so the attribute only moves more callers to the span overload without an error. Baseline validation doesn't see that move. ([Microsoft Learn: OverloadResolutionPriority attribute](https://learn.microsoft.com/dotnet/csharp/language-reference/attributes/general#overloadresolutionpriority-attribute))
- **Use `nameof(List<>)` on unbound generics instead of hard-coded type names in diagnostics and exceptions.** ([Microsoft Learn: What's new in C# 14](https://learn.microsoft.com/dotnet/csharp/whats-new/csharp-14))
- **Leave nested loops with a labelled `break` or `continue`, not a Boolean flag or a `goto`.** Put the label on the loop, as in `outer: for (...)`, and write `break outer;` or `continue outer;`. [IDE0410](https://learn.microsoft.com/dotnet/fundamentals/code-analysis/style-rules/ide0410) reports the flag and `goto` patterns that a labelled jump replaces. ([Microsoft Learn: What's new in C# 15](https://learn.microsoft.com/dotnet/csharp/whats-new/csharp-15))
- **Use `StringComparison.Ordinal` for every machine-facing comparison, and `CultureInfo.InvariantCulture` for every machine-facing format or parse.** Never use `StringComparison.InvariantCulture`: its collation isn't invariant. For details, see [globalization.md](globalization.md).
- **Clone records with `with`, and never declare an instance `Clone()` method.** It conflicts with the compiler-generated clone. If you want a named method, wrap `with` in an extension method. ([Meziantou: Adding a Clone method to a C# record](https://www.meziantou.net/adding-a-clone-method-to-a-csharp-record.htm))

## Coming next (preview, not yet the opinion)

C# 15 includes a preview of new memory safety rules, planned to ship as a C# 16 feature in .NET 12. ([Lander: Improving C# Memory Safety](https://devblogs.microsoft.com/dotnet/improving-csharp-memory-safety/)) Under them, `unsafe` on a member means its callers must also be in an `unsafe` context, and declaring a pointer type no longer needs one. It takes `<LangVersion>preview</LangVersion>` and the `updated-memory-safety-rules` feature flag, so don't enable it in shipping code. For the plan, see [security.md](security.md#coming-next-preview-not-yet-the-opinion). ([Microsoft Learn: What's new in C# 15](https://learn.microsoft.com/dotnet/csharp/whats-new/csharp-15))
