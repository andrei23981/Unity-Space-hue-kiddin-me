using System;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;

public class EvaluationFlowController : MonoBehaviour
{
    [SerializeField, Range(1, 10)] private float passingScore = 7f;

    private UnityWebRequest activeRequest;
    private bool cancelled;

    public bool IsEvaluating => activeRequest != null;
    public ClefEvaluator.EvaluationResult LastResult { get; private set; }
    public bool Passed => LastResult != null && LastResult.IsGradable && LastResult.Score >= passingScore;

    public event Action<ClefEvaluator.EvaluationResult> EvaluationCompleted;
    public event Action<string> EvaluationFailed;

    /* Trimite cele doua imagini si anunta rezultatul sau eroarea primita. */
    public async void Evaluate(Texture2D reference, Texture2D drawing, string exercise = null)
    {
        if (IsEvaluating)
        {
            EvaluationFailed?.Invoke("O evaluare este deja in curs.");
            return;
        }
        if (!isActiveAndEnabled)
        {
            EvaluationFailed?.Invoke("Controllerul de evaluare trebuie sa fie activ.");
            return;
        }

        LastResult = null;
        cancelled = false;
        string error = null;
        try
        {
            if (ClefEvaluator.IsBlankDrawing(drawing))
            {
                LastResult = new ClefEvaluator.EvaluationResult { MainError = "blank" };
            }
            else
            {
                Debug.Log("[Evaluare] Se pregateste cererea catre model.", this);
                using (activeRequest = CreateRequest(ClefEvaluator.CreatePayload(reference, drawing, exercise)))
                {
                    await Awaitable.FromAsyncOperation(activeRequest.SendWebRequest());
                    Debug.Log($"[Evaluare] Cerere terminata: HTTP {activeRequest.responseCode}, {activeRequest.result}.", this);
                    if (activeRequest.result != UnityWebRequest.Result.Success)
                        throw new InvalidOperationException(
                            $"Evaluarea a esuat (HTTP {activeRequest.responseCode}): {activeRequest.error}");

                    LastResult = ClefEvaluator.ReadResult(activeRequest.downloadHandler.text);
                    Debug.Log("[Evaluare] Raspunsul modelului a fost interpretat cu succes.", this);
                }
            }
        }
        catch (Exception exception)
        {
            if (!cancelled)
                Debug.LogWarning($"[Evaluare] Eroare: {exception.GetType().Name}.", this);
            error = exception.Message;
        }
        finally
        {
            activeRequest = null;
        }

        if (cancelled)
            return;
        if (error != null)
            EvaluationFailed?.Invoke(error);
        else
            EvaluationCompleted?.Invoke(LastResult);
    }

    /* Pregateste cererea catre Cloudflare folosind cheia din .env. */
    static UnityWebRequest CreateRequest(string payload)
    {
        /* shortcut: apel direct pentru teste locale; muta cheia si apelul pe backend inainte de publicare. */
        string account = ReadSetting("CLOUDFLARE_ACCOUNT_ID");
        string token = ReadSetting("CLOUDFLARE_API_TOKEN");
        if (string.IsNullOrWhiteSpace(account) || string.IsNullOrWhiteSpace(token))
            throw new ArgumentException("Completeaza CLOUDFLARE_ACCOUNT_ID si CLOUDFLARE_API_TOKEN in .env.");

        string url = "https://api.cloudflare.com/client/v4/accounts/" +
            Uri.EscapeDataString(account.Trim()) + "/ai/run/@cf/cloudflare/clef-flash";
        var request = UnityWebRequest.Post(url, payload, "application/json");
        request.timeout = 60;
        request.redirectLimit = 0;
        request.SetRequestHeader("Authorization", "Bearer " + token.Trim());
        return request;
    }

    /* Cauta o setare in fisierul .env din radacina proiectului. */
    static string ReadSetting(string key)
    {
        string path = Path.Combine(Application.dataPath, "..", ".env");
        if (!File.Exists(path))
            throw new FileNotFoundException("Lipseste fisierul .env din radacina proiectului.");

        foreach (string line in File.ReadAllLines(path))
        {
            string entry = line.Trim();
            if (entry.Length == 0 || entry.StartsWith("#"))
                continue;

            string[] parts = entry.Split(new[] { '=' }, 2);
            if (parts.Length != 2 || parts[0].Trim() != key)
                continue;

            string value = parts[1].Trim();
            bool doubleQuoted = value.StartsWith("\"") && value.EndsWith("\"");
            bool singleQuoted = value.StartsWith("'") && value.EndsWith("'");
            if (value.Length >= 2 && (doubleQuoted || singleQuoted))
                value = value.Substring(1, value.Length - 2);
            return value;
        }
        return null;
    }

    void OnDisable()
    {
        cancelled = true;
        activeRequest?.Abort();
    }
}
