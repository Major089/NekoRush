using System;
using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

public class ApiManager : MonoBehaviour
{
    public static ApiManager Instance { get; private set; }

#if UNITY_EDITOR
    public string BaseUrl { get; private set; } = "http://127.0.0.1:3001";
#else
    public string BaseUrl { get; private set; } = "https://calm-squid-3347.a.tuna.free";
#endif

    public string AccessToken { get; private set; }
    public string RefreshToken { get; private set; }
    public UserProfile CurrentUser { get; private set; }
    public bool HasSavedSession => !string.IsNullOrEmpty(RefreshToken);

    private const string KEY_ACCESS = "game_auth_access";
    private const string KEY_REFRESH = "game_auth_refresh";

    public string DeviceName
    {
        get
        {
#if UNITY_EDITOR
            return "Unity Editor (" + SystemInfo.operatingSystem + ")";
#else
            return string.IsNullOrEmpty(SystemInfo.deviceModel) ? "Android Device" : SystemInfo.deviceModel;
#endif
        }
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        AccessToken = PlayerPrefs.GetString(KEY_ACCESS, "");
        RefreshToken = PlayerPrefs.GetString(KEY_REFRESH, "");
    }

    public void SaveSession(string access, string refresh, UserProfile user)
    {
        AccessToken = access ?? "";
        RefreshToken = refresh ?? "";
        CurrentUser = user;

        PlayerPrefs.SetString(KEY_ACCESS, AccessToken);
        PlayerPrefs.SetString(KEY_REFRESH, RefreshToken);
        PlayerPrefs.Save();
    }

    public void ClearSession()
    {
        AccessToken = "";
        RefreshToken = "";
        CurrentUser = null;

        PlayerPrefs.DeleteKey(KEY_ACCESS);
        PlayerPrefs.DeleteKey(KEY_REFRESH);
        PlayerPrefs.Save();
    }

    // ==================== АВТОРИЗАЦИЯ И РЕГИСТРАЦИЯ ====================

    public void Register(string username, string email, string password, Action<bool, string> onDone)
    {
        var body = JsonUtility.ToJson(new RegisterReq { username = username, email = email, password = password });
        StartCoroutine(SendRaw("POST", "/api/auth/register", body, false, (code, res) =>
        {
            var data = Parse<AuthStepRes>(res);
            if (code >= 200 && code < 300)
                onDone?.Invoke(true, data?.message ?? "Код отправлен на почту");
            else
                onDone?.Invoke(false, data?.error ?? "Ошибка регистрации");
        }));
    }

    public void VerifyEmail(string email, string code6, Action<bool, string> onDone)
    {
        var body = JsonUtility.ToJson(new VerifyReq { email = email, code = code6, deviceName = DeviceName });
        StartCoroutine(SendRaw("POST", "/api/auth/verify-email", body, false, (code, res) =>
        {
            var data = Parse<SessionRes>(res);
            if (code >= 200 && code < 300 && !string.IsNullOrEmpty(data?.accessToken))
            {
                SaveSession(data.accessToken, data.refreshToken, data.user);
                onDone?.Invoke(true, "Почта подтверждена!");
            }
            else
            {
                onDone?.Invoke(false, data?.error ?? "Неверный код");
            }
        }));
    }

    public void ResendCode(string email, string type, Action<bool, string> onDone)
    {
        var body = JsonUtility.ToJson(new ResendReq { email = email, type = type });
        StartCoroutine(SendRaw("POST", "/api/auth/resend-code", body, false, (code, res) =>
        {
            var data = Parse<AuthStepRes>(res);
            if (code >= 200 && code < 300)
                onDone?.Invoke(true, data?.message ?? "Новый код отправлен");
            else
                onDone?.Invoke(false, data?.error ?? "Не удалось отправить код");
        }));
    }

    public void Login(string login, string password, Action<bool, bool, string, string> onDone)
    {
        // onDone(success, needsVerification, emailOrEmpty, message)
        var body = JsonUtility.ToJson(new LoginReq { login = login, password = password, deviceName = DeviceName });
        StartCoroutine(SendRaw("POST", "/api/auth/login", body, false, (code, res) =>
        {
            var data = Parse<SessionRes>(res);
            if (code >= 200 && code < 300 && !string.IsNullOrEmpty(data?.accessToken))
            {
                SaveSession(data.accessToken, data.refreshToken, data.user);
                onDone?.Invoke(true, false, "", "Вход выполнен");
            }
            else if (code == 403 && data != null && data.needsVerification)
            {
                onDone?.Invoke(false, true, data.email, data.error ?? "Подтвердите почту");
            }
            else
            {
                onDone?.Invoke(false, false, "", data?.error ?? "Ошибка входа");
            }
        }));
    }

    public void AutoLogin(Action<bool> onDone)
    {
        if (!HasSavedSession)
        {
            onDone?.Invoke(false);
            return;
        }
        RefreshProfile(onDone);
    }

    public void RefreshProfile(Action<bool> onDone)
    {
        StartCoroutine(SendAuthorized("GET", "/api/auth/me", null, (code, res) =>
        {
            var data = Parse<MeRes>(res);
            if (code >= 200 && code < 300 && data?.user != null)
            {
                CurrentUser = data.user;
                onDone?.Invoke(true);
            }
            else
            {
                ClearSession();
                onDone?.Invoke(false);
            }
        }));
    }

    public void ForgotPassword(string email, Action<bool, string> onDone)
    {
        var body = JsonUtility.ToJson(new EmailReq { email = email });
        StartCoroutine(SendRaw("POST", "/api/auth/forgot-password", body, false, (code, res) =>
        {
            var data = Parse<AuthStepRes>(res);
            if (code >= 200 && code < 300)
                onDone?.Invoke(true, data?.message ?? "Код отправлен на почту");
            else
                onDone?.Invoke(false, data?.error ?? "Ошибка отправки кода");
        }));
    }

    public void ResetPassword(string email, string code6, string newPassword, Action<bool, string> onDone)
    {
        var body = JsonUtility.ToJson(new ResetPassReq { email = email, code = code6, newPassword = newPassword });
        StartCoroutine(SendRaw("POST", "/api/auth/reset-password", body, false, (code, res) =>
        {
            var data = Parse<AuthStepRes>(res);
            if (code >= 200 && code < 300)
                onDone?.Invoke(true, data?.message ?? "Пароль обновлён");
            else
                onDone?.Invoke(false, data?.error ?? "Ошибка сброса пароля");
        }));
    }

    public void ChangePassword(string currentPassword, string newPassword, Action<bool, string> onDone)
    {
        var body = JsonUtility.ToJson(new ChangePassReq { currentPassword = currentPassword, newPassword = newPassword });
        StartCoroutine(SendAuthorized("POST", "/api/auth/change-password", body, (code, res) =>
        {
            var data = Parse<AuthStepRes>(res);
            if (code >= 200 && code < 300)
            {
                if (CurrentUser != null) CurrentUser.hasPassword = true;
                onDone?.Invoke(true, data?.message ?? "Пароль изменён");
            }
            else
            {
                onDone?.Invoke(false, data?.error ?? "Ошибка смены пароля");
            }
        }));
    }

    public void Logout(Action onDone = null)
    {
        var body = JsonUtility.ToJson(new RefreshReq { refreshToken = RefreshToken });
        ClearSession();
        StartCoroutine(SendRaw("POST", "/api/auth/logout", body, false, (_, __) => onDone?.Invoke()));
    }

    public void LogoutAll(Action<bool, string> onDone)
    {
        StartCoroutine(SendAuthorized("POST", "/api/auth/logout-all", "{}", (code, res) =>
        {
            var data = Parse<AuthStepRes>(res);
            ClearSession();
            if (code >= 200 && code < 300)
                onDone?.Invoke(true, data?.message ?? "Все сессии завершены");
            else
                onDone?.Invoke(false, data?.error ?? "Ошибка выхода");
        }));
    }

    public void DeleteAccount(string password, Action<bool, string> onDone)
    {
        var body = JsonUtility.ToJson(new DeleteAccReq { password = password });
        StartCoroutine(SendAuthorized("DELETE", "/api/auth/account", body, (code, res) =>
        {
            var data = Parse<AuthStepRes>(res);
            if (code >= 200 && code < 300)
            {
                ClearSession();
                onDone?.Invoke(true, data?.message ?? "Аккаунт удалён");
            }
            else
            {
                onDone?.Invoke(false, data?.error ?? "Не удалось удалить аккаунт");
            }
        }));
    }

    // ==================== OAUTH 2.0 ====================

    public void InitOAuth(string provider, bool linkCurrentAccount, Action<bool, string, string> onDone)
    {
        var body = JsonUtility.ToJson(new OAuthInitReq { provider = provider, deviceName = DeviceName });
        StartCoroutine(SendRaw("POST", "/api/auth/oauth/init", body, linkCurrentAccount, (code, res) =>
        {
            var data = Parse<OAuthInitRes>(res);
            if (code >= 200 && code < 300 && !string.IsNullOrEmpty(data?.authUrl))
                onDone?.Invoke(true, data.state, data.authUrl);
            else
                onDone?.Invoke(false, "", data?.error ?? "OAuth недоступен");
        }));
    }

    public void PollOAuth(string state, Action<string, string> onDone)
    {
        // status: "pending" | "done" | "error" | "expired"
        StartCoroutine(SendRaw("GET", "/api/auth/oauth/poll?state=" + UnityWebRequest.EscapeURL(state), null, false, (code, res) =>
        {
            var data = Parse<OAuthPollRes>(res);
            if (data == null)
            {
                onDone?.Invoke("error", "Нет ответа от сервера");
                return;
            }
            if (data.status == "done" && !string.IsNullOrEmpty(data.accessToken))
            {
                SaveSession(data.accessToken, data.refreshToken, data.user);
                onDone?.Invoke("done", "Вход выполнен!");
            }
            else if (data.status == "pending")
            {
                onDone?.Invoke("pending", "");
            }
            else
            {
                onDone?.Invoke("error", data.error ?? "Ошибка OAuth");
            }
        }));
    }

    // ==================== CRUD СОХРАНЕНИЙ ====================

    public void GetSaves(Action<bool, SaveItem[], string> onDone)
    {
        StartCoroutine(SendAuthorized("GET", "/api/saves", null, (code, res) =>
        {
            var data = Parse<SavesListRes>(res);
            if (code >= 200 && code < 300)
                onDone?.Invoke(true, data?.saves ?? Array.Empty<SaveItem>(), "");
            else
                onDone?.Invoke(false, null, data?.error ?? "Ошибка загрузки");
        }));
    }

    public void CreateSave(string slotName, int level, int progress, Action<bool, string> onDone)
    {
        var body = JsonUtility.ToJson(new SaveReq { slot_name = slotName, level = level, progress = progress });
        StartCoroutine(SendAuthorized("POST", "/api/saves", body, (code, res) =>
        {
            var data = Parse<AuthStepRes>(res);
            if (code >= 200 && code < 300) onDone?.Invoke(true, "Сохранение создано");
            else onDone?.Invoke(false, data?.error ?? "Ошибка создания");
        }));
    }

    public void UpdateSave(int id, string slotName, int level, int progress, Action<bool, string> onDone)
    {
        var body = JsonUtility.ToJson(new SaveReq { slot_name = slotName, level = level, progress = progress });
        StartCoroutine(SendAuthorized("PUT", "/api/saves/" + id, body, (code, res) =>
        {
            var data = Parse<AuthStepRes>(res);
            if (code >= 200 && code < 300) onDone?.Invoke(true, "Сохранение обновлено");
            else onDone?.Invoke(false, data?.error ?? "Ошибка обновления");
        }));
    }

    public void DeleteSave(int id, Action<bool, string> onDone)
    {
        StartCoroutine(SendAuthorized("DELETE", "/api/saves/" + id, null, (code, res) =>
        {
            var data = Parse<AuthStepRes>(res);
            if (code >= 200 && code < 300) onDone?.Invoke(true, "Сохранение удалено");
            else onDone?.Invoke(false, data?.error ?? "Ошибка удаления");
        }));
    }

    // ==================== СЕТЕВОЙ СЛОЙ + AUTO REFRESH ====================

    private IEnumerator SendAuthorized(string method, string path, string jsonBody, Action<long, string> callback)
    {
        long firstCode = 0;
        string firstText = "";
        yield return SendRaw(method, path, jsonBody, true, (c, t) => { firstCode = c; firstText = t; });

        if (firstCode == 401 && !string.IsNullOrEmpty(RefreshToken))
        {
            bool refreshed = false;
            var refBody = JsonUtility.ToJson(new RefreshReq { refreshToken = RefreshToken });
            yield return SendRaw("POST", "/api/auth/refresh", refBody, false, (rc, rt) =>
            {
                var data = Parse<SessionRes>(rt);
                if (rc >= 200 && rc < 300 && !string.IsNullOrEmpty(data?.accessToken))
                {
                    SaveSession(data.accessToken, data.refreshToken, data.user);
                    refreshed = true;
                }
            });

            if (refreshed)
            {
                yield return SendRaw(method, path, jsonBody, true, callback);
                yield break;
            }
            ClearSession();
        }

        callback?.Invoke(firstCode, firstText);
    }

    private IEnumerator SendRaw(string method, string path, string jsonBody, bool withAuth, Action<long, string> callback)
    {
        string url = BaseUrl.TrimEnd('/') + path;
        using var req = new UnityWebRequest(url, method);

        if (!string.IsNullOrEmpty(jsonBody))
        {
            req.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(jsonBody));
            req.SetRequestHeader("Content-Type", "application/json");
        }
        req.downloadHandler = new DownloadHandlerBuffer();

        if (withAuth && !string.IsNullOrEmpty(AccessToken))
            req.SetRequestHeader("Authorization", "Bearer " + AccessToken);

        yield return req.SendWebRequest();

        string text = req.downloadHandler != null ? req.downloadHandler.text : "";
        if (req.result == UnityWebRequest.Result.ConnectionError)
            text = "{\"error\":\"Нет соединения с сервером\"}";

        callback?.Invoke(req.responseCode, text);
    }

    private static T Parse<T>(string json) where T : class
    {
        if (string.IsNullOrEmpty(json)) return null;
        try { return JsonUtility.FromJson<T>(json); }
        catch { return null; }
    }

    // ==================== DTO МОДЕЛИ ====================

    [Serializable]
    public class UserProfile
    {
        public int id;
        public string username;
        public string email;
        public bool emailVerified;
        public bool hasPassword;
        public string[] providers;
        public int activeSessions;
    }

    [Serializable] public class SaveItem { public int id; public string slot_name; public int level; public int progress; }
    [Serializable] private class RegisterReq { public string username; public string email; public string password; }
    [Serializable] private class VerifyReq { public string email; public string code; public string deviceName; }
    [Serializable] private class ResendReq { public string email; public string type; }
    [Serializable] private class LoginReq { public string login; public string password; public string deviceName; }
    [Serializable] private class EmailReq { public string email; }
    [Serializable] private class ResetPassReq { public string email; public string code; public string newPassword; }
    [Serializable] private class ChangePassReq { public string currentPassword; public string newPassword; }
    [Serializable] private class RefreshReq { public string refreshToken; }
    [Serializable] private class DeleteAccReq { public string password; }
    [Serializable] private class OAuthInitReq { public string provider; public string deviceName; }
    [Serializable] private class SaveReq { public string slot_name; public int level; public int progress; }

    [Serializable] private class AuthStepRes { public bool needsVerification; public string email; public string message; public string error; }
    [Serializable] private class SessionRes { public string accessToken; public string refreshToken; public UserProfile user; public bool needsVerification; public string email; public string error; }
    [Serializable] private class MeRes { public UserProfile user; public string error; }
    [Serializable] private class OAuthInitRes { public string state; public string authUrl; public string error; }
    [Serializable] private class OAuthPollRes { public string status; public string accessToken; public string refreshToken; public UserProfile user; public string error; }
    [Serializable] private class SavesListRes { public SaveItem[] saves; public string error; }
}