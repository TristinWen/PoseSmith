# PoseSmith development plan

One shared scenario drives the work. Run, brake, draw, cut, reverse, sheathe and return to running. Record baseline and candidate in the same scene at 30, 60 and 120 Hz. Keep the public package independent of the optional AssetContinuum SDK. Use original synthetic fixtures in Git. Keep private rigs, game scripts, clips, previews, reports and tickets outside this repository.

## Delivered foundations

- Transition blends wrist targets before IK. It cannot correct gait by itself.
- StrikeIntent schedules a bounded tip offset. Three heights on one private rig passed at the exact sampled contact with a virtual tip. This did not exercise moving collisions. Read shoulder pivots from rig bindings. Transform ancestry gave invalid reach on a flat rig.
- MotionAudit records final foot drift, wrist speed, strike distance and timing. Supply actual contact events, never assign the scheduled timestamp as the observation.
- Optional Python comparison pairs AssetContinuum motion reviews. Hash differences flag review work. They do not grade animation.

## Next independent tasks

### PS01 | Reproducible full sequence
Replay all seven phases twice at each rate. Record event order, support intervals and the original gameplay clock. Fail missing phases and report the earliest diverging sample. Keep a standalone public synthetic rig.

### PS02 | Braking and planted turns
Test both feet at three speeds and a reversal. Measure ground-relative drift during stance, root velocity and pelvis acceleration. Target no more than 1 cm stance drift on level ground. Preserve input and footstep times.

### PS03 | Strike contact and reach
Use a swept blade segment against moving targets at three heights and distances. Compare real collision events with the schedule. Target 1 cm and one simulation tick. Replan a legal step or reject impossible reach. Cover cuts and reversals.

### PS04 | Follow-through and interrupts
Carry shoulder, pelvis and wrist motion across cancels. Test an early dodge, interrupted draw and return to run. Compare angular velocity jumps and peak acceleration to baseline. Reject extra hits or input delay.

### PS05 | Cross-rig constraints
Repeat on short, tall and heeled rigs with explicit joint bindings. Detect elbow flips, excess extension and weapon penetration. Distinguish intentional contact. Preserve facial animation and independent outfit state.

### PS06 | AssetContinuum visual acceptance
Use its existing character motionCheck and review extraction for compatible clips. Supply a separate runtime capture for procedural IK. Match view, lighting, actor revision and sample times. Reject stale pairs and inspect the worst frames alongside quantitative results.

### PS07 | Agent edits and rollback
Expose a bounded intent patch with units and locked channels. Preview changes, reject stale revisions and restore both recipe and pose after a failed check. Verify unrelated actors and authored timing are unchanged after reload.

## Completion

Each task needs a failing example, a targeted test, a documented limit and a scoped Conventional Commit. Run the full sequence in isolation before enabling a runtime change. Publish only generic code, synthetic tests and anonymized measurements.

### PS01 replay evidence

The offline comparator caught a skipped cut at tick 90 (30 Hz), changed events,
truncation and a changed pose. An isolated Unity preview replayed a five-second
seven-phase scenario twice for each combination of 30/60/120 Hz, three approach
speeds and both turn directions. All 18 pairs matched exactly. The trace includes
the pivot support window and actual gait events. At 60 Hz and 3.5 m/s one reversal
showed 205 m/s² peak pelvis acceleration and a wrist jump at the second cut.
This uses a scripted clock, real rig and path samples with a virtual blade.
Draw and return are weighted reaches. Full gameplay, all stance intervals and
weapon attachment remain open. Next measure the pivot and smooth the handoff.

### PS02 first pivot experiment

At 5.3 m/s the original pivot anchor fell outside leg reach as braking continued.
In the PS01 matrix, planning before contact with 0.42 m horizontal reach reduced
maximum ankle-underfoot drift at 30/60/120 Hz from 0/123/205 mm to below 1 mm
on both sides during normalized pivot [0.25, 0.58]. This point excludes toe yaw.
A 55 ms visual height filter with leg reach limits reduced one direction's
3.5 m/s peak pelvis acceleration over 0.9–1.8 s from 79/205/393 to 41/46/48 m/s².
Root motion and recorded step ticks were preserved. At 5.3 m/s and 60 Hz the
peak worsened from 129.99 to 130.44. Slow-motion frames show close boot passes.
Do not enable by default. Check swing clearance, toe rotation, resume impacts
and curved paths next. No new dependencies or game assets.

### PS01 handoff and measurement follow-up

The first direct-cut baseline overstated the benefit. Repeated the 18 pairs
with an approximation of the existing 77 ms handoff. Applying Transition to
the wrist and torso for 100 ms and easing the other wrist for 120 ms reduced
peak root-relative wrist speed in the first 100 ms at 30/60/120 Hz from
2.29/2.54/2.57 to 2.28/2.39/2.47 m/s. Over 160 ms peaks were identical.
A 140 ms trial overlapped acceleration and raised the 30 Hz peak.
Samples from 2.9 to 3.3 s matched the reference, including the approach to
the second contact. No collision or input latency claim. The optional offline
metrics helper reports peak ticks for visual review. Next run actual combat
inputs and capture both blade endpoints independently of scheduled hits.

### PS02 swing pass revision

Review showed an extended arm spread, near crossing and a neutral reset before
draw. Added a swing-only arc. The private adapter also blends toward a bent-arm
guard and carries knee flexion into preparation. In 18 paired takes, minimum
3D distance between sole markers during 1.15–1.5 s increased from 110 to 216 mm
with the 125 mm outward, 40 mm upward arc. Peak hand separation in the turn
fell from 1.075 to 0.711 m. Root and step ticks matched. These marker distances
do not certify boot clearance. Still need the actual input-driven controller.

### PS03 first interval check

Corrected a segment projection sign after the middle-blade crossing test failed.
54 moving sphere cases cover both directions, three heights, three ranges and
three rates. Replayed unretargeted virtual blade traces against 105 mm spheres
at heights 1/1.2/1.4 m and ranges 0.7/1/1.3 m, moving laterally at 0.35 m/s.
Only 4 of 18 strike-target combinations overlapped at each rate. Classifications
agreed and witness times differed by under 2 ms. This exposes poor aim, especially
on the reverse cut. No engine damage events observed. Next bound contact aiming
and reject unreachable targets without altering the hit schedule.

### PS03 bounded contact orientation

On the same recorded traces, interpolating the virtual blade at scheduled
contact and easing a rotation over 190 ms on either side with a 35 degree cap
gave 8/18 overlaps at all three rates. The remaining ten plans were rejected
by length or angle. This offline experiment rotates the blade only. Some first
overlaps precede the schedule by about 16 ms, exceeding one 120 Hz tick.
Next solve the wrist with arm limits, check timing and plan a step for misses.

### PS03 grounded strikes and gameplay events

Added a two-step drive with separate loading, pelvic rotation, torso and
wrist channels. Six rate/contact tests cover support order and peak alignment.
An isolated editor adapter drove the actual combat simulation, actor, weapon
mesh and enemy. The first input sequence selected a different combo. Waiting
for expiry enabled draw, horizontal cut and reverse. The paired continuous
takes delay enemy retaliation via a local recovery setting. Separate draw
and two-cut tests used the original recovery. All used training mode.

At 30/60/120 Hz the paired takes preserved root, damage and hit serial timing.
Observed game clock minus scheduled time was +1.86/+2.20/+4.31 ms in attack
order. Game damage uses range and phase. A separate line from the guard to
the current mesh tip intersected torso or thigh triangles on 6/9 baseline
damage frames and 9/9 revised frames. The reversal previously passed early.
The isolated longer-range opener also missed until forward reach and pitch
were adjusted. Independent original-recovery checks then passed 9/9.
At 60 Hz frames with both ankles over 20 mm above reference fell from 15 to
zero. Peak wrist speed rose from 15.17 to 15.40 m/s. The initial combo reset
caused a pelvis spike at 120 Hz, fixed by carrying the previous offset.
These are sampled intersections, not continuous volume or sole tests.
The adapter runs after presentation, so trails may lag corrected wrists.
Next integrate before effects and check moving targets, recovery and spacing.

### PS03 moving pursuit

A third-phase enemy crossed the arena and approached during windup. The prior
fixed lead could move the trailing ankle through the leading ankle. Selecting
the forward foot and bounding predicted travel cut peak ankle speeds from
11.69/5.05 to 7.63/2.52 m/s in the 0.86–1.16 s window at 60 Hz. Replacing
the current ribbon sample after wrist correction reduced peak sampled endpoint
error from 134 mm to below 1 mm. Old trail history stays in world space.
The private preview rebuilds strike effects after pose correction. Move the
hook before effects for production. The endpoint test excludes ribbon history,
partial formation and particle motion.

### PS04 chase, chain and retraction

Paired five-second previews used the real stage, battle lens, impact timing,
unmodified enemy recovery and third-phase AI. A scripted starting phase and
inputs exercised chase, two cuts, enemy rush, dodge and liquid blade return.
At 30/60/120 Hz each pair matched simulation clocks, positions, damage events
and enemy states. Both observed damage events followed schedule by 2.20 and
4.31 ms respectively. A guard-to-tip segment crossed torso triangles on all
six revised event frames. Damage is still decided by gameplay range and phase.

At 60 Hz in 1.22–1.31 simulation seconds, wrist peak acceleration dropped
410 to 259 m/s² with local carry and an adapter-specific intermediate target.
Tip peak speed rose 12.61 to 13.87 m/s. During return (2.76–3.29 s) wrist
peak speed fell 10.64 to 2.08 m/s. These differences use frame intervals
and world positions. Both 300-frame takes were inspected via frame sheets.
This is an editor replay, not a player build. Remaining work includes
independent pursuit directions, contact during interruption, correcting
retraction particles before emission and reducing the tip speed regression.

### PS04 runtime integration

Integrated the two MIT runtime modules into the private game's active combat
path. The hero adapter runs before weapon and ribbon generation, with a
same-clock hit-stop correction and a reversible in-game toggle. A fresh editor
stage replay compared the game paths directly, without post-processing poses.
Across 30/60/120 Hz the simulation traces matched. The stock blade segment
crossed the sampled enemy surface on 3/6 damage frames and the revised segment
on 6/6. Peak current trail endpoint error was below 1 mm after correcting the
held hit frame. These checks cover one scripted pursuit and the private rig.
The comparison uses screenshots only. Old review images and traces are removed
when refreshed. Next verify more entry distances and interruption cases.

### PS02 staircase regression in the private host

An inclined root path with a level gait let the shoe cross risers. Separate
return flights, stationary support targets and toe/heel clearance corrected
the sampled case. Both directions at 30, 60 and 120 Hz showed no measured
tread penetration for one rig (222 low vertices per shoe, foot-bone transform).
This route-specific host fix is not generic terrain support. Next check
other footwear and measure support drift through turns.

### PS02 | Running load and reach

A straight 3.5 m/s replay showed the knee extending before contact and a
second upward pelvis impulse. Advancing the visual pelvis and changing the
phase and amplitude of compression reduced peak vertical acceleration over
one steady second from 44.4/108.6/255.2 to 9.8/10.3/10.4 m/s^2 at 30/60/120 Hz.
The host uses its existing two-bone solver. Four matched views cover one
second at normal and one-third speed. Toe/heel reference drift was below
1 mm in sampled straight support windows. Turning, stops, sustained sprint,
different shoes and input transitions require separate checks.

### PS02 | Heavy pursuit check

A second host rig raised both feet while also lifting the body at full
stride. Over 0.10–0.55 s at 60 Hz the range of torso height fell from
268 to 69 mm and the maximum simultaneous ankle gap above the rest
reference fell from 155 to 20 mm. The host reduced lift, delayed the free
arm swing and biased compression toward loading. Three-second paired
runs at 30/60/120 Hz matched actor positions, clock, hit counters and
windup. This checks pursuit only. Inspect ground-relative foot travel,
attack transitions and heavy recovery next. No host assets are included.

### PS08 | Unified motion limits

Use audit.inspect_take on consecutive frames with named nonnegative errors
in consistent units. It reports the first breach and peak for each limit,
including repeat drift. Missing channels and invalid values reject a take.
The host must supply geometry and reference poses. No image scoring.

Synthetic regression covers missing samples and a changed grip and pose.

### PS09 | Editor preview

Read Preview.Weight(key) from the existing animation path. In the Editor
apply [0,1] weights with Preview.Apply(Preview.Revision, patch). Stale and
invalid patches are rejected before mutation. Reset discards all overrides.
Entering play clears overrides. Players return the authored weight.
Unity verification covers reset, invalid patches and stale revisions.
The host exposes running balance and pursuit weight. No recipe writes.

### PS10 | Unity scenario runner

Run python -B Adapters/scenarios.py path/to/suite.json [names...].
The project-root JSON maps names to {"script":"Tests/run.cs","expect":"PASS"}.
Only run trusted local scripts. The host supplies input and fixed clocks.
Verified movement, turns, stairs, pursuit, combo and dodge scenarios across
five scripts. UTF-8 decoding fixed a Windows error masking CLI failures.
No player build or simulated OS input.

### PS11 | Footprint clearance

Footprint.Extent projects heel, tip and half width onto a local axis.
PlaneLift measures the signed vertical ankle correction for an upward
plane. Rise anticipates the next riser within a bounded margin. Tested
a synthetic slope, backward heel projection and step sweeps at three
rates. Host queries and support selection stay outside the solver.
Rectangular bounds can overestimate clearance on pointed shoes.

### PS12 | Phase-driven load chain

LoadChain supplies compression, pelvis, ribs and hand waves with adjustable
lag in radians. Pulse accepts staggered onset and release times around a
shared authored hit. Unity checks reverse sampling, phase order and contact
at three rates. The host maps leg and claw phases to its existing chase.
No physics impulses or automatic attack rewriting.

### PS13 | Footwear retargeting

Measure active shoe bounds in ankle space after an outfit swap. Setback
preserves the uphill edge for longer shoes before solving the legs.
On one private staircase 17 rig/outfit combinations at 60 Hz went from
up to 187.3 mm sampled vertical tread overlap to none measured. Six
combinations also passed at 30 and 120 Hz. Rigid vertex samples exclude
skirts, rails and continuous intersections. Contact area and arbitrary
terrain remain open. Keep the host two-link solver and expression layer.

### PS14 | Bounded search

Preview.Search runs the current weight and up to 64 candidates against
fresh host state. Return a finite lower-is-better score or null to reject.
Nested edits are locked. Search restores weights on failure or by default.
Only apply=true commits the winner to the session. In a five-value private
run test the existing full weight won with 10.4 versus 255.2 m/s^2 at zero.
This optimizes a single scalar, not visual quality or external assets.

### PS15 | Offline review workbench

The optional SDK adapter pairs motionCheck PNGs by clip and timestamp.
The local HTML supports synchronized scrubbing, speed selection and
temporary flags. Tested 55 paired host frames through the SDK response
format and checked playback, next frame and flag navigation in Edge.
Nine Python tests and six private editor scenarios passed. Reports retain
images locally. No persistent approval, live AssetContinuum connection,
scene writes or automatic visual grading. New work should validate more
terrain and movement transitions, then add camera identity checks.

### PS16 | Dynamic balance probe
Accumulate weighted joint positions with Balance.Add, project Capture using
horizontal velocity and height, then check Outside against a support capsule.
A private five-second combat replay measured 0.752/0.791/0.822 m peak excess
at 30/60/120 Hz. These are estimated masses and ankle references including
flight. No automatic fall classification or force simulation.

### PS17 | End-effector intent
MotionIntent.Sample generates anticipation, contact, overshoot and recovery
from seconds and local offsets. Cubic paths share velocity at impact.
Replayed two real blade contacts at three rates with the observed tips
as target constraints. This tests timing and interpolation, not independent
target acquisition, reach or a full-body controller.

### PS18 | Visual review selection
With optional Pillow installed run python -B Adapters/visual.py paired.gif.
Reports absolute change, motion and excess motion versus the original with
inclusive frame windows. Five real paired takes flagged a stop in frames
30–34 of the creature walk. A visual check showed a fast upright recovery.
The score measures pixel change, not naturalness or broken contacts. Use
fixed framing and inspect flagged windows before accepting edits.

### PS19 | Creature support
Lift uses per-limb phase offsets, stance fractions and swing heights.
Release holds residual load through a stop and respects zero dt. Synthetic
four-limb test maintains two contacts. Private biped test reduced peak
lateral body speed during a stop from 2.58 to 0.72 m/s at 60 Hz. Paired
replays at three rates preserved game state. No automatic skeleton inference.

### PS20 | Sampled environment clearance
Observe the uncorrected sole height and local obstacle envelope at each
phase. TryOffset rejects blocked endpoints and excessive lift. A private
stair query rejected linear ascent under a 25 cm budget. Earlier vertical
rise needed 5.4/6.0/6.0 cm additional clearance. This is path planning
against sampled heights, not navigation or continuous collision detection.

### PS21 | Shared contact
Tested two measured arm spans at three rates. At 60 Hz 148 samples admitted a common point and 152 rejected it. Reach spheres only, no collision or paired IK guarantee.

### PS22 | Weapon load
Moving grip replay with assumed 1.5 kg, 40% balance and 200 ms stop yielded 25.13/29.50/36.60 m/s peaks. Sampling sensitivity remains open. Rod estimate only, no axial roll or gameplay changes.

### PS23 | Style
Previewed a shoulder layer on a walking rig at three rates. Rotation stayed within 0.8–4 degrees and was restored before baseline checks. Visual selection pending.

### PS24 | Channel revisions
Exercised a four-channel local catalog, protected one channel and rolled a preview back from 0.8 to 1.0. Acceptance advances only the session baseline.

### PS25 | Editor worker
One process serves requests sequentially. Dirty scene rejected a normal case and allowed an explicitly isolated controller test. Timeout stops the worker, not Unity. No coordination across separate workers.

### PS26 | Agent session
Discovered seven scenarios and four channels, patched and rolled back in memory, ran a controller scenario in Unity. Editor scenarios use their own configuration. Rig introspection and applying staged values to a host need host bindings.

### PS27 | Presentation cadence
Measured five seconds per rate in an editor host. Distant optional slots 38/75/150 vs 150/300/600 simulation ticks, two contacts each. Editor stage means 1.422/1.245/0.865 ms including reflection, not shipping frame times. Allocation counter failed calibration. Cadence shadow test only. Next measure allocations via profiler and investigate tip peaks before enabling LOD.

### PS28 | derive joint reach from segment lengths
Unity synthetic two-link reach and invalid-length checks passed. Flexion bounds are per rig. Axial motion needs separate validation.

### PS29 | guide elbows relative to the chest and shoulder
Unity checked rotated rear reach and mirrored bend guidance. Uses the existing shoulder socket, without translating bones.

### PS30 | blend forward poses with bounded two link targets
Unity checked FK endpoint recovery and rejection of overreach with a bounded fallback. Pole chooses the bend plane.

### PS31 | carry a counterbalancing arm through the planted turn
Unity checked hip participation and counterarm length. Host supplies the support phase, foot contacts and force timing.

### PS32 | check forearm clearance against body and weapon capsules
Unity verified crossing capsules and point clearance. Contact regions must be excluded by the caller. Discrete samples cannot rule out tunnelling.

### PS33 | flag rear reach and wrong way elbow bends per sample
Unity distinguished mirrored forward and rear wrists with identical lengths. Behind is a free guard policy, intentionally not used on a weapon wind-up.

### PS34 | stage arm repairs and restore rejected poses
Unity verified a reachable correction and exact rollback when all candidates collide. Repair operates on one sample and callers own continuity.

### PS35 | capture four matched views of a frozen sample
Unity checked four optical axes. Review renders front, side, rear and oblique views with camera restoration. A human must still judge motion and occlusion.

### PS36 | validate sword arm reach and wrist alignment
Check calibrated palm, elbow pole, flex and segment lengths. Axial roll needs a separate orientation check. Verified by the cumulative StrikePlan check against Unity 6.7 math on Mono.

### PS37 | classify the cutting direction through impact
Compare blade displacement around contact with a signed template. Use actor space without root translation. Verified by the cumulative StrikePlan check against Unity 6.7 math on Mono.

### PS38 | plan a reachable backswing from the intended cut
Solve a shoulder-relative rear target. Preserve the input on overreach. Check body clearance separately. Verified by the cumulative StrikePlan check against Unity 6.7 math on Mono.

### PS39 | stagger leg torso and hand drive without shifting contact
Three time channels advance the base and torso before the hand. The host supplies the original curves. Verified by the cumulative StrikePlan check against Unity 6.7 math on Mono.

### PS40 | bound weapon braking and check both grips
Estimate minimum braking time for constant torque about the grip. This does not simulate wrist roll. Verified by the cumulative StrikePlan check against Unity 6.7 math on Mono.

### PS41 | predict support loss and sliding during a planted strike
Use the capture point and planted anchors on level ground. Exclude flight, sliding and deliberate steps. Verified by the cumulative StrikePlan check against Unity 6.7 math on Mono.

### PS42 | smooth the blade path through a locked contact
Use shared contact velocity with explicit rest on a reversal. Recheck the swept edge after substitution. Verified by the cumulative StrikePlan check against Unity 6.7 math on Mono.

### PS43 | rank alternate loads without mutating approved keys
Search nine signed offsets in author space. Host vetoes collisions and timing failures. The solver never writes assets. Verified by the cumulative StrikePlan check against Unity 6.7 math on Mono.

### PS44 | review synchronized continuous samples from four angles
Check sample and view order. The host owns scene reset and render target. Camera rendering needs Unity and visual inspection. Verified by the cumulative StrikePlan check against Unity 6.7 math on Mono.

### PS45 | audit full strike sequences and report failing frames
Run each declared cut at 30/60/120 Hz. Feed per-frame rig and collision results via valid. Review flags manually for hit stop. Coverage depends on the host catalogue. Verified by the cumulative StrikePlan check against Unity 6.7 math on Mono.

### PS45 | integration evidence
A Unity host verified one opening cut at 30, 60 and 120 Hz against actual blade contact and trail samples. Entry blending erased the load at 30 Hz. An earlier blend exposed a trail gap. The adjusted load clears before impact. Skip repeated simulation clocks and compare unit tangents across a shortened hit-stop interval. Four views were captured over 36 samples. Wider body regression does not certify all grips or cut directions. Next, calibrate palm axes and define signed intents per weapon before extending automatic acceptance.
