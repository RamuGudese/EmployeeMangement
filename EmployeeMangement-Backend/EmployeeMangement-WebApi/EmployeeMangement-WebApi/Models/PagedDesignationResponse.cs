namespace EmployeeMangement_WebApi.Models
{
    /// <summary>Represents a paginated collection of designations.</summary>
    public sealed record PagedDesignationResponse(
        IReadOnlyList<Designation> Items,
        int Page,
        int PageSize,
        int TotalCount,
        int TotalPages);
}
