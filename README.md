# PoseSmith

Small Unity 6 package for procedural movement and attack transitions. It blends a moving target before IK and ends the correction at or before an authored contact. No motion database or character assets required.

## Install

Use Package Manager → Install package from Git URL with
`https://github.com/TristinWen/PoseSmith.git#v0.1.0`.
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

## Check

From a Unity project connected to the Unity CLI, set $repo to this checkout in PowerShell. This exercises the source in an editor script without installing the package.

```powershell
$src = Get-Content "$repo/Runtime/Transition.cs" -Raw
$first = $src.IndexOf('public struct')
$test = Join-Path $env:TEMP ("pose-" + [guid]::NewGuid() + ".cs")
Copy-Item "$repo/Checks/Verify.cs.txt" $test
Add-Content $test $src.Substring($first, $src.LastIndexOf('}') - $first)
unity command script eval --file $test
```

Expect 45 synthetic cases across 30, 60 and 120 Hz. For character evaluation compare peak frame displacement over identical windows, contact error and visual follow-through. A lower peak alone does not establish natural motion.

## License

Original code MIT. Decay adapts the normalized quintic from [InertializationForUnity](https://github.com/portalmk2/InertializationForUnity/blob/2ee028f663bda3384e00362d62dc70a94425a2ce/InertiaAlgorithm.cs) by portalmk2, with bounded velocity and a zero initial acceleration branch. Retain THIRD-PARTY-LICENSE.txt (BSD-3-Clause) in redistributions.
