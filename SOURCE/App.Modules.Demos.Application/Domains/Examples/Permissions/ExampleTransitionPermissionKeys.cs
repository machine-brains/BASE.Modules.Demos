using App.Modules.Sys.Shared.Domains.Access.Constants;
using App.Modules.Sys.Substrate.Domains.RegisteredNames.Constants;

namespace App.Modules.Demos.Application.Domains.Examples.Permissions
{
    /// <summary>The transitions of the example parent and the record action key each one needs.</summary>
    /// <remarks>
    /// Objective: a transition is one of the record type's own actions, so a role holds it as a record action (access plan section
    /// 10.2) and the role editor lists it for that type.
    /// </remarks>
    public static class ExampleTransitionPermissionKeys
    {
        /// <summary>The transition that publishes an inactive parent.</summary>
        public const string PublishTransition = "Publish";

        /// <summary>The transition that withdraws an active parent.</summary>
        public const string WithdrawTransition = "Withdraw";

        private static readonly string RecordType = AccessPermissionKeys.NormalizeTypeKey(
            RegisteredNameConstants.RecordTypeKey("demos.example-a", "1.0"));

        /// <summary>Publish an example parent.</summary>
        public static readonly string Publish = AccessPermissionKeys.Record(RecordType, PublishTransition);

        /// <summary>Withdraw an example parent.</summary>
        public static readonly string Withdraw = AccessPermissionKeys.Record(RecordType, WithdrawTransition);
    }
}
