class Board:
    def __init__(self):
        self.cells = [" "] * 9

    def display(self):
        for row in range(3):
            start = row * 3
            values = [self.cells[i] if self.cells[i] != " " else str(i + 1)
                      for i in range(start, start + 3)]
            print(" " + " | ".join(values))
            if row < 2:
                print("---+---+---")
        print()

    def place(self, position, symbol):
        if not 1 <= position <= 9 or self.cells[position - 1] != " ":
            return False
        self.cells[position - 1] = symbol
        return True

    def has_winner(self, symbol):
        lines = [(0, 1, 2), (3, 4, 5), (6, 7, 8),
                 (0, 3, 6), (1, 4, 7), (2, 5, 8),
                 (0, 4, 8), (2, 4, 6)]
        return any(all(self.cells[i] == symbol for i in line) for line in lines)

    def is_full(self):
        return " " not in self.cells


class Player:
    def __init__(self, name, symbol):
        self.name = name
        self.symbol = symbol

    def choose_position(self):
        while True:
            try:
                position = int(input(f"{self.name} ({self.symbol}), choose a position (1-9): "))
                if 1 <= position <= 9:
                    return position
            except EOFError:
                return 0
            except ValueError:
                pass
            print("Invalid input. Enter a number from 1 to 9.")


class Game:
    def __init__(self):
        self.board = Board()
        self.players = [Player("Player 1", "X"), Player("Player 2", "O")]
        self.current_player = 0

    def play(self):
        print("Welcome to Tic-Tac-Toe!")
        self.board.display()
        while True:
            player = self.players[self.current_player]
            position = player.choose_position()
            if position == 0:
                print("Game ended.")
                break
            if not self.board.place(position, player.symbol):
                print("This position is already occupied. Try again.")
                continue

            self.board.display()
            if self.board.has_winner(player.symbol):
                print(f"{player.name} ({player.symbol}) wins!")
                break
            if self.board.is_full():
                print("It's a draw!")
                break
            self.current_player = 1 - self.current_player


if __name__ == "__main__":
    Game().play()
