using System;
using System.Collections.Generic;

namespace MinesweeperGame
{
    public enum GameStatus
    {
        Ready,
        Playing,
        Won,
        Lost
    }

    public sealed class Cell
    {
        public bool IsMine;
        public bool IsRevealed;
        public bool IsFlagged;
        public int AdjacentMines;
    }

    public sealed class GameEngine
    {
        private readonly Random random;
        private Cell[,] cells;
        private bool minesPlaced;
        private int revealedSafeCells;

        public int Width { get; private set; }
        public int Height { get; private set; }
        public int MineCount { get; private set; }
        public int FlagCount { get; private set; }
        public GameStatus Status { get; private set; }

        public GameEngine(int width, int height, int mineCount)
            : this(width, height, mineCount, null)
        {
        }

        public GameEngine(int width, int height, int mineCount, int? seed)
        {
            random = seed.HasValue ? new Random(seed.Value) : new Random();
            Reset(width, height, mineCount);
        }

        public void Reset(int width, int height, int mineCount)
        {
            if (width < 2 || height < 2)
                throw new ArgumentException("The board must be at least 2 by 2.");
            if (mineCount < 1 || mineCount >= width * height)
                throw new ArgumentException("Mine count must fit within the board.");

            Width = width;
            Height = height;
            MineCount = mineCount;
            FlagCount = 0;
            revealedSafeCells = 0;
            minesPlaced = false;
            Status = GameStatus.Ready;
            cells = new Cell[width, height];

            for (int x = 0; x < width; x++)
                for (int y = 0; y < height; y++)
                    cells[x, y] = new Cell();
        }

        public Cell GetCell(int x, int y)
        {
            if (!InBounds(x, y))
                throw new ArgumentOutOfRangeException();
            return cells[x, y];
        }

        public bool Reveal(int x, int y)
        {
            if (!InBounds(x, y) || Status == GameStatus.Won || Status == GameStatus.Lost)
                return false;

            Cell selected = cells[x, y];
            if (selected.IsFlagged || selected.IsRevealed)
                return false;

            if (!minesPlaced)
            {
                PlaceMines(x, y);
                Status = GameStatus.Playing;
            }

            if (selected.IsMine)
            {
                selected.IsRevealed = true;
                RevealAllMines();
                Status = GameStatus.Lost;
                return true;
            }

            FloodReveal(x, y);
            CheckForWin();
            return true;
        }

        public bool ToggleFlag(int x, int y)
        {
            if (!InBounds(x, y) || Status == GameStatus.Won || Status == GameStatus.Lost)
                return false;

            Cell cell = cells[x, y];
            if (cell.IsRevealed)
                return false;

            cell.IsFlagged = !cell.IsFlagged;
            FlagCount += cell.IsFlagged ? 1 : -1;
            return true;
        }

        public bool Chord(int x, int y)
        {
            if (!InBounds(x, y) || Status != GameStatus.Playing)
                return false;

            Cell center = cells[x, y];
            if (!center.IsRevealed || center.AdjacentMines == 0)
                return false;

            int adjacentFlags = 0;
            ForEachNeighbor(x, y, delegate(int nx, int ny)
            {
                if (cells[nx, ny].IsFlagged)
                    adjacentFlags++;
            });

            if (adjacentFlags != center.AdjacentMines)
                return false;

            bool changed = false;
            bool hitMine = false;
            ForEachNeighbor(x, y, delegate(int nx, int ny)
            {
                Cell neighbor = cells[nx, ny];
                if (neighbor.IsFlagged || neighbor.IsRevealed || hitMine)
                    return;

                if (neighbor.IsMine)
                {
                    neighbor.IsRevealed = true;
                    hitMine = true;
                    changed = true;
                }
                else
                {
                    FloodReveal(nx, ny);
                    changed = true;
                }
            });

            if (hitMine)
            {
                RevealAllMines();
                Status = GameStatus.Lost;
            }
            else
            {
                CheckForWin();
            }

            return changed;
        }

        private void PlaceMines(int safeX, int safeY)
        {
            List<int> candidates = new List<int>();
            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    if (Math.Abs(x - safeX) <= 1 && Math.Abs(y - safeY) <= 1)
                        continue;
                    candidates.Add(y * Width + x);
                }
            }

            // Very dense custom boards may not leave a complete safe ring.
            if (candidates.Count < MineCount)
            {
                candidates.Clear();
                for (int x = 0; x < Width; x++)
                    for (int y = 0; y < Height; y++)
                        if (x != safeX || y != safeY)
                            candidates.Add(y * Width + x);
            }

            for (int i = candidates.Count - 1; i > 0; i--)
            {
                int swapIndex = random.Next(i + 1);
                int temp = candidates[i];
                candidates[i] = candidates[swapIndex];
                candidates[swapIndex] = temp;
            }

            for (int i = 0; i < MineCount; i++)
            {
                int packed = candidates[i];
                cells[packed % Width, packed / Width].IsMine = true;
            }

            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    int count = 0;
                    ForEachNeighbor(x, y, delegate(int nx, int ny)
                    {
                        if (cells[nx, ny].IsMine)
                            count++;
                    });
                    cells[x, y].AdjacentMines = count;
                }
            }

            minesPlaced = true;
        }

        private void FloodReveal(int startX, int startY)
        {
            Queue<int> queue = new Queue<int>();
            queue.Enqueue(startY * Width + startX);

            while (queue.Count > 0)
            {
                int packed = queue.Dequeue();
                int x = packed % Width;
                int y = packed / Width;
                Cell cell = cells[x, y];

                if (cell.IsRevealed || cell.IsFlagged || cell.IsMine)
                    continue;

                cell.IsRevealed = true;
                revealedSafeCells++;

                if (cell.AdjacentMines != 0)
                    continue;

                ForEachNeighbor(x, y, delegate(int nx, int ny)
                {
                    Cell neighbor = cells[nx, ny];
                    if (!neighbor.IsRevealed && !neighbor.IsFlagged && !neighbor.IsMine)
                        queue.Enqueue(ny * Width + nx);
                });
            }
        }

        private void CheckForWin()
        {
            if (revealedSafeCells != Width * Height - MineCount)
                return;

            Status = GameStatus.Won;
            FlagCount = 0;
            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    if (cells[x, y].IsMine)
                    {
                        cells[x, y].IsFlagged = true;
                        FlagCount++;
                    }
                }
            }
        }

        private void RevealAllMines()
        {
            for (int x = 0; x < Width; x++)
                for (int y = 0; y < Height; y++)
                    if (cells[x, y].IsMine)
                        cells[x, y].IsRevealed = true;
        }

        private bool InBounds(int x, int y)
        {
            return x >= 0 && x < Width && y >= 0 && y < Height;
        }

        private void ForEachNeighbor(int x, int y, Action<int, int> action)
        {
            for (int dx = -1; dx <= 1; dx++)
            {
                for (int dy = -1; dy <= 1; dy++)
                {
                    if (dx == 0 && dy == 0)
                        continue;
                    int nx = x + dx;
                    int ny = y + dy;
                    if (InBounds(nx, ny))
                        action(nx, ny);
                }
            }
        }
    }
}
