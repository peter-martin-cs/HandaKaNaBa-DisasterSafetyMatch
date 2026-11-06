# Handa Ka Na Ba? - Disaster Safety Match

A small C# Windows Forms puzzle game for an introductory OOP presentation.

## How to run

```bash
dotnet run --project DisasterSafetyMatch.csproj
```

If running on Linux, this project can be built with `dotnet build`; the actual
Windows Forms window must be launched on Windows.

## OOP concepts shown

- **Encapsulation:** `Player` protects hearts, score, and combo behind methods.
- **Inheritance:** `DisasterCard` and `SafetyActionCard` inherit from `Card`.
- **Polymorphism:** both card types implement `GetCardType()` differently.
- **Abstraction:** `Card` contains the shared card rules and matching behavior.
- **Composition:** `GameManager` owns a `Board` and a `Player`.
- **Single responsibility:** the board creates cards, the player tracks stats, and
  the form handles only user interface events.

## Game rules

Match each disaster with the correct preparedness action. Correct pairs earn
points and build a combo. Wrong pairs remove a heart and reset the combo. Match
all eight pairs to win.
