using System;
using System.Diagnostics;
using Dalamud.Game.Gui.ContextMenu;
using Dalamud.Interface.Windowing;
using Dalamud.Plugin;
using Dalamud.Plugin.Services;

namespace RankingLookup;

public sealed class Plugin : IDalamudPlugin
{
    // {0} = 玩家名稱，{1} = 伺服器（皆已 URL 編碼）
    private const string InitEngineerUrl = "https://ranking.init.engineer/user/{0}?server={1}";
    private const string XivtcUrl = "https://ranking.xivtc.com/#view=me&name={0}&psrv={1}";

    // 只在這些視窗的玩家右鍵選單出現（null = 直接右鍵場景中的角色）
    private static readonly string?[] SupportedAddons =
    {
        null, "PartyMemberList", "FriendList", "FreeCompany", "LinkShell", "CrossWorldLinkshell",
        "ChatLog", "ContactList", "SocialList", "_PartyList", "LookingForGroup", "BlackList",
        "ContentMemberList", "CharacterInspect", "BeginnerChatList",
    };

    private readonly IDalamudPluginInterface pluginInterface;
    private readonly IContextMenu contextMenu;
    private readonly IPluginLog log;
    private readonly WindowSystem windowSystem = new("RankingLookup");
    private readonly MainWindow mainWindow;

    public Plugin(IDalamudPluginInterface pluginInterface, IContextMenu contextMenu, IPluginLog log)
    {
        this.pluginInterface = pluginInterface;
        this.contextMenu = contextMenu;
        this.log = log;
        this.Configuration = pluginInterface.GetPluginConfig() as Configuration ?? new Configuration();

        this.mainWindow = new MainWindow(this);
        this.windowSystem.AddWindow(this.mainWindow);

        pluginInterface.UiBuilder.Draw += this.windowSystem.Draw;
        pluginInterface.UiBuilder.OpenMainUi += this.ToggleMainWindow;
        pluginInterface.UiBuilder.OpenConfigUi += this.ToggleMainWindow;
        this.contextMenu.OnMenuOpened += this.OnMenuOpened;
    }

    public Configuration Configuration { get; }

    public void Dispose()
    {
        this.contextMenu.OnMenuOpened -= this.OnMenuOpened;
        this.pluginInterface.UiBuilder.Draw -= this.windowSystem.Draw;
        this.pluginInterface.UiBuilder.OpenMainUi -= this.ToggleMainWindow;
        this.pluginInterface.UiBuilder.OpenConfigUi -= this.ToggleMainWindow;
        this.windowSystem.RemoveAllWindows();
    }

    public void SaveConfiguration() => this.pluginInterface.SavePluginConfig(this.Configuration);

    private void ToggleMainWindow() => this.mainWindow.Toggle();

    private void OpenUrl(string format, string name, string world)
    {
        var url = string.Format(format, Uri.EscapeDataString(name), Uri.EscapeDataString(world));
        try
        {
            Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            this.log.Error(ex, "無法開啟瀏覽器：{Url}", url);
        }
    }

    private void OnMenuOpened(IMenuOpenedArgs args)
    {
        if (args.MenuType != ContextMenuType.Default || args.Target is not MenuTargetDefault target)
            return;
        if (Array.IndexOf(SupportedAddons, args.AddonName) < 0)
            return;

        var name = target.TargetName;
        if (string.IsNullOrWhiteSpace(name) || !target.TargetHomeWorld.IsValid || target.TargetHomeWorld.RowId == 0)
            return;

        var world = target.TargetHomeWorld.Value.Name.ExtractText();
        if (string.IsNullOrWhiteSpace(world))
            return;

        var item = new MenuItem
        {
            Name = "查詢排行榜",
            PrefixChar = 'R',
            // 點擊當下才讀設定，切換網站不需重開選單
            OnClicked = _ => this.OpenUrl(
                this.Configuration.Site == RankingSite.Xivtc ? XivtcUrl : InitEngineerUrl, name, world),
        };
        if (this.Configuration.PrefixColor == 0)
            item.UseDefaultPrefix = true;
        else
            item.PrefixColor = this.Configuration.PrefixColor;

        args.AddMenuItem(item);
    }
}
