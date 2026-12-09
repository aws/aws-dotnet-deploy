// Copyright Amazon.com, Inc. or its affiliates. All Rights Reserved.
// SPDX-License-Identifier: Apache-2.0

using System.Threading.Tasks;
using Amazon.CloudFormation;
using AWS.Deploy.CLI.IntegrationTests.Helpers;
using Xunit;

namespace AWS.Deploy.CLI.IntegrationTests
{
    /// <summary>
    /// Base class for tests that deploy an application with the CLI.
    /// Each deployment is in its own test class so xUnit can run them in parallel.
    /// </summary>
    public abstract class DeploymentTestBase : IAsyncLifetime
    {
        protected readonly CloudFormationHelper _cloudFormationHelper = new(new AmazonCloudFormationClient());
        protected string? _stackName;

        public Task InitializeAsync() => Task.CompletedTask;

        public async Task DisposeAsync()
        {
            if (!string.IsNullOrEmpty(_stackName) && !await _cloudFormationHelper.IsStackDeleted(_stackName))
            {
                await _cloudFormationHelper.DeleteStack(_stackName);
            }
        }
    }
}
