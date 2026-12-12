using Sovrant.Desktop.ViewModels;

namespace Sovrant.Ui.Tests;

/// <summary>Phase 153 - the paging model behind every Desktop gallery and table.</summary>
public sealed class GalleryPagingTests
{
    [Fact]
    public void ShortLists_ShowJustTheCount_AndNoButtons()
    {
        var p = new GalleryPaging { Noun = "skills" };
        p.SetTotal(9);
        Assert.False(p.ShowControls);
        Assert.Equal("9 skills", p.Range);
    }

    [Fact]
    public void Range_SaysWhichItemsAreOnThePage()
    {
        var p = new GalleryPaging { Noun = "skills" };
        p.SetTotal(32);
        Assert.Equal("1-12 of 32", p.Range);
        p.NextCommand.Execute(null);
        p.NextCommand.Execute(null);
        Assert.Equal("25-32 of 32", p.Range);
        Assert.False(p.HasNext);
    }

    [Fact]
    public void Slice_TakesOnlyThePageOfTheWholeList()
    {
        var p = new GalleryPaging();
        var all = Enumerable.Range(1, 30).ToList();
        p.SetTotal(all.Count);
        p.GoToCommand.Execute(3);
        Assert.Equal([25, 26, 27, 28, 29, 30], p.Slice(all));
    }

    [Fact]
    public void ChangingPageSize_RestartsAtPageOne_AndTellsTheOwner()
    {
        var p = new GalleryPaging();
        p.SetTotal(100);
        p.GoToCommand.Execute(4);
        var raised = 0;
        p.Changed += (_, _) => raised++;
        p.PageSize = 24;
        Assert.Equal(1, p.Page);
        Assert.Equal(5, p.PageCount);
        Assert.True(raised >= 1);
    }

    [Fact]
    public void SetTotal_KeepsThePageInRange_AndCanResetToTheFirstPage()
    {
        var p = new GalleryPaging();
        p.SetTotal(100);
        p.GoToCommand.Execute(9);
        p.SetTotal(20);
        Assert.Equal(2, p.Page); // clamped, not reset
        p.SetTotal(100, resetToFirstPage: true);
        Assert.Equal(1, p.Page);
    }

    [Fact]
    public void SettingTheTotal_DoesNotCountAsAPersonChangingPage()
    {
        var p = new GalleryPaging();
        var raised = 0;
        p.Changed += (_, _) => raised++;
        p.SetTotal(50);
        p.SetTotal(10, resetToFirstPage: true);
        Assert.Equal(0, raised);
    }

    [Fact]
    public void Numbers_CollapseLongRanges_WithEllipses_AndMarkTheCurrentPage()
    {
        var p = new GalleryPaging();
        p.SetTotal(12 * 20);
        p.GoToCommand.Execute(10);
        var shown = p.Numbers.Select(n => n.Text).ToList();
        Assert.Equal(["1", "…", "9", "10", "11", "…", "20"], shown);
        Assert.Equal(10, Assert.Single(p.Numbers, n => n.IsCurrent).Number);
    }

    [Fact]
    public void GoTo_IgnoresPagesOutsideTheList()
    {
        var p = new GalleryPaging();
        p.SetTotal(30);
        p.GoToCommand.Execute(0);
        p.GoToCommand.Execute(99);
        Assert.Equal(1, p.Page);
    }
}
