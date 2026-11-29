#!/usr/bin/env dotnet
#:include ../generic/Test.cs

// Test.Until = "Part III";
// https://everybody.codes/event/2026/quests/18
Test.Run((notes, _, expected) => {
    var stacks = notes.Split(Environment.NewLine).SelectMany(Stack.From).ToArray();
    // Log(stacks);
    long material = CastKey(stacks);
    Assert.ActualEqualsExpected(material, expected);
});
return;

long CastKey(Stack[] stacks) {
    (bool left, bool right) reachedMax = (false, false);
    int maxSquares = stacks.Max(it => it.Squares);
    Test.Log(("max", maxSquares));
    long result = 0;
    for (int l = 0, r = stacks.Length - 1;;) {
        var current = stacks[l];
        result += current.Squares;
        // Test.Log((l, r, ((float)(l + stacks.Length - 1 - r) / stacks.Length * 100).ToString("F"), result));
        //Test.Log((result, "left current", current.Column, current.Squares, l));
        if (l >= r) {
            break;
        }
        bool higher = current.Squares < maxSquares;
        if (!reachedMax.left && !higher) {
            reachedMax.left = true;
        }
        var next = higher && !reachedMax.left ? current : stacks[++l];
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
        long times = next.Column - current.Column - 1;
        int min = int.Min(current.Squares, next.Squares);
        result += min * times;
        //Test.Log((result, "left next", higher ? "higher" : "highest", next.Column, next.Squares, l), 1);
        // Test.Step();

        current = stacks[r];
        result += current.Squares;
        //Test.Log((result, "right current", current.Column, current.Squares, r));
        higher = current.Squares < maxSquares;
        if (!reachedMax.right && !higher) {
            reachedMax.right = true;
        }
        next = higher && !reachedMax.right ? current : stacks[--r];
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
        times = current.Column - next.Column - 1;
        min = int.Min(current.Squares, next.Squares);
        result += min * times;
        //Test.Log((result, "right next", higher ? "higher" : "highest", next.Column, next.Squares, r), 1);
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
