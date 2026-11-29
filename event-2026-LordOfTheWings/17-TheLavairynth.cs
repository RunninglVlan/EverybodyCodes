#!/usr/bin/env dotnet
#:include ../generic/Test.cs

// https://everybody.codes/event/2026/quests/17
Test.Run((notes, part, expected) => {
    int result = 0;
    Assert.ActualEqualsExpected(result, expected);
});
