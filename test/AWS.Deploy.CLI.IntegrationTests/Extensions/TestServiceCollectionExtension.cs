// Copyright Amazon.com, Inc. or its affiliates. All Rights Reserved.
// SPDX-License-Identifier: Apache-2.0

using System;
using System.Threading.Tasks;
using AWS.Deploy.CLI.IntegrationTests.Services;
using AWS.Deploy.CLI.IntegrationTests.Utilities;
using AWS.Deploy.CLI.Utilities;
using AWS.Deploy.Common.Data;
using AWS.Deploy.Orchestration;
using AWS.Deploy.Orchestration.Utilities;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace AWS.Deploy.CLI.IntegrationTests.Extensions
{
    public static class TestServiceCollectionExtension
    {
        /// <summary>
        /// Extension method for <see cref="IServiceCollection"/> that injects essential app dependencies for testing.
        /// </summary>
        /// <param name="serviceCollection"><see cref="IServiceCollection"/> instance that holds the app dependencies.</param>
        public static void AddTestServices(this IServiceCollection serviceCollection)
        {
            serviceCollection.AddSingleton<InMemoryInteractiveService>();
            serviceCollection.AddSingleton<IToolInteractiveService>(serviceProvider => serviceProvider.GetRequiredService<InMemoryInteractiveService>());
            serviceCollection.AddSingleton<IOrchestratorInteractiveService>(serviceProvider => serviceProvider.GetRequiredService<InMemoryInteractiveService>());
            serviceCollection.Replace(ServiceDescriptor.Singleton<IAWSResourceQueryer, SharedPlatformsAWSResourceQueryer>());
            serviceCollection.Replace(ServiceDescriptor.Singleton<ICommandLineWrapper, SerialBootstrapCommandLineWrapper>());
        }

        public static async Task<int> RunDeployToolAsync(this IServiceCollection serviceCollection,
            string[] args,
            Action<IServiceProvider>? onProviderBuilt = null)
        {
            var registrar = new TypeRegistrar(serviceCollection);

            if (onProviderBuilt != null)
                registrar.ServiceProviderBuilt += onProviderBuilt;

            var app = App.ConfigureServices(registrar);

            // The CLI runs without a synchronization context. xUnit's runs test code on one thread per CPU, and the tool
            // blocks its thread while it validates settings, so deployments that ran at the same time hung each other.
            return await Task.Run(() => App.RunAsync(args, app, registrar));
        }

    }
}
