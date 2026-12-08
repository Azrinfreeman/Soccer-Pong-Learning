using System;
using System.Collections;
using UnityEngine;

/// <summary>DTO matching the server ranking JSON shape ({ "ranking": [...] }).</summary>
[Serializable]
public class ScoreEntry
{
    public string nama;
    public int score;
    public string id_ingame;
}

[Serializable]
public class RankingData
{
    public ScoreEntry[] ranking;
    public static RankingData Empty => new RankingData { ranking = Array.Empty<ScoreEntry>() };
}

public interface IScoreBackend
{
    /// <summary>onDone(ok, serverMessage). Message mirrors legacy "Insert Successful"/"Update Successful" text when available.</summary>
    IEnumerator SubmitScore(string playerName, string playerId, int totalStars, int totalRounds, Action<bool, string> onDone);
    IEnumerator FetchRanking(Action<RankingData> onDone);
    IEnumerator DeletePlayer(string playerName, Action<bool> onDone);
}

/// <summary>
/// PlayerPrefs access that never throws: inside a sandboxed portfolio iframe
/// (no same-origin storage) Unity storage calls can fail, so every call falls
/// back to a static in-memory dictionary for the session.
/// </summary>
public static class SafePrefs
{
    private static readonly System.Collections.Generic.Dictionary<string, string> Memory =
        new System.Collections.Generic.Dictionary<string, string>();

    public static string GetString(string key, string fallback = "")
    {
        try { return PlayerPrefs.GetString(key, fallback); }
        catch (Exception) { return Memory.TryGetValue(key, out var v) ? v : fallback; }
    }

    public static int GetInt(string key, int fallback = 0)
    {
        try { return PlayerPrefs.GetInt(key, fallback); }
        catch (Exception) { return Memory.TryGetValue(key, out var v) && int.TryParse(v, out var i) ? i : fallback; }
    }

    public static void SetString(string key, string value)
    {
        Memory[key] = value;
        try { PlayerPrefs.SetString(key, value); PlayerPrefs.Save(); } catch (Exception) { }
    }

    public static void SetInt(string key, int value) => SetString(key, value.ToString());

    public static void DeleteKey(string key)
    {
        Memory.Remove(key);
        try { PlayerPrefs.DeleteKey(key); PlayerPrefs.Save(); } catch (Exception) { }
    }
}
