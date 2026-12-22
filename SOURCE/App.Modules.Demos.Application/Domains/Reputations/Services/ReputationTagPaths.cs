using System.Text;
using App.Modules.Demos.Shared.Domains.Reputations.Constants;

namespace App.Modules.Demos.Application.Domains.Reputations.Services
{
    /// <summary>The pure rules that build and rewrite the stored paths of the Reputation tag tree.</summary>
    /// <remarks>
    /// <para>
    /// Objective: a tag's stored path (<c>/seekers/believers/</c>) and display path (<c>Seekers &gt; Believers</c>) are
    /// derived values. Keeping the derivation in one place of plain functions means the service, the seeders and the tests
    /// agree, and "the path is always the parent's path plus the key" can be tested without a database.
    /// </para>
    /// <para>
    /// Constellation: <c>ReputationTagApplicationService</c> calls these when it creates, renames or moves a tag; the
    /// profile filter matches a tag's stored path as a prefix. Invariants: a key is lower-case words joined by hyphens and
    /// never contains the path separator, so one path can never be a prefix of an unrelated one; the path of a tag always
    /// starts with its parent's path.
    /// </para>
    /// </remarks>
    public static class ReputationTagPaths
    {
        /// <summary>Turns a title into a key: lower-case ASCII letters and digits, with single hyphens between words.</summary>
        /// <param name="title">The title to derive from.</param>
        /// <returns>The key, never empty and never longer than the key maximum.</returns>
        public static string KeyFromTitle(string title)
        {
            StringBuilder key = new();
            bool pendingHyphen = false;
            foreach (char letter in (title ?? string.Empty).Trim().ToLowerInvariant())
            {
                if (letter is >= 'a' and <= 'z' or >= '0' and <= '9')
                {
                    if (pendingHyphen && key.Length > 0)
                    {
                        key.Append('-');
                    }

                    key.Append(letter);
                    pendingHyphen = false;
                }
                else
                {
                    pendingHyphen = true;
                }
            }

            string result = key.Length == 0 ? "tag" : key.ToString();
            return result.Length > ReputationTagConstants.KeyMaximumLength
                ? result[..ReputationTagConstants.KeyMaximumLength].TrimEnd('-')
                : result;
        }

        /// <summary>Says whether a key is well formed: lower-case letters, digits and single hyphens, within the maximum length.</summary>
        /// <param name="key">The key to check.</param>
        /// <returns><c>true</c> when the key may be stored.</returns>
        public static bool IsWellFormedKey(string? key) =>
            !string.IsNullOrEmpty(key)
            && key.Length <= ReputationTagConstants.KeyMaximumLength
            && key == KeyFromTitle(key)
            && key.All(letter => letter is >= 'a' and <= 'z' or >= '0' and <= '9' or '-');

        /// <summary>The stored path of a tag: its parent's path, then its key, then the separator.</summary>
        /// <param name="parentPath">The parent's stored path, or an empty string for a top tag.</param>
        /// <param name="key">The tag's key.</param>
        /// <returns>The stored path.</returns>
        public static string BuildPath(string parentPath, string key)
        {
            string head = string.IsNullOrEmpty(parentPath) ? ReputationTagConstants.PathSeparator.ToString() : parentPath;
            return head + key + ReputationTagConstants.PathSeparator;
        }

        /// <summary>The display path of a tag: its parent's display path, the separator words, then its title.</summary>
        /// <param name="parentDisplayPath">The parent's display path, or an empty string for a top tag.</param>
        /// <param name="title">The tag's title.</param>
        /// <returns>The display path.</returns>
        public static string BuildDisplayPath(string parentDisplayPath, string title) =>
            string.IsNullOrEmpty(parentDisplayPath) ? title : parentDisplayPath + ReputationTagConstants.DisplayPathSeparator + title;

        /// <summary>Replaces the start of a stored value when it begins with <paramref name="oldPrefix"/>.</summary>
        /// <param name="value">A descendant's stored path or display path.</param>
        /// <param name="oldPrefix">The moved or renamed tag's old path or display path.</param>
        /// <param name="newPrefix">The new one.</param>
        /// <returns>The rewritten value, or the value unchanged when it does not start with the old prefix.</returns>
        public static string Rebase(string value, string oldPrefix, string newPrefix) =>
            value.StartsWith(oldPrefix, StringComparison.Ordinal) ? newPrefix + value[oldPrefix.Length..] : value;

        /// <summary>Says whether moving a tag beneath <paramref name="newParentPath"/> would make it its own ancestor.</summary>
        /// <param name="movingPath">The stored path of the tag being moved.</param>
        /// <param name="newParentPath">The stored path of the proposed parent.</param>
        /// <returns><c>true</c> when the proposed parent is the tag itself or one of its descendants.</returns>
        public static bool WouldCreateCycle(string movingPath, string newParentPath) =>
            newParentPath.StartsWith(movingPath, StringComparison.Ordinal);
    }
}
