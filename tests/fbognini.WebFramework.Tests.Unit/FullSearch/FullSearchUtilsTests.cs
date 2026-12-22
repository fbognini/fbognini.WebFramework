using fbognini.WebFramework.FullSearch;
using fbognini.WebFramework.Validation;

namespace fbognini.WebFramework.Tests.Unit.FullSearch;

public class FullSearchUtilsTests
{
    [Fact]
    public void ToFullSearch_WithOnlyLength_ReturnsTheFirstPage()
    {
        var fullSearch = new FullSearchQueryParameters { PageSize = 50 }.ToFullSearch();

        var pagination = fullSearch.Pagination.ShouldNotBeNull();
        pagination.PageSize.ShouldBe(50);
        pagination.PageNumber.ShouldBe(1);
    }

    [Fact]
    public void ToFullSearch_WithStart_ReturnsThePageContainingIt()
    {
        var fullSearch = new FullSearchQueryParameters { PageSize = 50, StartIndex = 100 }.ToFullSearch();

        fullSearch.Pagination.ShouldNotBeNull().PageNumber.ShouldBe(3);
    }

    [Fact]
    public void ToFullSearch_WithoutLength_IsNotPaginated()
    {
        var fullSearch = new FullSearchQueryParameters().ToFullSearch();

        fullSearch.Pagination.ShouldBeNull();
    }

    [Theory]
    [InlineData(10, 0, 1, "start")]
    [InlineData(10, -1, null, "start")]
    [InlineData(10, null, 0, "page")]
    [InlineData(0, null, null, "length")]
    public void ToFullSearch_WithInvalidPagination_ThrowsAValidationFailureOnTheParameter(int pageSize, int? startIndex, int? pageNumber, string parameter)
    {
        var search = new FullSearchQueryParameters { PageSize = pageSize, StartIndex = startIndex, PageNumber = pageNumber };

        var exception = Should.Throw<ValidationException>(() => search.ToFullSearch());

        exception.Failures.Keys.ShouldBe(new[] { parameter });
    }

    [Fact]
    public void ToFullSearch_WithMoreSortColumnsThanDirections_ThrowsAValidationFailure()
    {
        var search = new FullSearchQueryParameters { SortColumns = new[] { "name", "date" }, SortDirections = new[] { "asc" } };

        var exception = Should.Throw<ValidationException>(() => search.ToFullSearch());

        exception.Failures.Keys.ShouldBe(new[] { "sort-dir" });
    }
}
