// Copyright Amazon.com, Inc. or its affiliates. All Rights Reserved.
// SPDX-License-Identifier: Apache-2.0

using System;
using System.Threading.Tasks;
using Amazon.CloudWatchLogs;
using Amazon.CloudWatchLogs.Model;
using Xunit;

namespace AWS.Deploy.CLI.IntegrationTests.Helpers
{
    public class CloudWatchLogsHelper
    {
        private readonly IAmazonCloudWatchLogs _client;

        public CloudWatchLogsHelper(IAmazonCloudWatchLogs client)
        {
            _client = client;
        }

        /// <summary>
        /// Waits until <paramref name="message"/> shows up in the log group.
        /// Containers send their output to CloudWatch Logs in batches, so it is not there yet when the deployment completes.
        /// </summary>
        public async Task WaitUntilLogMessageExists(string logGroup, string message, TimeSpan frequency, TimeSpan timeout)
        {
            try
            {
                await Orchestration.Utilities.Helpers.WaitUntil(() => LogMessageExists(logGroup, message), frequency, timeout);
            }
            catch (TimeoutException)
            {
                Assert.True(false, $"\"{message}\" was not found in the {logGroup} log group.");
            }
        }

        private async Task<bool> LogMessageExists(string logGroup, string message)
        {
            var request = new FilterLogEventsRequest
            {
                LogGroupName = logGroup,
                FilterPattern = $"\"{message}\""
            };

            await foreach (var logEvent in _client.Paginators.FilterLogEvents(request).Events)
            {
                if (logEvent.Message.Contains(message))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
