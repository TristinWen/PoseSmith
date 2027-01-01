# PoseSmith

[Development tasks and acceptance criteria](ROADMAP.md)

Small Unity 6 package for procedural movement and attack transitions. It blends a moving target before IK and ends the correction at or before an authored contact. No motion database or character assets required.

## Install

Use Package Manager → Install package from Git URL with
`https://github.com/TristinWen/PoseSmith.git#v0.2.0`.
Reference the PoseSmith assembly from your assembly definition.

## Drive one wrist

Keep a separate value per target per actor. Use character-local coordinates and seconds throughout. At the state change call Begin once with the last two displayed poses and the first incoming target. Use the actual sample interval and incoming linear velocity. If interrupted, restart from the displayed poses. Sample the live destination every frame, including at time zero.

```csharp
using UnityEngine;
using PoseSmith;

public sealed class WristDriver
{
    Transition blend;

    public void Enter(Pose prior, Pose shown, Pose target, Vector3 velocity,
                      float dt, float untilHit)
    {
        blend.Begin(prior, shown, target, velocity, dt, Transition.RunToStrike, untilHit);
    }

    public Pose BeforeIK(Pose target, float elapsed) => blend.Sample(target, elapsed);
}
```

Try RunToIdle (160 ms), RunToStrike (150 ms) or StrikeToStrike (90 ms). Pass positive infinity for no deadline. Shorten windows for rapid inputs. Reset to default on teleports. Keep planted feet, root motion, input and hit logic outside the filter. Rotation uses shortest-path residual decay without angular velocity tracking. Position clamps incompatible velocities per axis to prevent residual overshoot. This is a transition primitive, not a gait generator.

## Contact targeting

Give StrikeIntent three times in seconds, a wrist-local tip offset, and a target in the same space as the sampled wrist and shoulder. Pass the unmodified contact pose at every sample. Evaluate the exact contact separately between frames. A false result requests replanning. This upper reach bound cannot guarantee joint feasibility after IK. Measure the solved tip again.

## Check

From a Unity project connected to the Unity CLI, set $repo to this checkout in PowerShell. This exercises the source in an editor script without installing the package.

```powershell
$files=Get-ChildItem "$repo/Runtime/*.cs"
$test=Join-Path $env:TEMP ("pose-"+[guid]::NewGuid()+".cs")
Copy-Item "$repo/Checks/Verify.cs.txt" $test
foreach($f in $files){$s=Get-Content $f -Raw;Add-Content $test $s.Substring($s.IndexOf('{')+1,$s.LastIndexOf('}')-$s.IndexOf('{')-1)}
unity command script eval --file $test
```

Expect 45 synthetic cases across 30, 60 and 120 Hz. For character evaluation compare peak frame displacement over identical windows, contact error and visual follow-through. A lower peak alone does not establish natural motion.

## License

Original code MIT. Decay adapts the normalized quintic from [InertializationForUnity](https://github.com/portalmk2/InertializationForUnity/blob/2ee028f663bda3384e00362d62dc70a94425a2ce/InertiaAlgorithm.cs) by portalmk2, with bounded velocity and a zero initial acceleration branch. Retain THIRD-PARTY-LICENSE.txt (BSD-3-Clause) in redistributions.

## Audit after IK

For each foot call MotionAudit.Frame at strictly increasing times with world wrist and support point positions. Mark support only during a stationary plant. Call Contact once per actual strike with measured tip, target and actual and planned seconds. Passes requires sustained support and the specified positive contact count. Tolerances use metres and seconds. Compare peak wrist speed separately. A pass says nothing about penetration or visual quality.

## Optional AssetContinuum review

Set PYTHONPATH to Adapters and the [AssetContinuum](https://github.com/TristinOrg/AssetContinuum) tools directory (formerly SceneReplay). Run python -B -m unittest discover -s Checks.
Call reviews.compare(before, after) on two unwrapped AssetContinuum character responses containing motionCheck reviews. Use the same actor, camera and lighting. The helper pairs PNG bytes by clip and seconds and reports SHA-256 differences. It cannot verify scene identity, infer quality from hashes, run an animator or approve an edit. Keep all responses local.

## Fixed-tick replay

With Adapters on PYTHONPATH, call sequence.compare(sequence.read(a), sequence.read(b), fps)
on two open headerless CSV streams. Use edited=True only for intentional pose changes.
Rows contain zero-based tick, elapsed gameplay seconds, phase index (see sequence.PHASES),
footstep (True/False), stationary support bits (1 first foot, 2 second), then world XYZ
triples in metres for root, pelvis, wrist and both soles. Append any fixed-width numeric
channels. The result contains footstep ticks and half-open support intervals. Capture
every simulation tick from zero, including pauses only when simulation time advances.
Check the expected duration and required events separately for each scenario.
Checks/test_sequence.py provides an analytic point rig for testing the recorder contract.

## Planned turns

Before planting, call Stance.TryPlant with a preferred ground point, predicted
entry and exit hip projections, and a conservative horizontal reach in metres.
Use the tightest reach over the support interval. A false result requires a step
or a new trajectory. Cache a successful anchor until lift-off. Only straight
projected travel is covered. Check intermediate poses for curved turns.

Keep one PelvisHeight per actor. Before IK, sample the desired height with the
minimum reachable height ceiling from both legs, simulation dt and a smoothing
time in seconds (try 0.055). Reset to default on teleports. Recompute hip sockets
and solve the legs against unchanged foot targets. The ceiling takes precedence
over smoothing. Measure final sole points independently of target positions.

Call sequence.metrics(rows, fps, start, stop) on a full take to locate peak
values and ticks in a half-open time window. Velocity uses backward differences,
pelvis acceleration uses centered differences, and wrist speed subtracts root
translation only. A missing foot metric means no sustained support was measured
in the window. Compare equal windows, including the approach to contact.

SwingArc.Offset adds lateral clearance and lift to a swing ankle before IK.
Normalize phase over the intended pass, supply the outward model-space vector
and dimensions in metres. Leave the support leg unchanged. Verify reach and
mesh clearance separately. The envelope has zero velocity and acceleration at
both ends.

## Blade contact

Call previous.Sweep(next, combinedRadius, out fraction) on BladeFrame values
containing world grip, tip and moving sphere center. Interpolate the observation
time from the two simulation times only on SweepResult.Hit. This is a sampled
overlap witness, not exact first contact. Miss rules out overlap for linear
endpoint travel. Uncertain requires finer sampling and must not award damage.
The query uses up to 64 subintervals. Subdivide curved paths at the source.

At the scheduled contact, call BladeFrame.TryAim with a rotation limit in degrees.
On success, pre-multiply wrist orientation by the returned world rotation, easing
from identity to full correction at contact and back during follow-through.
The grip stays fixed. A false result requests replanning. Recheck joint limits
and swept contact after solving the arm.

## Grounded strikes

Call StrikeDrive.Sample with normalized gameplay phase, normalized contact,
two displayed starting ankle positions, two reachable ground stance targets
(all world metres) and lead lift in metres. Snapshot the endpoints at entry.
The lead moves first, followed by the rear foot. Hold phase during hit stop.
Power supplies a model-space shift, pelvic and torso rotations and a
caller-specified wrist yaw for +X forward rigs. Add the shift and pre-multiply
rotations before IK. Solve both legs, then solve the arms against live grip
targets. Re-check reach and preserve displayed offsets when chaining.
The caller owns placement, recovery steps, collision and the simulation clock.

## Pursuit and blade ribbons

Choose Pursuit.Lead from displayed ankle positions and facing. At attack entry
use Pursuit.Plan for a bounded horizontal prediction in world metres, seconds
and m/s. Snapshot the resulting stance targets until release. Check leg reach
and handle reversals separately. After final IK use Pursuit.SyncTrail on the
newest ribbon sample with the exact simulation timestamp. Provide the actual
tip and grip and a width fraction in [0,1]. Rebuild the ribbon before rendering.

## Combo and recovery

Pursuit.Carry accepts the incoming pose now and at entry, the last displayed
pose and outgoing minus incoming velocity in one local space. Cap the window
at time to contact. The limit in metres bounds velocity times window before
Hermite weighting. Rotation uses shortest-path residual decay. For retraction,
Pursuit.Recover passes from ready through a low pose at halfway to live rest.
Drive it from the weapon clock and cancel on an interrupt. Sample the ribbon
after these corrections.

## Running and pursuit checks

Pass consecutive (pelvis height, left clearance, right clearance) triples in
metres and a fixed sample frequency to sequence.stride_peaks. It returns
(value, zero-based tick) for peak absolute vertical acceleration and the
largest simultaneous gap above ground. Use signed sole distances for actual
contact. Ankle heights minus a rest offset give a proxy only. Compare the
same time interval, speed and rate, with at least three samples.

## Editor and offline workflow

- Use Preview.Weight("balance") in a presentation channel. In the Unity
  Editor use Preview.Apply with the current revision and a dictionary of
  normalized weights. Preview.Reset restores authored values. Preview.Search
  evaluates fresh takes with one unlocked weight. Return null for rejected
  takes. Leave apply false until the result has been reviewed.
- For rigid shoes call Footprint.Measure on the combined active mesh bounds
  in ankle space. Use Setback along the local uphill direction before
  computing clearance. Use PlaneLift on a planar surface or Rise for regular
  stairs. The host supplies geometry, contact state and the final leg solve.
- LoadChain takes absolute phase, lag and load offset in radians. Use
  LoadChain.Pulse for layers with different onsets and one contact phase.
- Call audit.inspect_take(frames, limits, repeat) for consecutive dictionaries
  with tick starting at zero. Provide a nonnegative error for every limit
  except repeat, which measures Euclidean distance between pose arrays.
  Omit repeat from limits and arguments when no second take is available.
- Run trusted Unity editor scenarios with
  `python -B Adapters/scenarios.py path/to/suite.json [case ...]`.
  Keep suite.json at the host root. Each entry maps a case name to a script
  and expected success text, e.g. `{"run":{"script":"Tests/run.cs","expect":"PASS"}}`.
  A script executes inside the editor with project access. It must bound
  loops, clean up and emit the marker only after checking its assertions.

### Local comparison player

Add AssetContinuum/tools to PYTHONPATH. Run
`python -B Adapters/workbench.py before.json after.json review.html`.
Supply two motionCheck SDK responses for the same camera, speed, actor,
lighting and revision, using one clip identifier per view. The player
requires identical clip/time keys, embeds paired PNGs and omits tickets.
Open the HTML locally, select a clip, scrub or play at 1×, ½× or ¼×.
Flag frame adds a temporary jump link until reload. Keep the HTML private.
No frames are uploaded and no project assets are changed.

## Motion tools PS16–27

Runtime types are independent. Balance estimates support from caller weights. MotionIntent
pins contact time. CreatureGait schedules limb phases. ClearanceArc checks a sampled
swing against lift limits. SharedContact checks paired reach. WeaponLoad expects
grip-relative vectors in metres. MotionStyle samples a local additive shoulder layer.
Use MotionBudget.Due only for optional presentation, with elapsed milliseconds from
the host. Keep simulation and contact solving on every tick.

Adapters/visual.py screens paired GIFs for review. For a local editor session run
`python Adapters/agent.py suite.json weights.json` with a trusted scenario manifest
and a catalog shaped like `{"entries":[{"key":"swing","value":1}]}`.
Send one JSON object per line, for example

```json
{"method":"motion.describe"}
{"method":"motion.patch","version":0,"values":{"swing":0.6}}
{"method":"motion.rollback","version":1}
{"method":"motion.preview","case":"walk"}
```

Use motion.protect with a list of keys and motion.accept to update the session
baseline. These operations require the current version. They never write assets
or automatically bind values to preview scripts. motion.audit takes frames and
limits. motion.compare takes before and after responses and requires the review SDK.
Run one worker per project. A manifest case needs script and expect. Mark isolated
true only for scripts reviewed to leave open scenes untouched. A CLI timeout
may leave Unity working. Check the editor before starting another worker.

## Arm review on master (PS28–PS35)

Use the master revision for ArmMotion. The v0.2.0 tag predates it. Supply measured segment lengths in metres. Use one shared coordinate frame with +X forward, +Y up and side ±Z. Start each frame from a fresh pose.

1. Compute PelvicFollow and Counter from the current support and chest rotations. ShoulderSwing constrains rear reach relative to the chest. No extra scapula bone is created.
2. Call Solve with an authored wrist and an elbow pole. On false, the returned chain may be clamped or unchanged. Reject it if contact is mandatory. Preserve a seated hand by rotating the elbow around the shoulder-to-grip axis.
3. Inspect is for a free guard. Pass capsules for the trunk and exposed edge, excluding the grip. Repair searches five pole/target offsets and restores the input if none passes. Check continuity separately at transitions.
4. In an isolated editor preview, set up a camera with a render target. Call Review once for each frozen sample and read the target in the callback. Keep projection and time identical in comparisons. Reject blocked views and inspect normal and slow playback. This does not classify visual quality.

Run the arm checks from an editor-connected project with the repository path in $repo.

```powershell
$src=Get-Content "$repo/Runtime/ArmMotion.cs" -Raw
$test=Join-Path $env:TEMP ("arms-"+[guid]::NewGuid()+".cs")
try {
    Copy-Item "$repo/Checks/ArmMotion.cs.txt" $test
    Add-Content $test 'return "Arm checks passed" + string.Empty;'
    Add-Content $test $src.Substring($src.IndexOf('{')+1,$src.LastIndexOf('}')-$src.IndexOf('{')-1)
    unity command script eval --file $test
} finally { Remove-Item -LiteralPath $test }
```

## Plan and review a strike (PS36–45, master)

Keep the hit time and guard immutable. Use metres, seconds and actor axes X forward, Y up.
Choose a signed Cut direction, then use Wind to propose a reachable wrist relative to the shoulder.
Drive returns base, torso and hand phases. Evaluate existing curves at those times, or sample Sweep between load and release.
For each candidate from Choose, simulate on a fresh actor. Reject unreachable grips, anatomy faults, collisions, support loss and inadequate recovery time with a negative score.
Use BrakeTime with WeaponLoad.Sample for a torque budget. Score survivors against the approved clip. Keep the original if none pass.

Run Audit on each uniformly sampled attack at 30, 60 and 120 Hz. Supply the real contact index, a per-frame constraint callback and blade tips relative to the actor. Separate hit stops from travel. Review renders four angles per sample with a dedicated camera. The caller owns the scene, focus, action list and acceptance decision.

On Windows run `./Checks/strike.ps1 -EditorData '<Unity installation>/Editor/Data'` with Unity 6.7. This tests the math and capture order without opening a scene.
