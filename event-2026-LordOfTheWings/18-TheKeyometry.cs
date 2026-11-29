#!/usr/bin/env dotnet
#:include ../generic/Test.cs

// https://everybody.codes/event/2026/quests/18
Test.Run((notes, part, expected) => {
    var stacks = notes.Split(Environment.NewLine).Select(Stack.From).ToArray();
    // Log(stacks);
    int material = CastKey(stacks);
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

int CastKey(Stack[] stacks) {
    (int i, int value) maxSquares = (-1, -1);
    for (var i = 0; i < stacks.Length; i++) {
        var stack = stacks[i];
        if (maxSquares.i == -1 || stack.Squares > maxSquares.value) {
            maxSquares = (i, stack.Squares);
        }
    }
    var result = 0;
    for (var i = 0;;) {
        var current = stacks[i];
        result += current.Squares;
        Test.Log((result, "current", current.Column));
        if (i + 1 >= stacks.Length) {
            break;
        }
        if (i < maxSquares.i) {
            var nextHigher = current;
            for (int j = i + 1; j < stacks.Length; j++) {
                var stack = stacks[j];
                if (stack.Squares > nextHigher.Squares) {
                    nextHigher = stack;
                    i = j;
                    break;
                }
            }
            int times = nextHigher.Column - current.Column - 1;
            result += current.Squares * times;
            Test.Log((result, "next higher", nextHigher.Column), 1);
        } else {
            var nextHighest = stacks[++i];
            for (int j = i + 1; j < stacks.Length; j++) {
                var stack = stacks[j];
                if (stack.Squares > nextHighest.Squares) {
                    nextHighest = stack;
                    i = j;
                }
            }
            int times = nextHighest.Column - current.Column - 1;
            result += nextHighest.Squares * times;
            Test.Log((result, "next highest", nextHighest.Column), 1);
        }
    }
    return result;
}

readonly record struct Stack(int Column, int Squares) {
    public static Stack From(string stack) {
        int[] pair = [.. stack.Split(' ').Select(it => it.Split('=').Last()).Select(int.Parse)];
        return new Stack(pair.First(), pair.Last());
    }
}
