// Copyright Amazon.com, Inc. or its affiliates. All Rights Reserved.
// SPDX-License-Identifier: Apache-2.0

using System;
using System.IO;
using AWS.Deploy.ServerMode.Client.Utilities;
using Xunit;

namespace AWS.Deploy.ServerMode.Client.UnitTests
{
    public class PathUtilitiesTests : IClassFixture<PathUtilitiesTests.ToolDirectory>
    {
        public class ToolDirectory : IDisposable
        {
            public string Root { get; } = Path.Combine(Path.GetTempPath(), "PathUtilitiesTests_" + Guid.NewGuid().ToString("N"));
            public string QuotedDirectoryTool { get; }

            public ToolDirectory()
            {
                QuotedDirectoryTool = Path.Combine(Root, "Program Files (x86)", "O'Brien", "tool");
                Directory.CreateDirectory(Path.GetDirectoryName(QuotedDirectoryTool)!);
                File.WriteAllText(Path.Combine(Root, "tool"), string.Empty);
                File.WriteAllText(QuotedDirectoryTool, string.Empty);
            }

            public void Dispose() => Directory.Delete(Root, true);
        }

        private readonly ToolDirectory _tools;

        public PathUtilitiesTests(ToolDirectory tools) => _tools = tools;

        [Theory]
        [InlineData("$")]
        [InlineData("`")]
        [InlineData(";")]
        [InlineData("|")]
        [InlineData("<")]
        [InlineData(">")]
        [InlineData("&")]
        [InlineData("\"")]
        [InlineData("%")]
        [InlineData("\n")]
        [InlineData("\r")]
        public void IsDeployToolPathValid_RejectsShellMetacharacters(string metacharacter)
        {
            // The path resolves to an existing file, so only the character check can reject it.
            var path = Path.Combine(_tools.Root, $"a{metacharacter}b", "..", "tool");

            Assert.True(File.Exists(path));
            Assert.False(PathUtilities.IsDeployToolPathValid(path));
        }

        [Fact]
        public void IsDeployToolPathValid_AcceptsSpacesParenthesesAndApostrophes()
        {
            Assert.True(PathUtilities.IsDeployToolPathValid(_tools.QuotedDirectoryTool));
        }
    }
}
