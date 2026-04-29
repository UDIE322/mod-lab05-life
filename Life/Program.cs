using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Text.Json;
using ScottPlot;
using System.Globalization;

namespace cli_life
{
    public class AppSettings
    {
        public int Width { get; set; } = 50;
        public int Height { get; set; } = 20;
        public int CellSize { get; set; } = 1;
        public double LiveDensity { get; set; } = 0.3;
        public int DelayMs { get; set; } = 300;
        public string SaveFile { get; set; } = "save.txt";
        public string LoadFile { get; set; } = "";
    }

    public class Cell
    {
        public bool IsAlive;
        public readonly List<Cell> neighbors = new List<Cell>();
        private bool IsAliveNext;
        public void DetermineNextLiveState()
        {
            int liveNeighbors = neighbors.Where(x => x.IsAlive).Count();
            if (IsAlive)
                IsAliveNext = liveNeighbors == 2 || liveNeighbors == 3;
            else
                IsAliveNext = liveNeighbors == 3;
        }
        public void Advance()
        {
            IsAlive = IsAliveNext;
        }
    }
    public class Board
    {
        public readonly Cell[,] Cells;
        public readonly int CellSize;

        public int Columns { get { return Cells.GetLength(0); } }
        public int Rows { get { return Cells.GetLength(1); } }
        public int Width { get { return Columns * CellSize; } }
        public int Height { get { return Rows * CellSize; } }

        public Board(int width, int height, int cellSize, double liveDensity = .1)
        {
            CellSize = cellSize;

            Cells = new Cell[width / cellSize, height / cellSize];
            for (int x = 0; x < Columns; x++)
                for (int y = 0; y < Rows; y++)
                    Cells[x, y] = new Cell();

            ConnectNeighbors();
            Randomize(liveDensity);
        }

        public int CountFigureFromFile(string path)
        {
            string[] lines = File.ReadAllLines(path)
                .Where(line => !string.IsNullOrWhiteSpace(line))
                .ToArray();

            int figureWidth = lines.Max(line => line.Length);
            int figureHeight = lines.Length;

            bool[,] pattern = new bool[figureWidth, figureHeight];

            for (int y = 0; y < figureHeight; y++)
            {
                for (int x = 0; x < lines[y].Length; x++)
                {
                    pattern[x, y] = lines[y][x] == '*';
                }
            }

            int count = 0;

            for (int boardY = 0; boardY <= Rows - figureHeight; boardY++)
            {
                for (int boardX = 0; boardX <= Columns - figureWidth; boardX++)
                {
                    if (MatchesPattern(boardX, boardY, pattern, figureWidth, figureHeight))
                        count++;
                }
            }

            return count;
        }

        private bool MatchesPattern(int startX, int startY, bool[,] pattern, int patternWidth, int patternHeight)
        {
            for (int y = 0; y < patternHeight; y++)
            {
                for (int x = 0; x < patternWidth; x++)
                {
                    if (Cells[startX + x, startY + y].IsAlive != pattern[x, y])
                        return false;
                }
            }

            return true;
        }

        public int CountAliveCells()
        {
            int count = 0;

            foreach (var cell in Cells)
                if (cell.IsAlive)
                    count++;

            return count;
        }

        readonly Random rand = new Random();
        public void Randomize(double liveDensity)
        {
            foreach (var cell in Cells)
                cell.IsAlive = rand.NextDouble() < liveDensity;
        }

        public void Advance()
        {
            foreach (var cell in Cells)
                cell.DetermineNextLiveState();
            foreach (var cell in Cells)
                cell.Advance();
        }

        public void SaveToFile(string path)
        {
            using StreamWriter writer = new StreamWriter(path);

            for (int y = 0; y < Rows; y++)
            {
                for (int x = 0; x < Columns; x++)
                    writer.Write(Cells[x, y].IsAlive ? '*' : '.');

                writer.WriteLine();
            }
        }

        public void LoadFromFile(string path)
        {
            string[] lines = File.ReadAllLines(path);

            for (int y = 0; y < Rows && y < lines.Length; y++)
            {
                for (int x = 0; x < Columns && x < lines[y].Length; x++)
                {
                    Cells[x, y].IsAlive = lines[y][x] == '*';
                }
            }
        }

        private void ConnectNeighbors()
        {
            for (int x = 0; x < Columns; x++)
            {
                for (int y = 0; y < Rows; y++)
                {
                    int xL = (x > 0) ? x - 1 : Columns - 1;
                    int xR = (x < Columns - 1) ? x + 1 : 0;

                    int yT = (y > 0) ? y - 1 : Rows - 1;
                    int yB = (y < Rows - 1) ? y + 1 : 0;

                    Cells[x, y].neighbors.Add(Cells[xL, yT]);
                    Cells[x, y].neighbors.Add(Cells[x, yT]);
                    Cells[x, y].neighbors.Add(Cells[xR, yT]);
                    Cells[x, y].neighbors.Add(Cells[xL, y]);
                    Cells[x, y].neighbors.Add(Cells[xR, y]);
                    Cells[x, y].neighbors.Add(Cells[xL, yB]);
                    Cells[x, y].neighbors.Add(Cells[x, yB]);
                    Cells[x, y].neighbors.Add(Cells[xR, yB]);
                }
            }
        }
    }
    class Program
    {
        static Board board;
        static AppSettings settings;

        public static int FindStableGeneration(double density)
        {
            Board testBoard = new Board(
                width: settings.Width,
                height: settings.Height,
                cellSize: settings.CellSize,
                liveDensity: density
            );

            int previousAlive = testBoard.CountAliveCells();
            int stableCount = 0;

            for (int generation = 1; generation <= 1000; generation++)
            {
                testBoard.Advance();

                int currentAlive = testBoard.CountAliveCells();

                if (currentAlive == previousAlive)
                    stableCount++;
                else
                    stableCount = 0;

                if (stableCount >= 10)
                    return generation;

                previousAlive = currentAlive;
            }

            return 1000;
        }

        static void CountFigures()
        {
            string projectDir = Path.GetFullPath(
                Path.Combine(AppContext.BaseDirectory, "..", "..", "..")
            );

            string figuresDir = Path.Combine(projectDir, "figures");

            if (!Directory.Exists(figuresDir))
            {
                Console.WriteLine($"Папка figures не найдена: {figuresDir}");
                Console.ReadKey();
                return;
            }

            string[] files = Directory.GetFiles(figuresDir, "*.txt");

            Console.Clear();
            Console.WriteLine("Количество найденных фигур:");
            Console.WriteLine();

            foreach (string file in files)
            {
                int count = board.CountFigureFromFile(file);
                string name = Path.GetFileNameWithoutExtension(file);

                Console.WriteLine($"{name}: {count}");
            }

            Console.ReadKey();
        }

        static void RunExperiment()
        {
            string root = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", ".."));
            string dataPath = Path.Combine(root, "Data", "data.txt");

            Directory.CreateDirectory(Path.GetDirectoryName(dataPath)!);

            double[] densities = { 0.1, 0.2, 0.3, 0.4, 0.5, 0.6, 0.7, 0.8, 0.9 };
            int attempts = 10;

            using StreamWriter writer = new StreamWriter(dataPath);
            writer.WriteLine("Density,AverageGeneration");

            foreach (double density in densities)
            {
                int sum = 0;

                for (int i = 0; i < attempts; i++)
                    sum += FindStableGeneration(density);

                double average = (double)sum / attempts;

                writer.WriteLine($"{density.ToString(CultureInfo.InvariantCulture)},{average.ToString(CultureInfo.InvariantCulture)}");
            }

            Console.WriteLine($"Data saved to {dataPath}");
            Console.ReadKey();
        }

        static AppSettings LoadSettings()
        {
            string path = Path.Combine(AppContext.BaseDirectory, "..", "..", "..","settings.json");

            path = Path.GetFullPath(path);

            if (!File.Exists(path))
            {
                var defaultSettings = new AppSettings();

                string json = JsonSerializer.Serialize(defaultSettings, new JsonSerializerOptions
                {
                    WriteIndented = true
                });

                File.WriteAllText(path, json);
                return defaultSettings;
            }

            string text = File.ReadAllText(path);
            return JsonSerializer.Deserialize<AppSettings>(text) ?? new AppSettings();
        }

        static private void Reset()
        {
            settings = LoadSettings();

            board = new Board(
                width: settings.Width,
                height: settings.Height,
                cellSize: settings.CellSize,
                liveDensity: settings.LiveDensity
            );

            if (string.IsNullOrWhiteSpace(settings.LoadFile))
                return;

            string projectDir = Path.GetFullPath(
                Path.Combine(AppContext.BaseDirectory, "..", "..", "..")
            );

            string loadPath = Path.Combine(projectDir, settings.LoadFile);

            if (File.Exists(loadPath))
            {
                foreach (var cell in board.Cells)
                    cell.IsAlive = false;

                board.LoadFromFile(loadPath);
            }
            else
            {
                Console.WriteLine($"Файл не найден: {loadPath}");
                Console.ReadKey();
            }
        }
        static void Render()
        {
            for (int row = 0; row < board.Rows; row++)
            {
                for (int col = 0; col < board.Columns; col++)
                {
                    var cell = board.Cells[col, row];
                    if (cell.IsAlive)
                    {
                        Console.Write('*');
                    }
                    else
                    {
                        Console.Write(' ');
                    }
                }
                Console.Write('\n');
            }
        }

        static void CreatePlot()
        {
            string root = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", ".."));
            string dataPath = Path.Combine(root, "Data", "data.txt");
            string plotPath = Path.Combine(root, "Data", "plot.png");

            if (!File.Exists(dataPath))
            {
                Console.WriteLine("Сначала запусти эксперимент: E");
                Console.ReadKey();
                return;
            }

            string[] lines = File.ReadAllLines(dataPath).Skip(1).ToArray();

            double[] densities = new double[lines.Length];
            double[] generations = new double[lines.Length];

            for (int i = 0; i < lines.Length; i++)
            {
                string[] parts = lines[i].Split(',');

                densities[i] = double.Parse(parts[0], CultureInfo.InvariantCulture);
                generations[i] = double.Parse(parts[1], CultureInfo.InvariantCulture);
            }

            var plt = new ScottPlot.Plot();

            plt.Add.Scatter(densities, generations);

            plt.Title("Переход в стабильное состояние");
            plt.XLabel("Плотность случайного заполнения");
            plt.YLabel("Среднее число поколений до стабильности");

            plt.SavePng(plotPath, 1200, 800);

            Console.WriteLine($"Plot saved to {plotPath}");
            Console.ReadKey();
        }

        static void Main(string[] args)
        {
            Reset();

            while (true)
            {
                Console.Clear();
                Render();

                Console.WriteLine();
                Console.WriteLine("S - save | Q - quit | E - experiment | P - plot | F - figures");

                if (Console.KeyAvailable)
                {
                    ConsoleKey key = Console.ReadKey(true).Key;

                    if (key == ConsoleKey.S)
                    {
                        string projectDir = Path.GetFullPath(
                            Path.Combine(AppContext.BaseDirectory, "..", "..", "..")
                        );

                        string savePath = Path.Combine(projectDir, settings.SaveFile);

                        Directory.CreateDirectory(Path.GetDirectoryName(savePath)!);

                        board.SaveToFile(savePath);

                        Console.WriteLine($"Saved to {savePath}");
                        Thread.Sleep(700);
                    }

                    if (key == ConsoleKey.E)
                    {
                        RunExperiment();
                        Console.WriteLine("Experiment saved to Data/data.txt");
                        Thread.Sleep(1000);
                    }

                    if (key == ConsoleKey.P)
                    {
                        CreatePlot();
                        Console.WriteLine("Plot saved to Data/plot.png");
                        Thread.Sleep(1000);
                    }

                    if (key == ConsoleKey.F)
                    {
                        CountFigures();
                    }

                    if (key == ConsoleKey.Q)
                        break;
                }

                board.Advance();
                Thread.Sleep(settings.DelayMs);
            }
        }
    }
}