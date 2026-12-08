using UnityEngine;

/// <summary>
/// Resolves the active backend. Priority:
/// 1. An explicitly assigned BackendConfig on the calling component.
/// 2. Resources asset: BackendConfigDemo under PORTFOLIO_DEMO, else BackendConfigProduction.
/// 3. Safe fallback: WebGL always runs Local (offline demo), other platforms Remote with empty baseUrl (warning logged).
/// </summary>
public static class BackendProvider
{
    private static IScoreBackend _default;
    private static readonly System.Collections.Generic.Dictionary<BackendConfig, IScoreBackend> _byConfig =
        new System.Collections.Generic.Dictionary<BackendConfig, IScoreBackend>();

    /// <summary>Backend from the Resources config. Created once and cached.</summary>
    public static IScoreBackend Current => _default ??= Create(ResolveConfig());

    /// <summary>Backend for an explicitly assigned config (null = Current). Cached per config.</summary>
    public static IScoreBackend ForConfig(BackendConfig config)
    {
        if (config == null) return Current;
        if (!_byConfig.TryGetValue(config, out var backend))
            _byConfig[config] = backend = Create(config);
        return backend;
    }

    private static IScoreBackend Create(BackendConfig cfg)
    {
        if (!cfg.IsLocal && string.IsNullOrEmpty(cfg.baseUrl))
            Debug.LogWarning("[Backend] Remote mode with empty baseUrl — assign BackendConfigProduction asset (Tools > Portfolio Demo > Create Backend Configs).");
        Debug.Log($"[Backend] mode={cfg.mode} baseUrl={cfg.baseUrl}");
        return cfg.IsLocal ? (IScoreBackend)new LocalScoreBackend() : new RemoteScoreBackend(cfg);
    }

    private static BackendConfig ResolveConfig()
    {
#if PORTFOLIO_DEMO
        var demo = Resources.Load<BackendConfig>("BackendConfigDemo");
        return demo != null ? demo : BackendConfig.CreateDemo();
#elif UNITY_WEBGL
        var demoWeb = Resources.Load<BackendConfig>("BackendConfigDemo");
        if (demoWeb != null) return demoWeb;
        return BackendConfig.CreateDemo();
#else
        var prod = Resources.Load<BackendConfig>("BackendConfigProduction");
        return prod != null ? prod : BackendConfig.CreateProductionFallback();
#endif
    }
}
