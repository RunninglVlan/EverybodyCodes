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
        var source = new Move(start, Screen.DOWN);
        var target = new Move(end, Screen.RIGHT);
        return FollowRightEdge(source, target) + FollowRightEdge(target, source);
    }

    int FollowRightEdge(Move current, Move target) {
        var steps = 2;
        Log(current, steps);
        while (current != target) {
            bool canGoForward = walkableCells.Contains(current.Point + current.Direction);
            var directionRight = Screen.TurnRight(current.Direction);
            bool canGoRight = walkableCells.Contains(current.Point + directionRight);
            if (canGoRight) {
                current = new Move(current.Point + directionRight, directionRight);
                steps++;
            } else if (!canGoForward) {
                current = current with { Direction = Screen.TurnLeft(current.Direction) };
            } else {
                current = current with { Point = current.Point + current.Direction };
                steps++;
            }
            Log(current, steps);
        }
        return steps;
    }

    void Log(Move current, int steps) {
        return;
        Console.CursorTop = current.Point.Y;
        Console.CursorLeft = current.Point.X;
        Console.ForegroundColor = ConsoleColor.Red;
        Console.Write(Screen.ToChar(current.Direction));
        Console.CursorTop = end.Y + 1;
        Console.CursorLeft = 0;
        Test.Log($"steps: {steps}");
    }
}

readonly record struct Move(Point Point, Point Direction);
