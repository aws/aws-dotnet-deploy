// Copyright Amazon.com, Inc. or its affiliates. All Rights Reserved.
// SPDX-License-Identifier: Apache-2.0

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Amazon.ElasticBeanstalk.Model;
using AWS.Deploy.Common;
using AWS.Deploy.Common.Data;
using AWS.Deploy.Orchestration.Data;

namespace AWS.Deploy.CLI.IntegrationTests.Utilities
{
    /// <summary>
    /// Every deploy command lists the Elastic Beanstalk platform versions when it starts. The list is the same for every test,
    /// so the tests fetch it once and share it, like a fixture that creates one resource for several test classes.
    /// Without this, the test classes that start together sent enough of these requests at once to be throttled.
    /// </summary>
    public class SharedPlatformsAWSResourceQueryer(IAWSClientFactory awsClientFactory) : AWSResourceQueryer(awsClientFactory), IAWSResourceQueryer
    {
        private static readonly SemaphoreSlim _lock = new(1, 1);
        private static readonly Dictionary<string, List<PlatformSummary>> _platforms = new();
        private static readonly Dictionary<string, PlatformSummary> _latestPlatforms = new();

        public new Task<List<PlatformSummary>> GetElasticBeanstalkPlatformArns(string? targetFramework, params BeanstalkPlatformType[]? platformTypes)
        {
            var key = $"{targetFramework}:{string.Join(',', platformTypes ?? [])}";
            return FetchOnce(_platforms, key, () => base.GetElasticBeanstalkPlatformArns(targetFramework, platformTypes));
        }

        public new Task<PlatformSummary> GetLatestElasticBeanstalkPlatformArn(string? targetFramework, BeanstalkPlatformType platformType)
        {
            var key = $"{targetFramework}:{platformType}";
            return FetchOnce(_latestPlatforms, key, () => base.GetLatestElasticBeanstalkPlatformArn(targetFramework, platformType));
        }

        private static async Task<T> FetchOnce<T>(Dictionary<string, T> shared, string key, Func<Task<T>> fetch)
        {
            await _lock.WaitAsync();
            try
            {
                if (!shared.TryGetValue(key, out var value))
                {
                    value = await fetch();
                    shared[key] = value;
                }

                return value;
            }
            finally
            {
                _lock.Release();
            }
        }
    }
}
