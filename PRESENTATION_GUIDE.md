# Presentation Guide

## One-minute explanation

“Our game is called Handa Ka Na Ba? Disaster Safety Match. The player matches
each disaster with the correct safety action. Correct matches increase the
score and combo. Wrong matches remove a heart and reset the combo. The player
wins after matching all eight disaster pairs.”

## Main classes

| Class | Responsibility |
|---|---|
| `MainForm` | Displays the board and responds to button clicks |
| `GameManager` | Coordinates game rules and current selections |
| `Board` | Creates and stores the cards |
| `Player` | Stores hearts, score, and combo |
| `Card` | Abstract parent for shared card behavior |
| `DisasterCard` | Represents a disaster |
| `SafetyActionCard` | Represents the correct response |

## OOP answers

**Why is `Card` abstract?**  
Every card has shared data such as a title, description, and pair ID, but the
two card types have different identities. The abstract `GetCardType()` method
requires each child class to provide its own implementation.

**Where is inheritance?**  
`DisasterCard` and `SafetyActionCard` inherit from `Card`.

**Where is polymorphism?**  
The board stores both child objects inside `List<Card>`. The program can call
`GetCardType()` through the parent type, and the correct child implementation
is used.

**Where is encapsulation?**  
`Player` keeps its fields private through properties with private setters.
Other classes must call `CorrectMatch()` or `WrongMatch()` instead of changing
the score directly.

**Where is composition?**  
`GameManager` contains a `Board` and a `Player`. The game is composed of these
objects working together.

**Why is this design useful?**  
To add a new card type, we can inherit from `Card` without rewriting the board.
To change scoring, we edit `Player` without changing the user interface.
