
using IlRegnoDorato.Domain.Dogs.Entities;
using IlRegnoDorato.Domain.Dogs.Enums;

namespace IlRegnoDorato.Tests.Tests;

public class DogGenealogyTests
{
    // ==========================================
    // HELPERS
    // ==========================================

    private static DogGenealogy CreateGenealogy()
    {
        return new DogGenealogy(Guid.NewGuid());
    }

    private static DogGenealogy CreateVerifiedGenealogy()
    {
        var genealogy = CreateGenealogy();

        genealogy.AssignParents(
            Guid.NewGuid(),
            Guid.NewGuid());

        genealogy.UpdateSource(
            GenealogySource.OfficialPedigree);

        genealogy.Verify();

        return genealogy;
    }


    // ==========================================
    // CONSTRUCTOR TESTS
    // ==========================================

    [Fact]
    public void Constructor_ShouldInitializeGenealogy()
    {
        var dogId = Guid.NewGuid();

        var genealogy = new DogGenealogy(dogId);

        Assert.NotEqual(Guid.Empty, genealogy.Id);
        Assert.Equal(dogId, genealogy.DogId);

        Assert.Null(genealogy.FatherId);
        Assert.Null(genealogy.MotherId);

        Assert.False(genealogy.HasFather);
        Assert.False(genealogy.HasMother);
        Assert.False(genealogy.HasBothParents);

        Assert.Equal(
            GenealogySource.Unknown,
            genealogy.Source);

        Assert.False(genealogy.IsVerified);
        Assert.Null(genealogy.VerifiedAt);
        Assert.Null(genealogy.Notes);
        Assert.Null(genealogy.UpdatedAt);
        Assert.NotEqual(default, genealogy.CreatedAt);
    }

    [Fact]
    public void Constructor_ShouldRejectEmptyDogId()
    {
        Assert.Throws<ArgumentException>(() =>
            new DogGenealogy(Guid.Empty));
    }

    [Fact]
    public void Constructor_ShouldGenerateUniqueIds()
    {
        var first = CreateGenealogy();
        var second = CreateGenealogy();

        Assert.NotEqual(first.Id, second.Id);
    }


    // ==========================================
    // PARENT ASSIGNMENT TESTS
    // ==========================================

    [Fact]
    public void AssignFather_ShouldSetFather()
    {
        var genealogy = CreateGenealogy();
        var fatherId = Guid.NewGuid();

        genealogy.AssignFather(fatherId);

        Assert.Equal(fatherId, genealogy.FatherId);
        Assert.True(genealogy.HasFather);
        Assert.False(genealogy.HasMother);
        Assert.False(genealogy.HasBothParents);
        Assert.NotNull(genealogy.UpdatedAt);
    }

    [Fact]
    public void AssignMother_ShouldSetMother()
    {
        var genealogy = CreateGenealogy();
        var motherId = Guid.NewGuid();

        genealogy.AssignMother(motherId);

        Assert.Equal(motherId, genealogy.MotherId);
        Assert.True(genealogy.HasMother);
        Assert.False(genealogy.HasFather);
        Assert.False(genealogy.HasBothParents);
    }

    [Fact]
    public void AssignParents_ShouldSetBothParents()
    {
        var genealogy = CreateGenealogy();

        var fatherId = Guid.NewGuid();
        var motherId = Guid.NewGuid();

        genealogy.AssignParents(fatherId, motherId);

        Assert.Equal(fatherId, genealogy.FatherId);
        Assert.Equal(motherId, genealogy.MotherId);

        Assert.True(genealogy.HasBothParents);
    }

    [Fact]
    public void AssignFather_ShouldPreserveMother()
    {
        var genealogy = CreateGenealogy();
        var motherId = Guid.NewGuid();

        genealogy.AssignMother(motherId);
        genealogy.AssignFather(Guid.NewGuid());

        Assert.Equal(motherId, genealogy.MotherId);
    }

    [Fact]
    public void AssignMother_ShouldPreserveFather()
    {
        var genealogy = CreateGenealogy();
        var fatherId = Guid.NewGuid();

        genealogy.AssignFather(fatherId);
        genealogy.AssignMother(Guid.NewGuid());

        Assert.Equal(fatherId, genealogy.FatherId);
    }

    [Fact]
    public void AssignParents_ShouldAllowMissingFather()
    {
        var genealogy = CreateGenealogy();
        var motherId = Guid.NewGuid();

        genealogy.AssignParents(null, motherId);

        Assert.Null(genealogy.FatherId);
        Assert.Equal(motherId, genealogy.MotherId);
    }

    [Fact]
    public void AssignParents_ShouldAllowMissingMother()
    {
        var genealogy = CreateGenealogy();
        var fatherId = Guid.NewGuid();

        genealogy.AssignParents(fatherId, null);

        Assert.Equal(fatherId, genealogy.FatherId);
        Assert.Null(genealogy.MotherId);
    }


    // ==========================================
    // PARENT VALIDATION TESTS
    // ==========================================

    [Fact]
    public void AssignFather_ShouldRejectEmptyId()
    {
        var genealogy = CreateGenealogy();

        Assert.Throws<ArgumentException>(() =>
            genealogy.AssignFather(Guid.Empty));
    }

    [Fact]
    public void AssignMother_ShouldRejectEmptyId()
    {
        var genealogy = CreateGenealogy();

        Assert.Throws<ArgumentException>(() =>
            genealogy.AssignMother(Guid.Empty));
    }

    [Fact]
    public void AssignFather_ShouldRejectSelfReference()
    {
        var genealogy = CreateGenealogy();

        Assert.Throws<ArgumentException>(() =>
            genealogy.AssignFather(genealogy.DogId));
    }

    [Fact]
    public void AssignMother_ShouldRejectSelfReference()
    {
        var genealogy = CreateGenealogy();

        Assert.Throws<ArgumentException>(() =>
            genealogy.AssignMother(genealogy.DogId));
    }

    [Fact]
    public void AssignParents_ShouldRejectIdenticalParents()
    {
        var genealogy = CreateGenealogy();
        var parentId = Guid.NewGuid();

        Assert.Throws<ArgumentException>(() =>
            genealogy.AssignParents(parentId, parentId));
    }

    [Fact]
    public void AssignFather_ShouldRejectExistingMother()
    {
        var genealogy = CreateGenealogy();
        var motherId = Guid.NewGuid();

        genealogy.AssignMother(motherId);

        Assert.Throws<ArgumentException>(() =>
            genealogy.AssignFather(motherId));
    }

    [Fact]
    public void AssignMother_ShouldRejectExistingFather()
    {
        var genealogy = CreateGenealogy();
        var fatherId = Guid.NewGuid();

        genealogy.AssignFather(fatherId);

        Assert.Throws<ArgumentException>(() =>
            genealogy.AssignMother(fatherId));
    }


    // ==========================================
    // PARENT REMOVAL TESTS
    // ==========================================

    [Fact]
    public void RemoveFather_ShouldClearFather()
    {
        var genealogy = CreateGenealogy();

        genealogy.AssignFather(Guid.NewGuid());
        genealogy.RemoveFather();

        Assert.Null(genealogy.FatherId);
        Assert.False(genealogy.HasFather);
    }

    [Fact]
    public void RemoveMother_ShouldClearMother()
    {
        var genealogy = CreateGenealogy();

        genealogy.AssignMother(Guid.NewGuid());
        genealogy.RemoveMother();

        Assert.Null(genealogy.MotherId);
        Assert.False(genealogy.HasMother);
    }

    [Fact]
    public void RemoveParents_ShouldClearBothParents()
    {
        var genealogy = CreateGenealogy();

        genealogy.AssignParents(
            Guid.NewGuid(),
            Guid.NewGuid());

        genealogy.RemoveParents();

        Assert.Null(genealogy.FatherId);
        Assert.Null(genealogy.MotherId);
        Assert.False(genealogy.HasBothParents);
    }

    [Fact]
    public void RemoveFather_ShouldPreserveMother()
    {
        var genealogy = CreateGenealogy();
        var motherId = Guid.NewGuid();

        genealogy.AssignParents(
            Guid.NewGuid(),
            motherId);

        genealogy.RemoveFather();

        Assert.Equal(motherId, genealogy.MotherId);
    }

    [Fact]
    public void RemoveMother_ShouldPreserveFather()
    {
        var genealogy = CreateGenealogy();
        var fatherId = Guid.NewGuid();

        genealogy.AssignParents(
            fatherId,
            Guid.NewGuid());

        genealogy.RemoveMother();

        Assert.Equal(fatherId, genealogy.FatherId);
    }


    // ==========================================
    // SOURCE TESTS
    // ==========================================

    [Theory]
    [InlineData(GenealogySource.Unknown)]
    [InlineData(GenealogySource.KennelRecords)]
    [InlineData(GenealogySource.OfficialPedigree)]
    [InlineData(GenealogySource.OwnerDeclaration)]
    [InlineData(GenealogySource.DnaTest)]
    [InlineData(GenealogySource.ExternalRegistry)]
    public void UpdateSource_ShouldAcceptDefinedSource(
        GenealogySource source)
    {
        var genealogy = CreateGenealogy();

        genealogy.UpdateSource(source);

        Assert.Equal(source, genealogy.Source);
    }

    [Theory]
    [InlineData((GenealogySource)(-1))]
    [InlineData((GenealogySource)999)]
    public void UpdateSource_ShouldRejectInvalidSource(
        GenealogySource source)
    {
        var genealogy = CreateGenealogy();

        Assert.Throws<ArgumentException>(() =>
            genealogy.UpdateSource(source));
    }


    // ==========================================
    // VERIFICATION TESTS
    // ==========================================

    [Fact]
    public void Verify_ShouldVerifyCompleteGenealogy()
    {
        var genealogy = CreateGenealogy();

        genealogy.AssignParents(
            Guid.NewGuid(),
            Guid.NewGuid());

        genealogy.UpdateSource(
            GenealogySource.OfficialPedigree);

        genealogy.Verify();

        Assert.True(genealogy.IsVerified);
        Assert.NotNull(genealogy.VerifiedAt);
    }

    [Fact]
    public void Verify_ShouldRejectMissingParents()
    {
        var genealogy = CreateGenealogy();

        genealogy.UpdateSource(
            GenealogySource.OfficialPedigree);

        Assert.Throws<InvalidOperationException>(() =>
            genealogy.Verify());
    }

    [Fact]
    public void Verify_ShouldRejectMissingFather()
    {
        var genealogy = CreateGenealogy();

        genealogy.AssignMother(Guid.NewGuid());

        genealogy.UpdateSource(
            GenealogySource.OfficialPedigree);

        Assert.Throws<InvalidOperationException>(() =>
            genealogy.Verify());
    }

    [Fact]
    public void Verify_ShouldRejectMissingMother()
    {
        var genealogy = CreateGenealogy();

        genealogy.AssignFather(Guid.NewGuid());

        genealogy.UpdateSource(
            GenealogySource.OfficialPedigree);

        Assert.Throws<InvalidOperationException>(() =>
            genealogy.Verify());
    }

    [Fact]
    public void Verify_ShouldRejectUnknownSource()
    {
        var genealogy = CreateGenealogy();

        genealogy.AssignParents(
            Guid.NewGuid(),
            Guid.NewGuid());

        Assert.Throws<InvalidOperationException>(() =>
            genealogy.Verify());
    }

    [Fact]
    public void Verify_ShouldBeIdempotent()
    {
        var genealogy = CreateVerifiedGenealogy();

        var verifiedAt = genealogy.VerifiedAt;
        var updatedAt = genealogy.UpdatedAt;

        genealogy.Verify();

        Assert.Equal(verifiedAt, genealogy.VerifiedAt);
        Assert.Equal(updatedAt, genealogy.UpdatedAt);
    }

    [Fact]
    public void RevokeVerification_ShouldClearVerification()
    {
        var genealogy = CreateVerifiedGenealogy();

        genealogy.RevokeVerification();

        Assert.False(genealogy.IsVerified);
        Assert.Null(genealogy.VerifiedAt);
    }

    [Fact]
    public void RevokeVerification_ShouldBeIdempotent()
    {
        var genealogy = CreateGenealogy();

        genealogy.RevokeVerification();

        Assert.False(genealogy.IsVerified);
        Assert.Null(genealogy.VerifiedAt);
        Assert.Null(genealogy.UpdatedAt);
    }


    // ==========================================
    // VERIFICATION INVALIDATION TESTS
    // ==========================================

    [Fact]
    public void AssignFather_ShouldInvalidateVerification()
    {
        var genealogy = CreateVerifiedGenealogy();

        genealogy.AssignFather(Guid.NewGuid());

        Assert.False(genealogy.IsVerified);
        Assert.Null(genealogy.VerifiedAt);
    }

    [Fact]
    public void AssignMother_ShouldInvalidateVerification()
    {
        var genealogy = CreateVerifiedGenealogy();

        genealogy.AssignMother(Guid.NewGuid());

        Assert.False(genealogy.IsVerified);
        Assert.Null(genealogy.VerifiedAt);
    }

    [Fact]
    public void RemoveFather_ShouldInvalidateVerification()
    {
        var genealogy = CreateVerifiedGenealogy();

        genealogy.RemoveFather();

        Assert.False(genealogy.IsVerified);
        Assert.Null(genealogy.VerifiedAt);
    }

    [Fact]
    public void RemoveMother_ShouldInvalidateVerification()
    {
        var genealogy = CreateVerifiedGenealogy();

        genealogy.RemoveMother();

        Assert.False(genealogy.IsVerified);
        Assert.Null(genealogy.VerifiedAt);
    }

    [Fact]
    public void RemoveParents_ShouldInvalidateVerification()
    {
        var genealogy = CreateVerifiedGenealogy();

        genealogy.RemoveParents();

        Assert.False(genealogy.IsVerified);
        Assert.Null(genealogy.VerifiedAt);
    }

    [Fact]
    public void UpdateSource_ShouldInvalidateVerification()
    {
        var genealogy = CreateVerifiedGenealogy();

        genealogy.UpdateSource(GenealogySource.DnaTest);

        Assert.False(genealogy.IsVerified);
        Assert.Null(genealogy.VerifiedAt);
    }

    [Fact]
    public void AssignSameParents_ShouldPreserveVerification()
    {
        var genealogy = CreateVerifiedGenealogy();

        var verifiedAt = genealogy.VerifiedAt;
        var updatedAt = genealogy.UpdatedAt;

        genealogy.AssignParents(
            genealogy.FatherId,
            genealogy.MotherId);

        Assert.True(genealogy.IsVerified);
        Assert.Equal(verifiedAt, genealogy.VerifiedAt);
        Assert.Equal(updatedAt, genealogy.UpdatedAt);
    }

    [Fact]
    public void UpdateSameSource_ShouldPreserveVerification()
    {
        var genealogy = CreateVerifiedGenealogy();

        var verifiedAt = genealogy.VerifiedAt;
        var updatedAt = genealogy.UpdatedAt;

        genealogy.UpdateSource(genealogy.Source);

        Assert.True(genealogy.IsVerified);
        Assert.Equal(verifiedAt, genealogy.VerifiedAt);
        Assert.Equal(updatedAt, genealogy.UpdatedAt);
    }


    // ==========================================
    // QUERY TESTS
    // ==========================================

    [Fact]
    public void HasParent_ShouldReturnTrueForFather()
    {
        var genealogy = CreateGenealogy();
        var fatherId = Guid.NewGuid();

        genealogy.AssignFather(fatherId);

        Assert.True(genealogy.HasParent(fatherId));
    }

    [Fact]
    public void HasParent_ShouldReturnTrueForMother()
    {
        var genealogy = CreateGenealogy();
        var motherId = Guid.NewGuid();

        genealogy.AssignMother(motherId);

        Assert.True(genealogy.HasParent(motherId));
    }

    [Fact]
    public void HasParent_ShouldReturnFalseForUnknownId()
    {
        var genealogy = CreateGenealogy();

        Assert.False(genealogy.HasParent(Guid.NewGuid()));
    }

    [Fact]
    public void HasParent_ShouldReturnFalseForEmptyId()
    {
        var genealogy = CreateGenealogy();

        Assert.False(genealogy.HasParent(Guid.Empty));
    }

    [Fact]
    public void GetParentIds_ShouldReturnEmptyCollection()
    {
        var genealogy = CreateGenealogy();

        Assert.Empty(genealogy.GetParentIds());
    }

    [Fact]
    public void GetParentIds_ShouldReturnFather()
    {
        var genealogy = CreateGenealogy();
        var fatherId = Guid.NewGuid();

        genealogy.AssignFather(fatherId);

        var parents = genealogy.GetParentIds();

        Assert.Single(parents);
        Assert.Contains(fatherId, parents);
    }

    [Fact]
    public void GetParentIds_ShouldReturnMother()
    {
        var genealogy = CreateGenealogy();
        var motherId = Guid.NewGuid();

        genealogy.AssignMother(motherId);

        var parents = genealogy.GetParentIds();

        Assert.Single(parents);
        Assert.Contains(motherId, parents);
    }

    [Fact]
    public void GetParentIds_ShouldReturnBothParents()
    {
        var genealogy = CreateGenealogy();

        var fatherId = Guid.NewGuid();
        var motherId = Guid.NewGuid();

        genealogy.AssignParents(fatherId, motherId);

        var parents = genealogy.GetParentIds();

        Assert.Equal(2, parents.Count);
        Assert.Contains(fatherId, parents);
        Assert.Contains(motherId, parents);
    }


    // ==========================================
    // NOTES TESTS
    // ==========================================

    [Fact]
    public void UpdateNotes_ShouldNormalizeValue()
    {
        var genealogy = CreateGenealogy();

        genealogy.UpdateNotes("  Official pedigree  ");

        Assert.Equal("Official pedigree", genealogy.Notes);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void UpdateNotes_ShouldNormalizeEmptyValue(
        string? notes)
    {
        var genealogy = CreateGenealogy();

        genealogy.UpdateNotes("Previous notes");
        genealogy.UpdateNotes(notes);

        Assert.Null(genealogy.Notes);
    }

    [Fact]
    public void UpdateNotes_ShouldPreserveVerification()
    {
        var genealogy = CreateVerifiedGenealogy();

        genealogy.UpdateNotes("Additional information");

        Assert.True(genealogy.IsVerified);
    }


    // ==========================================
    // STATE CONSISTENCY TESTS
    // ==========================================

    [Fact]
    public void InvalidParentAssignment_ShouldPreserveState()
    {
        var genealogy = CreateVerifiedGenealogy();

        var fatherId = genealogy.FatherId;
        var motherId = genealogy.MotherId;
        var verifiedAt = genealogy.VerifiedAt;
        var updatedAt = genealogy.UpdatedAt;

        Assert.Throws<ArgumentException>(() =>
            genealogy.AssignParents(
                Guid.NewGuid(),
                genealogy.DogId));

        Assert.Equal(fatherId, genealogy.FatherId);
        Assert.Equal(motherId, genealogy.MotherId);
        Assert.Equal(verifiedAt, genealogy.VerifiedAt);
        Assert.Equal(updatedAt, genealogy.UpdatedAt);
        Assert.True(genealogy.IsVerified);
    }

    [Fact]
    public void InvalidSource_ShouldPreserveState()
    {
        var genealogy = CreateVerifiedGenealogy();

        var source = genealogy.Source;
        var verifiedAt = genealogy.VerifiedAt;
        var updatedAt = genealogy.UpdatedAt;

        Assert.Throws<ArgumentException>(() =>
            genealogy.UpdateSource((GenealogySource)999));

        Assert.Equal(source, genealogy.Source);
        Assert.Equal(verifiedAt, genealogy.VerifiedAt);
        Assert.Equal(updatedAt, genealogy.UpdatedAt);
        Assert.True(genealogy.IsVerified);
    }

    [Fact]
    public void Modification_ShouldUpdateTimestamp()
    {
        var genealogy = CreateGenealogy();

        genealogy.AssignFather(Guid.NewGuid());

        Assert.NotNull(genealogy.UpdatedAt);

        Assert.True(
            genealogy.UpdatedAt.Value >=
            genealogy.CreatedAt);
    }
}
