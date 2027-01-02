#nullable enable

using System.CommandLine;

namespace Apify.CLI.Commands;

internal static partial class UsersApiGroupCommand
{
    static partial void CustomizeCommand(ref Command command);

    public static Command Create()
    {
        var command = new Command(@"users", @"Users endpoint commands.");
                         command.Subcommands.Add(UsersIntegrationsGitCreateRepoPostCommandApiCommand.Create());
                         command.Subcommands.Add(UsersIntegrationsGitGetCommandApiCommand.Create());
                         command.Subcommands.Add(UsersIntegrationsGitRegisterDeploymentKeyPostCommandApiCommand.Create());
                         command.Subcommands.Add(UsersUserGetCommandApiCommand.Create());
                         command.Subcommands.Add(UsersUsersMeGetCommandApiCommand.Create());
                         command.Subcommands.Add(UsersUsersMeIdentityGetCommandApiCommand.Create());
        CustomizeCommand(ref command);
        return command;
    }
}