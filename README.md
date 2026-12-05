# Soccer Gameplay Simulator

A Unity tool that plays back a recorded soccer match from tracking data: every player and the ball are placed frame by frame from a JSON sequence, in team colours, on a pitch you can scrub through like a video.

I wrote it in 2023 as a code assignment for a job application. The sample sequence it was built against is included in `Assets/Resources/Data`.

## How it works

- **Data:** `JSONReader` turns the sequence into `Frame`s, each holding the ball and every tracked person: players and referees, with position, speed, team side and jersey number.
- **Playback:** `GameplaySimulator` steps through the frames at the sequence's own frame rate, forwards or in reverse, at any speed from 1x to 4800x.
- **Rendering:** `FrameSimulator` hands each frame's objects to an `IObjectSimulator`. The default one draws players as numbered capsules and the ball as a sphere; a different look only needs a new implementation.
- **Colours:** team jerseys and the ball come from a `SimulationColorData` ScriptableObject.

## Controls

Select the `GameplaySimulator` object in the scene. A custom inspector adds:

- Play, resume, pause, stop and rewind
- Skip 5, 10 or 30 seconds forwards or back
- 0.5x, 1.5x and 2x playback speed

## Run it

Open the `SoccerGameplaySimulator` folder in Unity 2021.3 (built with 2021.3.21f1), open `SampleScene` and press Play, or use the inspector buttons.
