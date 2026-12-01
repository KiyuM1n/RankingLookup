using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Windowing;

namespace RankingLookup;

public sealed class MainWindow : Window
{
    // UIColor 列號與對應的預覽色
    private static readonly (string Label, ushort Id, Vector4 Rgba)[] ColorOptions =
    {
        ("金黃", 559, new Vector4(1f, 0xE1 / 255f, 0x19 / 255f, 1f)),
        ("淡黃", 25, new Vector4(1f, 1f, 0x67 / 255f, 1f)),
        ("橘色", 500, new Vector4(1f, 0x7B / 255f, 0x1A / 255f, 1f)),
        ("Dalamud 預設", 0, new Vector4(0.7f, 0.6f, 1f, 1f)),
    };

    private readonly Plugin plugin;

    public MainWindow(Plugin plugin)
        : base("Ranking Lookup 設定###RankingLookupMain", ImGuiWindowFlags.AlwaysAutoResize)
    {
        this.plugin = plugin;
    }

    public override void Draw()
    {
        var config = this.plugin.Configuration;

        ImGui.TextUnformatted("「查詢排行榜」要開啟的網站");
        if (ImGui.RadioButton("ranking.init.engineer", config.Site == RankingSite.InitEngineer))
        {
            config.Site = RankingSite.InitEngineer;
            this.plugin.SaveConfiguration();
        }

        if (ImGui.RadioButton("ranking.xivtc.com", config.Site == RankingSite.Xivtc))
        {
            config.Site = RankingSite.Xivtc;
            this.plugin.SaveConfiguration();
        }

        ImGui.Separator();
        ImGui.TextUnformatted("右鍵選單前綴 R 的顏色");
        foreach (var (label, id, rgba) in ColorOptions)
        {
            if (ImGui.RadioButton($"##color{id}", config.PrefixColor == id))
            {
                config.PrefixColor = id;
                this.plugin.SaveConfiguration();
            }

            ImGui.SameLine();
            ImGui.TextColored(rgba, $"R  {label}");
        }
    }
}
