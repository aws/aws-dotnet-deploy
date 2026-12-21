## Release 2026-12-21

### AWS.Deploy.CLI (2.2.1)
* Require authentication for the server mode Recipe API endpoints.
### AWS.Deploy.ServerMode.Client (2.2.1)
* Launch a custom deploy tool path directly instead of through the system shell, and reject shell metacharacters in it.
### AWS.Deploy.Recipes.CDK.Common (2.2.1)

## Release 2026-12-08

### AWS.Deploy.CLI (2.2.0)
* Updated the AWS SDK for .NET dependencies to version 4.1
* Update CDK Bootstrap template to version 34
### AWS.Deploy.ServerMode.Client (2.2.0)
* Updated the AWSSDK.Core dependency to version 4.1
### AWS.Deploy.Recipes.CDK.Common (2.2.0)

## Release 2026-10-30 #2

### AWS.Deploy.CLI (2.1.3)
* Allow up to 30 seconds for MSBuild project evaluation, so slow machines no longer fall back to reading the project file directly.
* Fix incomplete CDK deployment projects when several are generated at the same time, and report template generation failures instead of ignoring them.
### AWS.Deploy.Recipes.CDK.Common (2.1.3)
### AWS.Deploy.ServerMode.Client (2.1.3)

## Release 2026-10-30

### AWS.Deploy.CLI (2.1.2)
* Explicitly suppress the internal Elastic Beanstalk 'Create new application' toggle on server-mode redeployment to an existing application.
* Add support for framework-dependent .NET 10 deployments to AWS Elastic Beanstalk instead of forcing a self-contained build.
### AWS.Deploy.Recipes.CDK.Common (2.1.2)
### AWS.Deploy.ServerMode.Client (2.1.2)

## Release 2026-08-31

### AWS.Deploy.CLI (2.1.1)
* Improve error display when there are invalid command line parameters
### AWS.Deploy.Recipes.CDK.Common (2.1.1)
### AWS.Deploy.ServerMode.Client (2.1.1)

## Release 2026-07-08

### AWS.Deploy.CLI (2.1.0)
* Add support for deploying .NET AI Agents built with AWS.AgentCore.Hosting to Amazon Bedrock AgentCore runtime
* Add MSBuild evaluation for accurate project property and package reference resolution. Supports Central Package Management, Directory.Build.props, and conditional properties.
* Add VPC configuration support for the AgentCore deployment recipe. Users can opt-in to place the runtime in a VPC for access to private resources.
### AWS.Deploy.Recipes.CDK.Common (2.1.0)
### AWS.Deploy.ServerMode.Client (2.1.0)

## Release 2026-06-02

### AWS.Deploy.CLI (2.0.7)
* Added AWSSDK.Signin dependency to resolve AWS credentials when authenticated using the AWS CLI v2 'aws login' SSO flow
* Update CDK Bootstrap template to version 31
* Update CDK Bootstrap template to version 32
### AWS.Deploy.Recipes.CDK.Common (2.0.7)
### AWS.Deploy.ServerMode.Client (2.0.7)

## Release 2026-03-19

### AWS.Deploy.CLI (2.0.6)
* Update CDK Bootstrap template to version 30
* Update AWS .NET SDK dependencies
### AWS.Deploy.ServerMode.Client (2.0.6)
* Bumped AWSSDK.Core version to 4.0.3.3
### AWS.Deploy.Recipes.CDK.Common (2.0.6)

## Release 2025-12-03

### AWS.Deploy.CLI (2.0.5)
* Updated the version of Amazon.CDK.Lib to 2.231.0
### AWS.Deploy.Recipes.CDK.Common (2.0.5)
* Updated the version of Amazon.CDK.Lib to 2.231.0
### AWS.Deploy.ServerMode.Client (2.0.5)

## Release 2025-09-24

### AWS.Deploy.ServerMode.Client (2.0.4)
* Revert Microsoft.AspNetCore.SignalR.Client to 8.0.0 down from 8.0.15 to maintain support for older Visual Studio versions. Visual Studio 17.13 and older support up to 8.0.0.
### AWS.Deploy.CLI (2.0.4)
### AWS.Deploy.Recipes.CDK.Common (2.0.4)

## Release 2025-09-08

### AWS.Deploy.CLI (2.0.3)
* Update the version of Amazon.CDK.Lib to 2.214.0
* Update CDK Bootstrap template to version 29
### AWS.Deploy.Recipes.CDK.Common (2.0.3)
* Update the version of Amazon.CDK.Lib to 2.214.0
### AWS.Deploy.ServerMode.Client (2.0.3)

## Release 2025-07-15

### AWS.Deploy.CLI (2.0.2)
* Add the --load flag in docker buildx build because, unlike the standard docker build command, buildx doesn't automatically load the resulting image into the local Docker image store. When using buildx with certain docker drivers (like docker-container), the build process happens in a container, and the resulting image needs to be explicitly loaded into the local image store using --load.
### AWS.Deploy.Recipes.CDK.Common (2.0.2)
### AWS.Deploy.ServerMode.Client (2.0.2)

## Release 2025-06-25

### AWS.Deploy.CLI (2.0.1)
* Fixed intermittent IAM permission failures in delete-deployment command by ensuring CloudFormation client is created after AWS credentials are configured
### AWS.Deploy.Recipes.CDK.Common (2.0.1)
### AWS.Deploy.ServerMode.Client (2.0.1)

## Release 2025-06-16

### AWS.Deploy.CLI (2.0.0)
* NodeJS has been removed from the generated Dockerfiles. If you have an application that requires NodeJS, you will need to add it to the generated Dockerfile and rerun the Deploy Tool.
* Upgrade the Deploy Tool from .NET 6 to .NET 8
* Switch from System.CommandLine to Spectre.CLI for a better CLI experience
* Update Amazon CDK library to 2.194.0 and CDK CLI to 2.1013.0
* Update AWS .NET SDK to V4
* Upgrade Microsoft Templating Engine from .NET 5 to .NET 8
* Add support for deploying .NET 10 applications across different recipes
* Add support for Podman in addition to the existing Docker support
* Update the minimum NodeJS version from 14.x to 18.x
### AWS.Deploy.Recipes.CDK.Common (2.0.0)
### AWS.Deploy.ServerMode.Client (2.0.0)

## Release 2025-06-05

### AWS.Deploy.CLI (1.30.1)
* Update CDK Bootstrap template to version 28
### AWS.Deploy.Recipes.CDK.Common (1.30.1)
### AWS.Deploy.ServerMode.Client (1.30.1)

## Release 2025-05-01

### AWS.Deploy.CLI (1.30.0)
* Automatically deploy unsupported .NET versions using a self-contained build to Elastic Beanstalk
### AWS.Deploy.Recipes.CDK.Common (1.30.0)
### AWS.Deploy.ServerMode.Client (1.30.0)

## Release 2025-04-24

### AWS.Deploy.CLI (1.29.0)
* Add support for deploying ARM web apps to ECS Fargate
* Add support for deploying ARM console apps to ECS Fargate
* Add support for deploying ARM web apps to Elastic Beanstalk on Linux
### AWS.Deploy.Recipes.CDK.Common (1.29.0)
### AWS.Deploy.ServerMode.Client (1.29.0)

## Release 2025-03-28

### AWS.Deploy.CLI (1.28.2)
* Update the default docker image node version from version 18 to 22
### AWS.Deploy.Recipes.CDK.Common (1.28.2)
### AWS.Deploy.ServerMode.Client (1.28.2)

## Release 2024-12-30

### AWS.Deploy.CLI (1.28.1)
* Update the version of Amazon.CDK.Lib to 2.171.1
### AWS.Deploy.Recipes.CDK.Common (1.28.1)
* Update the version of Amazon.CDK.Lib to 2.171.1
### AWS.Deploy.ServerMode.Client (1.28.1)

## Release 2024-11-15

### AWS.Deploy.ServerMode.Client (1.28.0)
* Update Microsoft.AspNetCore.SignalR.Client version to fix System.Text.Json vulnerability
### AWS.Deploy.CLI (1.28.0)
* Update beanstalk platform resolution logic to additionally use 'Deprecated' versions in order to continue supporting .NET 6.
* Read region value for non default profiles
### AWS.Deploy.Recipes.CDK.Common (1.28.0)

## Release 2024-10-24

### AWS.Deploy.CLI (1.27.0)
* Added support for .NET 9 in deployment recipes.
* Added ability to configure EC2 IMDSv1 access for the Windows and Linux Elastic Beanstalk recipes.
* Support Elastic Beanstalk's transition to using EC2 Launch Templates from the deprecated Launch Configuration.
### AWS.Deploy.Recipes.CDK.Common (1.27.0)
### AWS.Deploy.ServerMode.Client (1.27.0)

## Release 2024-10-11

### AWS.Deploy.CLI (1.26.1)
* Update the CDK Bootstrap template to the latest version
* Removed the System.Text.Json dependency from the deployment project templates
### AWS.Deploy.Recipes.CDK.Common (1.26.1)
* Removed the System.Text.Json dependency from the deployment project templates
### AWS.Deploy.ServerMode.Client (1.26.1)
* Removed the System.Text.Json dependency from the deployment project templates

## Release 2024-09-27

### AWS.Deploy.CLI (1.26.0)
* Update the CDK Bootstrap template to the latest version
* Fix an issue causing container deployments to fail when run on an ARM-based system
