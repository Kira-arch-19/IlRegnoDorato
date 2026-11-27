
using IlRegnoDorato.Domain.Dogs.Entities;
using IlRegnoDorato.Domain.Dogs.Enums;
using IlRegnoDorato.Domain.Dogs.Services;

namespace IlRegnoDorato.Tests.Tests;

public class DogGenealogyServiceTests
{
    private readonly DogGenealogyService _service = new();


    // ==========================================
    // HELPERS
    // ==========================================

    private static Dog CreateDog(
        DogSex sex,
        int birthYear)
    {
        return new Dog(
            "Golden Retriever",
            sex,
            new DateOnly(birthYear, 1, 1));
    }

    private static DogGenealogy CreateGenealogy(
        Guid dogId,
        Guid? fatherId = null,
        Guid? motherId = null)
    {
        var genealogy = new DogGenealogy(dogId);

        genealogy.AssignParents(fatherId, motherId);

        return genealogy;
    }

    private static Dictionary<Guid, DogGenealogy>
        CreateGraph(params DogGenealogy[] genealogies)
    {
        return genealogies.ToDictionary(
            genealogy => genealogy.DogId);
    }


    // ==========================================
    // FATHER VALIDATION TESTS
    // ==========================================

    [Fact]
    public void ValidateFather_ShouldAcceptValidFather()
    {
        var child = CreateDog(DogSex.Male, 2024);
        var father = CreateDog(DogSex.Male, 2020);

        var exception = Record.Exception(() =>
            _service.ValidateFather(child, father));

        Assert.Null(exception);
    }

    [Theory]
    [InlineData(DogSex.Female)]
    [InlineData(DogSex.Unknown)]
    public void ValidateFather_ShouldRejectInvalidSex(
        DogSex sex)
    {
        var child = CreateDog(DogSex.Male, 2024);
        var father = CreateDog(sex, 2020);

        Assert.Throws<InvalidOperationException>(() =>
            _service.ValidateFather(child, father));
    }

    [Fact]
    public void ValidateFather_ShouldRejectSelfReference()
    {
        var dog = CreateDog(DogSex.Male, 2020);

        Assert.Throws<InvalidOperationException>(() =>
            _service.ValidateFather(dog, dog));
    }

    [Theory]
    [InlineData(2024)]
    [InlineData(2025)]
    public void ValidateFather_ShouldRejectInvalidBirthDate(
        int fatherBirthYear)
    {
        var child = CreateDog(DogSex.Male, 2024);

        var father = CreateDog(
            DogSex.Male,
            fatherBirthYear);

        Assert.Throws<InvalidOperationException>(() =>
            _service.ValidateFather(child, father));
    }

    [Fact]
    public void ValidateFather_ShouldRejectNullChild()
    {
        var father = CreateDog(DogSex.Male, 2020);

        Assert.Throws<ArgumentNullException>(() =>
            _service.ValidateFather(null!, father));
    }

    [Fact]
    public void ValidateFather_ShouldRejectNullFather()
    {
        var child = CreateDog(DogSex.Male, 2024);

        Assert.Throws<ArgumentNullException>(() =>
            _service.ValidateFather(child, null!));
    }


    // ==========================================
    // MOTHER VALIDATION TESTS
    // ==========================================

    [Fact]
    public void ValidateMother_ShouldAcceptValidMother()
    {
        var child = CreateDog(DogSex.Male, 2024);
        var mother = CreateDog(DogSex.Female, 2020);

        var exception = Record.Exception(() =>
            _service.ValidateMother(child, mother));

        Assert.Null(exception);
    }

    [Theory]
    [InlineData(DogSex.Male)]
    [InlineData(DogSex.Unknown)]
    public void ValidateMother_ShouldRejectInvalidSex(
        DogSex sex)
    {
        var child = CreateDog(DogSex.Male, 2024);
        var mother = CreateDog(sex, 2020);

        Assert.Throws<InvalidOperationException>(() =>
            _service.ValidateMother(child, mother));
    }

    [Fact]
    public void ValidateMother_ShouldRejectSelfReference()
    {
        var dog = CreateDog(DogSex.Female, 2020);

        Assert.Throws<InvalidOperationException>(() =>
            _service.ValidateMother(dog, dog));
    }

    [Theory]
    [InlineData(2024)]
    [InlineData(2025)]
    public void ValidateMother_ShouldRejectInvalidBirthDate(
        int motherBirthYear)
    {
        var child = CreateDog(DogSex.Male, 2024);

        var mother = CreateDog(
            DogSex.Female,
            motherBirthYear);

        Assert.Throws<InvalidOperationException>(() =>
            _service.ValidateMother(child, mother));
    }

    [Fact]
    public void ValidateMother_ShouldRejectNullChild()
    {
        var mother = CreateDog(DogSex.Female, 2020);

        Assert.Throws<ArgumentNullException>(() =>
            _service.ValidateMother(null!, mother));
    }

    [Fact]
    public void ValidateMother_ShouldRejectNullMother()
    {
        var child = CreateDog(DogSex.Male, 2024);

        Assert.Throws<ArgumentNullException>(() =>
            _service.ValidateMother(child, null!));
    }


    // ==========================================
    // CYCLE DETECTION TESTS
    // ==========================================

    [Fact]
    public void WouldCreateCycle_ShouldDetectSelfReference()
    {
        var dogId = Guid.NewGuid();
        var graph = CreateGraph();

        bool result = _service.WouldCreateCycle(
            dogId,
            dogId,
            graph);

        Assert.True(result);
    }

    [Fact]
    public void WouldCreateCycle_ShouldDetectDirectCycle()
    {
        var dogA = Guid.NewGuid();
        var dogB = Guid.NewGuid();

        var graph = CreateGraph(
            CreateGenealogy(dogB, dogA));

        bool result = _service.WouldCreateCycle(
            dogA,
            dogB,
            graph);

        Assert.True(result);
    }

    [Fact]
    public void WouldCreateCycle_ShouldDetectIndirectCycle()
    {
        var dogA = Guid.NewGuid();
        var dogB = Guid.NewGuid();
        var dogC = Guid.NewGuid();

        var graph = CreateGraph(
            CreateGenealogy(dogB, dogC),
            CreateGenealogy(dogC, dogA));

        bool result = _service.WouldCreateCycle(
            dogA,
            dogB,
            graph);

        Assert.True(result);
    }

    [Fact]
    public void WouldCreateCycle_ShouldDetectDeepCycle()
    {
        var ids = Enumerable.Range(0, 10)
            .Select(_ => Guid.NewGuid())
            .ToArray();

        var graph = CreateGraph();

        for (int i = 1; i < ids.Length - 1; i++)
        {
            graph.Add(
                ids[i],
                CreateGenealogy(ids[i], ids[i + 1]));
        }

        graph.Add(
            ids[^1],
            CreateGenealogy(ids[^1], ids[0]));

        bool result = _service.WouldCreateCycle(
            ids[0],
            ids[1],
            graph);

        Assert.True(result);
    }

    [Fact]
    public void WouldCreateCycle_ShouldAllowUnrelatedParent()
    {
        var dogId = Guid.NewGuid();
        var parentId = Guid.NewGuid();

        var graph = CreateGraph();

        bool result = _service.WouldCreateCycle(
            dogId,
            parentId,
            graph);

        Assert.False(result);
    }

    [Fact]
    public void WouldCreateCycle_ShouldAllowValidAncestor()
    {
        var child = Guid.NewGuid();
        var parent = Guid.NewGuid();
        var grandparent = Guid.NewGuid();

        var graph = CreateGraph(
            CreateGenealogy(child, parent),
            CreateGenealogy(parent, grandparent));

        bool result = _service.WouldCreateCycle(
            child,
            parent,
            graph);

        Assert.False(result);
    }

    [Fact]
    public void WouldCreateCycle_ShouldHandleSharedAncestor()
    {
        var dog = Guid.NewGuid();
        var proposedParent = Guid.NewGuid();

        var father = Guid.NewGuid();
        var mother = Guid.NewGuid();
        var sharedAncestor = Guid.NewGuid();

        var graph = CreateGraph(
            CreateGenealogy(
                proposedParent,
                father,
                mother),

            CreateGenealogy(father, sharedAncestor),

            CreateGenealogy(mother, sharedAncestor));

        bool result = _service.WouldCreateCycle(
            dog,
            proposedParent,
            graph);

        Assert.False(result);
    }

    [Fact]
    public void WouldCreateCycle_ShouldHandleExistingUnrelatedCycle()
    {
        var dog = Guid.NewGuid();
        var dogA = Guid.NewGuid();
        var dogB = Guid.NewGuid();

        var graph = CreateGraph(
            CreateGenealogy(dogA, dogB),
            CreateGenealogy(dogB, dogA));

        bool result = _service.WouldCreateCycle(
            dog,
            dogA,
            graph);

        Assert.False(result);
    }

    [Fact]
    public void WouldCreateCycle_ShouldRejectEmptyDogId()
    {
        Assert.Throws<ArgumentException>(() =>
            _service.WouldCreateCycle(
                Guid.Empty,
                Guid.NewGuid(),
                CreateGraph()));
    }

    [Fact]
    public void WouldCreateCycle_ShouldRejectEmptyParentId()
    {
        Assert.Throws<ArgumentException>(() =>
            _service.WouldCreateCycle(
                Guid.NewGuid(),
                Guid.Empty,
                CreateGraph()));
    }

    [Fact]
    public void WouldCreateCycle_ShouldRejectNullGraph()
    {
        Assert.Throws<ArgumentNullException>(() =>
            _service.WouldCreateCycle(
                Guid.NewGuid(),
                Guid.NewGuid(),
                null!));
    }


    // ==========================================
    // ANCESTOR DISCOVERY TESTS
    // ==========================================

    [Fact]
    public void GetAncestors_ShouldReturnEmptyForUnknownDog()
    {
        var result = _service.GetAncestors(
            Guid.NewGuid(),
            CreateGraph());

        Assert.Empty(result);
    }

    [Fact]
    public void GetAncestors_ShouldReturnEmptyWithoutParents()
    {
        var dogId = Guid.NewGuid();

        var graph = CreateGraph(
            CreateGenealogy(dogId));

        var result = _service.GetAncestors(
            dogId,
            graph);

        Assert.Empty(result);
    }

    [Fact]
    public void GetAncestors_ShouldReturnDirectParents()
    {
        var dog = Guid.NewGuid();
        var father = Guid.NewGuid();
        var mother = Guid.NewGuid();

        var graph = CreateGraph(
            CreateGenealogy(dog, father, mother));

        var result = _service.GetAncestors(
            dog,
            graph);

        Assert.Equal(2, result.Count);
        Assert.Contains(father, result);
        Assert.Contains(mother, result);
    }

    [Fact]
    public void GetAncestors_ShouldReturnMultipleGenerations()
    {
        var dog = Guid.NewGuid();

        var father = Guid.NewGuid();
        var mother = Guid.NewGuid();

        var grandfather1 = Guid.NewGuid();
        var grandmother1 = Guid.NewGuid();

        var grandfather2 = Guid.NewGuid();
        var grandmother2 = Guid.NewGuid();

        var graph = CreateGraph(
            CreateGenealogy(dog, father, mother),

            CreateGenealogy(
                father,
                grandfather1,
                grandmother1),

            CreateGenealogy(
                mother,
                grandfather2,
                grandmother2));

        var result = _service.GetAncestors(
            dog,
            graph,
            2);

        var expected = new HashSet<Guid>
        {
            father,
            mother,
            grandfather1,
            grandmother1,
            grandfather2,
            grandmother2
        };

        Assert.True(expected.SetEquals(result));
    }

    [Theory]
    [InlineData(1, 1)]
    [InlineData(2, 2)]
    [InlineData(3, 3)]
    [InlineData(4, 3)]
    public void GetAncestors_ShouldRespectGenerationLimit(
        int maxGenerations,
        int expectedCount)
    {
        var dog = Guid.NewGuid();
        var father = Guid.NewGuid();
        var grandfather = Guid.NewGuid();
        var greatGrandfather = Guid.NewGuid();

        var graph = CreateGraph(
            CreateGenealogy(dog, father),

            CreateGenealogy(father, grandfather),

            CreateGenealogy(
                grandfather,
                greatGrandfather));

        var result = _service.GetAncestors(
            dog,
            graph,
            maxGenerations);

        Assert.Equal(expectedCount, result.Count);
    }

    [Fact]
    public void GetAncestors_ShouldExcludeRootDog()
    {
        var dog = Guid.NewGuid();
        var father = Guid.NewGuid();

        var graph = CreateGraph(
            CreateGenealogy(dog, father));

        var result = _service.GetAncestors(
            dog,
            graph);

        Assert.DoesNotContain(dog, result);
    }

    [Fact]
    public void GetAncestors_ShouldRemoveDuplicateAncestors()
    {
        var dog = Guid.NewGuid();
        var father = Guid.NewGuid();
        var mother = Guid.NewGuid();
        var sharedAncestor = Guid.NewGuid();

        var graph = CreateGraph(
            CreateGenealogy(dog, father, mother),

            CreateGenealogy(father, sharedAncestor),

            CreateGenealogy(mother, sharedAncestor));

        var result = _service.GetAncestors(
            dog,
            graph,
            5);

        Assert.Equal(3, result.Count);

        Assert.Contains(father, result);
        Assert.Contains(mother, result);
        Assert.Contains(sharedAncestor, result);
    }

    [Fact]
    public void GetAncestors_ShouldHandleIncompleteGenealogy()
    {
        var dog = Guid.NewGuid();
        var father = Guid.NewGuid();

        var graph = CreateGraph(
            CreateGenealogy(dog, father));

        var result = _service.GetAncestors(
            dog,
            graph,
            10);

        Assert.Single(result);
        Assert.Contains(father, result);
    }

    [Fact]
    public void GetAncestors_ShouldHandleExistingCycle()
    {
        var dogA = Guid.NewGuid();
        var dogB = Guid.NewGuid();
        var dogC = Guid.NewGuid();

        var graph = CreateGraph(
            CreateGenealogy(dogA, dogB),

            CreateGenealogy(dogB, dogC),

            CreateGenealogy(dogC, dogA));

        var result = _service.GetAncestors(
            dogA,
            graph,
            10);

        Assert.Equal(2, result.Count);
        Assert.Contains(dogB, result);
        Assert.Contains(dogC, result);
        Assert.DoesNotContain(dogA, result);
    }

    [Fact]
    public void GetAncestors_ShouldUseShortestGenerationPath()
    {
        var dog = Guid.NewGuid();
        var father = Guid.NewGuid();
        var mother = Guid.NewGuid();
        var intermediate = Guid.NewGuid();
        var sharedAncestor = Guid.NewGuid();
        var olderAncestor = Guid.NewGuid();

        var graph = CreateGraph(
            CreateGenealogy(dog, father, mother),

            CreateGenealogy(father, intermediate),

            CreateGenealogy(intermediate, sharedAncestor),

            CreateGenealogy(mother, sharedAncestor),

            CreateGenealogy(sharedAncestor, olderAncestor));

        var result = _service.GetAncestors(
            dog,
            graph,
            3);

        Assert.Contains(olderAncestor, result);
        Assert.Equal(5, result.Count);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-10)]
    public void GetAncestors_ShouldRejectInvalidGenerationLimit(
        int maxGenerations)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            _service.GetAncestors(
                Guid.NewGuid(),
                CreateGraph(),
                maxGenerations));
    }

    [Fact]
    public void GetAncestors_ShouldRejectEmptyDogId()
    {
        Assert.Throws<ArgumentException>(() =>
            _service.GetAncestors(
                Guid.Empty,
                CreateGraph()));
    }

    [Fact]
    public void GetAncestors_ShouldRejectNullGraph()
    {
        Assert.Throws<ArgumentNullException>(() =>
            _service.GetAncestors(
                Guid.NewGuid(),
                null!));
    }


    // ==========================================
    // COMMON ANCESTOR TESTS
    // ==========================================

    [Fact]
    public void GetCommonAncestors_ShouldReturnEmptyForUnrelatedDogs()
    {
        var dogA = Guid.NewGuid();
        var dogB = Guid.NewGuid();

        var graph = CreateGraph(
            CreateGenealogy(
                dogA,
                Guid.NewGuid(),
                Guid.NewGuid()),

            CreateGenealogy(
                dogB,
                Guid.NewGuid(),
                Guid.NewGuid()));

        var result = _service.GetCommonAncestors(
            dogA,
            dogB,
            graph);

        Assert.Empty(result);
    }

    [Fact]
    public void GetCommonAncestors_ShouldFindSharedFather()
    {
        var dogA = Guid.NewGuid();
        var dogB = Guid.NewGuid();
        var father = Guid.NewGuid();

        var graph = CreateGraph(
            CreateGenealogy(
                dogA,
                father,
                Guid.NewGuid()),

            CreateGenealogy(
                dogB,
                father,
                Guid.NewGuid()));

        var result = _service.GetCommonAncestors(
            dogA,
            dogB,
            graph);

        Assert.Single(result);
        Assert.Contains(father, result);
    }

    [Fact]
    public void GetCommonAncestors_ShouldFindBothSharedParents()
    {
        var dogA = Guid.NewGuid();
        var dogB = Guid.NewGuid();

        var father = Guid.NewGuid();
        var mother = Guid.NewGuid();

        var graph = CreateGraph(
            CreateGenealogy(dogA, father, mother),

            CreateGenealogy(dogB, father, mother));

        var result = _service.GetCommonAncestors(
            dogA,
            dogB,
            graph);

        Assert.Equal(2, result.Count);
        Assert.Contains(father, result);
        Assert.Contains(mother, result);
    }

    [Fact]
    public void GetCommonAncestors_ShouldFindSharedGrandparent()
    {
        var dogA = Guid.NewGuid();
        var dogB = Guid.NewGuid();

        var fatherA = Guid.NewGuid();
        var fatherB = Guid.NewGuid();

        var grandfather = Guid.NewGuid();

        var graph = CreateGraph(
            CreateGenealogy(dogA, fatherA),

            CreateGenealogy(dogB, fatherB),

            CreateGenealogy(fatherA, grandfather),

            CreateGenealogy(fatherB, grandfather));

        var result = _service.GetCommonAncestors(
            dogA,
            dogB,
            graph,
            2);

        Assert.Single(result);
        Assert.Contains(grandfather, result);
    }

    [Fact]
    public void GetCommonAncestors_ShouldRespectGenerationLimit()
    {
        var dogA = Guid.NewGuid();
        var dogB = Guid.NewGuid();

        var fatherA = Guid.NewGuid();
        var fatherB = Guid.NewGuid();

        var grandfather = Guid.NewGuid();

        var graph = CreateGraph(
            CreateGenealogy(dogA, fatherA),

            CreateGenealogy(dogB, fatherB),

            CreateGenealogy(fatherA, grandfather),

            CreateGenealogy(fatherB, grandfather));

        var result = _service.GetCommonAncestors(
            dogA,
            dogB,
            graph,
            1);

        Assert.Empty(result);
    }

    [Fact]
    public void GetCommonAncestors_ShouldReturnUniqueResults()
    {
        var dogA = Guid.NewGuid();
        var dogB = Guid.NewGuid();

        var father = Guid.NewGuid();
        var mother = Guid.NewGuid();
        var ancestor = Guid.NewGuid();

        var graph = CreateGraph(
            CreateGenealogy(dogA, father, mother),

            CreateGenealogy(dogB, father, mother),

            CreateGenealogy(father, ancestor),

            CreateGenealogy(mother, ancestor));

        var result = _service.GetCommonAncestors(
            dogA,
            dogB,
            graph);

        Assert.Equal(3, result.Count);

        Assert.Contains(father, result);
        Assert.Contains(mother, result);
        Assert.Contains(ancestor, result);
    }

    [Fact]
    public void GetCommonAncestors_ShouldHandleUnknownDog()
    {
        var dog = Guid.NewGuid();

        var graph = CreateGraph(
            CreateGenealogy(dog, Guid.NewGuid()));

        var result = _service.GetCommonAncestors(
            dog,
            Guid.NewGuid(),
            graph);

        Assert.Empty(result);
    }

    [Fact]
    public void GetCommonAncestors_ShouldBeSymmetric()
    {
        var dogA = Guid.NewGuid();
        var dogB = Guid.NewGuid();
        var father = Guid.NewGuid();

        var graph = CreateGraph(
            CreateGenealogy(dogA, father),

            CreateGenealogy(dogB, father));

        var first = _service.GetCommonAncestors(
            dogA,
            dogB,
            graph);

        var second = _service.GetCommonAncestors(
            dogB,
            dogA,
            graph);

        Assert.True(
            new HashSet<Guid>(first).SetEquals(second));
    }
}
