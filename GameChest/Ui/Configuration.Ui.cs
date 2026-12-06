using System.Collections.Generic;

namespace GameChest;

/// <summary>
/// UI preferences saved by ZuneCommon: pages detached from the main window and the selected theme.
/// Kept in its own file under Ui/ so the test build (GameChest.Tests/GameLogic, which has no ZuneCommon reference) skips it.
/// </summary>
internal partial class Configuration : IDetachedPageStore, IEditableThemeStore {
    // "ownerId/pageId" of the pages the user moved to their own window
    public List<string> DetachedPages { get; set; } = new();
    ICollection<string> IDetachedPageStore.DetachedPages => DetachedPages;

    public string SelectedThemeId { get; set; } = ThemeManager.DefaultThemeId;
    public List<UiTheme> CustomThemes { get; set; } = new();
    IReadOnlyList<UiTheme> IThemeStore.CustomThemes => CustomThemes;
    IList<UiTheme> IEditableThemeStore.CustomThemes => CustomThemes;
}
