#!/usr/bin/env dotnet
#:include ../generic/Test.cs
#:include ../generic/Pathfinding.cs
#:include ../generic/Geometry.cs

using System.Diagnostics;

// https://everybody.codes/event/2026/quests/17
Test.Run((notes, part, expected) => {
    var grid = new Grid();
    grid.Read(notes);
    int steps = part == 1 ? grid.PathToTarget() : grid.PathToTargetAndBack();
    Assert.ActualEqualsExpected(steps, expected);
});

class Grid {
    readonly Point start = Point.ZERO;
    Point end;
    readonly HashSet<Point> walkableCells = [];

    public void Read(string grid) {
        Console.Clear();
        Test.Log(grid, color: ConsoleColor.Gray);
        string[] rows = grid.Split(Environment.NewLine);
        int width = rows[0].Length, height = rows.Length;
        for (var y = 0; y < height; y++) {
            for (var x = 0; x < width; x++) {
                if (rows[y][x] != '#') {
                    continue;
                }
                walkableCells.Add(new Point(x, y));
            }
        }
        end = new Point(width - 1, height - 1);
    }

    public int PathToTarget() {
        var path = Pathfinding<Point>.Shortest(start, end, Next);
        return path?.Count - 1 ?? throw new UnreachableException();

        IEnumerable<Point> Next(Point current) {
            return Point.Directions4.Select(it => current + it).Where(it => walkableCells.Contains(it));
        }
    }

    public int PathToTargetAndBack() {
        (Point point, Point direction) current = (start, Screen.DOWN);
        var target = (start, Screen.LEFT);
        var steps = 4;
        Log(current, steps);
        while (current != target) {
            bool canGoForward = walkableCells.Contains(current.point + current.direction);
            var directionRight = Screen.TurnRight(current.direction);
            bool canGoRight = walkableCells.Contains(current.point + directionRight);
            if (canGoRight) {
                current.point += directionRight;
                current.direction = directionRight;
                steps++;
            } else if (!canGoForward) {
                current.direction = Screen.TurnLeft(current.direction);
            } else {
                current.point += current.direction;
                steps++;
            }
            Log(current, steps);
            // Test.Step();
        }
        return steps;
    }

    void Log((Point point, Point direction) current, int steps) {
        return;
        Console.CursorTop = current.point.Y;
        Console.CursorLeft = current.point.X;
        Console.ForegroundColor = ConsoleColor.Red;
        Console.Write(Screen.ToChar(current.direction));
        Console.CursorTop = end.Y + 1;
        Console.CursorLeft = 0;
        Test.Log($"steps: {steps}");
    }
}
