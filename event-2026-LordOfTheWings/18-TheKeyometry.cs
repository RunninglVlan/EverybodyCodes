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
    int highest;

    public void Read(string notes) {
        stacks = [.. notes.Split(Environment.NewLine).Select(Stack.From)];
        int maxSquares = stacks.Max(it => it.Squares);
        highest = stacks.Index().Where(it => it.Item.Squares == maxSquares).Select(it => it.Index).Min();
    }

    public long CastKey() {
        long result = 0;
        var l = 0;
        for (int r = stacks.Length - 1; l < r;) {
            result += CastFromLeft(ref l, r);
            result += CastFromRight(ref r, l);
        }
        return result + stacks[l].SquaresTotal;
    }

    long CastFromLeft(ref int l, int r) {
        var current = stacks[l];
        long result = current.SquaresTotal;
        bool higher = l < highest;
        var next = higher ? current : stacks[++l];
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
        long gap = next.LeftColumn - current.RightColumn - 1;
        return result + int.Min(current.Squares, next.Squares) * gap;
    }

    long CastFromRight(ref int r, int l) {
        var current = stacks[r];
        long result = current.SquaresTotal;
        bool higher = r > highest;
        var next = higher ? current : stacks[--r];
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
        long gap = current.LeftColumn - next.RightColumn - 1;
        return result + int.Min(current.Squares, next.Squares) * gap;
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
