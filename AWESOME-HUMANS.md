# Awesome humans

These are the vetted sources behind every opinion in this repository. An opinion can use content only if it traces to a source listed here, or cites a reserved `house:<profile>` ID described below.

To propose a source, [suggest it for vetting](https://github.com/awesome-humans/website/issues/new?template=suggest-source.yml&ecosystem=.NET). If you're a listed source and don't want your work cited, [ask to opt out](https://github.com/awesome-humans/website/issues/new?template=opt-out.yml). For how both work, see [Want in or out?](https://awesome-humans.net/want-in-or-out/)

## Admission criteria

Every awesome-humans ecosystem admits a source by the same rules, in [awesome-humans/website: Admission criteria](https://github.com/awesome-humans/website/blob/main/pages/conventions/admission-criteria.md). Read it before you vet a source or cite one. It defines the track record a source needs, the reserved `house:` prefix, the `**Discovery-only.**` and `**Corroborate.**` markings, and the references an opinion can link without vetting. This roster applies the rules for independence this way:

- `avalonia-blog`, `james-montemagno`, `maarten-balliauw`, and `shay-rojansky` each record a usage limit under [Source notes](#source-notes).
- Vendor work with critical distance needs no limit, as from `stephen-toub` or `khalid`.
- `duende-blog` and `telerik-blog` are on the [Watch list](#watch-list-track-record-still-forming-or-previously-strong-but-now-dormant) because their bylines vary and a usage limit can't address independence that changes with the author.

### How the roster is organised

- **IDs:** Each source has a stable `id`, which `sources:` metadata uses.
- **Order:** Rows in every roster table, and the sections under [Source notes](#source-notes), are sorted by `id`. Insert a new source in order.
- **Tables:** A row holds only what identifies a source: its ID, its kind, where to read it, what it covers, and how far back it goes.
- **Kind:** `person` or `publication`. A newsletter or link blog that one person writes is still a `publication`. A person's Source link text starts with their name, as in `Andrew Lock: .NET Escapades`, because the site takes the name from it.
- **Notes:** The evidence behind a row goes in its notes section, in the shape [Source notes](#source-notes) describes, one sentence per line. Rows stay short, and a reworded sentence shows in a diff as that one sentence.
- **Decision log:** Entries run newest first, so add each one at the top, under the header row. Each entry gives the decision and the fact behind it. The evidence is in the source's notes and the pull request. It's the only table Prettier doesn't align: `<!-- prettier-ignore -->` stops one long Detail cell from realigning every row.

## Citable: quotable in opinions and templates

Every source here meets all four criteria. The `Since` column shows the length of each record, and any independence concern, conflict of interest, or usage limit is in the source's section under [Source notes](#source-notes).

The table lists 35 sources: 25 people and 10 publications.

| id                   | Kind        | Source                                                                                                                                               | Focus                                                                                                           | Since                                       |
| -------------------- | ----------- | ---------------------------------------------------------------------------------------------------------------------------------------------------- | --------------------------------------------------------------------------------------------------------------- | ------------------------------------------- |
| `aaron-stannard`     | person      | [Aaron Stannard: Aaronontheweb](https://aaronstannard.com/) and his posts on the [Petabridge blog](https://petabridge.com/blog/)                     | OSS versioning and compatibility, property and performance testing, Akka.NET, checking agent code, agent skills | 2010                                        |
| `andrew-lock`        | person      | [Andrew Lock: .NET Escapades](https://andrewlock.net/)                                                                                               | ASP.NET Core internals, "Exploring .NET" per-release series                                                     | 2016                                        |
| `ardalis`            | person      | [Steve Smith: ardalis.com](https://ardalis.com/) and [DevIQ](https://deviq.com/)                                                                     | Application architecture, Clean Architecture and DDD, design patterns and principles                            | 2003                                        |
| `aspnet-blog`        | publication | [ASP.NET Core category, .NET Blog](https://devblogs.microsoft.com/dotnet/category/aspnetcore/)                                                       | ASP.NET Core announcements & deep-dives                                                                         | ~2004                                       |
| `avalonia-blog`      | publication | [Avalonia UI blog](https://avaloniaui.net/blog) and [docs](https://docs.avaloniaui.net/)                                                             | Cross-platform desktop UI, rendering                                                                            | ~2022                                       |
| `awesome-avalonia`   | publication | [awesome-avalonia](https://github.com/AvaloniaCommunity/awesome-avalonia)                                                                            | Curated Avalonia library/resource list                                                                          | 2020                                        |
| `awesome-blazor`     | publication | [awesome-blazor](https://github.com/AdrienTorris/awesome-blazor)                                                                                     | Curated Blazor library/resource list                                                                            | 2018                                        |
| `awesome-dotnet`     | publication | [awesome-dotnet](https://github.com/quozd/awesome-dotnet)                                                                                            | Curated library/tool list                                                                                       | 2014                                        |
| `code-with-mukesh`   | person      | [Mukesh Murugan: CodeWithMukesh](https://codewithmukesh.com/)                                                                                        | Best-practice roundups, EF Core, benchmarks                                                                     | 2020                                        |
| `csharp-digest`      | publication | [C# Digest](https://csharpdigest.net/)                                                                                                               | Weekly newsletter aggregation                                                                                   | ~2017                                       |
| `damien-bowden`      | person      | [Damien Bowden: damienbod](https://damienbod.com/)                                                                                                   | ASP.NET Core security, OpenID Connect, BFF, passkeys                                                            | 2013                                        |
| `daniel-marbach`     | person      | [Daniel Marbach: planetgeek.ch](https://www.planetgeek.ch/author/danielmarbach/) and his posts on the [Particular blog](https://particular.net/blog) | Allocation-aware performance, Azure Service Bus and messaging, async, trimming and Native AOT                   | 2009                                        |
| `derek-comartin`     | person      | [Derek Comartin: CodeOpinion](https://codeopinion.com/)                                                                                              | Event-driven architecture, messaging, CQRS, DDD, modular monoliths                                              | 2012                                        |
| `dotnet-blog`        | publication | [.NET Blog](https://devblogs.microsoft.com/dotnet/)                                                                                                  | Everything .NET; canonical announcements                                                                        | ~2004                                       |
| `fsharp-weekly`      | publication | [Sergey Tihon: F# Weekly](https://sergeytihon.com/category/f-weekly/)                                                                                | Weekly F# link aggregation                                                                                      | 2011                                        |
| `gerald-versluis`    | person      | [Gerald Versluis](https://blog.verslu.is/)                                                                                                           | .NET MAUI, Xamarin, Blazor Hybrid                                                                               | 2015                                        |
| `james-montemagno`   | person      | [James Montemagno](https://montemagno.com/)                                                                                                          | Xamarin/.NET MAUI, cross-platform mobile                                                                        | ~2012                                       |
| `jeremy-miller`      | person      | [Jeremy D. Miller: The Shade Tree Developer](https://jeremydmiller.com/)                                                                             | Messaging, event sourcing, persistence, dependency injection, testing long-lived codebases                      | 2007                                        |
| `jetbrains-dotnet`   | publication | [JetBrains .NET Blog](https://blog.jetbrains.com/dotnet/)                                                                                            | C# language features, tooling                                                                                   | ~2010s                                      |
| `jon-skeet`          | person      | [Jon Skeet's coding blog](https://codeblog.jonskeet.uk/)                                                                                             | C# language semantics (records, generics, equality), date/time correctness, API design                          | 2005                                        |
| `khalid`             | person      | [Khalid Abuhakmeh](https://khalidabuhakmeh.com/) and his posts on the [Duende blog](https://duendesoftware.com/blog)                                 | Practical .NET, tooling; identity and OpenID Connect since 2025                                                 | ~2012                                       |
| `maarten-balliauw`   | person      | [Maarten Balliauw](https://blog.maartenballiauw.be/) and his posts on the [Duende blog](https://duendesoftware.com/blog)                             | ASP.NET Core security, passkeys, OpenID Connect, C# language features, NuGet                                    | 2006                                        |
| `mark-seemann`       | person      | [Mark Seemann: ploeh blog](https://blog.ploeh.dk/)                                                                                                   | Unit testing and TDD, dependency injection, type-driven and functional design in C#, code quality               | 2006                                        |
| `meziantou`          | person      | [Gérald Barré: Meziantou's blog](https://www.meziantou.net/)                                                                                         | C# language, analyzers, practical best practices                                                                | ~2015                                       |
| `milan-jovanovic`    | person      | [Milan Jovanović](https://www.milanjovanovic.tech/blog)                                                                                              | Architecture, EF Core, CQRS, modular monoliths                                                                  | ~2020                                       |
| `ms-learn`           | publication | [Microsoft Learn: .NET docs](https://learn.microsoft.com/dotnet/) and [Azure Architecture Center](https://learn.microsoft.com/azure/architecture/)   | Official documentation, breaking changes, architecture e-books, cloud design patterns                           | ~2016 (docs.microsoft.com era; MSDN before) |
| `nicholas-blumhardt` | person      | [Nicholas Blumhardt](https://nblumhardt.com/)                                                                                                        | Structured logging (Serilog), DI/IoC (Autofac), tracing and diagnostics                                         | 2007                                        |
| `oskar-dudycz`       | person      | [Oskar Dudycz: Event-Driven.io](https://event-driven.io/)                                                                                            | Event sourcing, event-driven architecture, CQRS, vertical slices                                                | 2011                                        |
| `rockford-lhotka`    | person      | [Rockford Lhotka: blog.lhotka.net](https://blog.lhotka.net/) and his [weblog archive](https://lhotka.net/weblog/index.html)                          | CSLA .NET, Blazor render modes and per-user state, building AI agents in .NET                                   | 2004                                        |
| `scott-wlaschin`     | person      | [Scott Wlaschin: F# for Fun and Profit](https://fsharpforfunandprofit.com/)                                                                          | F#, functional design, domain modelling                                                                         | 2012                                        |
| `shay-rojansky`      | person      | [Shay Rojansky](https://www.roji.org/)                                                                                                               | .NET ↔ PostgreSQL mapping (Npgsql), EF Core internals                                                           | 2014                                        |
| `stephen-cleary`     | person      | [Stephen Cleary](https://blog.stephencleary.com/)                                                                                                    | Async and concurrency, `SynchronizationContext` and `ConfigureAwait`, cancellation                              | 2008                                        |
| `stephen-toub`       | person      | [Stephen Toub (author page)](https://devblogs.microsoft.com/dotnet/author/toub/)                                                                     | Runtime/BCL performance, async internals                                                                        | ~2005                                       |
| `steve-gordon`       | person      | [Steve Gordon](https://www.stevejgordon.co.uk/)                                                                                                      | High-performance .NET, HttpClient, Span/ArrayPool                                                               | ~2016                                       |
| `william-woodruff`   | person      | [William Woodruff: ENOSUCHBLOG](https://blog.yossarian.net/)                                                                                         | GitHub Actions security, CI/CD and package supply chain, zizmor                                                 | 2015                                        |

## Watch list: track record still forming, or previously strong but now dormant

A watch-list source is never cited. `scripts/validate-sources.cs` rejects a watch-list ID in any `sources:` list, however good the back catalogue. Use these sources for discovery and cross-checking: follow a claim you find here to a citable source, and cite that. `vet-source` re-evaluates them when a blocker might have cleared.

| id                 | Kind        | Source                                                                 | Focus                                                        | Since |
| ------------------ | ----------- | ---------------------------------------------------------------------- | ------------------------------------------------------------ | ----- |
| `barry-dorrans`    | person      | [Barry Dorrans: idunno.org](https://idunno.org/)                       | .NET security, CVE triage, supply chain                      | 2025  |
| `chris-sainty`     | person      | [Chris Sainty](https://chrissainty.com/)                               | Blazor components, routing, auth                             | 2018  |
| `duende-blog`      | publication | [Duende Software blog](https://duendesoftware.com/blog)                | IdentityServer, BFF, OpenID Connect and SAML                 | 2020  |
| `mikesdotnetting`  | person      | [Mike Brind: Mikesdotnetting](https://www.mikesdotnetting.com/)        | ASP.NET web dev, Razor Pages                                 | 2007  |
| `morning-brew`     | publication | [The Morning Brew](https://blog.cwa.me.uk/)                            | Daily .NET link aggregation                                  | 2008  |
| `ms-aspire-skills` | publication | [Microsoft: Aspire skills](https://github.com/microsoft/aspire-skills) | Agent skills for Aspire AppHosts, monitoring, and migration  | 2026  |
| `ms-dotnet-skills` | publication | [.NET team: dotnet/skills](https://github.com/dotnet/skills)           | Agent skills for .NET, C#, MSBuild, testing, and diagnostics | 2026  |
| `nick-polyak`      | person      | [Nick Polyak (Dev.to)](https://dev.to/npolyak)                         | Avalonia/WPF/XAML architecture, reactive patterns            | 2008  |
| `scott-brady`      | person      | [Scott Brady](https://www.scottbrady.io/)                              | OAuth, OpenID Connect, identity, cryptography                | —     |
| `syncfusion-blog`  | publication | [Syncfusion Blogs](https://www.syncfusion.com/blogs/)                  | Release summaries, performance roundups                      | —     |
| `telerik-blog`     | publication | [Telerik Blogs: .NET](https://www.telerik.com/blogs)                   | Release summaries                                            | —     |
| `udi-dahan`        | person      | [Udi Dahan: The Software Simplist](https://udidahan.com/)              | SOA, messaging, service boundaries, domain events            | ~2007 |

## Named references

The [admission criteria](https://github.com/awesome-humans/website/blob/main/pages/conventions/admission-criteria.md#reserved-ids-markings-and-references) define a reference and the rules for citing one, such as pinning a line anchor to a commit. They also define a reference fact, which a reference supports without a roster source. For a choice or a judgement, a reference only corroborates a roster source. A reference never appears in `sources:`. A package's or tool's own repository already qualifies when an opinion names it, official or not, so it isn't listed here. That covers `dotnet/sdk` for the `dotnet` CLI, and `dotnet/dotnet-docker` for the official container images and their tags. This roster also names:

- **[dotnet/csharplang](https://github.com/dotnet/csharplang):** The proposal or design notes for a C# feature an opinion names, for how the feature behaves, not whether to use it.
- **[fsharp/fslang-design](https://github.com/fsharp/fslang-design):** The RFC for an F# language or FSharp.Core feature an opinion names, for how the feature behaves, not whether to use it.
- **[dotnet/designs](https://github.com/dotnet/designs):** The design document for a .NET platform feature an opinion names.
- **[dotnet/core](https://github.com/dotnet/core):** Release notes and known issues for a .NET release an opinion targets.

A guidance repository, such as `dotnet/skills`, is a source, not a reference, so propose it with `vet-source`. An archived repository's content has moved, such as `dotnet/aspire` to `microsoft/aspire`, so cite where it went.

## Opted out

A source moves here when its author asks to stop being cited. Its row keeps the same five columns, and its section under [Source notes](#source-notes) goes. The ID stays reserved, so a later suggestion of the source is turned away, and `scripts/validate-sources.cs` rejects it in any `sources:` list. An opt-out from any awesome-humans ecosystem covers this one too, so `vet-source` reads every other ecosystem's Opted out section before admitting anyone. Opting back in is a suggestion like any other, and the source leaves this section only on admission. For the policy, see [Want in or out?](https://awesome-humans.net/want-in-or-out/)

No source has opted out.

## Source notes

Each section holds the evidence behind a row: the track record, what a citation can rest on, and any conflict to declare. Each source has at most one section, sorted by ID. A source with nothing to record has none.

Write each section in this shape:

1. **Verdict:** Open with the verdict in a line or two. For a watch-listed source, say what blocks it. A short note stops here.
2. **Labelled bullets:** A longer note continues with one `**Label:**` bullet per criterion or rule that has something to record, in this order, leaving out empty labels:
   1. **Scope**
   2. **Longevity** or **Dormancy**
   3. **Depth**
   4. **Accuracy**
   5. **Authorship**
   6. **Independence**
   7. **Conflict of interest**
   8. **Cite** for a citable source, or **Use** for a watch-listed one
   9. **Re-evaluate**
3. **One sentence per line:** Put each sentence on its own line, indented under its bullet, so a reworded sentence shows in a diff as that one sentence.

The check reads markings from the whole section, heading included, so `**Discovery-only.**` or `**Corroborate.**` in either place marks the source.

### `aaron-stannard`: Citable

Citable on his code-backed engineering posts and on the dotnet-skills he wrote himself, with a conflict on anything Petabridge sells.

- **Scope:** Includes [dotnet-skills](https://github.com/Aaronontheweb/dotnet-skills), at v1.6.0 on 2026-09-16 with 37 skills and 6 subagents, which counts as authored documentation.
  It was watch-listed as a separate source on 2026-09-25 and merged into this ID the same day: the track record follows the person, so the repository's 2025-11-12 start doesn't hold it back.
- **Longevity:** Writing on aaronstannard.com since [2010-05-14](https://aaronstannard.com/blog/page19/), and on the Petabridge blog since 2015.
  Together they show posts in every year from 2010 to 2026, and both are live, with posts on 2026-08-21 and 2026-09-23.
  The personal blog thins to a few posts a year from 2016 to 2019, with a longest gap of 347 days (2018-10-16 to 2019-09-28), and the Petabridge blog fills those years.
- **Depth:** ["Introducing NBench"](https://aaronstannard.com/introducing-nbench/) starts from a throughput regression that unit tests couldn't catch.
  ["Property Testing in C# with FsCheck"](https://aaronstannard.com/fscheck-property-testing-csharp-part1/) works a shuffle through to a shrunk counter-example.
  ["Extend-Only Design"](https://aaronstannard.com/extend-only-design/) and ["OSS Compatibility Standards"](https://aaronstannard.com/oss-compatibility-standards/) reason through schema and API evolution in code.
  His 2026 "Software 2.0" series is the most concrete .NET-specific writing found on verifying agent-written code.
  It reports failures as well as wins: ["Planning and Verifying a Greenfield Project"](https://aaronstannard.com/software-2.0-case-study-textforge/) records the agent writing tests that only "checked the 'has test coverage' box".
  dotnet-skills publishes [evaluations](https://github.com/Aaronontheweb/dotnet-skills-evals), but they're small: 15 Akka.NET tasks, judged by the model that wrote the code.
- **Accuracy:** Sound, with in-post corrections on record.
  [".NET Core is Boiling the Ocean"](https://aaronstannard.com/dotnetcore-boil-ocean/) (2016) includes Miguel de Icaza's correction on WebAssembly and Mono.
  ["The New Rules for Playing in Microsoft's Open Source Sandbox"](https://aaronstannard.com/new-rules-dotnet-oss/) (2020) includes an `EDIT` that retracts a misreading of David Fowler.
  dotnet-skills is weaker, because nothing compiles its samples: its own `AGENTS.md` says "There is no build system, tests, or compiled output."
  On 2026-09-25, against SDK 10.0.400, the `testcontainers` samples failed with CS0246 against Testcontainers 4.15.0, which their own `Version="*"` references restore, and a `csharp-coding-standards` value object failed with CS0111.
  The same skill's records hold collections, which breaks value equality, and `with` bypasses a validating record.
  The package examples pin xUnit v2, FluentAssertions 6 and 7, and `Verify.Xunit`, which pulls in xUnit v2.
  Six skills ship CI on `dotnet-version: 9.0.x`, with 22 mutable action tags and no SHA pins.
  Its release notes do record corrections, including "fabricated APIs, compile errors" in the OpenTelemetry skill, and guidance that wrongly called adding optional parameters binary-compatible.
- **Authorship:** He made 68 of 82 dotnet-skills commits, but the skills that held up best under checking (`aot-trimming`, `csharp-nullable-reference-types`, and `opentelementry-dotnet-instrumentation` (sic)) came largely from Daniel Marbach, Mauro Servienti, and Tomasz Masternak of Particular Software.
  Their work isn't citable under this ID. Marbach's is citable under `daniel-marbach`, and the others aren't vetted.
- **Conflict of interest:** He's CEO of Petabridge, which sells Akka.NET support plans, consulting, and training, and sells the Phobos monitoring product through Sdkbin, a marketplace he built.
  Never cite him alone on adopting Akka.NET, the actor model, or Phobos.
  The same limit covers the six dotnet-skills skills and one subagent on Akka.NET.
  The posts on his workflow promote his free AI tooling (dotnet-skills, dotnet-slopwatch, and Netclaw), a milder conflict to flag where an opinion names one of them.
  On [2026-06-10](https://petabridge.com/blog/why-akkadotnet-remove-fluentassertions/), he removed FluentAssertions from Akka.NET on licensing grounds at a cost in convenience, which is evidence of critical distance.
- **Cite:** The engineering posts.
  Much of the catalogue is essays on the .NET ecosystem, open-source economics, and running a business, which argue from experience, not evidence.
  Cite Petabridge posts for mechanism, not adoption: it's his company's blog, with Akka.NET release announcements beside the technical posts.
  Cite a dotnet-skills skill only after its history shows he wrote it, and only for the principle it states: never its package versions or CI pins, and never a code sample you haven't compiled against the citing file's `targets`.

### `andrew-lock`: Citable

The standard reference for ASP.NET Core internals outside Microsoft, and author of _ASP.NET Core in Action_.

### `ardalis`: Citable, **Corroborate.**

Marked for mixed depth, and conflicted on the architecture and data-access topics he'd be cited for.

- **Scope:** The ID also covers [DevIQ](https://deviq.com/), published by NimblePros with Sarah Dutkiewicz, and the authored documentation at [specification.ardalis.com](https://specification.ardalis.com/) and the [Clean Architecture design decisions](https://cleanarchitecture.ardalis.com/).
  The documentation counts as writing; the repositories' commits and releases don't.
- **Longevity:** Writing since [2003-02-04](https://ardalis.com/first-post/), across four earlier blogs and the current domain.
  He's live: the latest post is from 2026-08-19, at about one a month as his effort moves to video and courses.
- **Depth:** ["Domain Modeling - Anemic Models"](https://ardalis.com/domain-modeling-anemic-models/) works a concrete failure through to the principle.
  ["From Microservices to Modular Monoliths"](https://ardalis.com/from-microservices-to-modular-monoliths/) has no migration guidance and ends on a discount code, and the Specification v9 post is release paraphrase by his own account.
  DevIQ is reference-grade on definitions and taxonomy, strongest on [design patterns](https://deviq.com/design-patterns/).
  Its entries argue in prose and diagrams, not code or measurements, so cite a measured source beside it for any claim an opinion rests on.
- **Accuracy:** Sound: no claim found reversed or left standing wrong.
  In ["Avoid Using C# Events"](https://ardalis.com/avoid-using-csharp-events-in-aspnetcore-apps/), the logged memory figures don't increase steadily and there's no control loop, so cite the argument, not the measurements.
- **Independence:** Co-founder of NimblePros and a Microsoft MVP, not an employee, so no independence limit.
- **Conflict of interest:** He sells training, mentoring, and courses, and maintains Ardalis.Specification, GuardClauses, Result, SmartEnum, and the Clean Architecture template.
  The DevIQ entries nearest data access recommend Ardalis.Specification, whose `Include` and `AsNoTracking` surface is a query object, not a Specification in Evans's sense, so never present that pattern as settled.
- **Cite:** The .NET posts. Most of the 2026 output is AI and agent tooling.
  GuardClauses, Result, and SmartEnum have had no release in about two years, and his Microsoft e-book [Architect modern web applications](https://learn.microsoft.com/dotnet/architecture/modern-web-apps-azure/) is still edition v8.0, so neither is current guidance for `net10.0`.

### `aspnet-blog`: Citable

The ASP.NET Core category of `dotnet-blog`: the same publisher and editorial standard, narrowed to ASP.NET Core posts.

### `avalonia-blog`: Citable

A product-team blog, release-driven and close to marketing: cite it and the docs for how something works, not whether to adopt it.

- **Scope:** Widened on 2026-08-20 to the project's own documentation, which explains mechanism the blog doesn't, under the same limit.
- **Longevity:** About four years, which is over the two-year minimum.
- **Independence:** The concern stands however long the record grows.

### `awesome-avalonia`: Citable, **Discovery-only.**

A discovery channel, not an opinion source. Backed by the Avalonia community organisation and actively maintained.

### `awesome-blazor`: Citable, **Discovery-only.**

A discovery channel, not an opinion source.

### `awesome-dotnet`: Citable, **Discovery-only.**

Library discovery. Verify its recommendations independently.

### `barry-dorrans`: Watch list

Blocked on longevity alone.
Depth and accuracy are recorded here, so a promotion is quick.

- **Longevity:** [idunno.org](https://idunno.org/) has been a blog only since 2025-11-18, with ten posts, the latest on 2026-08-03.
  The domain is older, and Wayback captures go back to 2003-06-04, but from at least 2015 to 2025-11-17 it was a static conference and biography page. A December 2024 capture still advertised a September 2020 talk as upcoming.
  Talks filled the decade between, and they're out of scope, so the record that counts is under a year.
- **Depth:** ["The year in .NET Security"](https://idunno.org/the-year-in-net-security/) takes CVE-2025-55248, CVE-2025-55247, and CVE-2025-30399 from root cause to the API that replaced the vulnerable one.
  ["Protecting your .NET app from Server-Side Request Forgery"](https://idunno.org/protecting-your-net-app-from-server-side-request-forgery-ssrf-vulnerabilities/) reasons from the Capital One breach and the cloud metadata endpoint to mitigation code.
  The code-signing post has about three thousand words of workflow configuration.
- **Accuracy:** He adds dated in-post updates when Microsoft renames a product.
- **Independence:** He's Microsoft's .NET security lead, and he writes CVE mechanism from the inside, not adoption copy, so no independence limit would apply once he clears the longevity bar.
- **Re-evaluate:** From 2027-11, when the blog turns two.

### `chris-sainty`: Watch list

Blocked on dormancy: no posts since 2023-08, and no verified continuing channel.
The 2018 to 2023 catalogue is strong, and usable for cross-checking on watch-list terms. Citing it needs admission first.

### `code-with-mukesh`: Citable, **Corroborate.**

A blog since 2020, marked for depth: SEO-shaped roundups that lead to courses, so use the shape of the guidance, not its specifics.
The 2026 output includes real benchmarks.

### `csharp-digest`: Citable, **Discovery-only.**

A discovery channel, not an opinion source. Archive verified back to 2017-12.

### `damien-bowden`: Citable

Independent depth on ASP.NET Core security, OpenID Connect, and BFF, shown in working code.

- **Longevity:** Writing since [2013-01-31](https://damienbod.com/2013/01/31/welcome-to-my-blog/), technical from the first week, and still publishing on 2026-09-01.
  Every sampled year between has several pages of posts, at least monthly. 2014, 2017, and 2022 weren't counted, and the years either side leave no room for a gap.
- **Depth:** [The BFF post](https://damienbod.com/2024/04/08/bff-secured-asp-net-core-application-using-downstream-api-and-an-oauth-client-credentials-jwt/) covers the OpenID Connect setup, a YARP transform, and a token cache, and explains why the downstream API refuses the user's delegated token.
  [The passkey post](https://damienbod.com/2026/01/05/set-the-amr-claim-when-using-passkeys-authentication-in-asp-net-core/) diagnoses an ASP.NET Core defect, links the runtime issue, and gives a re-sign-in workaround against RFC 8176.
- **Accuracy:** Maintained in the open: posts have dated History sections that record what each framework version changed.
  When Duende's co-founder commented that a 2023 post resembled Duende's own sample, he added the attribution and said so in the thread.
- **Independence:** A consultant in Switzerland with no vendor attachment, who covers Duende, OpenIddict, Entra ID, and ASP.NET Core Identity in turn, so no independence limit.
- **Conflict of interest:** He maintains `angular-auth-oidc-client` and writes tutorials that use it, and he sells application-security workshops through isolutions.
- **Cite:** Much of the catalogue pairs ASP.NET Core with an Angular front end, so check what a sample configures before you cite it.

### `daniel-marbach`: Citable

Citable on measured performance work and messaging internals, with a conflict on anything Particular Software sells.

- **Scope:** Includes his posts on the Particular blog, and the text his own commits wrote in two dotnet-skills skills: `aot-trimming` (f4d0d39 and 7a51516) and `csharp-nullable-reference-types` (4332ab4).
  Another author's later edit to either skill is out of scope, so check `git blame` on a rule before you cite it.
  The OpenTelemetry skill is out of scope, because Tomasz Masternak wrote its later rules.
  planetgeek.ch is a group blog, so only his [author page](https://www.planetgeek.ch/author/danielmarbach/) is in scope.
- **Longevity:** Writing on planetgeek.ch since 2009-01-15, with 274 posts, and on the Particular blog since 2015-06-10.
  planetgeek.ch has posts in every year from 2009 to 2017, none in 2018, then a series in 2019 and 2020 that ends on 2020-06-18.
  The Particular blog carries him to 2022-10-25, and neither channel has his writing again until a co-authored post on 2025-10-14.
  He resumed on planetgeek.ch on 2026-05-15, with 23 posts by 2026-12-01, and wrote four Particular posts in 2026-07 and 2026-08.
- **Depth:** ["Pool, stack, or span? Measure before choosing"](https://www.planetgeek.ch/2026/12/01/pool-stack-or-span-measure-before-choosing/) measures `ArrayPool<byte>` making a 16-byte buffer slower, 11.0 ns to 24.7 ns, where `stackalloc` takes 6.1 ns.
  ["Before replacing LINQ, read what it becomes"](https://www.planetgeek.ch/2026/11/05/before-replacing-linq-read-what-it-becomes/) reports the regression beside the wins: an empty lazy enumerable went from 20 ns to 31 ns.
  ["Small optimizations, large systems"](https://www.planetgeek.ch/2026/05/15/small-optimizations-large-systems-removing-allocations-from-event-hubs-partition-key-hashing/) works through his Azure SDK pull request, which measured 38% to 47% more throughput.
  The 2020 "Azure Service Bus .NET SDK deep dive" series covers the SDK feature by feature in runnable code.
  ["Preparing NServiceBus for trimming and AOT"](https://particular.net/blog/preparing-for-trimming-and-aot) explains why assembly scanning fails under trimming, and how a framework replaces it.
- **Accuracy:** Corrections are on record.
  In 2021 he updated 15 posts of the 2020 series to the new Azure Service Bus SDK, each with a dated `Updated:` line.
  A 2016 post carries an `Edit:` that changes its title, so it no longer implies a fault in Azure Service Bus.
  ["The dangers of ThreadLocal"](https://www.planetgeek.ch/2015/12/02/the-dangers-of-threadlocal/) says he was wrong about thread-specific data under `async`, and explains why.
  This pass didn't compile the samples in his two skills.
- **Independence:** An engineer at Particular Software, not in developer relations, and a Microsoft MVP.
  Of his 23 planetgeek.ch posts in 2026, 14 don't name NServiceBus, and the rest use it as the production code under measurement.
- **Conflict of interest:** Particular sells NServiceBus and the Particular Platform, and his Particular blog posts announce its features.
  Never cite him alone on adopting NServiceBus, or on choosing a messaging framework.
  The second source must have no stake in a messaging framework, so `derek-comartin`, whose posts Particular sponsors, and `jeremy-miller`, who sells Wolverine, don't count.
- **Cite:** The planetgeek.ch posts, and the Particular posts for mechanism, not adoption.
  Cite a skill only for the principle it states, never its package versions, and never a code sample you haven't compiled against the citing file's `targets`.
- **Re-evaluate:** The record has a gap from 2022-10-25 to 2025-10-14, so re-evaluate from 2027-12-01 if nothing follows his latest post.

### `derek-comartin`: Citable, **Corroborate.**

Marked for two reasons: no code or measurements, and sponsorship in the article body.
Cite him for the shape of an argument, and flag the sponsorship on anything about message queues.

- **Longevity:** Writing since 2012-12-11, at about 40 to 50 posts a year from 2016 to 2025, and active on 2026-08-19.
  He's better known for his YouTube channel, but the blog qualifies by itself: 2,000- to 2,500-word articles that argue in prose, with the companion video embedded, not replacing the text.
- **Depth:** The arguments are conceptual, with no code a reader could compile and no measurements they could reproduce.
- **Independence:** Particular Software's NServiceBus is a paid sponsor **inside the article body**, on a tracked link, in posts about the sponsor's own product category. Verified on 2026-09-03 on ["Decoupling in Software Architecture Moves Complexity"](https://codeopinion.com/decoupling-in-software-architecture-moves-complexity/), from 2026-08-06.
  He's also a Particular "NServiceBus Champ" and a Microsoft MVP.

### `dotnet-blog`: Citable

Includes Stephen Toub's annual "Performance Improvements in .NET" posts and the "What's new" series.

### `duende-blog`: Watch list

Blocked on independence, not longevity, and on four unvetted bylines.

- **Scope:** Dominick Baier's personal blog is a separate channel, dormant since 2024-10-01.
  It's named, not linked, because the host no longer completes a TLS handshake, so a link would fail the link check.
- **Longevity:** Publishing since [2020-10-01](https://duendesoftware.com/blog/20201001-helloduende) at one to four posts a month, so six years would be over the two-year minimum.
- **Authorship:** Several authors, so independence and quality vary by byline, the same blocker as `telerik-blog` and `syncfusion-blog`, not the `avalonia-blog` limit.
  Where one of the four has a track record, vet that person. `khalid` and `maarten-balliauw` are vetted, and their posts here are citable under their own IDs, with the limits recorded there.
- **Independence:** All four posts read in full for this pass end at the paid product in the post's own category, with no caveat against it.
  The depth makes that a blocker: a four-thousand-word piece with code and diagrams still ends by recommending Duende BFF.
- **Use:** Discovery and cross-checking, on the usual terms.

### `fsharp-weekly`: Citable, **Discovery-only.**

A discovery channel for the F# ecosystem, not an opinion source.

### `gerald-versluis`: Citable

Five books, Pluralsight courses, and active on his blog and the .NET Blog through 2026.
He's on the MAUI team, with the same independence limit as `james-montemagno`.

### `james-montemagno`: Citable

Cite only the pre-2024 Xamarin and MAUI catalogue, and expect nothing new from harvests.

- **Longevity:** Blogging since about 2012, first at motzcod.es, then montemagno.com.
  Re-vetted on 2026-08-23 on his writing alone, after the Merge Conflict podcast left scope. The blog still publishes, most recently on 2025-12-31, so he isn't dormant, but it now covers Copilot and tooling, and the last .NET post is from 2024-01-19.
- **Independence:** He works in Microsoft developer relations and writes to drive adoption, with little critical distance, so judge each piece on its own.

### `jeremy-miller`: Citable, **Corroborate.**

Cite the design essays, never the release notes, and never cite him alone on whether to adopt Marten or Wolverine.

- **Scope:** The [JasperFx news feed](https://jasperfx.net/news/) is out of scope, because it's almost all release announcements.
- **Longevity:** Writing since at least 2007-10-18 at codebetter.com, which no longer resolves, so an earlier start is likely but unverifiable. He continues on jeremydmiller.com almost daily, and was active on 2026-09-02.
- **Conflict of interest:** He created StructureMap, Marten, Wolverine, Lamar, and Alba, and founded JasperFx Software, which sells licences, support plans, and CritterWatch for that stack.
  He writes almost only about it: on 2026-09-03, eight of the nine posts on the front page were, and five of those were release announcements.
  The conflict is recorded, not limited, following `nicholas-blumhardt` and `oskar-dudycz`.

### `jetbrains-dotnet`: Citable

An institutional blog. It's about tools, but the language explainers keep critical distance, so no independence limit.

### `jon-skeet`: Citable

Created Noda Time, wrote _C# in Depth_, and is Stack Overflow's top contributor.

- **Longevity:** About four or five posts a year. Much of the recent output is general data modelling from a personal election-data project.
- **Independence:** Formerly Google developer relations, on the Cloud .NET client libraries, and between jobs as of 2026-07. He criticises language design he doesn't own, so no independence limit.
- **Cite:** The C# and BCL posts.
  _C# in Depth_ 4th edition (2019) predates records and isn't current guidance.

### `khalid`: Citable

Cite the personal blog in full. Cite his Duende posts for platform mechanism, and never alone on whether to adopt a Duende product.

- **Scope:** Widened on 2026-09-12 to his bylined posts on the [Duende blog](https://duendesoftware.com/blog), about two a month from 2025-03 to 2026-10-01.
  The publication is watch-listed separately, so this ID covers his byline and nobody else's.
  The documentation is evidence, not citable material, as with `shay-rojansky`: his 387 commits to the docs repository, the latest on 2026-09-03, author whole pages, but the published pages name no author to cite.
- **Longevity:** [khalidabuhakmeh.com](https://khalidabuhakmeh.com/) went quiet from 2025-04-22 and resumed on 2026-10-05 with two posts. His writing continued under the Duende byline through the gap.
  The two new posts are introductory: one explains `int.TryParse`, `int.Parse`, and `Convert.ToInt32`, and one maps Rails to ASP.NET Core.
  Neither has measurements, and no factual errors were found.
- **Independence:** Now at Duende Software. His JetBrains authorship ended in 2024.
  The widening follows `avalonia-blog`, with a stricter version of the same limit: each of the three Duende posts read in full for this pass ends on Duende BFF or IdentityServer.
  ["Understanding .NET 11 Automatic CSRF Protection"](https://duendesoftware.com/blog/20260901-understanding-dotnet-11-automatic-csrf-protection) (2026-09-01) shows the citable kind: it explains what the framework middleware does to OpenID Connect flows, and the product recommendation sits at the end, where a reader expects it.
  ["Securing Minimal APIs with Scope-Based Authorization in .NET 10"](https://duendesoftware.com/blog/securing-minimal-apis-with-scope-based-authorization-in-dotnet-10) (2026-09-29) is citable for the `AddAuthorizationBuilder` and `RequireClaim("scope", …)` mechanism. Its sample assumes IdentityServer's one-claim-per-scope token shape, so check the issuer's format before you quote it.

### `maarten-balliauw`: Citable

Cite the personal blog in full, except its post on what IdentityServer is.
Cite his Duende posts for platform and protocol mechanism, and never alone on whether to adopt a Duende product.

- **Scope:** Covers [his blog](https://blog.maartenballiauw.be/) and his bylined posts on the [Duende blog](https://duendesoftware.com/blog), about two a month from 2025-02-27 to 2026-12.
  The publication is watch-listed separately, so this ID covers his byline and nobody else's, as with `khalid`.
  Talks are out of scope, and so are the Duende docs, which his team owns but whose pages name no author.
- **Longevity:** Writing on his blog since [2006-08-14](https://blog.maartenballiauw.be/posts/2006-08-14-my-first-blog-post/), with posts in every year from 2006 to 2024 and again from 2026-06-11.
  The latest is from 2026-12-01.
  The blog thins to five to fifteen posts a year from 2014 to 2023, while he also wrote under a JetBrains byline, which wasn't counted.
  Between 2024-11-21 and 2026-06-11 the blog went quiet, and his writing continued under the Duende byline from 2025-02-27.
  The feed re-dates some old posts when he renames them, so take a post's date from its URL, not the feed.
- **Depth:** ["Understanding Antiforgery in ASP.NET Core"](https://duendesoftware.com/blog/20250325-understanding-antiforgery-in-aspnetcore) works through the attack, `AddAntiforgery` options, minimal APIs, JavaScript clients, and shared Data Protection keys behind a load balancer.
  ["Deep-Dive Into Relying Party ID and Origin With Passkeys"](https://duendesoftware.com/blog/20251014-deep-dive-into-relying-party-id-and-origin-with-passkeys) reasons through subdomains, multi-tenancy, user-generated content, and Related Origin Requests.
  ["Device Bound Session Credentials in ASP.NET Core"](https://blog.maartenballiauw.be/posts/2026-09-16-device-bound-session-credentials-in-aspnet-core/) explains the signed proof and where the server keeps the key, with code against the .NET 11 release candidate.
  ["Building a supply chain attack with .NET and NuGet"](https://blog.maartenballiauw.be/posts/2026-09-01-building-a-supply-chain-attack-with-dotnet-and-nuget/) builds the attack from module initializers, source generators, MSBuild targets, and startup hooks.
  The 2022 nullable reference types series reads the IL and attributes the compiler emits.
- **Accuracy:** He adds dated in-post updates when the platform moves.
  The Device Bound Session Credentials post opens with an "Update (October 2026)" that the implementation was pulled from .NET 11 after RC1, and links the tracking issue.
  His 2023 discriminated unions post carries an "Update (2026)" that points to C# 15's unions.
- **Independence:** Head of Customer Success at Duende Software since 2025, on its leadership team, and his team's work includes sales engineering.
  Before that he spent about 12 years at JetBrains, latterly as head of developer advocacy.
  Like `khalid`'s, his Duende posts mix the two kinds.
  The antiforgery post puts Duende BFF in one section and ends on Data Protection.
  The relying party post ends by recommending Duende IdentityServer for complex domain setups.
  The personal blog's sampled posts don't sell Duende products, except ["Duende IdentityServer: what it is and when you need it"](https://blog.maartenballiauw.be/posts/2026-06-11-what-is-identityserver-and-when-do-you-need-it/).
- **Conflict of interest:** Duende sells IdentityServer and the BFF Security Framework, which the identity opinions might recommend.
  He founded MyGet, a hosted NuGet feed, so declare that when citing him on package feeds.
- **Cite:** His JetBrains-era posts on Rider or ReSharper are vendor material, so cite them only for what the tool does.

### `mark-seemann`: Citable

Twenty years of writing, with depth you can verify in compiling code and real measurements.

- **Longevity:** Writing since 2006-01-05 on [MSDN blogs](https://learn.microsoft.com/archive/blogs/ploeh/), and on the current blog since 2009-01-28, with over 800 posts there. He wrote less in the mid-2010s, and was still publishing on 2026-08-13.
- **Independence:** Self-employed in Copenhagen with no vendor attachment, and he criticises design he doesn't own, so no independence limit.
- **Conflict of interest:** He sells books and video courses, and created AutoFixture, a mild conflict on testing and DI.
- **Cite:** The C# and .NET posts. About a third of the technical output is Haskell or F#, and from ["TDD as induction"](https://blog.ploeh.dk/2026/02/23/tdd-as-induction/) (2026-02-23), the 2026 posts turn to language-agnostic essays on AI and software philosophy.
  _Dependency Injection Principles, Practices, and Patterns_ (2019) supersedes _Dependency Injection in .NET_ (2011).

### `meziantou`: Citable

Very high volume and consistency.

### `mikesdotnetting`: Watch list

Blocked on dormancy: no posts since 2023-04, GitHub quiet since 2024-08, and no continuing channel.
The 2007 to 2023 archive and _Razor Pages in Action_ stay usable for cross-checking on watch-list terms.

### `milan-jovanovic`: Citable

Promoted from the watch list when the longevity bar dropped.

- **Longevity:** About six years, well over the two-year bar. The start year is an estimate.
- **Conflict of interest:** He sells courses and templates, and runs a sponsored newsletter. The conflict is recorded, and isn't serious enough for a usage limit.

### `morning-brew`: Watch list

Blocked on dormancy: demoted from citable on 2026-08-18.
The last issue, #3995 on 2024-08-02, announced a summer break, and publication never resumed. The site is up, and the RSS feed ends there.
The 2008 to 2024 archive stays usable for discovery.

### `ms-aspire-skills`: Watch list

Blocked on longevity: the official Aspire skill pack is under a year old.

- **Longevity:** Created 2026-05-08, with v0.0.1 on 2026-05-27 and v0.0.4 on 2026-10-15, so two years clear from 2028-05.
- **Depth:** 15 skills, with an `evals/` suite that grades skill routing and edits against no-edit fixtures.
- **Accuracy:** The changelog records corrections, such as v0.0.2's corrected monitoring guidance for `WithBrowserLogs()`.
- **Independence:** Microsoft's guidance for its own product, so it never decides whether to adopt Aspire. Aspire's own documentation and `microsoft/aspire` stay references for how it behaves.
- **Use:** Discovery and cross-checking, on the usual terms.

### `ms-dotnet-skills`: Watch list

Blocked on longevity, with an independence concern to settle at re-evaluation.

- **Scope:** The .NET team's skill pack, not `Aaronontheweb/dotnet-skills`, which `aaron-stannard` covers. The [.NET Blog announcement](https://devblogs.microsoft.com/dotnet/extend-your-coding-agent-with-dotnet-skills/) is citable as `dotnet-blog`.
- **Longevity:** Created 2026-02-03, with v1.0.0 on 2026-04-21, so two years clear from 2028-02.
- **Depth:** 114 skills across 51 plugins as of 2026-10-23, each scored against a no-skill baseline, with `eng/evaluation` and a nightly skill validator.
- **Accuracy:** Corrections land often: 30 of the 100 latest commits are fixes. `research/ai-usage.md` found two MSBuild skills with xUnit `2.7.0` and `2.9.0` samples on 2026-09-25.
- **Independence:** Its only test-authoring skill is `writing-mstest-tests`, and it migrates xUnit and NUnit to MSTest, Microsoft's own framework, against `testing.md`'s xUnit v3 choice. It also ships `migrate-xunit-to-xunit-v3`. Check at re-evaluation whether a usage limit contains this.
- **Use:** Discovery and cross-checking, on the usual terms.

### `ms-learn`: Citable

The "What's new" and "Breaking changes" pages for each release.

- **Scope:** Widened on 2026-08-24 from the .NET docs to first-party technical documentation across `learn.microsoft.com`, including the .NET architecture e-books and the Azure Architecture Center pattern catalogue.
  Same publisher and editorial standard, so a clarification, not an admission, following the `avalonia-blog` widening of 2026-08-20.
- **Cite:** For mechanism and pattern trade-offs, never product marketing or a service page that argues for adoption.
  Quote the page's review date from its `ms.date` metadata field, never `updated_at`. `updated_at` is a docset build timestamp shared by every page in a bulk republish, and it can run years ahead of the text.
  The difference matters because the pages age unevenly.
  The microservices e-book is 2018 and 2021 content, unreviewed since, and its 2023 and 2024 `updated_at` values are republishes.
  The Azure Architecture Center pattern pages are revised continually, and have recent `ms.date` values.

### `nicholas-blumhardt`: Citable

Created Autofac and Serilog, and founded Datalust, which sells Seq.

- **Dormancy:** The personal blog has been dormant since 2024-10. He stays citable under the dormancy exception, on published writing, not repository activity.
  The engineering posts on the [Datalust blog](https://datalust.co/blog/) continue, verified on 2026-08-23 through a post dated 2026-07-20 and a January 2026 engineering update.
- **Conflict of interest:** An opinion that cites him on logging, tracing, or DI must flag that he writes and sells the tools in question.
- **Cite:** The personal blog and the engineering posts, never Seq release announcements.

### `nick-polyak`: Watch list

Blocked on dormancy: demoted from citable on 2026-08-23.
His last post was on 2025-05-04 on Dev.to, the CodeProject archive (2008 to 2024) is read-only, and his 2025 and 2026 GitHub output is code and version bumps with no documentation, so the exception doesn't apply.
The back catalogue isn't citable while he's watch-listed. Re-vet him if the writing resumes.

### `oskar-dudycz`: Citable, **Corroborate.**

Event sourcing and event-driven design in worked, typed examples, from someone who builds tooling for those patterns.

- **Longevity:** Writing since 2011-09-21, on a Polish-language blog later moved into the current site, and steadily from 2020, at about 50 posts a year through 2023. Active on 2026-08-10.
- **Depth:** Verified on worked examples, with traced scenarios and typed code.
- **Conflict of interest:** He co-maintains Marten and Emmett, and sells event sourcing workshops.
  The conflict is recorded, not limited, following `milan-jovanovic` and `nicholas-blumhardt`. The marking states the usage rule.
- **Cite:** The .NET material. He also writes about Node, so check an example's language before you cite it.

### `rockford-lhotka`: Citable, **Corroborate.**

Marked for uneven depth: a 22-year record whose deepest posts are on Blazor and CSLA, while the 2026 agent series argues from his own project in prose.

- **Scope:** The ID also covers his [weblog archive](https://lhotka.net/weblog/index.html), which he moved from dasBlog to Markdown in 2021 and which holds his posts from 2004 to 2018.
  His books count as writing, but commits and releases to CSLA don't.
- **Longevity:** Writing since [2004-02-04](https://lhotka.net/weblog/Busyspring.aspx), with posts in every year from 2004 to 2026, and live, with a post on 2026-11-25.
  The archive thins to 3 posts in 2018, and the current blog, from 2018-03-24, takes over that year.
  The longest gap since then is 222 days, from 2019-01-11 to 2019-08-21.
- **Depth:** ["Per-User Blazor 8 State"](https://blog.lhotka.net/2023/11/28/Per-User-Blazor-8-State) tabulates which navigations between render modes keep the DI scope and `HttpContext`, with code and a demo repository, and follows ["Blazor 8 State Management"](https://blog.lhotka.net/2023/10/12/Blazor-8-State-Management), which links the ASP.NET Core issue he filed.
  ["CSLA 2-tier Data Portal Behavior History"](https://blog.lhotka.net/2025/04/21/CSLA-2-tier-Data-Portal-Behavior-History) reasons through why serializing the object graph even in 2-tier beat the faster by-reference path.
  The 2026 agent series includes ["Tools and Skills: Better Together"](https://blog.lhotka.net/2026/03/25/Tools-And-Skills-Better-Together), ["How RockBot Remembers"](https://blog.lhotka.net/2026/02/24/Agent-Memory-Systems), and ["Closing the Loop"](https://blog.lhotka.net/2026/09/25/Closing-The-Loop).
  It describes the design of RockBot, his own .NET agent, without code or reproducible measurements, and most of it isn't .NET-specific.
  Much of the rest is CSLA release posts and the "How I Got Into Computers" career series.
- **Accuracy:** Sound: no claim found reversed or left standing wrong.
  ["Blazor EditForm OnSubmit behavior"](https://blog.lhotka.net/2024/12/12/Blazor-EditForm-OnSubmit-behavior) corrects its own premise in a Solution section, crediting Jeff Handley: a `<button>` without a `type` defaults to `submit`.
  The same post's claim that MAUI Hybrid and WebAssembly hosts behave differently is left unexplained, so don't cite it.
- **Independence:** A Microsoft MVP and VP of Strategy at Xebia USA, a consultancy, not a vendor, so no independence limit.
  ["CSLA Sync API Poll Results"](https://blog.lhotka.net/2024/06/04/CSLA-Sync-API-Poll-Results) publishes that 12% of respondents would stop using CSLA without sync APIs, and the .NET team's contrary direction, which is evidence of critical distance.
- **Conflict of interest:** He created CSLA .NET, which is MIT-licensed, and sells consulting, training, and books on it through Marimer LLC.
  The agent series promotes RockBot, his own open-source project.
  Never cite him on adopting CSLA, mobile business objects, or RockBot.
- **Cite:** The Blazor and .NET architecture posts, for mechanism.
  Cite the agent series for a design argument beside an unmarked source, never for a measured result.

### `scott-brady`: Watch list

Blocked on dormancy, in his own words on the site: "While I am no longer actively blogging since moving away from individual contributor roles, this website includes an archive of material for those looking to learn OAuth and web security."

- **Dormancy:** The last substantial article is "Understanding WS-Federation: A modern primer for an obsolete protocol", from 2024-04. The 2026-03 entry above it in [the article index](https://www.scottbrady.io/articles) is a conference write-up.
  Nothing qualifies for the dormancy exception: the Substack newsletter's last issue was on 2023-03-23, and his newest live Pluralsight course is from 2022-08.
  The start year wasn't established, because dormancy settled the question first.
- **Use:** The OAuth and identity archive stays usable for cross-checking. Citing it needs admission first.

### `scott-wlaschin`: Citable

<!-- cspell:ignore Modeling -->

The standard independent F# resource, and author of _Domain Modeling Made Functional_.

### `shay-rojansky`: Citable

Lead maintainer of Npgsql and on Microsoft's EF Core team, with the deepest writing on .NET to PostgreSQL type mapping, which no other roster source covers.

- **Longevity:** Nine years of writing, 2014 to 2023.
- **Dormancy:** No long-form writing since 2023, on roji.org or the .NET Blog.
  He's held on the dormancy exception by the documentation he writes, re-verified on 2026-08-23: the EF Core 11 what's-new and breaking-change pages in `dotnet/EntityFramework.Docs`, latest commit 2026-05-12. They publish to Microsoft Learn, so they count as writing.
- **Independence:** Limited, because the citable material is first-party design rationale for products he maintains.
- **Cite:** For mechanism, meaning how Npgsql and EF Core behave and why. Corroborate adoption judgements elsewhere.
  The 2014 to 2023 blog catalogue is citable. Expect nothing new from blog harvests.

### `stephen-cleary`: Citable

Independent depth on async and concurrency in .NET, and author of _Concurrency in C# Cookbook_.
The cadence is thin, so watch it for dormancy.

- **Longevity:** Writing since [2008-06-20](https://blog.stephencleary.com/2008/06/interop-on-64-bit-platforms.html), at 30 to 67 posts a year from 2009 to 2013, and fewer than 20 a year after.
  The blog has no posts in 2019, between 2018-06 and 2020-03. The second edition of the book (O'Reilly, 2019-08) covers that year.
  He wrote eight MSDN Magazine articles from 2011 to 2015, including ["Async/Await: Best Practices in Asynchronous Programming"](https://learn.microsoft.com/archive/msdn-magazine/2013/march/async-await-best-practices-in-asynchronous-programming) (2013-03).
- **Dormancy:** Not dormant, but close: the latest post is ["Runtime Async"](https://blog.stephencleary.com/2026/12/runtime-async.html) (2026-12-03), the only post in 2026. Before it came ["Debug Dumps in Visual Studio"](https://blog.stephencleary.com/2025/12/debug-dumps-in-visual-studio.html) (2025-12-04), the only post in 2025, after five in 2024.
- **Depth:** ["There Is No Thread"](https://blog.stephencleary.com/2013/11/there-is-no-thread.html) traces an async write from the library through the driver, the interrupt, and the I/O completion port back to the awaiting context.
  ["Don't Block on Async Code"](https://blog.stephencleary.com/2012/07/dont-block-on-async-code.html) walks a `SynchronizationContext` deadlock step by step, and argues for async all the way over `ConfigureAwait(false)` as the fix.
  ["ConfigureAwait in .NET 8"](https://blog.stephencleary.com/2023/11/configureawait-in-net-8.html) covers each `ConfigureAwaitOptions` value, including that `SuppressThrowing` throws on `Task<T>`, which `CA2261` reports.
  ["Cancellation, Part 6: Linking"](https://blog.stephencleary.com/2024/10/cancellation-6-linking.html) explains why comparing `OperationCanceledException.CancellationToken` fails once a linked source sits between, and checks `IsCancellationRequested` instead.
  The 2025 post is a Visual Studio settings recipe, thinner than the async catalogue.
- **Accuracy:** Corrections are in the posts.
  The .NET 8 post says an earlier version wrongly claimed EF Core avoids `ConfigureAwait(false)`, and that EF Core added it in 5.0.0.
  The 2012 deadlock post has a 2014-12-01 update pointing to newer material.
  ["ASP.NET Core SynchronizationContext"](https://blog.stephencleary.com/2017/03/aspnetcore-synchronization-context.html) (2017) revisits the deadlock guidance for a host with no context.
- **Independence:** An independent consultant and Microsoft MVP with no vendor employer, so no independence limit.
- **Conflict of interest:** He sells the book and contract work, and maintains the free Nito.AsyncEx library, which some posts link. Flag it where an opinion names Nito.AsyncEx.
- **Cite:** The async, concurrency, and cancellation posts.
  The 2012 and 2013 posts predate ASP.NET Core, so check any claim about a `SynchronizationContext` against the host the citing opinion targets.
- **Re-evaluate:** From 2027-12-03, if no post or other writing has appeared since 2026-12-03.

### `stephen-toub`: Citable

Publishes through `dotnet-blog`.

### `steve-gordon`: Citable

Variable cadence: heavy in 2024, quiet in 2025, and active again in 2026. Works at Elastic.
The back catalogue is authoritative.

### `syncfusion-blog`: Watch list

Blocked on independence and depth, not longevity: close to marketing, with quality that varies by author.

### `telerik-blog`: Watch list

Blocked on independence and depth, not longevity: close to marketing, with quality that varies by author.
The lower longevity bar doesn't change this.

### `udi-dahan`: Watch list

Blocked on dormancy: no posts since 2016-02-19, and no continuing written channel. His talks and the Particular training courses are out of scope since the 2026-08-23 narrowing.

- **Longevity:** The start year is estimated from a testimonial that mentions the blog in 2007.
- **Independence:** Founder and CEO of Particular Software, which sells NServiceBus. That would limit his independence even if he cleared dormancy.
- **Use:** The 2005 to 2016 archive stays usable for discovery and cross-checking. `ms-learn` already cites him second-hand on domain events.

### `william-woodruff`: Citable

Independent depth on GitHub Actions security and the package supply chain, with a conflict wherever an opinion names zizmor or trusted publishing.

- **Scope:** The blog also covers Python packaging, Rust, and topics outside software.
  For this roster, only the GitHub Actions, CI/CD, and supply-chain posts are in scope.
- **Longevity:** Writing since [2015-02-10](https://blog.yossarian.net/2015/02/10/Configuration-For-Fun-And-Profit), with 8 to 31 posts every year since, and still publishing on [2026-12-07](https://blog.yossarian.net/2026/12/07/github-needs-collective-moderation-primitives).
  The GitHub Actions posts run from ["GitHub Actions could be so much better"](https://blog.yossarian.net/2023/09/22/GitHub-Actions-could-be-so-much-better) (2023-09-22) to ["GitHub Actions needs OIDC audience constraints"](https://blog.yossarian.net/2026/08/10/github-actions-needs-oidc-audience-constraints) (2026-08-10).
- **Depth:** ["zizmor would have caught the Ultralytics workflow vulnerability"](https://blog.yossarian.net/2024/12/06/zizmor-ultralytics-injection) reconstructs a real compromise from the workflow, the attacker's branches, and the cache poisoning, with a timeline appendix.
  ["Bypassing GitHub Actions policies in the dumbest way possible"](https://blog.yossarian.net/2025/06/11/github-actions-policies-dumb-bypass) shows that actions policies don't restrict a local `uses: ./` path.
  The OIDC audience post compares GitHub's dynamic token request with GitLab's static `aud`, and explains how a stolen token can pivot between services.
  ["We should all be using dependency cooldowns"](https://blog.yossarian.net/2025/11/21/We-should-all-be-using-dependency-cooldowns) argues from how supply-chain attacks unfold, and names the Dependabot and Renovate settings.
- **Accuracy:** Posts carry dated updates: the Ultralytics post through 2024-12-07, and the policy bypass post on 2025-06-13, when GitHub documented the bypass.
  ["Dependency cooldowns, redux"](https://blog.yossarian.net/2025/12/13/cooldowns-redux) answers the objections to the first post, and the Ultralytics post's TL;DR hedges its own title: "zizmor would have caught the vulnerability that caused this…mostly."
  No claim in the sample was later shown wrong.
- **Independence:** A personal blog with no advertising or product to sell, and critical of GitHub and of supply-chain security vendors in turn.
  He worked at Trail of Bits, a security consultancy, for seven years until 2025-06, then joined Astral, which builds Python tooling, as ["A new adventure"](https://blog.yossarian.net/2025/06/17/a-new-adventure) (2025-06-17) announces.
  Neither employer sells .NET tooling, and the sampled posts don't market either, so no independence limit.
- **Conflict of interest:** He leads [zizmor](https://github.com/zizmorcore/zizmor), a free workflow auditor, and several posts promote it.
  Flag the conflict where an opinion recommends zizmor, and pair any claim about how well it works with another source.
  He did much of the development of PyPI's trusted publishing at Trail of Bits, as [PyPI's announcement](https://blog.pypi.org/posts/2023-04-20-introducing-trusted-publishers/) credits, and wrote [Trail of Bits' post introducing it](https://blog.trailofbits.com/2023/05/23/trusted-publishing-a-new-benchmark-for-packaging-security/) (2023-05-23).
  He co-authored the crates.io trusted publishing RFC, as [rust-lang/rfcs#3691](https://github.com/rust-lang/rfcs/pull/3691) credits.
  Never cite him alone on adopting trusted publishing, NuGet's included.
- **Cite:** The GitHub Actions and supply-chain posts, for how a workflow is attacked and what a setting does.
  A post about PyPI or another package index applies to NuGet only where the citing opinion checks that NuGet behaves the same.

## Decision log

<!-- prettier-ignore -->
| Date | Decision | Detail |
| --- | --- | --- |
| 2026-12-20 | Admitted `daniel-marbach` | Writing since 2009, with measured performance posts, and back on planetgeek.ch since 2026-05-15 after a gap from 2022-10-25. Particular Software recorded as a conflict, and his two dotnet-skills skills brought into scope |
| 2026-12-20 | Admitted `rockford-lhotka` (marked **Corroborate.**) | Writing on .NET since 2004-02-04 and live, with depth in his Blazor and CSLA posts, while his 2026 agent series argues in prose from his own RockBot. Found as a candidate in `research/ai-usage.md`, and CSLA recorded as a conflict |
| 2026-12-20 | Admitted `maarten-balliauw` | Writing on .NET since 2006, on his blog and since 2025 under the Duende byline, with dated in-post corrections. Duende employs him, so his Duende posts carry the same limit as `khalid`'s |
| 2026-12-20 | Admitted `william-woodruff` | Writing since 2015-02-10, and on GitHub Actions security since 2023-09-22, with dated in-post updates. He leads zizmor and helped build PyPI's trusted publishing, which his notes record as conflicts |
| 2026-12-17 | Harvest (2026-11-14 to 2026-12-17) | Updated `ci.md` (NuGet staged publishing, and a minimum publish age), `csharp.md` (a case type per failure, and switch expressions over unions), `globalization.md` (invariant interpolated strings), `logging.md` (registering an `ActivitySource`, and spans per phase), `runtime-performance.md` (Cleary on runtime async), `testing.md` (fuzzing), and `ui-frameworks.md` (Avalonia 12.2 for WebAssembly on .NET 11). Added to `research/ai-usage.md` and `research/module-boundaries-and-events.md`. Flagged `nicholas-blumhardt` and `scott-wlaschin`. Cleared `stephen-cleary`'s dormancy check, since he posted on 2026-12-03 |
| 2026-11-14 | Harvest (2026-10-10 to 2026-11-14) | Updated `aspnet-core-security.md` (refresh token families, and a `token_version` check), `aspnet-core.md` (localized validation messages), `runtime-performance.md` (`FileOptions.Asynchronous`, and a runtime async migration order), and `ui-frameworks.md` (the UIKit scene lifecycle for Xcode 27). Fixed or dropped the unsupported claims that #238 reports, in 13 opinions and 5 templates. Flagged `ardalis`, `nicholas-blumhardt`, `scott-wlaschin`, and `stephen-cleary` |
| 2026-11-14 | Let a reference support a reference fact alone (no roster change) | A reference fact is a statement about a reference's own subject that a reader can check against it, including what the subject requires of a project that uses it. It needs no roster source. A choice or a judgement still rests on one. The shared admission criteria define the terms. The maintainer's decision, in awesome-humans/website#188 |
| 2026-10-23 | Watch-listed `ms-dotnet-skills` | The .NET team's skill pack, first published 2026-02-03, so short of two years. Re-evaluate from 2028-02, and check its MSTest steer then |
| 2026-10-23 | Watch-listed `ms-aspire-skills` | Microsoft's Aspire skill pack, first published 2026-05-08, so short of two years. Re-evaluate from 2028-05 |
| 2026-10-23 | Named four repositories as references (no roster change) | `dotnet/csharplang`, `fsharp/fslang-design`, `dotnet/designs`, and `dotnet/core` can corroborate a roster-sourced claim inline. Package repositories already qualify, and guidance repositories such as `dotnet/skills` still need `vet-source` |
| 2026-10-18 | Replaced the `house` ID with `house:<profile>` | House opinions belong to a house profile, such as `house:simon-mckenna`, and the site shows a profile's only to a reader who chooses it |
| 2026-10-17 | Admitted `stephen-cleary` | Writing on async and concurrency since 2008-06-20, with in-post corrections. Latest post 2025-12-04, so re-evaluate from 2026-12-04 if nothing follows (#167) |
| 2026-10-09 | Re-evaluated `khalid` (no tier change) | His personal blog resumed on 2026-10-05 after a gap from 2025-04-22, which the Duende byline covered. The notes now record the restart, and a token-shape limit on citing his scope-authorization post |
| 2026-10-09 | Harvest (2026-09-15 to 2026-10-09) | Updated `runtime-performance.md` (ILLink substitutions, and a .NET 11 runtime async note) and `ci.md` (signer allow-list upkeep). Flagged `khalid`, `james-montemagno`, and `nicholas-blumhardt` |
| 2026-09-25 | Merged `dotnet-skills` into `aaron-stannard` | The same person, so his track record covers the repository. Uncompiled samples and co-authored skills became usage limits in his notes |
| 2026-09-25 | Watch-listed `dotnet-skills` | Under a year old, with samples that don't compile against current packages, and several authors. Re-evaluate from 2027-11 |
| 2026-09-25 | Admitted `aaron-stannard` | Sixteen years of writing, with depth in code-backed engineering posts. Gave the `ai-usage` research topic a .NET practitioner source. Petabridge recorded as a conflict |
| 2026-09-20 | Merged Tier 1 and Tier 2 into one **Citable** table | No skill or check treated the tiers differently. Longevity is now two years, shown by `Since`, and the independence cap became a usage limit in the notes. No source's citability changed |
| 2026-09-15 | Defined references (no roster change) | A named package's own material can corroborate a roster-sourced claim inline, outside `sources:` (raised in review of #74) |
| 2026-09-14 | Harvest (2026-08-19 to 2026-09-14) | Updated `testing.md`, `ci.md`, `runtime-performance.md`, `ui-frameworks.md`, `fsharp.md`, `aspnet-core.md`, and `data-access.md`, and gave `architecture.md` its unmarked corroboration. Flagged `scott-wlaschin`, `steve-gordon`, and `nicholas-blumhardt` |
| 2026-09-12 | Ran `vet-source` on the `security` research topic's candidates | Seven checked: `damien-bowden` admitted, `barry-dorrans` watch-listed, and the OWASP Cheat Sheet Series and Philippe De Ryck declined |
| 2026-09-12 | Watch-listed `scott-brady` | Dormant by his own statement. Last substantial article 2024-04 |
| 2026-09-12 | Watch-listed `duende-blog` | Blocked on independence and five unvetted bylines. Khalid's posts are citable under his own ID |
| 2026-09-12 | Widened `khalid` to his Duende writing (no tier change) | His bylined Duende posts come into scope. Never cite him alone on adopting a Duende product |
| 2026-09-12 | Watch-listed `barry-dorrans` | Blog only since 2025-11-18. Strong writing recorded in the notes. Re-evaluate from 2027-11 |
| 2026-09-12 | Admitted `damien-bowden` (Tier 1) | Writing since 2013-01-31. The BFF and browser-authentication depth source the `security` research topic lacked |
| 2026-09-10 | Admitted `ardalis` (Tier 1, marked **Corroborate.**) | Writing since 2003, including DevIQ and his documentation. Marked for mixed depth. Conflict recorded |
| 2026-09-04 | Named the date field in the `ms-learn` citation rule (no tier change) | A research pass quoted `updated_at`, a build timestamp, and got six dates wrong. The rule now names `ms.date` |
| 2026-09-03 | Ran an admission pass for `opinions/architecture.md` | Added `mark-seemann` as the unmarked design source the file lacked |
| 2026-09-03 | Admitted `derek-comartin` (Tier 1, marked **Corroborate.**) | The blog clears the writing scope by itself. Marked for having no code or measurements, and for sponsorship in the article body |
| 2026-09-03 | Admitted `jeremy-miller` (Tier 1, marked **Corroborate.**) | Writing since 2007, almost only about the stack his company sells |
| 2026-09-03 | Admitted `mark-seemann` (Tier 1) | Twenty years of writing, with depth you can verify in code and measurements. Conflict recorded |
| 2026-08-24 | Widened `ms-learn` across `learn.microsoft.com` (no tier change) | Took in the Azure Architecture Center. Cite it for mechanism and trade-offs, with each page's review date |
| 2026-08-24 | Watch-listed `udi-dahan` | Dormant since 2016-02-19, with no continuing written channel |
| 2026-08-24 | Admitted `oskar-dudycz` (Tier 1, marked **Corroborate.**) | Sustained output from 2020. Filled the event-driven and vertical-slice gaps. Conflict recorded |
| 2026-08-23 | Re-vetted `james-montemagno` and `shay-rojansky` on writing alone (no tier changes) | Montemagno is citable before 2024 only. Rojansky is held on his EF Core documentation |
| 2026-08-23 | Demoted `nick-polyak` to the watch list (was Tier 1) | No writing since 2025-05-04. His two `ui-frameworks.md` citations moved to the Avalonia docs |
| 2026-08-23 | Replaced the depth cap with the `**Corroborate.**` marking | `code-with-mukesh` moves to Tier 1, marked. CI rejects an opinion whose only citable source is marked |
| 2026-08-23 | Re-verified `nicholas-blumhardt` under the new rule (no tier change) | The Datalust blog alone holds the exception |
| 2026-08-23 | Ruled that repository activity isn't evidence of a live source | Commits and releases don't keep a dormant source admitted. Documentation written in a repository does |
| 2026-08-23 | Removed `steve-sanderson` (was Tier 1) | Stood on talks and repositories, which the narrowed scope excludes. Never cited |
| 2026-08-23 | Narrowed scope to published writing | Video, talks, and podcasts no longer count, as citations or as track record |
| 2026-08-23 | Removed `nick-chapsas` (was Tier 2) | Never cited, and his notes already said to cite the primary source instead |
| 2026-08-23 | Clarified that the watch list never feeds `sources:` | Back catalogue included, as `validate-sources.cs` enforces. A demotion re-sources or drops its claims in the same pull request |
| 2026-08-21 | Admitted `shay-rojansky` (Tier 2) | Filled the .NET to PostgreSQL gap. Capped for independence. Dormant since 2023-05, admitted on the exception |
| 2026-08-20 | Widened `avalonia-blog` to the project docs (no tier change) | Gave the Avalonia localization mechanism a citable home. Same publisher, same cap |
| 2026-08-18 | Re-evaluated `khalid`, `nick-polyak`, and `james-montemagno` (no tier changes) | Narrowed the notes for all three |
| 2026-08-18 | Demoted `morning-brew` (Tier 1 to watch list) | Last issue 2024-08-02. An aggregator has no second channel for the dormancy exception |
| 2026-08-18 | Admitted `jon-skeet` (Tier 1) | Publishing since 2005-09. Filled the records and immutable-collection gaps |
| 2026-08-18 | Harvest (2026-08-13 to 2026-08-18), plus a first sweep of `nicholas-blumhardt` and `jon-skeet` | Updated `testing.md`, `runtime-performance.md`, and `csharp.md`, and opened `logging.md`. Flagged `james-montemagno`, `nick-polyak`, and `khalid` |
| 2026-08-17 | Admitted `nicholas-blumhardt` (Tier 1) | Publishing since 2007-07. Personal blog dormant since 2024-10, held on the Datalust engineering series. Sells Seq, recorded as a conflict |
| 2026-08-17 | **Experiment:** Tier 1 from 6 years to 5, and Tier 2 from 3 years to a 2-to-5-year band | No roster changes: every blocked row is blocked on something other than longevity |
| 2026-08-14 | Harvest of newly admitted sources (2025-11-01 to 2026-08-14) | Added Avalonia 12 to `ui-frameworks.md`, and opened `architecture.md` and `data-access.md` |
| 2026-08-14 | Kept 4 of 10 watch-list rows | `chris-sainty` and `mikesdotnetting` on dormancy, and `telerik-blog` and `syncfusion-blog` on independence and depth |
| 2026-08-14 | Admitted `avalonia-blog` (Tier 2) | Its 2022 start clears the 3-year bar. Capped for independence as a product-team blog |
| 2026-08-14 | Admitted `code-with-mukesh` (Tier 2) | Blog since 2020. Capped on depth as SEO-shaped and course-funnelled |
| 2026-08-14 | Admitted `nick-chapsas` (Tier 2) | Capped on depth: trend-driven video, with courses over the same ground (removed 2026-08-23) |
| 2026-08-14 | Admitted `awesome-avalonia` (Tier 1, discovery-only) | Created 2020-02, which the new bar clears |
| 2026-08-14 | Admitted `csharp-digest` (Tier 1, discovery-only) | Archive verified back to 2017-12 |
| 2026-08-14 | Admitted `milan-jovanovic` (Tier 1) | Started about 2020, weekly through 2026-08. Conflict of interest recorded, not capped |
| 2026-08-14 | Promoted `awesome-blazor` (Tier 2 to Tier 1, discovery-only) | Curated since 2018 |
| 2026-08-14 | Promoted `jetbrains-dotnet` (Tier 2 to Tier 1) | Publishing since the early 2010s. The language explainers keep critical distance |
| 2026-08-14 | Promoted `andrew-lock` and `steve-gordon` (Tier 2 to Tier 1) | Both publishing since about 2016 |
| 2026-08-14 | **Experiment:** lowered the longevity bars | Tier 1 from about a decade to 6 years, and Tier 2 from 8 years to 3. The rows below follow from re-running `vet-source` and `harvest-sources` |
| 2026-08-12 | Reserved the `house` ID | The maintainer's own opinions, exempt from admission and always visibly marked (#7) |
| 2026-08-12 | Updated the `steve-gordon` note | Publishing again from 2026-01 |
| 2026-08-12 | Corrected the `scott-wlaschin` harvest flag | Low cadence, not dormant: the sweep missed his 2025-12 posts |
| 2026-08-12 | Annotated `khalid` (kept Tier 1) | Blog quiet since 2025-04. Kept on GitHub activity, a basis withdrawn on 2026-08-23 |
| 2026-08-12 | Demoted `mikesdotnetting` (Tier 1 to watch list) | Dormant since 2023-04, with no continuing channel |
| 2026-08-12 | First harvest (2025-11-01 to 2026-08-12) | Seeded 8 opinion files. Flagged `mikesdotnetting`, `khalid`, and `scott-wlaschin` for `vet-source` |
| 2026-08-12 | Watch-listed `awesome-avalonia` | Created 2020-02, short of the eight-year discovery bar then in force (admitted 2026-08-14) |
| 2026-08-12 | Admitted `nick-polyak` (Tier 1) | Publishing since 2008 on CodeProject, then Dev.to (demoted 2026-08-23) |
| 2026-08-12 | Watch-listed `avalonia-blog` | Blog only since about 2022, short on longevity (admitted 2026-08-14) |
| 2026-08-12 | Watch-listed `chris-sainty` | Strong 2018 to 2023 Blazor catalogue, dormant since 2023-08 |
| 2026-08-12 | Admitted `awesome-blazor` (Tier 2, discovery-only) | Curated list since 2018, actively maintained |
| 2026-08-12 | Admitted `gerald-versluis` (Tier 2) | Blogging since 2015-03. Capped for independence as a MAUI team member |
| 2026-08-12 | Admitted `james-montemagno` (Tier 2) | Blogging since about 2012. Capped for independence as Microsoft developer relations |
| 2026-08-12 | Admitted `steve-sanderson` (Tier 1) | Blog dormant since 2020-01. Admitted on talks and repositories under the dormancy exception (removed 2026-08-23) |
| 2026-08-12 | Admitted `scott-wlaschin` and `fsharp-weekly` (Tier 1) | Filled the F# gap. Writing since 2012 and 2011 |
| 2026-08-12 | Initial roster | Seeded Tier 1, Tier 2, and the watch list from research verified against .NET 10 |
