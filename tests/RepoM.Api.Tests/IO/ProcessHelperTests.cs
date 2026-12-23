namespace RepoM.Api.Tests.IO;

using System.Diagnostics;
using AwesomeAssertions;
using RepoM.Api.IO;
using Xunit;

public class ProcessHelperTests
{
    [Theory]
    [InlineData("code", ProcessWindowStyle.Hidden)]
    [InlineData("\"C:\\Tools\\run.CMD\"", ProcessWindowStyle.Hidden)]
    [InlineData("build.bat", ProcessWindowStyle.Hidden)]
    [InlineData("\"C:\\Projects\\repo\"", ProcessWindowStyle.Normal)]
    [InlineData("C:/Projects/repo/app.sln", ProcessWindowStyle.Normal)]
    [InlineData("app.sln", ProcessWindowStyle.Normal)]
    [InlineData("https://github.com/coenm/RepoM", ProcessWindowStyle.Normal)]
    public void CreateShellStartInfo_ShouldOnlyHideWindowForCommands(string process, ProcessWindowStyle expected)
    {
        // act
        ProcessStartInfo result = ProcessHelper.CreateShellStartInfo(process, string.Empty);

        // assert
        result.WindowStyle.Should().Be(expected);
    }
}
