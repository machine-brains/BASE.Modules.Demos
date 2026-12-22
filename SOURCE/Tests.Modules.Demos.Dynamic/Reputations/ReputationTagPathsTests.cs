using App.Modules.Demos.Application.Domains.Reputations.Services;
using App.Modules.Demos.Shared.Domains.Reputations.Constants;

namespace Tests.Modules.Demos.Dynamic.Reputations
{
    /// <summary>The pure rules behind the tag tree's stored paths: keys, paths, display paths, rebasing and the cycle test.</summary>
    /// <remarks>
    /// Objective: a branch is one prefix match on the stored path, so the rules that build and rewrite a path are proved
    /// without a database. Invariant under test: a tag's path always starts with its parent's path, and one tag's path is
    /// never a prefix of an unrelated tag's path.
    /// </remarks>
    public sealed class ReputationTagPathsTests
    {
        [Theory]
        [InlineData("Seekers", "seekers")]
        [InlineData("  Natural Philosophers  ", "natural-philosophers")]
        [InlineData("Poets & Playwrights!", "poets-playwrights")]
        [InlineData("!!!", "tag")]
        [InlineData("", "tag")]
        public void KeyFromTitleMakesLowerCaseWordsJoinedByHyphens(string title, string expected)
        {
            Assert.Equal(expected, ReputationTagPaths.KeyFromTitle(title));
        }

        [Fact]
        public void KeyFromTitleNeverExceedsTheKeyMaximumAndNeverEndsInAHyphen()
        {
            string key = ReputationTagPaths.KeyFromTitle(new string('a', ReputationTagConstants.KeyMaximumLength - 1) + " b");

            Assert.True(key.Length <= ReputationTagConstants.KeyMaximumLength);
            Assert.False(key.EndsWith('-'));
        }

        [Theory]
        [InlineData("seekers", true)]
        [InlineData("natural-philosophers", true)]
        [InlineData("Seekers", false)]
        [InlineData("seekers-", false)]
        [InlineData("seek/ers", false)]
        [InlineData("double--hyphen", false)]
        [InlineData("", false)]
        [InlineData(null, false)]
        public void IsWellFormedKeyAcceptsOnlyLowerCaseWordsAndSingleHyphens(string? key, bool expected)
        {
            Assert.Equal(expected, ReputationTagPaths.IsWellFormedKey(key));
        }

        [Fact]
        public void ATopTagPathIsItsKeyBetweenSeparators()
        {
            Assert.Equal("/seekers/", ReputationTagPaths.BuildPath(string.Empty, "seekers"));
        }

        [Fact]
        public void ASubTagPathStartsWithItsParentsPath()
        {
            string parent = ReputationTagPaths.BuildPath(string.Empty, "seekers");

            string child = ReputationTagPaths.BuildPath(parent, "believers");
            string grandchild = ReputationTagPaths.BuildPath(child, "stoics");

            Assert.Equal("/seekers/believers/", child);
            Assert.StartsWith(parent, child);
            Assert.Equal("/seekers/believers/stoics/", grandchild);
            Assert.StartsWith(child, grandchild);
        }

        [Fact]
        public void APathIsNeverAPrefixOfAnUnrelatedTagsPath()
        {
            string seekers = ReputationTagPaths.BuildPath(string.Empty, "seekers");
            string seekersExtra = ReputationTagPaths.BuildPath(string.Empty, "seekers-extra");

            Assert.False(seekersExtra.StartsWith(seekers, StringComparison.Ordinal));
        }

        [Fact]
        public void ADisplayPathJoinsTitlesWithTheSeparatorWords()
        {
            Assert.Equal("Seekers", ReputationTagPaths.BuildDisplayPath(string.Empty, "Seekers"));
            Assert.Equal("Seekers > Believers", ReputationTagPaths.BuildDisplayPath("Seekers", "Believers"));
        }

        [Fact]
        public void RebaseRewritesTheMovedBranchAndLeavesOtherPathsAlone()
        {
            string moved = ReputationTagPaths.Rebase("/seekers/believers/stoics/", "/seekers/believers/", "/creators/believers/");
            string untouched = ReputationTagPaths.Rebase("/discoverers/", "/seekers/believers/", "/creators/believers/");

            Assert.Equal("/creators/believers/stoics/", moved);
            Assert.Equal("/discoverers/", untouched);
        }

        [Theory]
        [InlineData("/seekers/", "/seekers/", true)]
        [InlineData("/seekers/", "/seekers/believers/", true)]
        [InlineData("/seekers/believers/", "/seekers/", false)]
        [InlineData("/seekers/", "/seekers-extra/", false)]
        [InlineData("/seekers/", "/creators/", false)]
        public void MovingATagBeneathItselfOrADescendantIsACycle(string movingPath, string newParentPath, bool expected)
        {
            Assert.Equal(expected, ReputationTagPaths.WouldCreateCycle(movingPath, newParentPath));
        }
    }
}
