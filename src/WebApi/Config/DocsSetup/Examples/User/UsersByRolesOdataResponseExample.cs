namespace IAVH.BioTablero.CM.WebApi.Config.DocsSetup.Examples.User;

using System;
using System.Collections.Generic;

using IAVH.BioTablero.CM.Core.Domain.Models.Iam;

using IAVH.BioTablero.CM.WebApi.Interfaces;

/// <summary>
/// Users By Roles OData response example.
/// </summary>
public class UsersByRolesOdataResponseExample : IOpenApiExampleProvider<Dictionary<string, object>>
{
    /// <inheritdoc/>
    public Dictionary<string, object> GetExamples() => new()
    {
        ["value"] = new List<ExternalUser>()
        {
            new()
            {
                Id = Guid.Empty,
                Email = "user@example.com",
                EmailVerified = false,
                Username = "user@example.com",
                FirstName = "User",
                LastName = "Example",
            },
        },
    };
}
