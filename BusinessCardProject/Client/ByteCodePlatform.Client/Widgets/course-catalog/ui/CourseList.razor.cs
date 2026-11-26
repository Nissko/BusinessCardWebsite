using BusinessCardProject.Client.Entities.course.api;
using BusinessCardProject.Client.Entities.course.model;
using CourseService.Proto;
using Microsoft.AspNetCore.Components;
namespace BusinessCardProject.Client.Widgets.course_catalog.ui;

public partial class CourseList : IDisposable
{
    [Inject] private CourseCatalogService Catalog { get; set; } = null!;
    [Inject] private NavigationManager Navigation { get; set; } = null!;
    [Inject] private ILogger<CourseList> Logger { get; set; } = null!;
    private readonly CancellationTokenSource _lifetime = new();
    private List<CourseThemeInfoResponse> _courses = [];
    private IReadOnlyList<CourseCategory> _categories = [];
    private string _search = string.Empty;
    private string _category = string.Empty;
    private CostFilter _cost = CostFilter.All;
    private int _loadedCount = 9;
    private bool _loading = true, _error;
    private bool HasFilters => !string.IsNullOrWhiteSpace(_search) || _category.Length > 0 || _cost != CostFilter.All;
    private IReadOnlyList<CourseCategory> Categories => _categories.Where(c => _courses.Any(course => course.ProgrammingLanguage?.Id == c.Id)).OrderBy(c => c.Name).ToList();
    private string CategoryName(CourseThemeInfoResponse course) => _categories.FirstOrDefault(c => c.Id == course.ProgrammingLanguage?.Id)?.Name ?? "Курс";
    private List<CourseThemeInfoResponse> FilteredCourses => _courses.Where(c =>
        (string.IsNullOrEmpty(_category) || c.ProgrammingLanguage?.Id == _category) &&
        (_cost == CostFilter.All || (_cost == CostFilter.Free ? c.IsFree : !c.IsFree)) &&
        (string.IsNullOrWhiteSpace(_search) || c.Name.Contains(_search.Trim(), StringComparison.OrdinalIgnoreCase) || c.Description.Contains(_search.Trim(), StringComparison.OrdinalIgnoreCase))).ToList();
    protected override Task OnInitializedAsync() => LoadAsync();
    private async Task LoadAsync()
    {
        _loading = true; _error = false;
        try
        {
            var courses = Catalog.GetCoursesAsync(_lifetime.Token);
            var categories = Catalog.GetCategoriesAsync(_lifetime.Token);
            await Task.WhenAll(courses, categories);
            _courses = await courses;
            _categories = await categories;
        }
        catch (Exception error)
        {
            if (!_lifetime.IsCancellationRequested)
            {
                _error = true;
                Logger.LogWarning(error, "Unable to load the course catalog.");
            }
        }
        finally { _loading = false; }
    }
    private void SetSearch(string value) { _search = value ?? string.Empty; _loadedCount = 9; }
    private void SetCategory(string value) { _category = value; _loadedCount = 9; }
    private void SetCost(CostFilter value) { _cost = value; _loadedCount = 9; }
    private void ClearFilters() { _search = string.Empty; _category = string.Empty; _cost = CostFilter.All; _loadedCount = 9; }
    private void LoadMore() => _loadedCount += 9;
    private void OnCourseSelected(Guid id) => Navigation.NavigateTo($"/course/{id}");
    public void Dispose() { _lifetime.Cancel(); _lifetime.Dispose(); }
}
