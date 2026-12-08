using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

/// <summary>Real server backend. All URLs come from BackendConfig (no hardcoded endpoints).</summary>
public class RemoteScoreBackend : IScoreBackend
{
    private readonly BackendConfig _config;

    public RemoteScoreBackend(BackendConfig config) => _config = config;

    public IEnumerator SubmitScore(string playerName, string playerId, int totalStars, int totalRounds, Action<bool, string> onDone)
    {
        var form = new WWWForm();
        form.AddField("PlayerName", playerName ?? "");
        form.AddField("Playerid", playerId ?? "");
        form.AddField("totalStars", totalStars);
        form.AddField("totalRounds", totalRounds);
        form.AddField("deviceName", SystemInfo.deviceName);

        using (var www = UnityWebRequest.Post(_config.Url(_config.insertMarkEndpoint), form))
        {
            www.timeout = Mathf.Max(1, _config.timeoutSeconds);
            yield return www.SendWebRequest();
            if (www.result == UnityWebRequest.Result.ConnectionError || www.result == UnityWebRequest.Result.ProtocolError)
            {
                Debug.LogError($"[Backend] SubmitScore failed: {www.error} ({_config.Url(_config.insertMarkEndpoint)})");
                onDone?.Invoke(false, www.error);
            }
            else
            {
                string text = (www.downloadHandler.text ?? "").Trim();
                Debug.Log($"[Backend] SubmitScore: {text}");
                onDone?.Invoke(true, text);
            }
        }
    }

    public IEnumerator FetchRanking(Action<RankingData> onDone)
    {
        using (var www = UnityWebRequest.Get(_config.Url(_config.fetchRankingEndpoint)))
        {
            www.timeout = Mathf.Max(1, _config.timeoutSeconds);
            yield return www.SendWebRequest();
            if (www.result == UnityWebRequest.Result.ConnectionError || www.result == UnityWebRequest.Result.ProtocolError)
            {
                Debug.LogError($"[Backend] FetchRanking failed: {www.error}");
                onDone?.Invoke(null);
                yield break;
            }
            RankingData data = null;
            try { data = JsonUtility.FromJson<RankingData>(www.downloadHandler.text); }
            catch (Exception e) { Debug.LogError($"[Backend] FetchRanking parse failed: {e.Message}"); }
            onDone?.Invoke(data?.ranking == null ? RankingData.Empty : data);
        }
    }

    public IEnumerator DeletePlayer(string playerName, Action<bool> onDone)
    {
        string url = _config.Url(_config.fetchDeleteEndpoint) + "?name=" + UnityWebRequest.EscapeURL(playerName ?? "");
        using (var www = UnityWebRequest.Get(url))
        {
            www.timeout = Mathf.Max(1, _config.timeoutSeconds);
            yield return www.SendWebRequest();
            if (www.result == UnityWebRequest.Result.ConnectionError || www.result == UnityWebRequest.Result.ProtocolError)
            {
                Debug.LogError($"[Backend] DeletePlayer failed: {www.error}");
                onDone?.Invoke(false);
                yield break;
            }
            string text = (www.downloadHandler.text ?? "").Trim();
            Debug.Log($"[Backend] DeletePlayer: {text}");
            onDone?.Invoke(text.Equals("Player Deleted", StringComparison.OrdinalIgnoreCase));
        }
    }
}
