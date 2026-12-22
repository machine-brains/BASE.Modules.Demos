namespace App.Modules.Demos.Application.Domains.Reputations.Models
{
    /// <summary>The kinds of record a Reputation Profile owns as its children, each tied to one top tag.</summary>
    /// <remarks>
    /// Objective: a Creation says its person is a Creator, a Discovery says Discoverer, a Contribution says Seeker. The
    /// pairing is written once, in <c>ReputationChildRules</c>, and this enum is how a child service names which pairing it
    /// needs. Invariant: the enum only names the three child tables that exist; a new kind of child adds a value here and
    /// one line in the rules class, nowhere else.
    /// </remarks>
    public enum ReputationChildKind
    {
        /// <summary>A work the person made; tied to the Creators tag.</summary>
        Creation = 0,

        /// <summary>A finding the person made; tied to the Discoverers tag.</summary>
        Discovery = 1,

        /// <summary>A belief, teaching or tradition the person is known for; tied to the Seekers tag.</summary>
        Contribution = 2,
    }
}
