# Fruit Collector

A simple 3D collecting game. The player is a cube that moves with WASD / arrow keys.
Red obstacles take energy away, fruits give energy back. When energy reaches 0, the player stops.

## Roles
- **Main character** = `Player` (cube controlled with the keyboard)
- **Protected value** = `Energy` (always between 0 and maxEnergy), calculated property `IsAlive`
- **Decreases it** = `Obstacle`
- **Increases it** = `Fruit`
- **Data class** = `Collectible(name, points)`, created with `new` in `Fruit`

## Scene setup
- Player: Cube + `Player` script + Rigidbody (Use Gravity off, Is Kinematic on)
- Obstacle: Cube + `Obstacle` script, Collider with **Is Trigger** on
- Fruit: Sphere + `Fruit` script, Collider with **Is Trigger** on
