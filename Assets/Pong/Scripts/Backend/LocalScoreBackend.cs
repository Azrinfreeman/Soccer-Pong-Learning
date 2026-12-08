using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Offline demo backend: scores/profiles stay in browser PlayerPrefs
/// (with in-memory fallback inside sandboxed iframes). Sends nothing anywhere
/// and never touches SystemInfo.deviceName.
/// </summary>
public class LocalScoreBackend : IScoreBackend
{
    private const string DemoPrefix = "DemoScore_";

    // Placeholder rows so a first-time portfolio visitor sees a populated board.
    private static readonly ScoreEntry[] Placeholders =
    {
        new ScoreEntry { nama = "Ali Bot", score = 150, id_ingame = "demo_ali" },
        new ScoreEntry { nama = "Siti Demo", score = 100, id_ingame = "demo_siti" },
        new ScoreEntry { nama = "Ahmad Demo", score = 60, id_ingame = "demo_ahmad" },
    };

    public IEnumerator SubmitScore(string playerName, string playerId, int totalStars, int totalRounds, Action<bool, string> onDone)
    {
        string id = string.IsNullOrEmpty(playerId) ? playerName : playerId;
        string key = DemoPrefix + id;
        bool existed = !string.IsNullOrEmpty(SafePrefs.GetString(key));
        var entry = new ScoreEntry { nama = playerName ?? "", score = totalStars, id_ingame = playerId ?? "" };
        SafePrefs.SetString(key, JsonUtility.ToJson(entry));
        Debug.Log($"[Backend:Local] SubmitScore {playerName} stars={totalStars} rounds={totalRounds}");
        onDone?.Invoke(true, existed ? "Update Successful" : "Insert Successful");
        yield break;
    }

    public IEnumerator FetchRanking(Action<RankingData> onDone)
    {
        var byId = new Dictionary<string, ScoreEntry>();
        foreach (var p in Placeholders) byId[p.id_ingame] = p;

        int total = Mathf.Clamp(SafePrefs.GetInt("PlayerTotal"), 0, 100);
        for (int i = 0; i < total; i++)
        {
            string name = SafePrefs.GetString("Player_" + i);
            if (string.IsNullOrEmpty(name)) continue;
            string id = SafePrefs.GetString("Playerid_" + i);
            byId[string.IsNullOrEmpty(id) ? name : id] = new ScoreEntry
            {
                nama = name,
                score = SafePrefs.GetInt("PlayerScore_" + i),
                id_ingame = id,
            };
        }

        var list = new List<ScoreEntry>(byId.Values);
        list.Sort((a, b) => b.score.CompareTo(a.score));
        onDone?.Invoke(new RankingData { ranking = list.ToArray() });
        yield break;
    }

    public IEnumerator DeletePlayer(string playerName, Action<bool> onDone)
    {
        // Local storage cleanup itself is owned by PlayerDeleteController
        // (it also fixes up CurrentPlayer/collection UI). Here we only drop
        // the demo score blob and report success so deletion never blocks offline.
        int total = Mathf.Clamp(SafePrefs.GetInt("PlayerTotal"), 0, 100);
        for (int i = 0; i < total; i++)
        {
            if (SafePrefs.GetString("Player_" + i) == playerName)
            {
                string id = SafePrefs.GetString("Playerid_" + i);
                if (!string.IsNullOrEmpty(id)) SafePrefs.DeleteKey(DemoPrefix + id);
                SafePrefs.DeleteKey(DemoPrefix + playerName);
                break;
            }
        }
        Debug.Log($"[Backend:Local] DeletePlayer {playerName}");
        onDone?.Invoke(true);
        yield break;
    }
}
