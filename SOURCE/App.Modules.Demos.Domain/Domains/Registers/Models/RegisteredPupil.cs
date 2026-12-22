using App.Modules.Sys.Shared.Domains.AccessControl.Constants;
using App.Modules.Sys.Shared.Domains.Persistence.Models;
using App.Modules.Sys.Shared.Domains.Persistence.Models.Implementations.Base;
using App.Modules.Sys.Substrate.Domains.Models;

namespace App.Modules.Demos.Domain.Domains.Registers.Models
{
	/// <summary>The example register (access plan step 19.4): a pupil held by one school, findable by another by exact details.</summary>
	/// <remarks>
	/// <para>
	/// Objective: proves the register features. The region is the attribute a role can be limited by; the national number and date of birth
	/// are the identifying details "find a match" asks for. Demo records of it belong only to demo organisations.
	/// </para>
	/// </remarks>
	[ClassifiedByDefault(ClassificationLevelKeys.Confidential, "A record about a person.")]
	public class RegisteredPupil : DefaultAggregateRootBase, IHasTitle, IHasRegisterAttribute
	{
		/// <summary>The pupil's name.</summary>
		public string Title { get; set; } = string.Empty;

		/// <summary>The national pupil number.</summary>
		public string NationalNumber { get; set; } = string.Empty;

		/// <summary>Date of birth, written yyyy-MM-dd, matched exactly.</summary>
		public string DateOfBirth { get; set; } = string.Empty;

		/// <summary>The region the pupil is filed under.</summary>
		public Guid? RegisterAttributeFK { get; set; }
	}
}
