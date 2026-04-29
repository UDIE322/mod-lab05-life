using cli_life;
using Xunit;
using System.IO;

namespace Life.Tests
{
    public class UnitTest1
    {
        [Fact]
        public void EmptyBoard_HasZeroAliveCells()
        {
            Board board = new Board(10, 10, 1, 0);

            Assert.Equal(0, board.CountAliveCells());
        }

        [Fact]
        public void FullBoard_HasAllAliveCells()
        {
            Board board = new Board(10, 10, 1, 1);

            Assert.Equal(100, board.CountAliveCells());
        }

        [Fact]
        public void Board_HasCorrectColumns()
        {
            Board board = new Board(50, 20, 1, 0);

            Assert.Equal(50, board.Columns);
        }

        [Fact]
        public void Board_HasCorrectRows()
        {
            Board board = new Board(50, 20, 1, 0);

            Assert.Equal(20, board.Rows);
        }

        [Fact]
        public void Board_WidthIsCorrect()
        {
            Board board = new Board(50, 20, 1, 0);

            Assert.Equal(50, board.Width);
        }

        [Fact]
        public void Board_HeightIsCorrect()
        {
            Board board = new Board(50, 20, 1, 0);

            Assert.Equal(20, board.Height);
        }

        [Fact]
        public void EveryCell_HasEightNeighbors()
        {
            Board board = new Board(10, 10, 1, 0);

            Assert.Equal(8, board.Cells[0, 0].neighbors.Count);
        }

        [Fact]
        public void DeadCell_WithThreeAliveNeighbors_BecomesAlive()
        {
            Cell cell = new Cell();

            for (int i = 0; i < 3; i++)
                cell.neighbors.Add(new Cell { IsAlive = true });

            cell.DetermineNextLiveState();
            cell.Advance();

            Assert.True(cell.IsAlive);
        }

        [Fact]
        public void DeadCell_WithTwoAliveNeighbors_StaysDead()
        {
            Cell cell = new Cell();

            for (int i = 0; i < 2; i++)
                cell.neighbors.Add(new Cell { IsAlive = true });

            cell.DetermineNextLiveState();
            cell.Advance();

            Assert.False(cell.IsAlive);
        }

        [Fact]
        public void LiveCell_WithTwoAliveNeighbors_Survives()
        {
            Cell cell = new Cell { IsAlive = true };

            for (int i = 0; i < 2; i++)
                cell.neighbors.Add(new Cell { IsAlive = true });

            cell.DetermineNextLiveState();
            cell.Advance();

            Assert.True(cell.IsAlive);
        }

        [Fact]
        public void LiveCell_WithThreeAliveNeighbors_Survives()
        {
            Cell cell = new Cell { IsAlive = true };

            for (int i = 0; i < 3; i++)
                cell.neighbors.Add(new Cell { IsAlive = true });

            cell.DetermineNextLiveState();
            cell.Advance();

            Assert.True(cell.IsAlive);
        }

        [Fact]
        public void LiveCell_WithOneAliveNeighbor_Dies()
        {
            Cell cell = new Cell { IsAlive = true };

            cell.neighbors.Add(new Cell { IsAlive = true });

            cell.DetermineNextLiveState();
            cell.Advance();

            Assert.False(cell.IsAlive);
        }

        [Fact]
        public void LiveCell_WithFourAliveNeighbors_Dies()
        {
            Cell cell = new Cell { IsAlive = true };

            for (int i = 0; i < 4; i++)
                cell.neighbors.Add(new Cell { IsAlive = true });

            cell.DetermineNextLiveState();
            cell.Advance();

            Assert.False(cell.IsAlive);
        }

        [Fact]
        public void EmptyBoard_AfterAdvance_RemainsEmpty()
        {
            Board board = new Board(10, 10, 1, 0);

            board.Advance();

            Assert.Equal(0, board.CountAliveCells());
        }

        [Fact]
        public void SingleLiveCell_AfterAdvance_Dies()
        {
            Board board = new Board(10, 10, 1, 0);

            board.Cells[5, 5].IsAlive = true;
            board.Advance();

            Assert.Equal(0, board.CountAliveCells());
        }

        [Fact]
        public void BlockPattern_RemainsStable()
        {
            Board board = new Board(10, 10, 1, 0);

            board.Cells[4, 4].IsAlive = true;
            board.Cells[4, 5].IsAlive = true;
            board.Cells[5, 4].IsAlive = true;
            board.Cells[5, 5].IsAlive = true;

            board.Advance();

            Assert.True(board.Cells[4, 4].IsAlive);
            Assert.True(board.Cells[4, 5].IsAlive);
            Assert.True(board.Cells[5, 4].IsAlive);
            Assert.True(board.Cells[5, 5].IsAlive);
            Assert.Equal(4, board.CountAliveCells());
        }

        [Fact]
        public void BlinkerPattern_ChangesAfterOneGeneration()
        {
            Board board = new Board(10, 10, 1, 0);

            board.Cells[4, 5].IsAlive = true;
            board.Cells[5, 5].IsAlive = true;
            board.Cells[6, 5].IsAlive = true;

            board.Advance();

            Assert.True(board.Cells[5, 4].IsAlive);
            Assert.True(board.Cells[5, 5].IsAlive);
            Assert.True(board.Cells[5, 6].IsAlive);
            Assert.Equal(3, board.CountAliveCells());
        }

        [Fact]
        public void BlinkerPattern_ReturnsAfterTwoGenerations()
        {
            Board board = new Board(10, 10, 1, 0);

            board.Cells[4, 5].IsAlive = true;
            board.Cells[5, 5].IsAlive = true;
            board.Cells[6, 5].IsAlive = true;

            board.Advance();
            board.Advance();

            Assert.True(board.Cells[4, 5].IsAlive);
            Assert.True(board.Cells[5, 5].IsAlive);
            Assert.True(board.Cells[6, 5].IsAlive);
            Assert.Equal(3, board.CountAliveCells());
        }

        [Fact]
        public void SaveToFile_CreatesFile()
        {
            Board board = new Board(10, 10, 1, 0);
            string path = "test_save.txt";

            board.Cells[1, 1].IsAlive = true;
            board.SaveToFile(path);

            Assert.True(File.Exists(path));

            File.Delete(path);
        }

        [Fact]
        public void LoadFromFile_LoadsAliveCells()
        {
            string path = "test_load.txt";
            File.WriteAllLines(path, new[]
            {
                "..........",
                ".*........",
                "..........",
                "..........",
                "..........",
                "..........",
                "..........",
                "..........",
                "..........",
                ".........."
            });

            Board board = new Board(10, 10, 1, 0);
            board.LoadFromFile(path);

            Assert.True(board.Cells[1, 1].IsAlive);
            Assert.Equal(1, board.CountAliveCells());

            File.Delete(path);
        }
    }
}