# Dream Head Soccer

▶️ **[Play the WebGL demo](https://ahsan-rana007.github.io/Dream-Head-Soccer/)**

A 2D head-soccer game built in Unity. Pick your team, control your big-headed player, jump and head the ball past the AI opponent into the net to win the match.

## Gameplay / Features

- 2D character controller with jumping and heading physics
- AI opponent player that chases and contests the ball
- Team selection board with team sprites before the match
- Ball and net physics, game controller for match flow and scoring
- Sound manager, splash/loading screens and toast UI messages
- AdMob integration, including an end-of-game ad

## Tech Stack

- Unity 2021.3.12f1
- C#
- DOTween, TextMesh Pro, Unity UI (uGUI), Unity Analytics
- Google Mobile Ads (AdMob) SDK

## Project Structure

- `Assets/Scripts/` — player/AI controllers, ball, net, game controller, UI and ads
- `Assets/Scenes/` — LoadingScreen and Game scenes
- `Assets/Prefabs/`, `Assets/Graphics/`, `Assets/Sounds/`, `Assets/Animations/` — players, art and audio
- `Assets/GoogleMobileAds/` — AdMob SDK
- `Packages/` and `ProjectSettings/` — Unity package and project configuration

## Getting Started

1. Open the project in Unity 2021.3.12f1 (or a compatible 2021.3 LTS version).
2. Open `Assets/Scenes/LoadingScreen.unity`, then the Game scene.
3. Press Play, or build for Android/iOS from Build Settings.

## Notes

- AdMob IDs in this repository are placeholders — replace them with your own app and ad-unit IDs before publishing.
