using UnityEngine;

public enum BackendMode
{
    Remote,
    Local,
}

/// <summary>
/// All backend settings live in ScriptableObject assets, never in code.
/// Production asset (Android) points at the real server; Demo asset (WebGL portfolio
/// build, PORTFOLIO_DEMO define) runs fully offline in browser storage.
/// Create/edit via Tools > Portfolio Demo > Create Backend Configs.
/// </summary>
[CreateAssetMenu(menuName = "Pong/Backend Config", fileName = "BackendConfig")]
public class BackendConfig : ScriptableObject
{
    public BackendMode mode = BackendMode.Remote;

    [Tooltip("Base URL including trailing path, e.g. the production server folder. Empty in Local mode.")]
    public string baseUrl = "";

    public string insertMarkEndpoint = "insertmark.php";
    public string fetchRankingEndpoint = "fetchRanking.php";
    public string fetchDeleteEndpoint = "fetchDelete.php";
    public int timeoutSeconds = 10;

    public bool IsLocal => mode == BackendMode.Local;

    public string Url(string endpoint)
    {
        if (string.IsNullOrEmpty(baseUrl) || string.IsNullOrEmpty(endpoint))
            return endpoint ?? "";
        return baseUrl.TrimEnd('/') + "/" + endpoint.TrimStart('/');
    }

    public static BackendConfig CreateDemo()
    {
        var cfg = CreateInstance<BackendConfig>();
        cfg.mode = BackendMode.Local;
        cfg.baseUrl = "";
        return cfg;
    }

    public static BackendConfig CreateProductionFallback()
    {
        // Intentionally no server URL in code. The Production asset under
        // Assets/Pong/Resources carries the real baseUrl for Android builds.
        var cfg = CreateInstance<BackendConfig>();
        cfg.mode = BackendMode.Remote;
        cfg.baseUrl = "";
        return cfg;
    }
}
