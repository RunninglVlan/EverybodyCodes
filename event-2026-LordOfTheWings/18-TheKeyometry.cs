#!/usr/bin/env dotnet
#:include ../generic/Test.cs

// https://everybody.codes/event/2026/quests/18
Test.Run((notes, _, expected) => {
    var stacks = new Stacks();
    stacks.Read(notes);
    long material = stacks.CastKey();
    Assert.ActualEqualsExpected(material, expected);
});

class Stacks {
    Stack[] stacks = null!;

    public void Read(string notes) {
        stacks = [.. notes.Split(Environment.NewLine).Select(Stack.From)];
    }

    public long CastKey() {
        int maxSquares = stacks.Max(it => it.Squares);
        int highest = stacks.Index().Where(it => it.Item.Squares == maxSquares).Select(it => it.Index).Min();
        long result = 0;
        var l = 0;
        for (int r = stacks.Length - 1; l < r;) {
            var left = stacks[l];
            result += left.SquaresTotal;
            bool higher = l < highest;
            var next = higher ? left : stacks[++l];
            for (int i = l + 1; i <= r; i++) {
                var stack = stacks[i];
                if (stack.Squares <= next.Squares) {
                    continue;
                }
                next = stack;
                l = i;
                if (higher) {
                    break;
                }
            }
            long gap = next.LeftColumn - left.RightColumn - 1;
            result += int.Min(left.Squares, next.Squares) * gap;

            var right = stacks[r];
            result += right.SquaresTotal;
            higher = r > highest;
            next = higher ? right : stacks[--r];
            for (int i = r - 1; i >= l; i--) {
                var stack = stacks[i];
                if (stack.Squares <= next.Squares) {
                    continue;
                }
                next = stack;
                r = i;
                if (higher) {
                    break;
                }
            }
            gap = right.LeftColumn - next.RightColumn - 1;
            result += int.Min(right.Squares, next.Squares) * gap;
        }
        return result + stacks[l].SquaresTotal;
    }
}

readonly record struct Stack(int LeftColumn, int RightColumn, int Squares) {
    public long SquaresTotal => Squares * Width;
    long Width => RightColumn - LeftColumn + 1;

    public static Stack From(string stack) {
        int[] pair = [.. stack.Split(' ').Select(it => it.Split('=').Last()).Select(int.Parse)];
        int width = pair.Length > 2 ? pair[2] : 1;
        int leftColumn = pair[0];
        return new Stack(leftColumn, leftColumn + width - 1, pair[1]);
    }
}
