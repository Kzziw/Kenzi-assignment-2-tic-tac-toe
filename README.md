# Assignment 2: Tic-Tac-Toe Game

**Student:** Kenzi Benyettou  
**Course:** Programming Fundamentals  
**Topic:** 16 – Tic-Tac-Toe Game

## Description

A two-player console Tic-Tac-Toe game implemented in Python and C# using object-oriented programming. Players take turns placing X and O on a 3×3 board. The game checks for a winner or a draw after each valid move.

## Classes

| Class | Responsibility |
| --- | --- |
| Board | Stores the grid, displays positions, validates moves, checks winning lines and whether the board is full. |
| Player | Stores the player's name and symbol and reads a valid position. |
| Game | Creates the board and players, manages turns, and announces the result. |

## How to run

Python 3:

```sh
python python/tic_tac_toe.py
```

C# (.NET 8 SDK):

```sh
dotnet run --project csharp/TicTacToe.csproj
```

## Example

The positions are numbered from 1 to 9:

```text
 1 | 2 | 3
---+---+---
 4 | 5 | 6
---+---+---
 7 | 8 | 9
```

Enter a number corresponding to an empty position. Invalid input or an occupied position does not change the player's turn. Three equal symbols in a row, column, or diagonal win the game. A full board with no winner is a draw.

Example winning moves: 1, 4, 2, 5, 3 (Player 1 wins).

## Conclusion

This project demonstrates classes, objects, constructors, encapsulation, methods, arrays, loops, and conditional statements in Python and C#.
