namespace GroupFlowApi.DTOs;

/// <summary>
/// A student who is a member of a group (sent to the client inside StudentGroupDto).
/// </summary>
public class GroupMemberDto
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;
}