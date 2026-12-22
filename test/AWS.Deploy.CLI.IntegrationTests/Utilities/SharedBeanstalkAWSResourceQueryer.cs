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
    /// Every deploy command queries Elastic Beanstalk when it starts: it lists the platform versions, the environments in the
    /// account and the tags of each environment. The test classes start together, and their requests were throttled.
    /// The tests send these requests one at a time. The platform list and the tags of an environment are the same
    /// for every test, so the tests fetch them once and share them, like a fixture that creates one resource for several test classes.
    /// </summary>
    public class SharedBeanstalkAWSResourceQueryer(IAWSClientFactory awsClientFactory) : AWSResourceQueryer(awsClientFactory), IAWSResourceQueryer
    {
        private static readonly SemaphoreSlim _lock = new(1, 1);
        private static readonly Dictionary<string, List<PlatformSummary>> _platforms = new();
        private static readonly Dictionary<string, PlatformSummary> _latestPlatforms = new();
        private static readonly Dictionary<string, List<Tag>> _tags = new();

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

        public new Task<List<Tag>> ListElasticBeanstalkResourceTags(string resourceArn)
        {
            return FetchOnce(_tags, resourceArn, () => base.ListElasticBeanstalkResourceTags(resourceArn));
        }

        public new Task<List<EnvironmentDescription>> ListOfElasticBeanstalkEnvironments(string? applicationName = null, string? environmentName = null)
        {
            return OneAtATime(() => base.ListOfElasticBeanstalkEnvironments(applicationName, environmentName));
        }

        public new Task<List<ApplicationDescription>> ListOfElasticBeanstalkApplications(string? applicationName = null)
        {
            return OneAtATime(() => base.ListOfElasticBeanstalkApplications(applicationName));
        }

        private static async Task<T> OneAtATime<T>(Func<Task<T>> query)
        {
            await _lock.WaitAsync();
            try
            {
                return await query();
            }
            finally
            {
                _lock.Release();
            }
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
