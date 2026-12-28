# Review instructions

These instructions guide automated pull request reviews in this repository. Greptile, the agent reviewer, reads them, and so can any other agent asked to review a pull request here. They add review-specific guidance, such as what each severity means, to [AGENTS.md](AGENTS.md) and the `agents/` files it indexes, which stay the source of every other rule.

This repository is mostly prose. A finding matters when it would put a wrong or unsourced recommendation in front of a reader, or break a check or a skill that keeps the content current.

## What Important means here

Reserve Important for these. Everything else is Nit at most.

- **An unsourced claim.** A new or changed choice or judgement in `opinions/` or `templates/` that no ID in the file's `sources` supports, or that relies on a link used as a reference to support it. Don't report a reference fact that its reference states, such as the diagnostic a package reports and the setting that stops it. The [admission criteria](https://github.com/awesome-humans/website/blob/main/pages/conventions/admission-criteria.md#reserved-ids-markings-and-references) define all three terms. Quote the claim and name the source IDs the file lists.
- **A misquoted source.** The text says a roster source recommends something that the cited page doesn't say, or states a reference fact that its reference doesn't state. Quote the sentence from the source, with its link, or don't report it.
- **Guidance from an unvetted source,** folded in instead of proposed through [`vet-source`](skills/vet-source/SKILL.md).
- **A rule changed inside a research pull request.** A pull request that adds or changes a topic in `research/` and also changes a rule in `AGENTS.md`, `agents/`, `AWESOME-HUMANS.md`, or a `SKILL.md` that research applies. The rule needs its own pull request, so every open topic can be checked against it.
- **A house opinion out of place.** A `**House:**` rule outside a `/// house | <profile>` block or a `house:<profile>` region, sourced text edited or deleted to make room for a house opinion, or a block whose profile isn't in `sources`.
- **A downgrade.** An example, template pin, or `targets:` value that moves to an older TFM, SDK, or language version without saying why, or a preview feature presented as the opinion instead of a "Coming next" note.
- **An example that can't build.** A code block or template that wouldn't compile against the declared `targets`, with `TreatWarningsAsErrors` on. Cite the line and the diagnostic ID you expect, such as `CS0246`.
- **A broken skill.** A `SKILL.md` step that names a recipe, script, template, branch prefix, or file that doesn't exist, or that contradicts `AGENTS.md` or `agents/`.
- **A wrong check.** In `scripts/`, a check that passes on input it should reject, logic copied between scripts instead of shared through an `#:include` helper, or a script that no longer runs on its own with `dotnet run`. `build-site.cs` is the one the website runs that way.
- **An unsafe workflow.** A `pull_request_target` job that checks out or runs the pull request's code, a secret passed to a step that doesn't need it, or an action pinned to a tag instead of a commit SHA.
- **Weaker review rules.** A change to `REVIEW.md`, `AGENTS.md`, or `agents/` that drops an Important item, raises the nit cap, or skips a path or a class of finding, without saying why. The agent reviewer can read both files from the pull request's own branch, so such a change can soften its own review.

## Cap the nits

Report at most five Nits per review, the ones a reader would notice first. Writing-style findings, from `AGENTS.md: Writing style` and the shared page it links, are Nit at most.

## Don't report

- Anything CI already enforces: Prettier, markdownlint, cspell, analyzer warnings in `scripts/`, `just validate-metadata`, `just validate-sources`, `just validate-readme-index`, `just validate-skills`, redrawn diagrams, links, and the site's strict build.
- Generated files: `package-lock.json`, `packages.lock.json`, `.github/state/`, `assets/diagrams/`, and `artifacts/`.
- Wording, spelling, or titles inside a third-party quotation or link.
- An issue the pull request didn't introduce or make worse. Report one as pre-existing only when the changed lines depend on it.

## Always check

- An opinion and every template that encodes it change in the same pull request.
- `last-reviewed` moves forward only where every sourced claim in the file was checked, in this pull request or in a `review-opinions` report it links or quotes. It moves back when the change brings in claims last checked earlier, as `agents/metadata.md` describes.
- A transition note says what ends it and closes with `**Review by YYYY-MM-DD.**`, and the date is in the future.
- An opinion gives one recommendation. A second option gets at most one line on the cost that rules it out.
- A pull request that changes something a diagram shows, such as what starts a skill, its branch, its gates, or where its output lands, also updates the diagram in `scripts/export-diagrams.cs`. A change that no diagram shows doesn't need one.

## Evidence

Cite `file:line` for every finding about this repository's behaviour. Don't infer behaviour from a name. A finding about what a source says quotes the source.
