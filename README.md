# Fruit Collector

A simple 3D collecting game made in Unity. The player is a cube that moves with WASD / arrow keys.
Obstacles (cubes) take energy away, fruits (spheres) give energy and score, the battery (cylinder) fills energy to the maximum.
Collect all fruits to win. If energy reaches 0, the game is over.

## How to run
Open the project in Unity 6 (6000.4.0f1), open `Assets/Scenes/Main.unity` and press Play.
Energy and score are shown at the top left of the screen.

## OOP MAP

| # | Checklist item | File / Class | Concept |
|---|---|---|---|
| 1 | All fields private / protected / `[SerializeField] private` | all scripts | Encapsulation |
| 1 | Property with guard #1 | `Player.cs` → `Player.Energy` (0 … maxEnergy) | Property, setter guard |
| 1 | Property with guard #2 | `Player.cs` → `Player.Score` (0 … maxScore) | Property, setter guard |
| 1 | Calculated properties (get only) | `Player.IsAlive`, `Player.MaxEnergy`, `GameManager.IsWin` | Read-only property |
| 2 | Normal C# class with constructor | `Collectible.cs` → `Collectible(name, points)`, created with `new` in `Fruit.cs` | Class, object, constructor, `this` |
| 3 | Base class | `Interactable.cs` → `Interactable` (shared `OnTriggerEnter` code) | Inheritance |
| 3 | Child classes | `Obstacle.cs`, `Fruit.cs`, `Battery.cs` | Inheritance |
| 3 | Protected field for children | `Interactable.amount` | `protected` |
| 4 | Virtual / override | `Interactable.GetInfo()` is `virtual`, overridden in `Obstacle`, `Fruit`, `Battery` (they call `base.GetInfo()`) | Polymorphism, `base` |
| 4 | Called through an array of the base type | `GameManager.cs` → `Interactable[] items` (set in the Inspector), `foreach` calls `item.GetInfo()` | Polymorphism |
| 5 | Abstract class + abstract method | `Interactable` is `abstract`, `protected abstract void Apply(Player player)` overridden in all 3 children | Abstraction |
| 5 | Interface used in 2+ classes | `IDescribable.cs` → implemented by `Player` and `Interactable` (and its children) | Interface |
| 6 | At least 6 own classes, each with one job | `Player`, `Collectible`, `Interactable`, `Obstacle`, `Fruit`, `Battery`, `GameManager`, `GameUI` + `IDescribable` | Single responsibility |

## Classes and their jobs
- `Player` – moves the cube, keeps energy and score
- `Collectible` – data for a fruit (name, points)
- `Interactable` – shared touch code for all objects
- `Obstacle` – decreases energy
- `Fruit` – increases energy and score
- `Battery` – fills energy to the maximum
- `GameManager` – keeps all objects in an array, checks for a win
- `GameUI` – shows energy, score and the result on the screen
- `IDescribable` – interface for anything that can describe itself
