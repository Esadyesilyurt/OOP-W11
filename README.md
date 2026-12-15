# Fruit Collector

A simple 3D collecting game. The player is a cube that moves with WASD / arrow keys.
Obstacles (cubes) take energy away, fruits (spheres) give energy back, the battery (cylinder) fills energy to the maximum.
When energy reaches 0, the player stops.

## Roles (Step 1)
- **Main character** = `Player` (cube controlled with the keyboard)
- **Protected value** = `Energy` (always between 0 and maxEnergy), calculated property `IsAlive`
- **Decreases it** = `Obstacle`
- **Increases it** = `Fruit`, `Battery`
- **Data class** = `Collectible(name, points)`, created with `new` in `Fruit`

## Inheritance (Step 2)
- **Base class** = `Interactable` (touch code is written only here, virtual method `Apply(Player player)`)
- **Child classes** = `Obstacle`, `Fruit`, `Battery` (each overrides `Apply` and calls `base.Apply`)
- **Protected field** = `amount` (used by the children)

## How to run
Open the project in Unity, open `Assets/Scenes/Main.unity` and press Play.
Energy changes are shown in the Console.
