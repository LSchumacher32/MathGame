# Math Game (C# Console App)

A simple console math game built with C# and .NET, based on the project
of [The C# Academy](https://www.thecsharpacademy.com/).

## Features
- Menu loop to choose an operation: addition, subtraction, multiplication, division. After each round you return to the menu until you quit
- Selectable difficulty: Easy (up to 100), Medium (up to 500), Hard (up to 1000)
- Selectable number of questions per game (1-50); each correct answer earns a point
- No negative numbers: all operands and results stay between 0 and 1000
- Division only with integer results
- Input validation with `int.TryParse`, so invalid input does not crash the game
- Game history (date, operation, difficulty, score) stored in a `List` and viewable from the menu
- No database: all data is lost when the program closes

## Difficulty Levels

| Level  | Maximum number |
|--------|----------------|
| Easy   | 100            |
| Medium | 500            |
| Hard   | 1000           |

For addition, multiplication and division the numbers are chosen so that the result (or dividend) never exceeds the maximum. In subtraction, the second number is never larger than the first.

## Tech Stack
- C#, .NET console application (top-level statements)
- Git/GitHub for version control

## Getting Started
```bash
git clone <repo-url>
cd MathGame
dotnet run
```

## How to Play

| Key | Action         |
|-----|----------------|
| A   | Addition       |
| S   | Subtraction    |
| M   | Multiplication |
| D   | Division       |
| H   | Show history   |
| Q   | Quit           |

1. Enter your name.
2. Pick an operation from the menu.
3. Choose a difficulty (E / M / H).
4. Enter the number of questions.
5. Answer all questions and see your final score.

## Possible Improvements
- Save the history to a file or SQLite database
- Add a timer per round
- Split the logic into separate classes
- Add unit tests for number generation and calculation