# DotPlatformer Gameplay and Difficulty Redesign Plan

Status: Planning only. No gameplay redesign from this document has been applied yet.

## 1. Goal

Make the first minutes understandable and forgiving, then introduce challenge in deliberate steps. A new player should learn movement, jumping, hazards, enemies, attacking, and the timer one concept at a time. Later runs should become harder because of meaningful decisions and combinations, not because the game starts with an opaque, punishing layout.

The target experience is:

1. The player understands what to do within the first level.
2. Early failure explains what went wrong and gives the player another useful attempt.
3. Each progression band adds only one or two new demands.
4. Every generated level remains physically reachable, readable, and completable with the available controls.
5. Difficulty increases over time but never removes the possibility of recovery.

## 2. Current gameplay audit

### Current flow

- The build starts at `MainMenu`, then normally loads `Level_Generated` at build index 2.
- `LevelLibrary` selects one entry, one middle, and one exit chunk from the large hard-coded JSON string in `LevelDesignJson.cs`.
- The generator chooses structural variants randomly, but does not currently score a candidate by hazard density, enemy density, safe landing space, or reachability.
- `GameSession` persists across scene reloads and tracks lives, score, completed levels, timer state, and cached chunks.
- `HeadUpDisplay` disables movement during a two-message intro, then starts the round timer.
- Tutorial scenes exist in `Assets/Scenes/Levels`, but they are not in `ProjectSettings/EditorBuildSettings.asset`, so they are not currently part of the normal build flow.

### Why the current game feels difficult

1. **The difficulty setting is global rather than progressive.** `LevelGenerator` reads one `DifficultyLevel` value from Remote Config. The local fallback is Medium (`1`), and the value does not increase from one completed level to the next.
2. **Difficulty filters enemies only.** The current difficulty filter removes enemy records above the selected difficulty, but spikes, jumps, gaps, and layout complexity are unchanged.
3. **The generator has no safety budget.** Chunks are selected by entry/exit shape and random index. There is no validation for an unsafe spawn, a mandatory damage trade, a blind jump, an excessive hazard chain, or a route that is technically disconnected.
4. **A collision is very expensive.** Player durability is 100, while enemy damage is 100 and hazard damage is 200. In practice, one collision can consume a life, and there is no general post-hit forgiveness window.
5. **The timer creates pressure before mastery.** The current normal round is 40 seconds, with a 25-second minimum after death. That may be reasonable for an experienced player but is too aggressive while the player is still learning the movement and level language.
6. **The first level teaches little before demanding execution.** The HUD shows `Level #N` and `Go!`, while instructional content is based on trigger points. The build does not currently guarantee a controlled onboarding sequence before random generated layouts.
7. **The authored data is difficult to tune safely.** Layouts and enemy parameters are embedded in a very large C# string, which makes balancing, review, and automated validation harder than using structured assets.
8. **There is limited recovery.** Hearts exist, but their placement and frequency are determined by chunk data rather than a progression-aware recovery budget. A failed jump or enemy collision can leave the player with little opportunity to stabilize.

### Existing strengths to preserve

- Chunk entry/exit typing already provides a useful basis for connecting rooms.
- The game already has separate tutorial scenes for jump, static hazards, and enemies.
- Coins, hearts, lamps, enemy difficulty tags, and Remote Config provide existing progression hooks.
- The timer, pause menu, and level intro already form a usable round structure.
- The player has jump buffering and coyote-time-like forgiveness that can be tuned rather than replaced.

## 3. Proposed progression model

Use a `DifficultyProfile` selected from completed-level progress, not a single permanent global difficulty. The values below are starting targets for playtesting, not final balance numbers.

| Progress band | Learning goal | Round time | Enemy budget | Hazard budget | Recovery budget |
| --- | --- | ---: | --- | --- | --- |
| Tutorial | Learn one action at a time | 90 sec or no timer | None, then one slow walker | None, then isolated spikes | 3 lives, generous hearts/checkpoints |
| Levels 1–3 | Basic movement and jump confidence | 70 sec | 0–1 Easy walker | Sparse, never chained at spawn | 3 lives, one heart per level |
| Levels 4–6 | Combine movement with hazards | 60 sec | 1–2 Easy walkers | Short spike groups, readable gaps | 3 lives, one recovery item |
| Levels 7–10 | Introduce enemy timing | 55 sec | 1–2 walkers, optional slow flyer | Moderate hazards, one new pattern at a time | 3 lives, recovery item every 1–2 levels |
| Levels 11–15 | Mix learned mechanics | 45–50 sec | 2–3 mixed enemies | Moderate density, limited hazard/enemy overlap | 2–3 lives, occasional heart |
| Levels 16+ | Mastery and replayability | 40–45 sec | Medium/Hard enemies by budget | Full combinations with safe alternatives | Recovery becomes reward-driven |

### Progression rules

- Never introduce flying enemies and a new hazard pattern in the same onboarding level.
- Increase only one primary pressure variable per level band: time, enemy count, enemy speed, hazard density, or route complexity.
- Keep the player’s first screen and first 3–5 seconds safe and readable.
- Keep at least one recoverable route through every challenge segment.
- Do not require attacking before the player has received score and an attack explanation.
- Do not require a hard enemy type until the player has completed or safely encountered its easier version.
- If the player dies repeatedly at the same progression band, temporarily reduce the next generated profile rather than increasing punishment.

## 4. Onboarding redesign

### Tutorial sequence

Make the existing tutorial scenes reachable from a deliberate onboarding flow and add a clear “Skip tutorial” option.

1. **Movement room:** left/right only, no timer, no enemies, wide floor, obvious exit.
2. **Jump room:** one safe gap, one platform, jump instruction, generous coyote time and jump buffer.
3. **Hazard room:** isolated spike strip with a safe bypass, then a second strip requiring a jump.
4. **Enemy room:** one slow walker with a large approach distance and a safe retreat route.
5. **Attack room:** enough score to attack immediately, one stationary or slow enemy, explicit attack prompt.
6. **First generated level:** use the Level 1 profile, with a long timer and no hard combinations.

Each room should show the relevant mobile controls as well as keyboard controls. Instructions should pause or slow the game consistently and should never be required while the player is already under attack.

### First-run protections

- Persist an onboarding-complete flag in saved data.
- Give first-time players a short grace period after `Go!` during which hazards and enemies cannot reach the spawn area.
- Show the objective: reach the exit, collect coins for attack, and use hearts to recover lives.
- Add a clear visual marker or lighting treatment for the exit.
- After the first death, show a short cause-of-death message such as “Spikes require a jump” or “Move away from enemies.”

## 5. Player forgiveness and controls

Implement these as independent, tunable settings so they can be tested without rewriting level data.

- Increase early-game coyote time from the current approximately 0.12–0.20 seconds to roughly 0.18–0.25 seconds.
- Keep jump buffering around 0.15–0.20 seconds.
- Add a short post-hit invulnerability window, initially 0.75–1.0 seconds, with a clear blink effect.
- Consider changing hazards from an immediate 200-damage life loss to a configurable damage event. The first implementation can retain one-life loss but should respawn the player at a safe checkpoint with a grace window.
- Preserve the mobile steering release fix already made; add input-state telemetry during testing so stuck movement is distinguishable from intentional movement.
- Keep pause fully safe: timer, enemies, and hazards must stop together.
- Add optional reduced-speed practice mode, disabled for ranked or challenge runs.

## 6. Timer redesign

The timer should create urgency after the player understands the room, not act as the first obstacle.

- Use the progression profile for round time instead of a fixed 40-second value.
- Keep the intro popup outside the active timer, as it is now.
- Add visible warning states at 15 seconds and 5 seconds rather than continuously escalating screen shake from the beginning.
- Add optional time pickups worth 3–5 seconds in risky but readable locations.
- Guarantee that a normal first-time route can be completed with meaningful margin; target at least 15 seconds remaining in the Level 1 profile during playtests.
- Keep the existing safe fallback when Remote Config is unavailable.
- Record the selected profile and starting timer in debug telemetry so balancing is reproducible.

## 7. Level generation redesign

### Replace selection-only randomness with budgeted generation

Keep the authored chunks, but add metadata and validation around them.

Each chunk should expose or derive:

- Entry and exit height.
- Minimum safe spawn distance.
- Hazard count and maximum consecutive hazard length.
- Number and difficulty of enemies.
- Number of coins and hearts.
- Minimum safe platform width.
- Required action: run, jump, attack, or mixed.
- A difficulty rating and tags such as `tutorial`, `safe`, `combat`, `hazard`, `vertical`, or `recovery`.

`LevelLibrary` should select a connected three-chunk candidate using weighted rules:

1. Filter by the current progression profile.
2. Reject candidates that exceed enemy, hazard, or complexity budgets.
3. Reject candidates with unsafe spawn, finish, or transition zones.
4. Reject immediate repeats and recently used chunk combinations.
5. Prefer a readable opening chunk and a recovery or reward chunk after a difficult chunk.
6. Validate that the candidate contains the required player marker and exit marker.
7. Save the random seed and selected chunk IDs for reproduction.

### Add controlled variation

After a candidate is selected, apply only safe variations:

- Choose from approved background and decoration variants.
- Move coins within pre-authored sockets rather than arbitrary coordinates.
- Choose one of several enemy spawn sockets with minimum separation from the player and exit.
- Vary a safe platform decoration or optional collectible.
- Never randomize core ground topology until reachability validation exists.

### Long-term procedural option

Move the data from the C# constant in `LevelDesignJson.cs` into versioned JSON or ScriptableObject assets. This enables designers to tune chunks without code changes and enables editor validation reports. A later procedural generator can build short segments from tested room templates instead of generating raw collision geometry.

## 8. Difficulty director architecture

Introduce a small runtime service, for example `DifficultyDirector`, owned by `GameSession`.

Responsibilities:

- Read total completed levels and onboarding state.
- Select a `DifficultyProfile`.
- Apply profile values to timer, enemy filtering, hazard density, recovery, and forgiveness.
- Provide the active profile to `LevelLibrary`, `LevelGenerator`, `HeadUpDisplay`, and player damage handling.
- Clamp remote-configured values to safe ranges.
- Expose a debug summary: profile name, level number, timer, hazard budget, enemy budget, and seed.

Remote Config should provide optional tuning overrides, not the only source of difficulty. If Remote Config is unavailable, the local profile table must produce a playable game.

Suggested profile data:

```text
DifficultyProfile
  id
  minimumCompletedLevels
  roundTimeSeconds
  maximumEnemyCount
  maximumEnemyDifficulty
  hazardDensityMultiplier
  enemySpeedMultiplier
  postHitInvulnerabilitySeconds
  extraHeartChance
  requiredTutorialFlags
```

## 9. Testing and acceptance criteria

### Automated/editor validation

- Parse every authored chunk and report missing player, missing exit, invalid tile counts, and invalid enemy coordinates.
- Validate each entry/middle/exit combination for matching connection heights.
- Report candidate budgets for hazards, enemies, hearts, and coins.
- Validate that each difficulty profile has at least 20 valid candidate combinations.
- Run deterministic generation from a fixed seed and ensure the same seed reproduces the same level.

### Playtest matrix

For each profile, test at least 20 seeds on PC and mobile controls.

Track:

- Completion rate.
- Time to first death.
- Death cause: hazard, walker, flyer, timer, or fall.
- Number of retries before completion.
- Remaining time on completion.
- Whether the player ever spawns inside danger or cannot reach the exit.
- Whether movement, pause, restart, and scene transitions leave state stuck.

Initial targets:

- Tutorial completion: at least 90%.
- Levels 1–3 completion for a first-time player: 60–80% after learning the controls.
- No unavoidable deaths in any profile.
- No more than one new mechanic introduced per onboarding level.
- No generated level with zero valid routes or a mandatory damage trade.
- No runtime exceptions or compiler errors across 100 deterministic generated runs.

## 10. Implementation phases

### Phase 0 — Baseline and instrumentation

- Add profile/seed/debug logging.
- Add editor validation for chunk structure and markers.
- Measure current death causes and completion times.
- Keep current gameplay values unchanged in this phase.

### Phase 1 — Guided onboarding

- Put tutorial scenes into the intended onboarding flow or add a tutorial selector.
- Add clear control/objective prompts.
- Add Level 1 profile with no hard enemies, sparse hazards, and 70–90 seconds.
- Add first-run grace and post-hit forgiveness.

### Phase 2 — Profile-driven progression

- Add `DifficultyDirector` and profile data.
- Scale timer, enemy eligibility, speed, hazard density, and recovery by completed levels.
- Replace the single global difficulty assumption in `LevelGenerator`.

### Phase 3 — Budgeted level selection

- Add chunk metadata and candidate scoring.
- Reject unsafe combinations and prevent immediate repeats.
- Add deterministic seeds and a generation report.

### Phase 4 — Controlled variation and polish

- Add safe collectible/enemy socket variation.
- Improve exit readability and danger warnings.
- Add time pickups, death-cause feedback, and adaptive retry assistance.

### Phase 5 — Balance pass

- Run the playtest matrix on PC and mobile.
- Tune one variable at a time.
- Freeze a baseline profile table and document final values.

## 11. Files likely to change later

- `Assets/Scripts/GameSession.cs` — progression state and profile ownership.
- `Assets/Scripts/Level Design/LevelLibrary.cs` — weighted candidate selection and validation.
- `Assets/Scripts/Level Design/LevelGenerator.cs` — profile budgets, enemy scaling, and safe placement.
- `Assets/Scripts/Level Design/LevelDesignJson.cs` — eventual migration to external structured data.
- `Assets/Scripts/Menus/HeadUpDisplay.cs` — onboarding, timer warnings, and death feedback.
- `Assets/Scripts/Entities/Player/Player.cs` — forgiveness, checkpoint recovery, and damage handling.
- `Assets/Scripts/Entities/Enemy/Enemy.cs` and enemy types — profile speed and behavior modifiers.
- `Assets/Scripts/InstructionPoint.cs` and `InstructionsAssistant.cs` — guided learning flow.
- `Assets/Scripts/SavedData.cs` — onboarding and progression persistence.
- `ProjectSettings/EditorBuildSettings.asset` — tutorial scene availability if tutorials remain scene-based.
- Remote Config data — optional tuning overrides and safe defaults.

## 12. Guardrails and non-goals

- Do not make every level easier by simply removing all challenge; each band must teach and then test a mechanic.
- Do not add fully random collision geometry before reachability validation exists.
- Do not make Remote Config mandatory for a playable local build.
- Do not combine timer reduction, enemy speed increase, hazard density increase, and reduced lives in the same progression step.
- Do not remove the existing authored chunks until the replacement generator has deterministic tests and a fallback path.
- Do not apply the redesign in this planning task; implementation should happen phase by phase with a playable build after every phase.

## 13. Detailed implementation specification

This section turns the design into an implementation contract. The names are recommendations; the important part is the responsibility and behavior of each component.

### 13.1 Runtime ownership and data flow

The runtime flow should be:

```text
GameSession
  -> DifficultyDirector.ResolveProfile()
  -> LevelLibrary.GenerateLevel(context)
  -> LevelGenerator.DrawFromChunks(candidate, context)
  -> Player / enemies / HUD receive the same context
```

There must be one authoritative `DifficultyProfile` for the active round. Do not let `LevelGenerator`, `HeadUpDisplay`, and `Player` independently read Remote Config or calculate difficulty.

At the start of a round:

1. `GameSession` loads saved progression.
2. `DifficultyDirector` resolves the profile from completed-level count and tutorial state.
3. `GameSession` creates a `LevelGenerationContext` containing profile ID, completed-level count, random seed, and retry number.
4. `LevelLibrary` selects and validates a candidate using that context.
5. `LevelGenerator` instantiates the candidate and applies only instance-level modifiers.
6. `HeadUpDisplay` displays the objective, profile timer, and any active assistance.
7. The timer starts only after the intro/tutorial lock has ended.

If any step fails, the game must use a known safe fallback profile and a curated beginner candidate rather than continuing with null or zero values.

### 13.2 Difficulty profile data model

Create a serializable profile asset rather than hard-coding separate constants across scripts. A practical initial model is:

```text
DifficultyProfile
  id: string
  minimumCompletedLevels: int
  maximumCompletedLevels: int
  roundTimeSeconds: int
  minimumTimeAfterDeathSeconds: int
  maximumEnemyCount: int
  maximumEnemyDifficulty: Easy | Medium | Hard
  walkerSpeedMultiplier: float
  flyerSpeedMultiplier: float
  flyerEnabled: bool
  hazardDensityMultiplier: float
  maximumConsecutiveHazards: int
  minimumSafeStartColumns: int
  minimumSafeExitColumns: int
  extraHeartChance: float
  timePickupChance: float
  postHitInvulnerabilitySeconds: float
  coyoteTimeSeconds: float
  jumpBufferSeconds: float
  tutorialFlagsRequired: bit mask or list
```

Recommended asset location:

```text
Assets/Resources/DifficultyProfiles/
  Tutorial.asset
  Beginner.asset
  EarlyGame.asset
  MidGame.asset
  Advanced.asset
  Mastery.asset
```

Do not modify the base `Player`, `EnemyWalker`, or `EnemyFlying` prefab values when applying a profile. Set the calculated values on the runtime instance after instantiation. This prevents one generated level from permanently changing the next level.

### 13.3 Initial profile table

Use these values as the first playable implementation. They are deliberately conservative and should be tuned after the test matrix.

| Profile | Completed levels | Timer | Enemy rules | Hazards | Forgiveness | Recovery |
| --- | ---: | ---: | --- | --- | --- | --- |
| Tutorial | special | 0 or 90 sec | none, then one Easy walker | isolated only | coyote 0.25s, jump buffer 0.20s | 3 lives, hearts/checkpoints |
| Beginner | 0–2 | 90 sec | max 1 Easy walker, no flyers | density 0.35, max run 2 | 0.25s damage grace | heart guaranteed |
| EarlyGame | 3–5 | 65 sec | max 2 Easy walkers | density 0.50, max run 3 | 0.20s damage grace | heart guaranteed every 2 levels |
| Developing | 6–9 | 55 sec | max 2 enemies, one slow flyer allowed | density 0.65, max run 3 | 0.15s damage grace | heart chance 0.75 |
| MidGame | 10–15 | 48 sec | max 3 mixed enemies, max Medium | density 0.80, max run 4 | 0.10s damage grace | heart chance 0.50 |
| Advanced | 16–25 | 42 sec | max 4 mixed enemies, max Medium/Hard by budget | density 0.95, max run 5 | 0.10s damage grace | heart chance 0.35 |
| Mastery | 26+ | 40 sec | budgeted mixed enemies | density 1.00 | standard | reward-driven |

The first implementation must allow a debug profile override so designers can test any profile without changing saved data.

### 13.4 Difficulty profile resolution

Implement `DifficultyDirector.ResolveProfile(GameSession session)` using this precedence:

1. Explicit developer/debug override, if enabled.
2. Tutorial profile while onboarding is incomplete.
3. Profile selected by `session.GetLevelsCompleted()`.
4. Local Beginner profile if the level count is invalid.
5. Remote Config values only as bounded overrides.

Remote Config should not be allowed to set an unsafe arbitrary difficulty. Clamp values before use:

- Timer: 30–120 seconds.
- Enemy count: 0–6.
- Hazard density: 0.0–1.0.
- Speed multiplier: 0.5–1.5.
- Forgiveness values: 0.0–1.0 seconds.

When a profile is resolved, log one compact line:

```text
Gameplay profile=Beginner level=2 seed=123456 timer=90 enemies=1 hazardDensity=0.35
```

The log must be disabled or rate-limited in release builds.

### 13.5 Progression and saved data

Extend `SavedData` with progression fields instead of inferring onboarding from score:

```text
TutorialCompleted: bool
TutorialStep: int
LastCompletedProfileId: string
AssistanceLevel: int
TotalDeaths: int
TotalCompletedLevels: int
```

Keep the existing total-level field compatible with old save files. Missing fields must deserialize to safe defaults.

Separate these concepts:

- `TotalLevelsCompleted`: permanent progression used to select the normal profile.
- `GameSessionLevelsCompleted`: current run/session display and level number.
- `TutorialCompleted`: explicit onboarding state.
- `AssistanceLevel`: temporary adaptive help, capped and reset only by a deliberate user action.

If a player dies twice in the same profile without completing a level, increase assistance by one step for the next attempt. Assistance may add time, reduce one enemy, guarantee a heart, or lower hazard density. It must never silently remove the objective.

## 14. Tutorial and onboarding implementation

### Scene flow

The recommended flow is:

```text
Main Menu -> New Game -> Tutorial Coordinator -> Tutorial step scenes -> Beginner generated level
```

Add tutorial scenes to the build list or replace scene-index coupling with scene-name/path loading. If scene indices are retained, update `SceneIndexes` and `EditorBuildSettings.asset` in the same change; never insert a scene without checking every hard-coded index.

The tutorial coordinator should persist across tutorial scenes and expose:

```text
CurrentStep
CanSkip
CompleteStep()
SkipTutorial()
ReturnToMainMenu()
```

On completing the final tutorial step, set `TutorialCompleted = true` before loading the first generated level.

### Tutorial room contracts

Each room should have a measurable completion condition, not just a timer:

| Room | Required action | Completion condition | Failure policy |
| --- | --- | --- | --- |
| Movement | left/right | reach the marked platform | respawn at room start |
| Jump | jump | cross one safe gap | unlimited retries |
| Hazards | jump over spikes | cross two isolated strips | no life loss |
| Walker | avoid enemy | pass behind or over one slow walker | enemy reset |
| Attack | attack | hit one stationary/slow enemy | replenish score |
| First level | all learned actions | reach visible exit | normal Beginner rules |

The mobile UI must show only the controls relevant to the current room, while still allowing the player to open the pause menu.

### Instruction behavior

`InstructionsAssistant` should pause or slow the game through a single shared pause state. It must restore the previous speed rather than assuming speed 1.0. Instruction triggers should:

- display one short sentence;
- show the associated control visually;
- suspend enemy movement while the message is open;
- allow dismissing the message;
- mark the step as seen so it does not repeat unnecessarily.

## 15. Level data and metadata design

### Replace opaque tile-only chunks with metadata

The existing chunk tile array can remain as the source during migration, but every chunk must gain a metadata record:

```text
ChunkMetadata
  id: int
  category: Entry | Middle | Exit
  entryHeight: int
  exitHeight: int
  tags: [SafeStart, Hazard, Combat, Vertical, Recovery, Tutorial]
  difficulty: Easy | Medium | Hard
  hazardCount: int
  maximumConsecutiveHazards: int
  enemyCount: int
  maximumEnemyDifficulty: Easy | Medium | Hard
  minimumSafeStartColumns: int
  minimumSafeExitColumns: int
  heartCount: int
  coinCount: int
  requiredAction: None | Run | Jump | Attack | Mixed
  estimatedCompletionSeconds: float
```

Do not hand-maintain counts indefinitely. Provide an editor command that calculates counts from the tile/enemy data and writes or reports the metadata. Designers may override tags such as `SafeStart` or `Recovery` after visual review.

### Safe start and exit contracts

Every entry chunk must provide:

- a player marker;
- at least `minimumSafeStartColumns` continuous walkable columns;
- no spikes or enemies within that start rectangle;
- a platform wide enough for a player to stop and jump;
- a visible route to the first meaningful challenge.

Every exit chunk must provide:

- exactly one exit marker or a documented alternate exit;
- `minimumSafeExitColumns` safe columns around the exit;
- no unavoidable enemy overlap at the exit;
- a visible or signposted route to the finish.

## 16. Candidate generation algorithm

### Seed handling

Generate one seed at the beginning of each level attempt:

```text
seed = hash(session seed, total completed levels, retry count, run id)
```

Use a local deterministic random generator for selection. Do not use unrelated calls to `UnityEngine.Random` during selection, because background decoration or particle spawning would otherwise change level reproducibility.

Save the seed and selected chunk IDs in the debug state. A failed report must be replayable from those values.

### Selection procedure

Implement `TryGenerateCandidate(context, out candidate)` as follows:

1. Build the list of entry chunks compatible with the profile.
2. Choose an entry weighted toward `SafeStart` for early profiles.
3. Build middle candidates whose entry height matches the previous exit height.
4. Build exit candidates whose entry height matches the middle exit height.
5. Reject candidates exceeding enemy, hazard, or complexity budgets.
6. Reject candidates that repeat a recently used chunk or exact three-chunk tuple.
7. Reject candidates without the required recovery item for the profile.
8. Run structural reachability validation.
9. Score remaining candidates and select from the top-scoring group with weighted randomness.
10. If all attempts fail after 100 tries, use the curated Beginner fallback and emit a validation warning.

### Candidate score

Start with this score, then tune weights:

```text
score =
  + 30 * entrySafetyScore
  + 20 * routeReachabilityScore
  + 15 * profileBudgetFit
  + 10 * recoveryPlacementScore
  + 10 * varietyScore
  - 20 * repeatedChunkPenalty
  - 25 * hazardEnemyOverlapPenalty
  - 30 * unsafeTransitionPenalty
```

For Tutorial and Beginner, multiply safety and recovery scores by 2 and set variety lower. For Mastery, increase variety but never remove the hard safety constraints.

## 17. Reachability validation

Use two validation layers.

### Layer A: grid and socket validation

This is fast enough to run for every candidate:

- Confirm tile array length is exactly 100 for a 10x10 chunk.
- Confirm entry/middle/exit connection heights agree.
- Convert ground tiles into walkable platform cells.
- Mark spikes and occupied enemy cells as blocked or dangerous.
- Build platform nodes from continuous walkable runs.
- Add a graph edge when a run can be reached by walking or a jump within the player’s configured horizontal and vertical limits.
- Treat a dangerous edge as valid only if a non-dangerous alternative exists in Beginner and EarlyGame profiles.
- Confirm the graph contains a path from player marker to exit marker.

### Layer B: physics smoke test

Run only for selected candidates or in editor batch validation:

- Instantiate the candidate in a temporary scene.
- Spawn a test player at the entry marker.
- Simulate with fixed input sequences for walk, jump, and attack.
- Confirm the player does not spawn inside a collider, gets trapped, or reaches the exit only by touching a hazard.
- Destroy the temporary objects after the test.

Layer B does not need to prove every possible player movement. It should prove that the designed route is possible with the intended controls.

## 18. Hazard and enemy budgets

The generator should use a budget rather than a simple difficulty filter.

Example Beginner budget:

```text
enemy points: 2
  Easy walker = 1
  Easy flyer = 2
  Medium enemy = 3
  Hard enemy = 5

hazard points: 8
  isolated spike tile = 1
  spike pair = 2
  spike run of 3+ = 4
  hazard adjacent to enemy = +3 penalty
```

Each profile sets a maximum budget. A candidate is rejected when its total exceeds the budget or when a local rule is violated. This allows a level with one difficult enemy to be equivalent in budget to a level with two easy enemies, while still preventing unfair combinations.

Apply profile scaling after selection only within safe bounds:

- Enemy speed multiplier: 0.85–1.15 in normal profiles.
- Flyer range multiplier: 0.75–1.10.
- Never increase an enemy’s speed enough to make its warning animation shorter than the player reaction target.
- Do not scale spike collision size; scale layout density and combination instead.

## 19. Player damage and recovery design

Implement the minimum viable forgiveness system first:

1. Add `damageCooldownSeconds` to the active profile.
2. After a hit, set `Player.IsImmune = true`, flash the sprite, and disable repeated damage for the cooldown.
3. Stop or reduce horizontal velocity after a hit so the player can regain control.
4. If the hit is non-lethal, keep the current life and return control after the cooldown.
5. If the hit consumes a life, respawn at the current safe checkpoint rather than restarting a random level.
6. Reset the player’s velocity, hazards, and temporary enemy state on respawn.
7. Only show Lose Menu when the last life is consumed or the player explicitly chooses to quit.

The initial balance can keep the current three-life model. The important change is that early mistakes teach the player instead of causing an immediate chain of repeated collisions.

### Checkpoint contract

A checkpoint must be:

- on solid ground;
- at least two player widths away from hazards;
- outside enemy patrol paths;
- before the next major challenge;
- visually identifiable.

If a chunk has no explicit checkpoint, use its safe entry socket. Do not respawn at an arbitrary tile marker.

## 20. Timer and warning implementation

Keep timer state in `GameSession`, but expose profile-derived values through a dedicated API:

```text
GetRoundDuration()
GetMinimumDeathResetTime()
GetWarningThresholds()
AddTime(seconds)
```

`HeadUpDisplay` should:

- display whole seconds clamped to zero;
- not start the timer until the intro/tutorial lock completes;
- display a calm state above 15 seconds;
- display an amber warning between 15 and 6 seconds;
- display a red warning below 6 seconds;
- avoid starting a screen-shake coroutine every frame;
- start one warning effect per threshold crossing.

Time pickups should be profile-controlled. Beginner levels can place one visible +5-second pickup after the first major challenge. Mastery levels can replace some pickups with optional risky routes.

## 21. Mobile and keyboard control contract

Keep one logical movement API for both control schemes:

```text
SetMovementDirection(-1, 0, +1)
ClearMovementDirection()
```

The mobile adapter may receive `PointerDown`, `PointerUp`, `PointerExit`, `PointerCancel`, focus loss, and application pause in any order. All of those paths must be idempotent.

Required tests:

- press left, release left;
- press right, release right;
- press left, drag to right, release;
- press direction, open pause, close pause;
- press direction, background the application, resume;
- hold direction while another finger presses jump or attack;
- switch scenes while a direction is held.

After every case, the horizontal player velocity must reach zero when no direction is active.

## 22. Remote Config contract

Keep existing keys for compatibility, but add bounded optional keys:

```text
GameplayDefaultProfileId
GameplayBeginnerTimerSeconds
GameplayEarlyGameTimerSeconds
GameplayHazardDensityMultiplier
GameplayMaximumEnemyCount
GameplayPostHitInvulnerabilitySeconds
GameplayTimePickupChance
GameplayAssistanceEnabled
```

Every key must have:

- a local fallback;
- a range clamp;
- a log entry in development builds;
- behavior that remains playable when fetching fails;
- no dependency on cloud availability for tutorial or first launch.

Do not use one `DifficultyLevel` integer as the long-term public contract. It can remain as a legacy override while the profile system is introduced.

## 23. Instrumentation design

Add a local development-only event recorder. It does not need to transmit data.

Each level attempt should record:

```text
runId
attemptId
profileId
completedLevels
seed
entryChunkId / middleChunkId / exitChunkId
startingTimer
enemyCount / hazardCount / heartCount
deathCause
deathPosition
remainingTimeOnDeath
completed
completionTime
```

Store only a bounded number of recent attempts in memory and write a compact JSON file only when a debug flag is enabled. This makes difficult seeds reproducible without adding release overhead.

## 24. Exact phase deliverables

### Phase 0 deliverable

- Profile classes/assets exist.
- No gameplay values change unless the debug profile is enabled.
- A generated-level log includes seed, chunk IDs, budgets, and profile.
- Editor validation reports malformed chunks.

### Phase 1 deliverable

- A new save starts in Tutorial or can explicitly skip it.
- Tutorial rooms can be completed on keyboard and mobile controls.
- Beginner generated levels have 70–90 seconds, no hard enemies, and a guaranteed recovery item.
- Two consecutive deaths do not force immediate escalation.

### Phase 2 deliverable

- Completed level count selects the documented profile table.
- Remote Config failure still produces the same local profile.
- Profile values are applied to runtime instances and reset between scene loads.

### Phase 3 deliverable

- Candidate generation is deterministic for a recorded seed.
- Invalid or unsafe candidates are rejected.
- A fallback candidate is used when the candidate pool is exhausted.
- No generated level starts with danger or ends with an unavoidable collision.

### Phase 4 deliverable

- Safe variation changes collectible/enemy sockets without breaking validation.
- Death causes are visible to the player and recorded in development telemetry.
- Timer warnings and time pickups are profile-aware.

### Phase 5 deliverable

- At least 100 deterministic generated runs have no runtime exceptions.
- At least 20 seeds per profile have been tested on PC and mobile controls.
- Completion and death targets are recorded and reviewed.
- Final tuning values are copied from the assets into this document.

## 25. Recommended implementation order within the codebase

1. Add profile data classes and local assets.
2. Add `DifficultyDirector` to `GameSession` with a fixed Beginner profile and debug logging.
3. Add generation context and deterministic seed handling to `LevelLibrary`.
4. Add chunk analysis and editor validation without changing selection behavior.
5. Add profile-based selection and the curated safe fallback.
6. Add tutorial coordinator and build-scene flow.
7. Add player damage cooldown, checkpoints, and death-cause feedback.
8. Replace timer constants with profile APIs and warning thresholds.
9. Add safe collectible/enemy socket variation.
10. Run the playtest matrix, tune one variable at a time, and update the profile table.

At the end of every step, open `Level_Generated`, run it, stop and restart it, and verify that the Console has no new project exceptions or compiler errors.

## 26. Implementation progress and resume log

Updated: 2026-11-12

### Unity 6 warning and compile cleanup pass

- Fixed the signed integer constant conversions in `GameSession.MixSeed`, which were producing the blocking `CS0266` error under Unity 6.
- Removed invalid `SerializeField` attributes from `TimeSpan` fields and replaced the deprecated `DEVELOPMENT_BUILD` conditional with a runtime `Debug.isDebugBuild` guard.
- Migrated all project runtime uses of `FindObjectOfType`/`FindObjectsOfType` to Unity 6 `FindAnyObjectByType`/parameterless `FindObjectsByType` calls.
- Updated camera lookup to use `CinemachineVirtualCameraBase`, so the code no longer depends on the deprecated Cinemachine virtual-camera type while remaining compatible with existing scene cameras.
- Removed the isolated editor-test assembly definition that could not reference the project’s predefined runtime assembly. Tests remain under `Assets/Tests/Editor` and are compiled as part of the standard Unity editor assembly.
- Updated the two legacy Newtonsoft plugin metadata files to the current `PluginImporter` serialization version, removing Unity’s import-format warning.

The earlier Unity log entries showing the old diagnostics are stale: the open editor had not completed a fresh import after these file changes. A new isolated editor compile/test pass is still required for final runtime confirmation.

### Completed in the current implementation

- The project is migrated to Unity `6000.6.9f1` and the package/runtime compile errors that blocked opening and building were repaired in earlier commits.
- The original zero-second timer failure is guarded locally. A missing or unavailable Remote Config response can no longer create a zero-duration round.
- `GameplayDifficultyProfile` and `DifficultyDirector` now provide six local progression profiles: Beginner, EarlyGame, Developing, MidGame, Advanced, and Mastery.
- `GameSession` applies profile values to round length, post-death minimum time, and the player’s forgiving jump timings. Remote Config can extend the local timer but cannot make the documented beginner timer shorter.
- Saved `TotalLevelsCompleted` is now loaded through `GameSettings.GetStoredData()` during session initialization. This avoids the Unity `Awake`/`Start` ordering bug that previously reset returning players to the Beginner profile.
- Profile and timer values are refreshed after each completed level, so a new difficulty band takes effect on the next round rather than one scene later.
- `LevelGenerator` now limits enemy count and enemy difficulty, disables flyers in early profiles, scales movement speed, and deterministically reduces spikes for early profiles.
- Player damage now has profile-controlled post-hit invulnerability. Coyote time and jump buffering are also profile-controlled.
- The timer HUD only starts a screen-shake warning when crossing a warning threshold; it no longer starts a coroutine every frame near timeout.
- Mobile movement releases now clear both the input direction and horizontal player velocity on pointer cancellation, focus loss, pause, disable, or a scene transition.
- `LevelChunkValidator` checks chunk dimensions, tile enum values, enemy bounds/types/difficulty, and finite movement parameters. `LevelLibrary` reports invalid authoring data and makes bounded attempts to select fresh candidates with safe entry/exit boundaries.
- `GameSession` now exposes `AddTime`, `GetRoundDuration`, and `GetMinimumDeathResetTime` so recovery systems do not edit timer state directly.
- Early profiles convert a deterministic subset of later coin sockets into visible cyan time pickups. Beginner and EarlyGame pickups grant five seconds; Advanced grants three seconds; Mastery has none.
- The existing HUD start overlay now teaches movement, jumping, and the goal on a new save, then keeps a shorter reminder through the EarlyGame band. The timer remains stopped until the overlay is dismissed.
- Legacy keyboard and touch polling has been migrated to Unity's Input System. The project now uses the Input System backend, and existing EventSystem instances replace their legacy Standalone Input Module at runtime so scene UI and mobile controls remain functional.
- Optional Unity AI Assistant and Sentis packages were removed from the game project because they are not used by gameplay and were introducing editor-only generator assembly failures during project compilation.
- `DeathCause` is now recorded for hazard hits, enemy hits, and timer expiry. The lose screen reuses its existing game-over label to show a short corrective hint, while keeping score and rewarded-life actions unchanged.
- Lamps now register their position as the session checkpoint, show a `Checkpoint reached` HUD notification, and respawn the player at the stored checkpoint position after a life loss. The checkpoint is cleared when the level is completed.
- Each generated level receives a stable seed derived from the saved generation seed and completed-level count. Retries reuse the same seed, while completed levels advance to a new seed. The seed is logged with the selected chunk IDs.
- `GameplayAttemptRecorder` keeps the latest 50 attempts in memory with run ID, profile, seed, chunk IDs, authored counts, timer, death cause/position, and completion time. File output is guarded behind an opt-in development flag and is disabled by default.
- After two consecutive deaths in a tutorial-enabled profile, the next retry keeps the same seed but lowers hazard density and enemy budget. Completing a level resets this retry assistance, so it teaches the current challenge without permanently flattening progression.
- A Unity Editor test assembly now covers Beginner/Mastery profile contracts and valid/invalid chunk boundary invariants. The test assembly imports and compiles with the project; the command-line runner could not emit a result file while the project was already open in the GUI editor, so those tests still need one isolated editor-run pass.
- The Build Settings now include Main Menu, Lose, Generated, Levels 1–4, Win, Title, and all four tutorial scenes. Existing scene indices are preserved, and an editor validator reports missing required scenes through `Tools/DotPlatformer/Validate Build Scenes`.
- `AnimatedSceneLoader` now validates scene indices and still loads when transition animator references are absent, which keeps a fresh checkout runnable even if optional transition wiring is incomplete.
- Startup HUD messages now use separate title/instruction/action sizes. The title remains prominent, long instructions use a readable 32pt size, and each message stays visible for a minimum duration plus extra time based on its character count before a short fade so longer instructions can be read.

### Verification already completed

- Unity batch compilation has been run with zero C# compilation-error matches.
- Repeated Play Mode sessions were run through startup, generated level loading, timer start, timeout/reload, pause/resume, and mobile-input release paths.
- No new runtime exception matches were found in the Unity log during those sessions.
- The generated level log showed the Beginner profile and the non-zero timer path on first launch.

### Current state and known limits

- The code changes above are the implemented foundation, not the full redesign. The tutorial flow is currently an in-level start overlay rather than a separate guided tutorial scene. Physics reachability simulation, authored pickup sockets, and broader PC/mobile playtest coverage are still pending; checkpoint feedback, deterministic seed/replay, local attempt telemetry, and death-cause feedback now exist in runtime form.
- Chunk validation is structural and boundary-based. It does not yet prove physics reachability across all possible player trajectories; the planned candidate simulation/playtest matrix remains necessary.
- The existing chunk data remains embedded in `LevelDesignJson.cs`. Moving it to a versioned asset is desirable, but should be done only after the validator and fallback behavior are covered by tests.
- The existing Remote Config event subscription is intentionally retained for compatibility. It should be consolidated later if duplicate persistent/scene objects are observed in a production build.

### Resume checklist

1. Run the Unity batch compile and inspect `Logs/batch-compile.log` for `error CS`, `Exception`, or `ScriptCompilation` entries. Run the EditMode test assembly once with the GUI editor closed so Unity can create `Logs/editmode-results.xml`.
2. Open `Level_Generated`, complete at least three rounds, and verify the profile log changes only at the documented completion thresholds.
3. Force an empty/invalid Remote Config response and verify that the local timer and profile still make the round playable.
4. Add a small editor/runtime test suite around `LevelChunkValidator` and the seed mixer; include malformed tile count, invalid enemy coordinates, non-finite movement values, unsafe start/end boundary cases, and identical-seed repeatability.
5. Implement the tutorial coordinator and first-run scene flow from Sections 9–11 before adding more enemy variety. The current HUD prompts are the fallback path.
6. Make checkpoints/respawn explicit and visible from Section 19, then replace coin-derived time pickups with authored pickup sockets if level data is externalized.
7. Run the Phase 3–5 playtest matrix with the logged seeds, then tune profile values and add physics reachability checks before final balance tuning.

### Commit boundary for this work

The follow-up commits now contain the saved-progression/timer synchronization fix, chunk validation/fallback foundation, early-game guidance/time recovery, actionable death feedback, checkpoint registration, deterministic level seeds, and bounded attempt recording. Earlier migration, timer, steering, and profile work is preserved in the preceding commits. Generated Unity `Library`, `Logs`, and user-local settings must remain uncommitted.

