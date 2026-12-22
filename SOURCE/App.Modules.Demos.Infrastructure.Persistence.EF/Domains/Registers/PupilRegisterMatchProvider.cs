using App.Modules.Demos.Domain.Domains.Registers.Models;
using App.Modules.Demos.Infrastructure.Persistence.EF;
using App.Modules.Demos.Shared.Domains.RecordTypes.Constants;
using App.Modules.Sys.Shared.Domains.Access.Registers;
using Microsoft.EntityFrameworkCore;

namespace App.Modules.Demos.Infrastructure.Domains.Registers
{
	/// <summary>Finds a pupil by national number and date of birth, returning only the name.</summary>
	public sealed class PupilRegisterMatchProvider : IRegisterMatchProvider
	{
		/// <summary>The national pupil number field.</summary>
		public const string NationalNumberField = "nationalNumber";

		/// <summary>The date of birth field.</summary>
		public const string DateOfBirthField = "dateOfBirth";

		/// <summary>The one field a finder may see.</summary>
		public const string TitleField = "title";

		private readonly ModuleDbContext _db;

		/// <summary>Initialises the provider.</summary>
		/// <param name="db">The Demos context.</param>
		public PupilRegisterMatchProvider(ModuleDbContext db)
		{
			this._db = db ?? throw new ArgumentNullException(nameof(db));
		}

		/// <inheritdoc />
		public string RecordTypeKey => DemosRecordTypeKeyConstants.RegisteredPupil;

		/// <inheritdoc />
		public IReadOnlyList<string> IdentifyingFields => [NationalNumberField, DateOfBirthField];

		/// <inheritdoc />
		public async Task<IReadOnlyList<RegisterMatch>> FindAsync(IReadOnlyDictionary<string, string> details, int limit, CancellationToken cancellationToken = default)
		{
			ArgumentNullException.ThrowIfNull(details);
			string number = details[NationalNumberField].Trim();
			string born = details[DateOfBirthField].Trim();
			List<RegisteredPupil> found = await this._db.Set<RegisteredPupil>().AsNoTracking()
				.Where(pupil => pupil.NationalNumber == number && pupil.DateOfBirth == born)
				.Take(limit)
				.ToListAsync(cancellationToken).ConfigureAwait(false);
			return found.Select(pupil => new RegisterMatch(pupil.Id, pupil.HomeContextFK, new Dictionary<string, string> { [TitleField] = pupil.Title })).ToList();
		}

		/// <summary>The groups the register's pupils fall into, as the register stores them, so a role can be limited to some of them.</summary>
		/// <remarks>The demo register keeps the group only as an id, so each is named by a short form of it and by how many pupils it holds.</remarks>
		/// <param name="cancellationToken">Cancels the call.</param>
		/// <returns>One value per group in use.</returns>
		public async Task<IReadOnlyList<RegisterAttributeValue>> AttributeValuesAsync(CancellationToken cancellationToken = default)
		{
			List<RegisterAttributeValue> groups = await this._db.Set<RegisteredPupil>().AsNoTracking()
				.Where(pupil => pupil.RegisterAttributeFK != null)
				.GroupBy(pupil => pupil.RegisterAttributeFK!.Value)
				.Select(group => new RegisterAttributeValue(group.Key, string.Empty, group.Count()))
				.ToListAsync(cancellationToken).ConfigureAwait(false);
			return groups.OrderBy(group => group.Id).Select(group => group with { Title = "Group " + group.Id.ToString("N")[..8] }).ToList();
		}
	}
}
