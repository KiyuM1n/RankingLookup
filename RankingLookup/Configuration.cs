using Dalamud.Configuration;

namespace RankingLookup;

public enum RankingSite
{
    InitEngineer = 0,
    Xivtc = 1,
}

public sealed class Configuration : IPluginConfiguration
{
    public int Version { get; set; } = 1;

    /// <summary>選單前綴 R 的顏色（UIColor 列號）；0 表示用 Dalamud 預設前綴。</summary>
    public ushort PrefixColor { get; set; } = 559;

    /// <summary>「查詢排行榜」要開啟的網站。</summary>
    public RankingSite Site { get; set; } = RankingSite.InitEngineer;
}
