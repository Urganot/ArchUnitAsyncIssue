namespace ArchUnitAsyncIssue.Tests;

using System;
using System.Linq;
using ArchUnitNET.Domain;
using ArchUnitNET.Loader;
using ArchUnitNET.xUnit;
using FluentAssertions;
using Xunit;
using static ArchUnitNET.Fluent.ArchRuleDefinition;

public class ArchUnitTest
{
    private static readonly Architecture architecture =
        new ArchLoader().LoadAssemblies(
                typeof(ArchUnitTest).Assembly,
                typeof(ArchUnitAsyncIssue.DemoClass).Assembly,
                typeof(DateTime).Assembly
            )
            .Build();


    [Fact]
    public void NameSpace_UsageCheck_NoDateTimeNowForGettingTimestamps()
    {
        var dateTimeNowGetMethodName = typeof(DateTime).GetProperty(nameof(DateTime.Now))?.GetGetMethod()?.Name;
        dateTimeNowGetMethodName.Should().NotBeNull();

        var methods = MethodMembers()
            .That()
            .AreDeclaredIn(typeof(DateTime))
            .And()
            .HaveFullNameContaining(dateTimeNowGetMethodName);

        var types = Types().That().DoNotResideInNamespace(typeof(DateTime).Namespace).And().DoNotHaveFullName(typeof(ArchUnitTest).FullName);

        var rule = MethodMembers()
            .That()
            .AreDeclaredIn(types)
            .Should()
            .NotCallAny(methods);

        rule.Check(architecture);
    }
}