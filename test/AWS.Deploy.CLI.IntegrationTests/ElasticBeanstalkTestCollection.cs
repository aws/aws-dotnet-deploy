// Copyright Amazon.com, Inc. or its affiliates. All Rights Reserved.
// SPDX-License-Identifier: Apache-2.0

using Xunit;

namespace AWS.Deploy.CLI.IntegrationTests
{
    // Server mode session tests list Elastic Beanstalk resources as soon as they start. Those calls were throttled when the
    // sessions started together with every other test class, so these tests run one at a time after the parallel tests.
    [CollectionDefinition(nameof(ElasticBeanstalkTestCollection), DisableParallelization = true)]
    public class ElasticBeanstalkTestCollection
    {
    }
}
