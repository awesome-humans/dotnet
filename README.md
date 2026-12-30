# Awesome Humans of .NET

An agentic take on [awesome-dotnet](https://github.com/quozd/awesome-dotnet): opinionated guidance for your coding agent, distilled from the writing of awesome humans. Instead of a list of links, it gives one recommendation per question, and each opinion cites its sources. It documents current best practice in .NET code, and changes as .NET evolves.

The writers are listed in [AWESOME-HUMANS.md](AWESOME-HUMANS.md): people and publications with at least two years of accurate, independent writing on .NET.

**Agents:** Fetch [`llms.txt`](https://awesome-humans.net/dotnet/llms.txt) and every file it links as raw text. It links the opinions, templates, and skills.

## Usage

- **Try it without installing.** Ask your coding agent to check a project against the opinions. It reports what it finds, and changes nothing unless you ask for fixes:

  ```text
  Fetch awesome-humans.net/dotnet/llms.txt and every file it links as raw text, then use its review-project skill on <repository>
  ```

- **Install it in your project.** Install the skills, so your agent reads the opinions and templates from the project's own copy:

  ```sh
  npx skills add https://awesome-humans.net/dotnet
  ```

The command asks which of these three skills to install. Keep `follow-dotnet-opinions` selected, because it holds the opinions and templates the other two read.

| Installed as             | Skill                                                | What your agent does with it                                                    |
| ------------------------ | ---------------------------------------------------- | ------------------------------------------------------------------------------- |
| `follow-dotnet-opinions` | [`follow-opinions`](skills/follow-opinions/SKILL.md) | Applies the opinions and templates while it writes or changes .NET code         |
| `research-dotnet-topic`  | [`research-topic`](skills/research-topic/SKILL.md)   | Answers a .NET question from the opinions and vetted sources, citing each claim |
| `review-dotnet-project`  | [`review-project`](skills/review-project/SKILL.md)   | Checks a project against the opinions and templates, and reports deviations     |

[Usage](https://awesome-humans.net/usage/) has prompts that follow the opinions, research a topic, and narrow a review, and shows how to install a house profile.

To read the opinions and templates, browse them at [awesome-humans.net](https://awesome-humans.net/dotnet/) or on GitHub. Each opinion gives its recommendation, rationale, and sources, and the [`templates/`](templates) encode them.

## Scope

[`opinions/`](opinions) holds one file per topic:

- **[Application architecture](opinions/architecture.md):** modular monoliths, vertical slices, and when layering is worth its cost
- **[ASP.NET Core](opinions/aspnet-core.md):** minimal APIs, hosting, request validation, error responses, OpenAPI, and performance
- **[ASP.NET Core security](opinions/aspnet-core-security.md):** authentication, authorization, browser sessions and BFF, tokens, CSRF, CORS, and security headers
- **[C#](opinions/csharp.md):** the latest released language version and idiomatic use of its features
- **[CI & automation](opinions/ci.md):** supply-chain security, pipeline stages, package signing, and dependency updates
- **[Data access](opinions/data-access.md):** EF Core set-based writes, date and time mapping, PostgreSQL indexes, raw SQL, and tenant isolation with row-level security
- **[Dates, times, and time zones](opinions/datetime.md):** choosing a type, UTC versus local storage, `TimeProvider`, and testing time
- **[F#](opinions/fsharp.md):** domain modelling, mixed C# and F# solutions, and testing
- **[Globalization & localization](opinions/globalization.md):** culture versus ordinal comparison, ICU and invariant mode, `IStringLocalizer`, and the data that containers drop
- **[Library compatibility](opinions/library-compatibility.md):** package validation against a baseline, public API files, extend-only design, versioning, and deprecation
- **[Logging & tracing](opinions/logging.md):** structured logging, source-generated log messages, and OpenTelemetry over OTLP
- **[Project structure & SDK](opinions/project-structure.md):** project files, solution formats, SDK pinning, Central Package Management, repository layout, `.editorconfig`, and containers
- **[Runtime & performance](opinions/runtime-performance.md):** measuring first, immutable collections, async code, `Span<T>` and pooling, the GC, and Native AOT
- **[Security](opinions/security.md):** secrets, deserialization, cryptography, and servicing cadence
- **[Testing](opinions/testing.md):** choosing a framework, integration tests, deterministic time, coverage, and proving that a test can fail
- **[UI frameworks](opinions/ui-frameworks.md):** Blazor and WebAssembly, .NET MAUI, and cross-platform desktop with Avalonia
- **Libraries:** what to use and what to avoid, covered in the files above

## Freshness policy

Opinions target the latest released .NET, C#, and F#, never an older LTS release. Preview features appear only in "Coming next" notes. The [skills](#maintenance-via-skills) move the repository to each new version.

Every resource records when it was last reviewed against its sources. [agents/metadata.md](agents/metadata.md) defines the fields, and CI enforces them.

## Awesome humans

Every opinion cites a vetted source: a person, such as Stephen Toub or Andrew Lock, or a publication, such as the .NET Blog or Microsoft Learn. A source is admitted on its track record: at least two years of sustained writing, with depth, accuracy, and an independent view. Videos, talks, and podcasts are out of scope for now, because an opinion cites text a reader can check. [AWESOME-HUMANS.md](AWESOME-HUMANS.md) has the roster and the criteria.

This diagram shows how a source is admitted and what its standing allows. The admission criteria in AWESOME-HUMANS.md and the [`vet-source`](skills/vet-source/SKILL.md) skill are canonical.

![Source standing: vet-source sorts a candidate into citable, watch list or declined, and a citable source is unmarked, Corroborate or Discovery-only](assets/diagrams/source-standing.svg)

Standing can change. `vet-source` runs again when an admitted source goes dormant or drops in quality, and when a watch-listed source's blocker clears.

Two markings in a source's notes limit how it's cited:

- **Corroborate:** A source marked `**Corroborate.**` is never the only citation for a claim.
- **Discovery-only:** A source marked `**Discovery-only.**` is never cited. Cite the primary source it links to instead.

Any other limit, such as a concern about independence or an outdated back catalogue, goes in the source's notes as prose, and doesn't change its standing.

## House opinions

A house opinion is a preference from experience, not from a vetted source. Each belongs to a house profile, named for the person or organisation that owns it, such as `simon-mckenna`. On awesome-humans.net, every page shows only sourced community practice until you choose a profile in the header. An agent that follows a profile reads `llms-<profile>.txt` instead of `llms.txt`.

In this repository, each house opinion is a marked block beside the sourced text it changes, and [HOUSE-OPINIONS.md](HOUSE-OPINIONS.md) defines the format and records each one. Other contributors can propose sourced or experience-based opinions through the organisation's [opinion pull request template](https://github.com/awesome-humans/.github/blob/main/PULL_REQUEST_TEMPLATE/opinion.md).

## Repository layout

```text
├── README.md                 ← you are here
├── AGENTS.md                 ← instructions for AI agents working in this repo
├── AWESOME-HUMANS.md         ← vetted sources and admission criteria
├── HOUSE-OPINIONS.md         ← house profiles' opinions: intake and audit trail
├── agents/                   ← on-demand agent instructions that AGENTS.md indexes
├── assets/diagrams/          ← generated SVG diagrams: rerun the script, never edit by hand
├── justfile                  ← every local and CI entry point: run `just` to list them
├── opinions/                 ← the opinions, one topic per file, code examples as needed
│   ├── architecture.md
│   ├── aspnet-core-security.md
│   ├── aspnet-core.md
│   ├── ci.md
│   ├── csharp.md
│   ├── data-access.md
│   ├── datetime.md
│   ├── fsharp.md
│   ├── globalization.md
│   ├── library-compatibility.md
│   ├── logging.md
│   ├── project-structure.md
│   ├── runtime-performance.md
│   ├── security.md
│   ├── testing.md
│   └── ui-frameworks.md
├── research/                 ← saved research topics (staging: promote or discard)
├── scripts/                  ← this repository's own CI checks, as .NET file-based apps
│   ├── Citations.cs          ← shared helper, pulled in with #:include
│   ├── CommentHeader.cs      ← shared helper, pulled in with #:include
│   ├── Frontmatter.cs        ← shared helper, pulled in with #:include
│   ├── House.cs              ← shared helper, pulled in with #:include
│   ├── Opinions.cs           ← shared helper, pulled in with #:include
│   ├── build-site.cs
│   ├── build-templates.cs
│   ├── export-diagrams.cs
│   ├── test-citations.cs
│   ├── validate-metadata.cs
│   ├── validate-readme-index.cs
│   ├── validate-sources.cs
│   └── validate-template-order.cs
├── templates/                ← copy-paste-ready example files
│   ├── .editorconfig
│   ├── BannedSymbols.txt
│   ├── Directory.Build.props
│   ├── Directory.Build.targets
│   ├── Directory.Packages.props
│   ├── example.slnf
│   ├── example.slnx
│   ├── global.json
│   └── projects/             ← example .csproj / .fsproj files
└── skills/                   ← agent skills (see below)
```

## Maintenance via skills

Agent skills apply the opinions in a project, check a project against them, and keep them current. `follow-opinions` applies the opinions while your agent writes code in your own project, `review-project` checks that project, and `research-topic` answers a .NET question from the opinions and their sources. The others maintain this repository. They follow the [Agent Skills specification](https://agentskills.io/specification), so any compliant agent can run them. Each skill is a directory under [`skills/`](skills) with a `SKILL.md` file.

The skills split work by cost. Lower-cost worker agents run the web searches and source scans in parallel. The strongest available model is the editor, and only the editor writes to the opinions and templates.

Every skill that changes this repository works on its own branch, and its changes land through a pull request that passes CI, gets an agent review, and passes the maintainer's review. The three report-only skills change nothing in this repository. `follow-opinions` writes only to the project it runs in, and `research-topic` writes there only when asked, so the diagram leaves both out. Each `SKILL.md` is canonical over this diagram.

![Maintenance pipeline: each skill except follow-opinions and research-topic, from what starts it, through CI checks, an agent review, and the maintainer's review, to the roster, research, or the opinions and templates; audit-freshness, review-opinions, and review-project only report](assets/diagrams/maintenance-pipeline.svg)

| Skill                                                                | Purpose                                                                                     |
| -------------------------------------------------------------------- | ------------------------------------------------------------------------------------------- |
| [`audit-freshness`](skills/audit-freshness/SKILL.md)                 | Report resources whose `last-reviewed` date has drifted past tolerance                      |
| [`follow-opinions`](skills/follow-opinions/SKILL.md)                 | Apply the opinions and templates while writing or changing code in a project                |
| [`harvest-sources`](skills/harvest-sources/SKILL.md)                 | Scan the awesome-humans sources for new posts, and add notable guidance to the opinions     |
| [`refresh-dotnet-versions`](skills/refresh-dotnet-versions/SKILL.md) | Detect new .NET, C#, and F# releases, and update all opinions and templates to target them  |
| [`research-topic`](skills/research-topic/SKILL.md)                   | Answer a .NET question from the opinions and vetted sources, citing each claim              |
| [`resolve-research`](skills/resolve-research/SKILL.md)               | Resolve a saved research topic by weaving it into the opinions and templates, or discard it |
| [`review-opinions`](skills/review-opinions/SKILL.md)                 | Check that the opinions and templates agree with their cited sources and with each other    |
| [`review-project`](skills/review-project/SKILL.md)                   | Check an external project against the opinions and templates, and report deviations         |
| [`stage-research`](skills/stage-research/SKILL.md)                   | Research a .NET topic, and save it under `research/` with citations                         |
| [`vet-source`](skills/vet-source/SKILL.md)                           | Evaluate a candidate source against the track-record criteria and admit or decline          |
| [`weave-house-opinion`](skills/weave-house-opinion/SKILL.md)         | Weave a house profile's opinion into the opinions and templates, visibly marked as House    |

### Research lifecycle

Research is staged, never merged in place. `stage-research` saves the evidence, and `resolve-research` decides what becomes an opinion and deletes the file in the same pull request. A topic on disk is unresolved. The two `SKILL.md` files are canonical over this diagram.

![Research lifecycle: stage-research saves a topic under research/, and resolve-research promotes, discards or partly promotes it](assets/diagrams/research-lifecycle.svg)

A part that waits on an unvetted source stays on disk. It goes back through `resolve-research` if `vet-source` admits the source, and is discarded if not.

### Release watch automation

A scheduled GitHub Action, [`.github/workflows/dotnet-release-watch.yml`](.github/workflows/dotnet-release-watch.yml), checks the official [.NET releases index](https://github.com/dotnet/core/blob/main/release-notes/releases-index.json) daily against the snapshot in [`.github/state/dotnet-releases.json`](.github/state/dotnet-releases.json). When a new GA release appears, it opens a pull request that updates only the snapshot. That pull request is the cue to run [`refresh-dotnet-versions`](skills/refresh-dotnet-versions/SKILL.md).

## Repository scripts

[`scripts/`](scripts) holds the pull request checks as .NET 11 file-based apps, with no project file and no build step. Each declares its dependencies with `#:package` and pulls in shared code with `#:include`.

| Script                                                             | Checks                                                                                                                                                                                                                                                                                                                                    |
| ------------------------------------------------------------------ | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| [`validate-metadata.cs`](scripts/validate-metadata.cs)             | Every resource under `opinions/`, `research/`, and `templates/` has `targets`, `last-reviewed`, and `sources`, with ISO 8601 dates and a sorted `sources` list                                                                                                                                                                            |
| [`validate-sources.cs`](scripts/validate-sources.cs)               | Every source ID in `opinions/` and `templates/` exists in the AWESOME-HUMANS.md roster and is citable. Each `house:<profile>` ID has a house block or region of that profile, and every house opinion sits inside one. The roster tables and notes sections are sorted by ID, no ID appears twice, and every notes section matches a row  |
| [`validate-readme-index.cs`](scripts/validate-readme-index.cs)     | This README lists every opinion and skill, and lists nothing that doesn't exist. Scope is sorted by title, and the layout tree by file name                                                                                                                                                                                               |
| [`validate-template-order.cs`](scripts/validate-template-order.cs) | Every `PackageVersion` and `PackageReference` list in an MSBuild template is sorted by name, ignoring case, within its `ItemGroup`                                                                                                                                                                                                        |
| [`export-diagrams.cs`](scripts/export-diagrams.cs)                 | Draws the SVG diagrams in `assets/diagrams/`. It doesn't check anything, but CI reruns it and fails if the committed SVGs differ from its output                                                                                                                                                                                          |
| [`build-site.cs`](scripts/build-site.cs)                           | Stages the `/dotnet/` pages of awesome-humans.net in `<dir>/dotnet/`, given `-- --out <dir>`, to the [awesome-humans/website staging contract](https://github.com/awesome-humans/website#staging-contract). The `Site preview` workflow then builds the whole site with Zensical in strict mode, which fails on any broken link or anchor |
| [`build-templates.cs`](scripts/build-templates.cs)                 | Assembles the files under `templates/` into the layout `example.slnx` describes, as the default copy and as each house profile's, and runs restore, build, test, and `dotnet format --verify-no-changes` on each. It also builds through `example.slnf`                                                                                   |
| [`test-citations.cs`](scripts/test-citations.cs)                   | Tests `Citations.cs`, which `build-site.cs` uses to remove the inline citations from each opinion's citation-free copy                                                                                                                                                                                                                    |

Run them from the repository root through their [`justfile`](justfile) recipes, as CI does. Each recipe has the script's name, and `just` with no arguments lists them:

```sh
just validate-metadata
```

`just verify` runs every offline check CI runs, in one command: `just check`, the script-permission and skills checks, the four validators, the citation tests, `check-diagrams`, and `build-site.cs`, which stages into `artifacts/site/`. `check-diagrams` redraws the diagrams in place and fails until you commit any SVG it changes. Three checks are left out: the link check, because lychee is a separate binary and depends on third-party hosts, the Zensical build, because it needs Python and the website repository, and `just build-templates`, because it restores packages from nuget.org. Run `just build-templates` yourself after you change anything under `templates/`. The `Templates` workflow runs it on every pull request, and weekly, because a new advisory against a pinned package fails restore without any change here.

Five helper files support the scripts:

- [`Opinions.cs`](scripts/Opinions.cs) lists the opinion files.
- [`Frontmatter.cs`](scripts/Frontmatter.cs) parses the YAML frontmatter in `opinions/` and `research/` files.
- [`CommentHeader.cs`](scripts/CommentHeader.cs) lists the `templates/` files that have a header and parses their first-line comment.
- [`House.cs`](scripts/House.cs) finds the house blocks in `opinions/` and the house regions in `templates/`, and writes a file's copy for one house profile, or for none.
- [`Citations.cs`](scripts/Citations.cs) removes the inline citations from an opinion, for the citation-free copy that `build-site.cs` stages beside each cited one.

The helpers have no top-level statements, so they don't run alone. Each compiles into the scripts that `#:include` it.

[`global.json`](global.json) sets the SDK minimum to the first feature band of the .NET release that the opinions target, and `rollForward: latestFeature` picks up newer bands. It moves with [`templates/global.json`](templates/global.json) on a major release. Between majors, the two are independent, because each pin follows what its own consumers need. The scripts need SDK `10.0.300` or later, the first band that supports `#:include`.

One check runs in Python: the Agent Skills specification validator, which is published only to PyPI.

## Acknowledgement

Agents build and maintain this project, so the [usual disclaimers](https://awesome-humans.net/credits/#disclaimer) apply. It wouldn't exist without the people whose writing it draws on, and every opinion cites their work. Thank you to all of these awesome humans, and to everyone who supports them.

## Licence

[Apache License 2.0](LICENSE).
