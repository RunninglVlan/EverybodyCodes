#!/usr/bin/env dotnet
#:include ../generic/Test.cs
#:include ../generic/Pathfinding.cs
#:include ../generic/Geometry.cs

using System.Diagnostics;

// https://everybody.codes/event/2026/quests/17
Test.Run((notes, part, expected) => {
    var grid = new Grid();
    grid.Read(notes);
    int steps = grid.PathToTarget();
    Assert.ActualEqualsExpected(steps, expected);
});

class Grid {
    readonly Point start = Point.ZERO;
    Point end;
    readonly HashSet<Point> walkableCells = [];

    public void Read(string grid) {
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
}
