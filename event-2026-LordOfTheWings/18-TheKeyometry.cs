#!/usr/bin/env dotnet
#:include ../generic/Test.cs

Test.From = "Part II Example";
Test.Until = "Part II";
// https://everybody.codes/event/2026/quests/18
Test.Run((notes, _, expected) => {
    var stacks = notes.Split(Environment.NewLine).SelectMany(Stack.From).ToArray();
    // Log(stacks);
    long material = CastKey(stacks);
    Assert.ActualEqualsExpected(material, expected);
});
return;

long CastKey(Stack[] stacks) {
    int maxSquares = stacks.Max(it => it.Squares);
    int[] highestStacks = [.. stacks.Index().Where(it => it.Item.Squares == maxSquares).Select(it => it.Index)];
    (int min, int max) highest = (highestStacks.Min(), highestStacks.Max());
    long result = 0;
    for (int l = 0, r = stacks.Length - 1;;) {
        var left = stacks[l];
        var right = stacks[r];
        result += left.Squares;
        // Test.Log((l, r, ((float)(l + stacks.Length - 1 - r) / stacks.Length * 100).ToString("F"), result));
        // Test.Log((result, "left current", left.Column));
        if (left.Column >= right.Column) {
            break;
        }
        bool higher = l < highest.min;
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
        long times = next.Column - left.Column - 1;
        int min = int.Min(left.Squares, next.Squares);
        result += min * times;
        //Test.Log((result, "left next", higher ? "higher" : "highest", next.Column), 1);
        // Test.Step();

        result += right.Squares;
        //Test.Log((result, "right current", right.Column));
        higher = r > highest.max;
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
        times = right.Column - next.Column - 1;
        min = int.Min(right.Squares, next.Squares);
        result += min * times;
        //Test.Log((result, "right next", higher ? "higher" : "highest", next.Column), 1);
        // Test.Step();
    }
    return result;
}

readonly record struct Stack(int Column, int Squares) {
    public static IEnumerable<Stack> From(string stack) {
        int[] pair = [.. stack.Split(' ').Select(it => it.Split('=').Last()).Select(int.Parse)];
        int width = pair.Length > 2 ? pair[2] : 1;
        for (var w = 0; w < width; w++) {
            yield return new Stack(pair[0] + w, pair[1]);
        }
    }
}
