# Custom MsBuild Tasks

Custom MsBuild tasks for my builds.

## `NuGetPackageTodoCheckerTask` and `AssemblyTodoCheckerTask`

These tasks will raise a build error if the `AssemblyTitle`, `Product` or `Description` properties
in the project file contain `#TODO#`. We are forcing the user to set these to something meaningful.

## `OpenApiSpecificationCopyTask`

If `OpenApiSpecificationUri` and `OpenApiSpecificationCopyTarget` properties are defined, this
task will GET the content from `OpenApiSpecificationUri` and write it to the local file specified
by `OpenApiSpecificationCopyTarget`. This is for API-First-context webservices. The OpenAPI
specification is required on startup, but forcing a read of a URI is problematic (network errors,
changed URIs, etc).

## `CodingConfigSetupTask`

This task will attempt to setup coding configuration files such as `.editorconfig` and `.prettierrc`.
If the files already exist in the solution root, nothing is done. Otherwise, they are copied from
the user's home folder if they exist. If they don't exist, a pre-defined template is installed. These
templates are stored as embedded resources in this assembly.
