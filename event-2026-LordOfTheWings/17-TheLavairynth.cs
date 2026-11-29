#!/usr/bin/env dotnet
#:include ../generic/Test.cs
#:include ../generic/Pathfinding.cs
#:include ../generic/Geometry.cs

using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;

// https://everybody.codes/event/2026/quests/17
Test.Run((notes, part, expected) => {
    var grid = new Grid();
    grid.Read(notes);
    int steps = part == 1 ? grid.ShortestPath() : grid.PathFollowingEdge(part);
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

    public int ShortestPath() {
        var path = Pathfinding<Point>.Shortest(start, end, Next);
        return path?.Count - 1 ?? throw new UnreachableException();

        IEnumerable<Point> Next(Point current) {
            return Point.Directions4.Select(it => current + it).Where(it => walkableCells.Contains(it));
        }
    }

    [SuppressMessage("ReSharper", "ConvertIfStatementToReturnStatement")]
    public int PathFollowingEdge(int part) {
        var source = new Move(start, Screen.DOWN);
        var target = new Move(end, Screen.RIGHT);
        int targetSteps = FollowRightEdge(source, target);
        int sourceSteps = FollowRightEdge(target, source);
        bool loop = part == 2;
        bool shortestToTarget = part == 3;
        if (loop) {
            return targetSteps + sourceSteps;
        }
        if (shortestToTarget) {
            return int.Min(targetSteps, sourceSteps);
        }
        throw new UnreachableException();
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
