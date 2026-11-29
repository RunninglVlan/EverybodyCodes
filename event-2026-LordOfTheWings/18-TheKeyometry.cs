#!/usr/bin/env dotnet
#:include ../generic/Test.cs

// https://everybody.codes/event/2026/quests/18
Test.Run((notes, part, expected) => {
    foreach (var stack in notes.Split(Environment.NewLine).Select(Stack.From)) {
        Test.Log(stack);
    }
    var material = 0;
    Assert.ActualEqualsExpected(material, expected);
});

readonly record struct Stack(int Column, int Squares) {
    public static Stack From(string stack) {
        int[] pair = [.. stack.Split(' ').Select(it => it.Split('=').Last()).Select(int.Parse)];
        return new Stack(pair.First(), pair.Last());
    }
}
