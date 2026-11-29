#!/usr/bin/env dotnet
#:include ../generic/Test.cs

Test.LogEnabled = false;
// https://everybody.codes/event/2026/quests/18
Test.Run((notes, part, expected) => {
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
    int highest = stacks.Index().MaxBy(it => it.Item.Squares).Index;
    long result = 0;
    for (var l = 0;;) {
        var current = stacks[l];
        result += current.Squares;
        Test.Log((result, "current", current.Column));
        if (l + 1 >= stacks.Length) {
            break;
        }
        bool higher = l < highest;
        var next = higher ? current : stacks[++l];
        for (int i = l + 1; i < stacks.Length; i++) {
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
        Test.Log((result, "next", higher ? "higher" : "highest", next.Column), 1);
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
