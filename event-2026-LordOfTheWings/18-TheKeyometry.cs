#!/usr/bin/env dotnet
#:include ../generic/Test.cs

Test.LogEnabled = false;
// https://everybody.codes/event/2026/quests/18
Test.Run((notes, _, expected) => {
    var stacks = notes.Split(Environment.NewLine).Select(Stack.From).ToArray();
    long material = CastKey(stacks);
    Assert.ActualEqualsExpected(material, expected);
});
return;

long CastKey(Stack[] stacks) {
    int maxSquares = stacks.Max(it => it.Squares);
    int highest = stacks.Index().Where(it => it.Item.Squares == maxSquares).Select(it => it.Index).Min();
    long result = 0;
    for (int l = 0, r = stacks.Length - 1;;) {
        var left = stacks[l];
        result += left.Squares * left.Width;
        Test.Log((result, "left current", left.LeftColumn));
        if (l >= r) {
            break;
        }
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
        long times = next.LeftColumn - left.RightColumn - 1;
        int min = int.Min(left.Squares, next.Squares);
        result += min * times;
        Test.Log((result, "left next", higher ? "higher" : "highest", next.LeftColumn), 1);
        // Test.Step();

        var right = stacks[r];
        result += right.Squares * right.Width;
        Test.Log((result, "right current", right.RightColumn));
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
        times = right.LeftColumn - next.RightColumn - 1;
        min = int.Min(right.Squares, next.Squares);
        result += min * times;
        Test.Log((result, "right next", higher ? "higher" : "highest", next.RightColumn), 1);
        // Test.Step();
    }
    return result;
}

readonly record struct Stack(int LeftColumn, int RightColumn, int Squares) {
    public long Width => RightColumn - LeftColumn + 1;

    public static Stack From(string stack) {
        int[] pair = [.. stack.Split(' ').Select(it => it.Split('=').Last()).Select(int.Parse)];
        int width = pair.Length > 2 ? pair[2] : 1;
        int leftColumn = pair[0];
        return new Stack(leftColumn, leftColumn + width - 1, pair[1]);
    }
}
