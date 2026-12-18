// Copyright Amazon.com, Inc. or its affiliates. All Rights Reserved.
// SPDX-License-Identifier: Apache-2.0

using System;
using System.IO;
using System.Threading.Tasks;
using Xunit;

namespace AWS.Deploy.ServerMode.Client.UnitTests
{
    public class CommandLineWrapperTests : IDisposable
    {
        private readonly string _tempDirectory;

        public CommandLineWrapperTests()
        {
            _tempDirectory = Path.Combine(Path.GetTempPath(), "CommandLineWrapperTests_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_tempDirectory);
        }

        public void Dispose()
        {
            if (Directory.Exists(_tempDirectory))
                Directory.Delete(_tempDirectory, true);
        }

        [Fact]
        public async Task RunExecutable_DoesNotInvokeShell()
        {
            if (OperatingSystem.IsWindows())
                return;

            // Arrange
            var marker = Path.Combine(_tempDirectory, "marker");
            var scriptDirectory = Path.Combine(_tempDirectory, $"dir with space $(touch${{IFS}}{marker})");
            Directory.CreateDirectory(scriptDirectory);
            var script = Path.Combine(scriptDirectory, "tool");
            File.WriteAllText(script, "#!/bin/sh\necho \"argv: $@\"\n");
            File.SetUnixFileMode(script, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);

            // Act
            var result = await new CommandLineWrapper(false).RunExecutable(script, "server-mode --port 5 --parent-pid 7", "stdin-line");

            // Assert
            Assert.Equal(0, result.ExitCode);
            Assert.Contains("argv: server-mode --port 5 --parent-pid 7", result.StandardOut);
            Assert.False(File.Exists(marker));
        }
    }
}
