// Copyright Amazon.com, Inc. or its affiliates. All Rights Reserved.
// SPDX-License-Identifier: Apache-2.0

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using AWS.Deploy.CLI.Utilities;
using AWS.Deploy.Orchestration;
using AWS.Deploy.Orchestration.Utilities;

namespace AWS.Deploy.CLI.IntegrationTests.Utilities
{
    /// <summary>
    /// CDK bootstrap updates one CloudFormation stack per account and region, and CloudFormation rejects a second bootstrap
    /// while the first is in progress. When the test account's bootstrap stack is out of date, every deployment that starts
    /// with the others tries to update it, so the tests run the bootstrap command one at a time.
    /// </summary>
    public class SerialBootstrapCommandLineWrapper(IOrchestratorInteractiveService interactiveService) : CommandLineWrapper(interactiveService), ICommandLineWrapper
    {
        private static readonly SemaphoreSlim _bootstrapLock = new(1, 1);

        // The parameters are the ones ICommandLineWrapper.Run declares.
        public new async Task Run(
            string command,
            string workingDirectory,
            bool streamOutputToInteractiveService,
            Action<TryRunResult>? onComplete,
            bool redirectIO,
            string? stdin,
            IDictionary<string, string>? environmentVariables,
            bool needAwsCredentials,
            CancellationToken cancellationToken)
        {
            var isBootstrap = command.StartsWith("npx cdk bootstrap");
            if (isBootstrap)
            {
                await _bootstrapLock.WaitAsync(cancellationToken);
            }

            try
            {
                await base.Run(command, workingDirectory, streamOutputToInteractiveService, onComplete, redirectIO, stdin, environmentVariables, needAwsCredentials, cancellationToken);
            }
            finally
            {
                if (isBootstrap)
                {
                    _bootstrapLock.Release();
                }
            }
        }
    }
}
