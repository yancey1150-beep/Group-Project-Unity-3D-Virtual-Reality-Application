UNITY C# SCRIPTS USAGE GUIDE - 3D BALL BATTLE

IMPORTANT FILE RULE
Every C# script that inherits from MonoBehaviour or BallController must be saved in its own .cs file with a filename that matches the class name exactly (case-sensitive). Never attach both BallController.cs and a ball subclass script to the same ball prefab.

==================================================

1. CORE DATA AND BASE COMBAT SCRIPTS
   ==================================================

1.1 BallData.cs
Purpose:
Stores the base stats and prefab reference for each ball type as a ScriptableObject so data is separated from combat logic.

How to use:

⚬ Do not attach this script to any GameObject.
⚬ In the Unity Project window, right-click inside your Prefab or Data folder and select Create -> BallBattle -> BallData.
⚬ Rename the asset to match the ball (for example: BerserkerData, PlayerData).
⚬ Select the asset and fill in Ball Name, Max HP, Base Speed, Base Damage, and drag the matching Ball Prefab into the Ball Prefab slot.

1.2 BallController.cs
Purpose:
Base physics and combat controller for all balls. Handles constant-speed movement, speed capping, Continuous Dynamic collision detection, +/-3 degree anti-stuck wall bounces, HP tracking, healing, freezing, knockback, and virtual hooks for subclasses.

How to use:

⚬ Attach this directly to a basic starter ball prefab that has no special passive skill.
⚬ Do NOT attach this to special balls like BerserkerBall or VampireBall (they inherit from BallController automatically).
⚬ Inspector setup:
  ⚬ Data: Assign the matching BallData asset.
  ⚬ Collision VFX: Optional ParticleSystem prefab played when two balls collide.
  ⚬ Max Speed: Default is 25. Caps velocity so fast balls cannot phase through the 0.5-thick arena walls.
  ⚬ Full 3D Movement: Leave unchecked for floor-only bouncing, or check it to bounce off all 6 walls inside the glass cube.
  ⚬ Freeze Immunity Duration: Default is 1.5 seconds to prevent permanent freeze loops.
⚬ Make sure the ball's SphereCollider uses your zero-friction, bounciness-1 Physics Material.

==================================================
2. BALL SUBCLASS SCRIPTS (ATTACH ONE PER BALL PREFAB)

2.1 BerserkerBall.cs
Purpose:
Passive skill that permanently increases damage by +1 and speed by +0.5 every time the ball bounces off a wall.

How to use:

⚬ Attach to the Berserker Ball prefab (do not attach BallController.cs).
⚬ Link BerserkerData (100 HP, 10 m/s speed, 5 base damage) in the Data slot.
⚬ Ensure arena walls are tagged "Wall" so OnWallHit triggers properly.

2.2 VampireBall.cs
Purpose:
Passive skill that restores 5 HP to itself whenever it deals collision damage to an enemy ball.

How to use:

⚬ Attach to the Vampire Ball prefab.
⚬ Link VampireData (100 HP, 10 m/s speed, 10 base damage) in the Data slot.

2.3 SpikeTankBall.cs
Purpose:
Passive skill that reflects 6 flat damage back to the attacker whenever it takes direct collision damage.

How to use:

⚬ Attach to the Spike Tank Ball prefab.
⚬ Link SpikeTankData (100 HP, 9 m/s speed, 10 base damage) in the Data slot.
⚬ If you add decorative 3D spike meshes as children, remove or disable their Colliders so the ball rolls smoothly on its single SphereCollider.

2.4 VerityBall.cs
Purpose:
Passive skill giving a 30% chance on taking damage to transform (up to 2 times per round), increasing scale by +15%, damage by +20, and speed by +1.

How to use:

⚬ Attach to the Verity (Transform) Ball prefab.
⚬ Link VerityData (100 HP, 12 m/s speed, 5 base damage) in the Data slot.

2.5 EightBall.cs
Purpose:
Passive skill that aims a pool cue at the enemy every 3 seconds and strikes for 20 damage.

How to use:

⚬ Attach to the 8-Ball prefab.
⚬ Link EightBallData (100 HP, 12 m/s speed, 5 base damage) in the Data slot.
⚬ Inspector setup:
  ⚬ Cue Visual Prefab: Assign your 3D pool cue prefab.
  ⚬ Skill Interval: Default 3 seconds.
  ⚬ Cue Damage: Default 20.
  ⚬ Cue Range: Raycast strike distance (default 8).

2.6 MineBall.cs and MineHazard.cs
Purpose:
MineBall spawns mines either every 3 seconds or on wall impact. MineHazard handles detonation when an enemy touches the mine, dealing 8 damage and knocking them back.

How to use:

⚬ Create a Mine Prefab with a Collider set to Is Trigger = true, tag it "Hazard", and attach MineHazard.cs to it.
⚬ Attach MineBall.cs to the Mine Ball prefab and link MineBallData (100 HP, 12 m/s speed).
⚬ Inspector setup on MineBall:
  ⚬ Mine Prefab: Drag your Mine Prefab (with MineHazard.cs) here.
  ⚬ Spawn On Wall Hit: Unchecked spawns a mine every 3 seconds; checked spawns a mine whenever the ball hits a wall.
  ⚬ Spawn Interval: Default 3 seconds.

2.7 FrozeBall.cs and IceTrailHazard.cs
Purpose:
FrozeBall leaves ice patches behind as it moves. IceTrailHazard freezes any enemy that touches an ice patch for 3 seconds and deals 4 damage.

How to use:

⚬ Create an Ice Patch Prefab with a Collider set to Is Trigger = true, tag it "Hazard", and attach IceTrailHazard.cs to it.
⚬ Attach FrozeBall.cs to the Froze Ball prefab and link FrozeBallData (100 HP, 14 m/s speed, 6 base damage).
⚬ Inspector setup on FrozeBall:
  ⚬ Ice Prefab: Drag your Ice Patch Prefab (with IceTrailHazard.cs) here.
  ⚬ Drop Interval: How often ice patches spawn (default 0.25 seconds).

2.8 AxeBall.cs and AxeHitbox.cs
Purpose:
AxeBall swings an attached axe continuously, spinning faster as its HP drops. AxeHitbox deals 10 damage whenever the swinging axe hits an enemy.

How to use:

⚬ Attach AxeBall.cs to the root Axe Ball prefab and link AxeBallData (120 HP, 12 m/s speed).
⚬ Create an empty child object named AxePivot at the center of the ball (0, 0, 0).
⚬ Place your 3D Axe model as a child of AxePivot offset outward (for example Z = 1.2).
⚬ Add a BoxCollider (Is Trigger = true) and AxeHitbox.cs to the 3D Axe model.
⚬ Inspector setup:
  ⚬ On AxeBall: Drag AxePivot into the Axe Pivot slot. Tune Base Spin Speed and Spin Boost Per 5 HP if needed.
  ⚬ On AxeHitbox: Drag the root Axe Ball into the Owner slot and set Axe Damage to 10.

==================================================
3. ARENA CONTROL, INPUT, AND UI SCRIPTS

3.1 AimLauncher.cs
Purpose:
Reads mouse position on the arena plane, draws a LineRenderer trajectory line from the player's ball, and triggers launch on left-click.

How to use:

⚬ Attach to an empty GameObject in your scene named BattleDirector.
⚬ Unity automatically adds a LineRenderer component. Assign a bright unlit Material to the LineRenderer and set its width to around 0.15.
⚬ Inspector setup:
  ⚬ Main Camera: Drag your scene's Main Camera here.
  ⚬ Preview Length: Length of the aim trajectory line (default 4).
  ⚬ Floor Layer: Leave as Everything (~0) unless restricting raycasts.

3.2 ArenaManager.cs
Purpose:
Runs the match finite state machine (Aiming, Battling, RoundEnd, MatchOver), spawns player and enemy balls, tracks round wins, and updates the 2D HUD.

How to use:

⚬ Attach to the same BattleDirector GameObject as AimLauncher.cs.
⚬ Inspector setup:
  ⚬ Aim Launcher: Drag the AimLauncher component from BattleDirector.
  ⚬ Player Spawn and Enemy Spawn: Drag two empty GameObjects placed inside your arena.
  ⚬ Player Ball Data and Enemy Ball Data: Drag the BallData assets for each side.
  ⚬ Wins Needed: Set to 1 for Level 1 (Beginner Gym) or 2 for Best-of-3 matches (Normal and Boss Gyms).
  ⚬ Score Text and Status Text: Drag your two TextMeshPro UI text objects from HUD_Canvas.

3.3 FloatingHealthBar.cs
Purpose:
Keeps a 3D World-Space health bar floating upright above a ball as it moves and rolls, updating automatically when HP changes.

How to use:

⚬ Open a Ball Prefab in Prefab Mode.
⚬ Right-click the ball root and add UI -> Canvas. Set its Render Mode to World Space, Width to 200, Height to 50, Position to (0, 1.4, 0), and Scale to (0.01, 0.01, 0.01).
⚬ Add a UI Slider (delete its Handle) and a TextMeshPro text inside that Canvas.
⚬ Attach FloatingHealthBar.cs to the World-Space Canvas.
⚬ Inspector setup:
  ⚬ Target Ball: Drag the root ball's BallController (or subclass) here.
  ⚬ Hp Slider: Drag the Slider here.
  ⚬ Hp Text: Drag the TextMeshPro text here.
  ⚬ World Offset: Height offset above the ball (default 0, 1.4, 0).

==================================================
4. REQUIRED SCENE CHECKLIST

⚬ Tags: Create a tag named "Wall" for all arena wall colliders, and a tag named "Hazard" for Mine and Ice Trail prefabs.
⚬ Physics Material: Create one Physics Material with Dynamic Friction = 0, Static Friction = 0, Bounciness = 1, and Bounce Combine = Maximum. Assign it to all 6 arena walls and every ball's SphereCollider.
⚬ 2D HUD: Create HUD_Canvas (Screen Space - Overlay, Scale With Screen Size 1920x1080) at the root of the Hierarchy with ScoreText and StatusText anchored to Top-Center.
⚬ Ball Scale: Recommended ball scale for your 10x10x10 arena is (1.5, 1.5, 1.5).
