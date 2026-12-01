using System;
using System.Diagnostics;
using Dalamud.Game.Gui.ContextMenu;
using Dalamud.Plugin;
using Dalamud.Plugin.Services;

namespace RankingLookup;

public sealed class Plugin : IDalamudPlugin
{
    private const string UrlFormat = "https://ranking.init.engineer/user/{0}?server={1}";

    // 只在這些視窗的玩家右鍵選單出現（null = 直接右鍵場景中的角色）
    private static readonly string?[] SupportedAddons =
    {
        null, "PartyMemberList", "FriendList", "FreeCompany", "LinkShell", "CrossWorldLinkshell",
        "ChatLog", "ContactList", "SocialList", "_PartyList", "LookingForGroup", "BlackList",
        "ContentMemberList", "CharacterInspect", "BeginnerChatList",
    };

    private readonly IContextMenu contextMenu;
    private readonly IPluginLog log;

    public Plugin(IContextMenu contextMenu, IPluginLog log)
    {
        this.contextMenu = contextMenu;
        this.log = log;
        this.contextMenu.OnMenuOpened += this.OnMenuOpened;
    }

    public void Dispose()
    {
        this.contextMenu.OnMenuOpened -= this.OnMenuOpened;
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

        args.AddMenuItem(new MenuItem
        {
            Name = "查詢排行榜",
            PrefixChar = 'R',
            PrefixColor = 559, // UIColor #FFE119 金黃色
            OnClicked = _ => this.OpenRanking(name, world),
        });
    }

    private void OpenRanking(string name, string world)
    {
        var url = string.Format(UrlFormat, Uri.EscapeDataString(name), Uri.EscapeDataString(world));
        try
        {
            Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            this.log.Error(ex, "無法開啟瀏覽器：{Url}", url);
        }
    }
}
