// Copyright Amazon.com, Inc. or its affiliates. All Rights Reserved.
// SPDX-License-Identifier: Apache-2.0

using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Amazon.CloudFormation;
using Amazon.CloudWatchLogs;
using Amazon.ECS;
using AWS.Deploy.CLI.Common.UnitTests.IO;
using AWS.Deploy.CLI.Extensions;
using AWS.Deploy.CLI.IntegrationTests.Extensions;
using AWS.Deploy.CLI.IntegrationTests.Helpers;
using AWS.Deploy.CLI.IntegrationTests.Services;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace AWS.Deploy.CLI.IntegrationTests
{
    // xUnit runs the tests of a class one after another. Each deployment below takes around 7 minutes,
    // so each one is in its own class to let them run in parallel.
    public abstract class ConsoleAppTests : DeploymentTestBase
    {
        protected readonly IServiceCollection _serviceCollection;
        protected readonly ECSHelper _ecsHelper;
        protected readonly CloudWatchLogsHelper _cloudWatchLogsHelper;
        protected readonly TestAppManager _testAppManager;

        protected ConsoleAppTests()
        {
            var ecsClient = new AmazonECSClient();
            _ecsHelper = new ECSHelper(ecsClient);

            var cloudWatchLogsClient = new AmazonCloudWatchLogsClient();
            _cloudWatchLogsHelper = new CloudWatchLogsHelper(cloudWatchLogsClient);

            _serviceCollection = new ServiceCollection();

            _serviceCollection.AddCustomServices();
            _serviceCollection.AddTestServices();

            _testAppManager = new TestAppManager();
        }

        protected async Task DeployWithDefaultConfigurations(bool redeploy, params string[] components)
        {
            _stackName = $"{components[1]}{Guid.NewGuid().ToString().Split('-').Last()}";

            InMemoryInteractiveService interactiveService = null!;
            try
            {
                // Deploy
                var deployArgs = new[] { "deploy", "--project-path", _testAppManager.GetProjectPath(Path.Combine(components)), "--application-name", _stackName, "--diagnostics" };
                Assert.Equal(CommandReturnCodes.SUCCESS, await _serviceCollection.RunDeployToolAsync(deployArgs,
                    provider =>
                    {
                        interactiveService = provider.GetRequiredService<InMemoryInteractiveService>();

                        // Arrange input for deploy
                        interactiveService.StdInWriter.Write(Environment.NewLine); // Select default recommendation
                        interactiveService.StdInWriter.Write(Environment.NewLine); // Select default option settings
                        interactiveService.StdInWriter.Flush();
                    }));

                // Verify application is deployed and running
                Assert.Equal(StackStatus.CREATE_COMPLETE, await _cloudFormationHelper.GetStackStatus(_stackName));

                var cluster = await _ecsHelper.GetCluster(_stackName);
                Assert.Equal("ACTIVE", cluster.Status);

                // Verify CloudWatch logs
                var logGroup = await _ecsHelper.GetLogGroup(_stackName);
                await _cloudWatchLogsHelper.WaitUntilLogMessageExists(logGroup, "Hello World!", TimeSpan.FromSeconds(5), TimeSpan.FromMinutes(5));

                var deployStdOut = interactiveService.StdOutReader.ReadAllLines();

                var tempCdkProjectLine = deployStdOut.First(line => line.StartsWith("Saving AWS CDK deployment project to: "));
                var tempCdkProject = tempCdkProjectLine.Split(": ")[1].Trim();
                Assert.False(Directory.Exists(tempCdkProject), $"{tempCdkProject} must not exist.");

            }
            finally
            {
                interactiveService?.ReadStdOutStartToEnd();
            }

            try
            {
                // list
                var listArgs = new[] { "list-deployments", "--diagnostics" };
                Assert.Equal(CommandReturnCodes.SUCCESS, await _serviceCollection.RunDeployToolAsync(listArgs,
                    provider =>
                    {
                        interactiveService = provider.GetRequiredService<InMemoryInteractiveService>();
                    }));

                // Verify stack exists in list of deployments
                var listStdOut = interactiveService.StdOutReader.ReadAllLines().Select(x => x.Split()[0]).ToList();
                Assert.Contains(listStdOut, (deployment) => _stackName.Equals(deployment));
            }
            finally
            {
                interactiveService?.ReadStdOutStartToEnd();
            }

            if (redeploy)
            {
                try
                {
                    // Perform re-deployment
                    var deployArgs = new[] { "deploy", "--project-path", _testAppManager.GetProjectPath(Path.Combine(components)), "--application-name", _stackName, "--diagnostics" };
                    Assert.Equal(CommandReturnCodes.SUCCESS, await _serviceCollection.RunDeployToolAsync(deployArgs,
                        provider =>
                        {
                            interactiveService = provider.GetRequiredService<InMemoryInteractiveService>();

                            // Arrange input for re-deployment
                            interactiveService.StdInWriter.Write(Environment.NewLine); // Select default option settings
                            interactiveService.StdInWriter.Flush();
                        }));
                    Assert.Equal(StackStatus.UPDATE_COMPLETE, await _cloudFormationHelper.GetStackStatus(_stackName));
                }
                finally
                {
                    interactiveService?.ReadStdOutStartToEnd();
                }
            }

            try
            {
                // Delete
                var deleteArgs = new[] { "delete-deployment", _stackName, "--diagnostics" };
                Assert.Equal(CommandReturnCodes.SUCCESS, await _serviceCollection.RunDeployToolAsync(deleteArgs,
                    provider =>
                    {
                        interactiveService = provider.GetRequiredService<InMemoryInteractiveService>();

                        // Arrange input for delete
                        interactiveService.StdInWriter.Write("y"); // Select default option settings
                        interactiveService.StdInWriter.Flush();
                    }));

                // Verify application is deleted
                Assert.True(await _cloudFormationHelper.IsStackDeleted(_stackName), $"{_stackName} still exists.");
            }
            finally
            {
                interactiveService?.ReadStdOutStartToEnd();
            }
        }
    }

    public class ConsoleAppServiceTests : ConsoleAppTests
    {
        [Fact]
        public Task DefaultConfigurations() => DeployWithDefaultConfigurations(redeploy: true, "testapps", "ConsoleAppService", "ConsoleAppService.csproj");
    }

    public class ConsoleAppTaskTests : ConsoleAppTests
    {
        // This app prints one line and exits, but the default recommendation deploys it as an ECS service. A redeployment
        // waits for that service to be stable, which took between 2 and 32 minutes. ConsoleAppServiceTests covers the
        // redeployment with the same recipe and an app that keeps running.
        [Fact]
        public Task DefaultConfigurations() => DeployWithDefaultConfigurations(redeploy: false, "testapps", "ConsoleAppTask", "ConsoleAppTask.csproj");
    }

    public class ConsoleAppArmTests : ConsoleAppTests
    {
        [Theory]
        [InlineData("testapps", "ConsoleAppArmDeployment", "ConsoleAppArmDeployment.csproj")]
        public async Task FargateArmDeployment(params string[] components)
        {
            _stackName = $"{components[1]}Arm{Guid.NewGuid().ToString().Split('-').Last()}";

            InMemoryInteractiveService interactiveService = null!;
            try
            {
                // Deploy
                var deployArgs = new[] { "deploy", "--project-path", _testAppManager.GetProjectPath(Path.Combine(components)), "--application-name", _stackName, "--diagnostics" };
                Assert.Equal(CommandReturnCodes.SUCCESS, await _serviceCollection.RunDeployToolAsync(deployArgs,
                    provider =>
                    {
                        interactiveService = provider.GetRequiredService<InMemoryInteractiveService>();

                        // Arrange input for deploy
                        interactiveService.StdInWriter.Write(Environment.NewLine); // Select default recommendation
                        interactiveService.StdInWriter.WriteLine("7"); // Select "Environment Architecture"
                        interactiveService.StdInWriter.WriteLine("2"); // Select "Arm64"
                        interactiveService.StdInWriter.Write(Environment.NewLine); // Confirm selection and deploy
                        interactiveService.StdInWriter.Flush();
                    }));

                // Verify application is deployed and running
                Assert.Equal(StackStatus.CREATE_COMPLETE, await _cloudFormationHelper.GetStackStatus(_stackName));

                var cluster = await _ecsHelper.GetCluster(_stackName);
                Assert.Equal("ACTIVE", cluster.Status);

                // Verify CloudWatch logs
                var logGroup = await _ecsHelper.GetLogGroup(_stackName);
                await _cloudWatchLogsHelper.WaitUntilLogMessageExists(logGroup, "Hello World!", TimeSpan.FromSeconds(5), TimeSpan.FromMinutes(5));

                var deployStdOut = interactiveService.StdOutReader.ReadAllLines();

                var tempCdkProjectLine = deployStdOut.First(line => line.StartsWith("Saving AWS CDK deployment project to: "));
                var tempCdkProject = tempCdkProjectLine.Split(": ")[1].Trim();
                Assert.False(Directory.Exists(tempCdkProject), $"{tempCdkProject} must not exist.");
            }
            finally
            {
                interactiveService?.ReadStdOutStartToEnd();
            }

            try
            {
                // list
                var listArgs = new[] { "list-deployments", "--diagnostics" };
                Assert.Equal(CommandReturnCodes.SUCCESS, await _serviceCollection.RunDeployToolAsync(listArgs,
                    provider =>
                    {
                        interactiveService = provider.GetRequiredService<InMemoryInteractiveService>();
                    }));

                // Verify stack exists in list of deployments
                var listStdOut = interactiveService.StdOutReader.ReadAllLines().Select(x => x.Split()[0]).ToList();
                Assert.Contains(listStdOut, (deployment) => _stackName.Equals(deployment));
            }
            finally
            {
                interactiveService?.ReadStdOutStartToEnd();
            }

            try
            {
                // Perform re-deployment
                var deployArgs = new[] { "deploy", "--project-path", _testAppManager.GetProjectPath(Path.Combine(components)), "--application-name", _stackName, "--diagnostics" };
                Assert.Equal(CommandReturnCodes.SUCCESS, await _serviceCollection.RunDeployToolAsync(deployArgs,
                    provider =>
                    {
                        interactiveService = provider.GetRequiredService<InMemoryInteractiveService>();

                        // Arrange input for re-deployment
                        interactiveService.StdInWriter.Write(Environment.NewLine); // Select default option settings
                        interactiveService.StdInWriter.Flush();
                    }));
                Assert.Equal(StackStatus.UPDATE_COMPLETE, await _cloudFormationHelper.GetStackStatus(_stackName));
            }
            finally
            {
                interactiveService?.ReadStdOutStartToEnd();
            }

            try
            {
                // Delete
                var deleteArgs = new[] { "delete-deployment", _stackName, "--diagnostics" };
                Assert.Equal(CommandReturnCodes.SUCCESS, await _serviceCollection.RunDeployToolAsync(deleteArgs,
                    provider =>
                    {
                        interactiveService = provider.GetRequiredService<InMemoryInteractiveService>();

                        // Arrange input for delete
                        interactiveService.StdInWriter.Write("y"); // Select default option settings
                        interactiveService.StdInWriter.Flush();
                    }));

                // Verify application is deleted
                Assert.True(await _cloudFormationHelper.IsStackDeleted(_stackName), $"{_stackName} still exists.");
            }
            finally
            {
                interactiveService?.ReadStdOutStartToEnd();
            }
        }
    }
}
