#!/usr/bin/env dotnet
#:include ../generic/Test.cs

Test.LogEnabled = false;
// https://everybody.codes/event/2026/quests/18
Test.Run((notes, _, expected) => {
    var stacks = notes.Split(Environment.NewLine).SelectMany(Stack.From).ToArray();
    // Log(stacks);
    long material = CastKey(stacks);
    Assert.ActualEqualsExpected(material, expected);
});
return;

void Log(Stack[] stacks) {
    Console.Clear();
    int height = stacks.Max(it => it.Squares) + 1;
    foreach (var stack in stacks) {
        Console.CursorLeft = stack.Column;
        for (int row = height - stack.Squares; row < height; row++) {
            Console.CursorTop = row;
            Console.Write('#');
            Console.CursorLeft--;
        }
        Console.CursorTop = height;
        var number = stack.Column.ToString();
        foreach (char c in number) {
            Console.Write(c);
            Console.CursorLeft--;
            Console.CursorTop++;
        }
    }
    Console.CursorLeft = 0;
}

long CastKey(Stack[] stacks) {
    int maxSquares = stacks.Max(it => it.Squares);
    int[] highestStacks = [.. stacks.Index().Where(it => it.Item.Squares == maxSquares).Select(it => it.Index)];
    (int min, int max) highest = (highestStacks.Min(), highestStacks.Max());
    long result = 0;
    for (int l = 0, r = stacks.Length - 1;;) {
        var current = stacks[l];
        result += current.Squares;
        // Test.Log((l, r, ((float)(l + stacks.Length - 1 - r) / stacks.Length * 100).ToString("F"), result));
        // Test.Log((result, "left current", current.Column));
        if (l >= r) {
            break;
        }
        bool higher = l < highest.min;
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
        long times = next.Column - current.Column - 1;
        int min = int.Min(current.Squares, next.Squares);
        result += min * times;
        //Test.Log((result, "left next", higher ? "higher" : "highest", next.Column), 1);
        // Test.Step();

        current = stacks[r];
        result += current.Squares;
        //Test.Log((result, "right current", current.Column));
        higher = r > highest.max;
        next = higher ? current : stacks[--r];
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
