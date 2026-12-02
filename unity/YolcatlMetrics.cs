using System;
using System.Collections;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.Networking;

public class YolcatlMetrics : MonoBehaviour
{
    [Header("Configuración de la API")]
    [SerializeField]
    private string apiUrl = "https://yolcatl.netlify.app/api/metrics";

    [Tooltip("Solo minúsculas, números y guion bajo (máx. 40 caracteres).")]
    [SerializeField]
    private string launchStep = "game_launch";

    [Tooltip("Origen del build (ej. unity_apk, unity_pc, unity_editor). Solo a-z, 0-9 y _.")]
    [SerializeField]
    private string defaultSource = "unity_apk";

    [Header("Comportamiento")]
    [SerializeField]
    private bool sendOnStart = true;

    [Tooltip("Evita reenviar game_launch si la escena inicial se vuelve a cargar en la misma ejecución.")]
    [SerializeField]
    private bool sendLaunchOncePerRun = true;

    [SerializeField]
    private int requestTimeoutSeconds = 8;

    [SerializeField]
    private bool debugLogs = true;

    private static string _sessionId;
    private static bool _launchSent;

    [Serializable]
    private class MetricPayload
    {
        public string step;
        public string source;
        public string sessionId;
        public MetricMetadata metadata;
    }

    [Serializable]
    private class MetricMetadata
    {
        public string platform;
        public string version;
        public string unityVersion;
        public string deviceModel;
        public string os;
        public string locale;
        public string extra;
    }

    private void Awake()
    {
        if (string.IsNullOrEmpty(_sessionId))
        {
            _sessionId = Guid.NewGuid().ToString("N");
        }
    }

    private void Start()
    {
        if (!sendOnStart) return;
        if (sendLaunchOncePerRun && _launchSent) return;

        _launchSent = true;
        SendMetric(launchStep);
    }

    public void SendMetric(string step, string extraInfo = "")
    {
        if (Application.internetReachability == NetworkReachability.NotReachable)
        {
            if (debugLogs)
                Debug.Log("[YolcatlMetrics] Sin conexión a internet; se omite telemetría (modo offline).");
            return;
        }

        string cleanStep = SanitizeToken(step, "game_launch");
        string resolvedSource = ResolveSource();

        var payload = new MetricPayload
        {
            step = cleanStep,
            source = resolvedSource,
            sessionId = _sessionId,
            metadata = new MetricMetadata
            {
                platform = Application.platform.ToString(),
                version = Application.version,
                unityVersion = Application.unityVersion,
                deviceModel = Truncate(SystemInfo.deviceModel, 80),
                os = Truncate(SystemInfo.operatingSystem, 80),
                locale = Application.systemLanguage.ToString(),
                extra = Truncate(extraInfo, 120)
            }
        };

        string json = JsonUtility.ToJson(payload);
        StartCoroutine(PostJsonRoutine(json));
    }

    private IEnumerator PostJsonRoutine(string json)
    {
        byte[] bodyRaw = Encoding.UTF8.GetBytes(json);

        using (var req = new UnityWebRequest(apiUrl, UnityWebRequest.kHttpVerbPOST))
        {
            req.uploadHandler = new UploadHandlerRaw(bodyRaw);
            req.downloadHandler = new DownloadHandlerBuffer();
            req.SetRequestHeader("Content-Type", "application/json");
            req.timeout = Mathf.Max(1, requestTimeoutSeconds);

            yield return req.SendWebRequest();

            if (req.result == UnityWebRequest.Result.Success)
            {
                if (debugLogs)
                    Debug.Log($"[YolcatlMetrics] Métrica enviada ({req.responseCode}): {req.downloadHandler.text}");
            }
            else if (debugLogs)
            {
                Debug.LogWarning($"[YolcatlMetrics] No se pudo enviar métrica ({req.responseCode}): {req.error}");
            }
        }
    }

    private string ResolveSource()
    {
#if UNITY_EDITOR
        return "unity_editor";
#else
        return SanitizeToken(defaultSource, "unity_game");
#endif
    }

    private static string SanitizeToken(string raw, string fallback)
    {
        if (string.IsNullOrWhiteSpace(raw)) return fallback;

        string normalized = Regex.Replace(raw.Trim().ToLowerInvariant(), @"[^a-z0-9_]+", "_").Trim('_');
        if (string.IsNullOrEmpty(normalized)) return fallback;
        return normalized.Length > 40 ? normalized.Substring(0, 40) : normalized;
    }

    private static string Truncate(string value, int maxLength)
    {
        if (string.IsNullOrEmpty(value)) return "";
        return value.Length <= maxLength ? value : value.Substring(0, maxLength);
    }
}
