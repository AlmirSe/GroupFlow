using Xunit;
using GroupFlow.Data;
using GroupFlow.Models;
using GroupFlow.Repositories;
using Microsoft.EntityFrameworkCore;

namespace GroupFlow.Tests;

public class StudentGroupRepositoryTests
{
    private GroupFlowDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<GroupFlowDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new GroupFlowDbContext(options);
    }

    // ==================================================
    // POSITIVE TESTS - 6
    // ==================================================

    [Fact]
    public async Task AddAsync_ValidGroup_AddsGroup()
    {
        using var context = CreateContext();
        var repository = new StudentGroupRepository(context);

        var group = new StudentGroup
        {
            GroupName = "Group A",
            ProjectTopic = "Web Application",
            CourseSessionId = 1
        };

        await repository.AddAsync(group);

        var savedGroup =
            await context.StudentGroups.FirstOrDefaultAsync();

        Assert.NotNull(savedGroup);
        Assert.Equal("Group A", savedGroup.GroupName);
    }

    [Fact]
    public async Task GetByIdAsync_ExistingGroup_ReturnsGroup()
    {
        using var context = CreateContext();

        var group = new StudentGroup
        {
            GroupName = "Group B",
            ProjectTopic = "API",
            CourseSessionId = 1
        };

        context.StudentGroups.Add(group);
        await context.SaveChangesAsync();

        var repository = new StudentGroupRepository(context);

        var result = await repository.GetByIdAsync(group.Id);

        Assert.NotNull(result);
        Assert.Equal("Group B", result.GroupName);
    }

    [Fact]
    public async Task UpdateAsync_ExistingGroup_UpdatesGroup()
    {
        using var context = CreateContext();

        var group = new StudentGroup
        {
            GroupName = "Old Name",
            ProjectTopic = "Old Topic",
            CourseSessionId = 1
        };

        context.StudentGroups.Add(group);
        await context.SaveChangesAsync();

        var repository = new StudentGroupRepository(context);

        group.GroupName = "Updated Name";
        group.ProjectTopic = "Updated Topic";

        await repository.UpdateAsync(group);

        var updatedGroup =
            await context.StudentGroups.FindAsync(group.Id);

        Assert.NotNull(updatedGroup);
        Assert.Equal("Updated Name", updatedGroup.GroupName);
        Assert.Equal("Updated Topic", updatedGroup.ProjectTopic);
    }

    [Fact]
    public async Task MembershipExistsAsync_ExistingMembership_ReturnsTrue()
    {
        using var context = CreateContext();

        var membership = new GroupMembership
        {
            CourseMemberId = 1,
            StudentGroupId = 1
        };

        context.GroupMemberships.Add(membership);
        await context.SaveChangesAsync();

        var repository = new StudentGroupRepository(context);

        var result =
            await repository.MembershipExistsAsync(1, 1);

        Assert.True(result);
    }

    [Fact]
    public async Task GetGroupMemberCountAsync_GroupWithMembers_ReturnsCorrectCount()
    {
        using var context = CreateContext();

        context.GroupMemberships.AddRange(
            new GroupMembership
            {
                CourseMemberId = 1,
                StudentGroupId = 1
            },
            new GroupMembership
            {
                CourseMemberId = 2,
                StudentGroupId = 1
            });

        await context.SaveChangesAsync();

        var repository = new StudentGroupRepository(context);

        var result =
            await repository.GetGroupMemberCountAsync(1);

        Assert.Equal(2, result);
    }

    [Fact]
    public async Task GetByCourseAsync_MatchingSearch_ReturnsCorrectGroup()
    {
        using var context = CreateContext();

        context.StudentGroups.AddRange(
            new StudentGroup
            {
                GroupName = "Alpha",
                ProjectTopic = "Artificial Intelligence",
                CourseSessionId = 1
            },
            new StudentGroup
            {
                GroupName = "Beta",
                ProjectTopic = "Database",
                CourseSessionId = 1
            });

        await context.SaveChangesAsync();

        var repository = new StudentGroupRepository(context);

        var result =
            await repository.GetByCourseAsync(
                1,
                "Alpha",
                "Artificial");

        Assert.Single(result);
        Assert.Equal("Alpha", result[0].GroupName);
    }

    // ==================================================
    // NEGATIVE TESTS - 6
    // ==================================================

    [Fact]
    public async Task GetByIdAsync_NonExistingGroup_ReturnsNull()
    {
        using var context = CreateContext();
        var repository = new StudentGroupRepository(context);

        var result = await repository.GetByIdAsync(999);

        Assert.Null(result);
    }

    [Fact]
    public async Task MembershipExistsAsync_NonExistingMembership_ReturnsFalse()
    {
        using var context = CreateContext();
        var repository = new StudentGroupRepository(context);

        var result =
            await repository.MembershipExistsAsync(999, 999);

        Assert.False(result);
    }

    [Fact]
    public async Task GetMembershipAsync_NonExistingMembership_ReturnsNull()
    {
        using var context = CreateContext();
        var repository = new StudentGroupRepository(context);

        var result =
            await repository.GetMembershipAsync(999, 999);

        Assert.Null(result);
    }

    [Fact]
    public async Task MemberHasGroupInCourseAsync_MemberWithoutGroup_ReturnsFalse()
    {
        using var context = CreateContext();
        var repository = new StudentGroupRepository(context);

        var result =
            await repository.MemberHasGroupInCourseAsync(
                999,
                1);

        Assert.False(result);
    }

    [Fact]
    public async Task GetGroupMemberCountAsync_EmptyGroup_ReturnsZero()
    {
        using var context = CreateContext();
        var repository = new StudentGroupRepository(context);

        var result =
            await repository.GetGroupMemberCountAsync(999);

        Assert.Equal(0, result);
    }

    [Fact]
    public async Task GetByCourseAsync_NonMatchingSearch_ReturnsEmptyList()
    {
        using var context = CreateContext();

        context.StudentGroups.Add(
            new StudentGroup
            {
                GroupName = "Alpha",
                ProjectTopic = "Artificial Intelligence",
                CourseSessionId = 1
            });

        await context.SaveChangesAsync();

        var repository = new StudentGroupRepository(context);

        var result =
            await repository.GetByCourseAsync(
                1,
                "DoesNotExist",
                "Nothing");

        Assert.Empty(result);
    }
}