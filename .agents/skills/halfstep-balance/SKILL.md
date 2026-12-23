---
name: halfstep-balance
description: Run muted seeded Halfstep Unity duels and compare weapon performance, dominant strategies, round length and regressions. Use for Halfstep balance checks and combat experiments. Skip for purely visual changes or subjective playtest feedback.
---

# Halfstep balance

Work from the Halfstep root. Read AGENTS.md, the relevant decision in docs/proposals.md, tools/duel-harness.cs and Assets/Editor/DuelStrategies.cs. Keep accepted rules fixed unless the owner reopens them. A balance check alone authorizes no tuning.

## Compare like with like

- Capture a baseline before changing combat. Use the same scene, fixed timestep, seed order, bot memory resets and strategies on both sides. Record the revision and any uncommitted changes. For a setting comparison use a temporary copy of the harness outside Assets and change only the requested override. Never discard work to obtain an old baseline.
- Start with the unmodified harness. Each strategy plays 50 single rounds from seeds 1701–1750, capped at 20 seconds after countdown. Keep unfinished rounds visible. For match questions use firstTo = 3 in both copies. Match time includes countdowns and excludes unfinished matches. Record matchesPerSession because adaptation carries across matches.
- For weapons, compare the current pistol to each available weapon in mirror matches. Keep aim, movement and reaction scripts fixed. If a weapon or matchup isn't selectable, report that gap. Separate weapon effects from side advantage by swapping sides for mixed matchups when supported.
- Check what the scripted player actually does. The standard strategies omit player feints, guard and independent lean. For a changed mechanic, also use the relevant tools/check-*.cs or a focused seeded scenario. For a feint, count how often the shield starts to rise separately from how often it blocks the follow-up. Neither measures whether a human noticed it.

## Run quietly

Use the installed Unity CLI and pipeline instructions for this checkout. Confirm SampleScene, save the console cursor and inspect Editor status. Never take over an existing Play session or recompile during play. Read UnityEditor.EditorUtility.audioMasterMute via script eval, save it and set it true before starting. Confirm mute. Leave system audio alone. Restore any auto-tick changes.

In a fresh session you start, run these commands from PowerShell, targeting this project. Check exit status and CLI notifications. Save each result in a separate temporary file. Use try/finally to stop only your own session, restore the previous Editor mute after stopping and check console status even on failure.

```powershell
unity command editor.playmode start --wait
unity command script eval --file tools/duel-harness.cs --timeout 300 --result-only
unity command editor.playmode stop --wait
```

For two saved results run the bundled script. It accepts raw text or the JSON string returned by --result-only.

```powershell
python ".agents/skills/halfstep-balance/scripts/compare.py" baseline.txt candidate.txt
```

## Interpret

Check configuration headers and unexpected unfinished runs first. Report the largest changes by strategy, hit counts over shots for both sides, wins over attempts and duration. Compare a suspected dominant tactic with direct counters and varied movement. Confirm surprising results with fresh paired seeds and independent bot-memory sessions. Small changes in 50 trials are weak evidence. Never infer human win rates, readability or input feel from simulated ticks.

Log actual balance comparisons under the relevant proposal in docs/proposals.md with settings, seeds, sample size, outcomes and limitations. Keep the owner’s decision separate. A short report should say what changed, what stayed stable and what remains untested.
