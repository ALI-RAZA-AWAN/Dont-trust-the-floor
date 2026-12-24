using System.Collections;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;

public class LoginUI : MonoBehaviour
{
    public string baseUrl = "http://localhost:3000";
    public string nextSceneName = "01_Level_01";

    public TMP_InputField usernameInput;
    public TMP_InputField passwordInput;
    public TMP_Text statusText;

    [System.Serializable]
    private struct AuthPayload { public string username; public string password; }

    private void Start()
    {
        if (statusText != null)
            statusText.gameObject.SetActive(false);
    }

    public void OnRegisterClick() => StartCoroutine(Send("/register", false));
    public void OnLoginClick() => StartCoroutine(Send("/login", true));

    private void ShowStatus(string message)
    {
        if (statusText == null) return;
        statusText.text = message;
        statusText.gameObject.SetActive(true);
    }

    private IEnumerator Send(string route, bool goNextOnSuccess)
    {
        var payload = new AuthPayload
        {
            username = usernameInput.text.Trim(),
            password = passwordInput.text
        };

        byte[] body = Encoding.UTF8.GetBytes(JsonUtility.ToJson(payload));
        using var req = new UnityWebRequest(baseUrl + route, "POST");
        req.uploadHandler = new UploadHandlerRaw(body);
        req.downloadHandler = new DownloadHandlerBuffer();
        req.SetRequestHeader("Content-Type", "application/json");

        yield return req.SendWebRequest();

        if (req.result != UnityWebRequest.Result.Success)
        {
            ShowStatus(string.IsNullOrEmpty(req.downloadHandler.text) ? req.error : req.downloadHandler.text);
            yield break;
        }

        ShowStatus(req.downloadHandler.text);
        if (goNextOnSuccess) SceneManager.LoadScene(nextSceneName);
    }
}