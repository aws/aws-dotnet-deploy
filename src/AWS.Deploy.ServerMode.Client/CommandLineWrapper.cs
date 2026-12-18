// Copyright Amazon.com, Inc. or its affiliates. All Rights Reserved.\r
// SPDX-License-Identifier: Apache-2.0

using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using AWS.Deploy.ServerMode.Client.Utilities;

namespace AWS.Deploy.ServerMode.Client
{
    public class CommandLineWrapper
    {
        private readonly bool _diagnosticLoggingEnabled;

        public CommandLineWrapper(bool diagnosticLoggingEnabled)
        {
            _diagnosticLoggingEnabled = diagnosticLoggingEnabled;
        }

        public virtual async Task<RunResult> Run(string command, params string[] stdIn)
        {
            var arguments = RuntimeInformation.IsOSPlatform(OSPlatform.Windows) ? $"/c {command}" : $"-c \"{command}\"";

            var processStartInfo = CreateProcessStartInfo(GetSystemShell(), arguments);

            return await RunProcess(processStartInfo, stdIn).ConfigureAwait(false);
        }

        /// <summary>
        /// Starts <paramref name="executablePath"/> directly as the process image, without a system shell.
        /// No shell parses <paramref name="executablePath"/> or <paramref name="arguments"/>,
        /// and <paramref name="arguments"/> is passed to the process as-is.
        /// </summary>
        /// <param name="executablePath">Path of the executable file to start.</param>
        /// <param name="arguments">Command line arguments passed to the process as-is.</param>
        /// <param name="stdIn">Lines written to the standard input of the process.</param>
        /// <returns>The result of the process. If the process cannot be started, <see cref="RunResult.ExitCode"/> is -1 and <see cref="RunResult.StandardError"/> holds the reason.</returns>
        public virtual async Task<RunResult> RunExecutable(string executablePath, string arguments, params string[] stdIn)
        {
            var processStartInfo = CreateProcessStartInfo(executablePath, arguments);

            try
            {
                return await RunProcess(processStartInfo, stdIn).ConfigureAwait(false);
            }
            catch (Win32Exception ex)
            {
                return new RunResult
                {
                    ExitCode = -1,
                    StandardError = ex.Message
                };
            }
        }

        private ProcessStartInfo CreateProcessStartInfo(string fileName, string arguments)
        {
            return new ProcessStartInfo
            {
                FileName = fileName,
                Arguments = arguments,
                UseShellExecute = false, // UseShellExecute must be false in allow redirection of StdIn.
                RedirectStandardInput = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = !_diagnosticLoggingEnabled, // It allows displaying stdout and stderr on the screen.
            };
        }

        private async Task<RunResult> RunProcess(ProcessStartInfo processStartInfo, string[] stdIn)
        {
            var strOutput = new CappedStringBuilder(100);
            var strError = new CappedStringBuilder(50);

            var process = Process.Start(processStartInfo);
            if (process == null)
            {
                throw new InvalidOperationException();
            }

            try
            {
                foreach (var line in stdIn)
                {
                    await process.StandardInput.WriteLineAsync(line).ConfigureAwait(false);
                }
            }
            catch (Exception ex)
            {
                process.Kill();

                return await Task.FromResult(new RunResult
                {
                    ExitCode = -1,
                    StandardError = ex.Message
                }).ConfigureAwait(false);
            }

            process.OutputDataReceived += (sender, e) =>
            {
                strOutput.AppendLine(e.Data);
            };

            process.ErrorDataReceived += (sender, e) =>
            {
                strError.AppendLine(e.Data);
            };
            process.BeginOutputReadLine();
            process.BeginErrorReadLine();

            process.WaitForExit(-1);

            var result = new RunResult
            {
                ExitCode = process.ExitCode,
                StandardError = strError.ToString(),
                StandardOut = strOutput.GetLastLines(5),
            };

            return await Task.FromResult(result).ConfigureAwait(false);
        }

        private string GetSystemShell()
        {
            if (TryGetEnvironmentVariable("COMSPEC", out var comspec))
            {
                return comspec!;
            }

            if (TryGetEnvironmentVariable("SHELL", out var shell))
            {
                return shell!;
            }

            // fallback to defaults
            return RuntimeInformation.IsOSPlatform(OSPlatform.Windows) ? "cmd.exe" : "/bin/sh";
        }

        private bool TryGetEnvironmentVariable(string variable, out string? value)
        {
            value = Environment.GetEnvironmentVariable(variable);
            return !string.IsNullOrEmpty(value);
        }
    }

    public class RunResult
    {
        /// <summary>
        /// Indicates if this command was run successfully.  This checks that
        /// <see cref="StandardError"/> is empty.
        /// </summary>
        public bool Success => string.IsNullOrWhiteSpace(StandardError);

        /// <summary>
        /// Fully read <see cref="Process.StandardOutput"/>
        /// </summary>
        public string StandardOut { get; set; } = string.Empty;

        /// <summary>
        /// Fully read <see cref="Process.StandardError"/>
        /// </summary>
        public string StandardError { get; set; } = string.Empty;

        /// <summary>
        /// Fully read <see cref="Process.ExitCode"/>
        /// </summary>
        public int ExitCode { get; set; }
    }
}
