// Copyright Amazon.com, Inc. or its affiliates. All Rights Reserved.\r
// SPDX-License-Identifier: Apache-2.0

using System.IO;
using System.Linq;

namespace AWS.Deploy.ServerMode.Client.Utilities
{
    public class PathUtilities
    {
        /// <summary>
        /// Characters that cause substitution, expansion, command chaining or redirection in POSIX shells or cmd.exe.
        /// They do not appear in a legitimate deploy tool install path.
        /// </summary>
        private static readonly char[] ShellMetacharacters = { '$', '`', ';', '|', '<', '>', '&', '"', '%', '\n', '\r' };

        public static bool IsDeployToolPathValid(string deployToolPath)
        {
            deployToolPath = deployToolPath.Trim();

            if (string.IsNullOrEmpty(deployToolPath))
                return false;

            if (deployToolPath.StartsWith(@"\\"))
                return false;

            if (deployToolPath.Contains("&"))
                return false;

            if (deployToolPath.IndexOfAny(ShellMetacharacters) >= 0)
                return false;

            if (Path.GetInvalidPathChars().Any(x => deployToolPath.Contains(x)))
                return false;

            if (!File.Exists(deployToolPath))
                return false;

            return true;
        }
    }
}
