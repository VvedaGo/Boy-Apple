# Boy-Apple

A small Unity 2D game: catch apples and avoid falling boxes.

## Run

Open `Boy_Apple` with Unity **2020.1.15f1** and play `Assets/Scenes/Menu.unity`. Choose a difficulty. Hold the on-screen arrows, or use **A/D** or **Left/Right** on desktop. Tap Pause or press **Esc** to pause and resume. After hitting a box, use Reset or Menu.

## What is separated

- `PlayerController` owns horizontal motion and reactions to collisions. Scene references supply the score display, spawner and game-over flow.
- `DirectionButton` adapts pointer presses without touching the Rigidbody or animator.
- `Spawner` applies fixed-step elapsed time, per-instance hazard gravity, and an isolated `SpawnPace` difficulty model.
- `ButtonPlay`, `PauseButton` and `Death` handle their respective UI transitions. The existing score and difficulty preference keys are retained.

## Verify in Unity

1. Choose all three difficulties in turn. Confirm each launches Game immediately and restarting retains the selected mode.
2. Hold, release and drag off both on-screen buttons; verify the character stops, including after pausing and resuming. Verify both keyboard pairs.
3. Catch an apple. The score increases exactly once and the collection sound plays. Miss an apple and confirm it does not remain indefinitely.
4. Continue past 16 apples; apples and hazards must continue spawning. Boxes accelerate only on later spawns.
5. Tap Pause once; music mutes and gameplay stops. Tap again; music and visuals restore. Hit a box; verify loss occurs once and both result buttons appear and work.
6. Return to Menu and verify the new best score survives reopening the project.
7. Open **Window → General → Test Runner → EditMode** and run `SpawnPaceTests`.

The initial repository tracks generated Unity files. They were left untouched in this refactor; the ignore rules apply to new generated files only.
