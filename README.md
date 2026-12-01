# RankingLookup

FFXIV 繁中服的 Dalamud 插件（API 13）。在玩家的右鍵選單加入「查詢排行榜」，點下後用瀏覽器開啟該玩家在 [FFXIV 繁中服排行榜](https://ranking.init.engineer/) 的頁面：

```
https://ranking.init.engineer/user/<玩家名稱>?server=<原始伺服器>
```

## 建置

需要 .NET 9 SDK 與已安裝的 Dalamud（API 13）。

```powershell
dotnet build RankingLookup/RankingLookup.csproj -c Release "-p:DalamudLibPath=<Dalamud 所在資料夾>\\"
```

輸出在 `RankingLookup/bin/Release/`。

## 安裝（開發版）

1. `/xlsettings` → 試驗性功能 → 開發版外掛程式位置，貼上 `RankingLookup.dll` 的完整路徑並儲存。
2. `/xlplugins` → 開發工具 → 啟用 RankingLookup。
