# Fruit Collector

A simple 3D collecting game. The player is a cube that moves with WASD / arrow keys.
Obstacles (cubes) take energy away, fruits (spheres) give energy back. When energy reaches 0, the player stops.

## Roles
- **Main character** = `Player` (cube controlled with the keyboard)
- **Protected value** = `Energy` (always between 0 and maxEnergy), calculated property `IsAlive`
- **Decreases it** = `Obstacle`
- **Increases it** = `Fruit`
- **Data class** = `Collectible(name, points)`, created with `new` in `Fruit`

## How to run
Open the project in Unity, open `Assets/Scenes/Main.unity` and press Play.
Energy changes are shown in the Console.
