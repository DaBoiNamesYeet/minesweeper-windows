using System;
using MinesweeperGame;

internal static class EngineTests
{
    private static int passed;

    private static void Assert(bool condition, string name)
    {
        if (!condition)
            throw new Exception("FAILED: " + name);
        Console.WriteLine("PASS: " + name);
        passed++;
    }

    private static int CountMines(GameEngine game)
    {
        int count = 0;
        for (int x = 0; x < game.Width; x++)
            for (int y = 0; y < game.Height; y++)
                if (game.GetCell(x, y).IsMine)
                    count++;
        return count;
    }

    private static void Main()
    {
        GameEngine firstClick = new GameEngine(9, 9, 10, 1234);
        firstClick.Reveal(4, 4);
        Assert(!firstClick.GetCell(4, 4).IsMine, "first click is safe");
        bool safeRing = true;
        for (int x = 3; x <= 5; x++)
            for (int y = 3; y <= 5; y++)
                safeRing = safeRing && !firstClick.GetCell(x, y).IsMine;
        Assert(safeRing, "first click has a safe surrounding ring");
        Assert(CountMines(firstClick) == 10, "correct number of mines is placed");

        GameEngine flags = new GameEngine(9, 9, 10, 88);
        Assert(flags.ToggleFlag(0, 0), "an unopened cell can be flagged");
        Assert(flags.GetCell(0, 0).IsFlagged && flags.FlagCount == 1, "flag count increases");
        Assert(!flags.Reveal(0, 0), "a flagged cell cannot be revealed");
        Assert(flags.ToggleFlag(0, 0) && flags.FlagCount == 0, "a flag can be removed");

        GameEngine flood = new GameEngine(9, 9, 10, 77);
        flood.Reveal(4, 4);
        int revealed = 0;
        for (int x = 0; x < flood.Width; x++)
            for (int y = 0; y < flood.Height; y++)
                if (flood.GetCell(x, y).IsRevealed)
                    revealed++;
        Assert(revealed > 1, "empty areas reveal as a group");

        GameEngine loss = new GameEngine(9, 9, 10, 44);
        loss.Reveal(4, 4);
        bool mineClicked = false;
        for (int x = 0; x < loss.Width && !mineClicked; x++)
        {
            for (int y = 0; y < loss.Height && !mineClicked; y++)
            {
                if (loss.GetCell(x, y).IsMine)
                {
                    loss.Reveal(x, y);
                    mineClicked = true;
                }
            }
        }
        Assert(loss.Status == GameStatus.Lost, "revealing a mine loses the game");

        GameEngine win = new GameEngine(5, 5, 3, 5);
        win.Reveal(2, 2);
        for (int x = 0; x < win.Width; x++)
            for (int y = 0; y < win.Height; y++)
                if (!win.GetCell(x, y).IsMine)
                    win.Reveal(x, y);
        Assert(win.Status == GameStatus.Won, "revealing every safe cell wins the game");
        Assert(win.FlagCount == win.MineCount, "winning marks every mine");

        Console.WriteLine();
        Console.WriteLine("All " + passed + " tests passed.");
    }
}
