using System.Collections;
using System.Linq;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class AuthCrudUI : MonoBehaviour
{
    [Header("Основные панели")]
    public GameObject authPanel;
    public GameObject crudPanel;
    public TextMeshProUGUI statusText;

    [Header("Вкладки Auth")]
    public Button loginTabButton;
    public Button registerTabButton;
    public GameObject loginView;
    public GameObject registerView;
    public GameObject verifyView;
    public GameObject resetView;
    public GameObject oauthFooter;

    [Header("Форма Входа")]
    public TMP_InputField loginInput;
    public TMP_InputField loginPasswordInput;
    public Button togglePassButton;
    public Button loginSubmitButton;
    public Button forgotPasswordButton;

    [Header("Форма Регистрации")]
    public TMP_InputField regUsernameInput;
    public TMP_InputField regEmailInput;
    public TMP_InputField regPasswordInput;
    public TMP_InputField regConfirmInput;
    public Button registerSubmitButton;

    [Header("Подтверждение Email (6 цифр)")]
    public TextMeshProUGUI verifyInfoText;
    public TMP_InputField verifyCodeInput;
    public Button verifySubmitButton;
    public Button resendCodeButton;
    public Button verifyBackButton;

    [Header("Сброс пароля")]
    public TMP_InputField resetEmailInput;
    public Button sendResetCodeButton;
    public TMP_InputField resetCodeInput;
    public TMP_InputField resetNewPassInput;
    public Button resetSubmitButton;
    public Button resetBackButton;

    [Header("OAuth кнопки")]
    public Button googleButton;
    public Button githubButton;
    public Button yandexButton;

    [Header("CRUD и Профиль")]
    public TextMeshProUGUI profileBadgeText;
    public TextMeshProUGUI savesListText;
    public TMP_InputField saveIdInput;
    public TMP_InputField slotNameInput;
    public TMP_InputField progressInput;
    public Button createButton;
    public Button refreshButton;
    public Button updateButton;
    public Button deleteButton;
    public Button playButton;
    public Button securityButton;
    public Button logoutButton;

    [Header("Модальное окно Безопасности")]
    public GameObject securityModal;
    public TextMeshProUGUI securityDetailsText;
    public Button linkGoogleButton;
    public Button linkGithubButton;
    public Button linkYandexButton;
    public TMP_InputField currentPassInput;
    public TMP_InputField newPassInput;
    public Button changePassButton;
    public Button logoutAllButton;
    public TMP_InputField deleteAccPassInput;
    public Button deleteAccButton;
    public Button closeSecurityButton;

    [Header("Сцена меню (переход после входа)")]
    public string gameSceneName = "MainMenu";
    public bool autoLoadMenuAfterLogin = true;
    public static bool openCrudDirectly = false;

    private string _pendingEmail = "";
    private float _resendTimer = 0f;
    private Coroutine _oauthPollRoutine;
    private string _activeOAuthState = "";
    private bool _oauthLinkMode = false;
    private bool _passwordVisible = false;

    private static readonly Color TabActiveColor = new Color(0.925f, 0.282f, 0.6f, 1f);
    private static readonly Color TabInactiveColor = new Color(0.137f, 0.118f, 0.259f, 1f);

    private void Start()
    {
        BindEvents();
        Application.deepLinkActivated += OnDeepLinkActivated;

        if (securityModal != null) securityModal.SetActive(false);

        if (openCrudDirectly && ApiManager.Instance != null && ApiManager.Instance.CurrentUser != null)
        {
            EnterCrudScreen();
            SetStatus("Профиль: " + ApiManager.Instance.CurrentUser.username, "#34D399");
            return;
        }

        if (ApiManager.Instance != null && ApiManager.Instance.HasSavedSession)
        {
            ShowAuthScreen(true);
            SetStatus("Восстановление сессии...", "#38BDF8");
            ApiManager.Instance.AutoLogin(ok =>
            {
                if (ok)
                {
                    EnterCrudScreen();
                    SetStatus("С возвращением, " + ApiManager.Instance.CurrentUser.username + "!", "#34D399");
                }
                else
                {
                    openCrudDirectly = false;
                    SetStatus("Войдите в аккаунт или зарегистрируйтесь", "#94A3B8");
                }
            });
        }
        else
        {
            openCrudDirectly = false;
            ShowAuthScreen(true);
            SetStatus("", "#38BDF8");
        }
    }

    private void OnDestroy()
    {
        Application.deepLinkActivated -= OnDeepLinkActivated;
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (hasFocus && !string.IsNullOrEmpty(_activeOAuthState))
            PollOAuthOnce();
    }

    private void OnDeepLinkActivated(string url)
    {
        if (!string.IsNullOrEmpty(_activeOAuthState))
            PollOAuthOnce();
    }

    private void Update()
    {
        if (_resendTimer > 0f)
        {
            _resendTimer -= Time.deltaTime;
            if (resendCodeButton != null)
            {
                var lbl = resendCodeButton.GetComponentInChildren<TextMeshProUGUI>();
                if (_resendTimer > 0f)
                {
                    resendCodeButton.interactable = false;
                    if (lbl != null) lbl.text = $"Повторно через {Mathf.CeilToInt(_resendTimer)} с";
                }
                else
                {
                    resendCodeButton.interactable = true;
                    if (lbl != null) lbl.text = "Отправить код снова";
                }
            }
        }
    }

    private void BindEvents()
    {
        loginTabButton.onClick.AddListener(() => SwitchAuthView("login"));
        registerTabButton.onClick.AddListener(() => SwitchAuthView("register"));

        togglePassButton.onClick.AddListener(ToggleLoginPasswordVisibility);
        loginSubmitButton.onClick.AddListener(OnLoginClicked);
        forgotPasswordButton.onClick.AddListener(() =>
        {
            resetEmailInput.text = loginInput.text.Contains("@") ? loginInput.text.Trim() : "";
            resetCodeInput.text = "";
            resetNewPassInput.text = "";
            SwitchAuthView("reset");
            SetStatus("Введите email для получения кода сброса", "#38BDF8");
        });

        registerSubmitButton.onClick.AddListener(OnRegisterClicked);

        verifySubmitButton.onClick.AddListener(OnVerifyClicked);
        resendCodeButton.onClick.AddListener(OnResendClicked);
        verifyBackButton.onClick.AddListener(() => SwitchAuthView("login"));

        sendResetCodeButton.onClick.AddListener(OnSendResetCodeClicked);
        resetSubmitButton.onClick.AddListener(OnResetSubmitClicked);
        resetBackButton.onClick.AddListener(() => SwitchAuthView("login"));

        googleButton.onClick.AddListener(() => StartOAuth("google", false));
        githubButton.onClick.AddListener(() => StartOAuth("github", false));
        yandexButton.onClick.AddListener(() => StartOAuth("yandex", false));

        createButton.onClick.AddListener(OnCreateSave);
        refreshButton.onClick.AddListener(LoadSaves);
        updateButton.onClick.AddListener(OnUpdateSave);
        deleteButton.onClick.AddListener(OnDeleteSave);
        playButton.onClick.AddListener(OnPlayGame);
        securityButton.onClick.AddListener(OpenSecurityModal);
        logoutButton.onClick.AddListener(OnLogout);

        linkGoogleButton.onClick.AddListener(() => StartOAuth("google", true));
        linkGithubButton.onClick.AddListener(() => StartOAuth("github", true));
        linkYandexButton.onClick.AddListener(() => StartOAuth("yandex", true));
        changePassButton.onClick.AddListener(OnChangePasswordClicked);
        logoutAllButton.onClick.AddListener(OnLogoutAllClicked);
        deleteAccButton.onClick.AddListener(OnDeleteAccountClicked);
        closeSecurityButton.onClick.AddListener(() => securityModal.SetActive(false));
    }

    // ==================== НАВИГАЦИЯ ПО ЭКРАНАМ ====================

    private void ShowAuthScreen(bool toLoginTab)
    {
        StopOAuthPolling();
        authPanel.SetActive(true);
        crudPanel.SetActive(false);
        if (securityModal != null) securityModal.SetActive(false);
        SwitchAuthView(toLoginTab ? "login" : "register");
    }

    private void SwitchAuthView(string view)
    {
        loginView.SetActive(view == "login");
        registerView.SetActive(view == "register");
        verifyView.SetActive(view == "verify");
        resetView.SetActive(view == "reset");

        bool showTabsAndOAuth = (view == "login" || view == "register");
        loginTabButton.gameObject.SetActive(showTabsAndOAuth);
        registerTabButton.gameObject.SetActive(showTabsAndOAuth);
        if (oauthFooter != null) oauthFooter.SetActive(showTabsAndOAuth);

        SetTabHighlight(loginTabButton, view == "login");
        SetTabHighlight(registerTabButton, view == "register");
    }

    private static void SetTabHighlight(Button btn, bool active)
    {
        if (btn == null) return;
        var cb = btn.colors;
        cb.normalColor = active ? TabActiveColor : TabInactiveColor;
        cb.highlightedColor = active ? TabActiveColor : Color.Lerp(TabInactiveColor, Color.white, 0.12f);
        cb.selectedColor = cb.normalColor;
        btn.colors = cb;
    }

    private void EnterCrudScreen()
    {
        StopOAuthPolling();

        if (autoLoadMenuAfterLogin && !openCrudDirectly)
        {
            OnPlayGame();
            return;
        }

        openCrudDirectly = false;
        authPanel.SetActive(false);
        crudPanel.SetActive(true);
        UpdateProfileTexts();
        LoadSaves();
    }

    private void UpdateProfileTexts()
    {
        var u = ApiManager.Instance.CurrentUser;
        if (u == null) return;

        string mail = string.IsNullOrEmpty(u.email) ? "почта не указана" : u.email;
        if (profileBadgeText != null)
            profileBadgeText.text = $"Игрок: {u.username}  |  {mail}  |  Активных сессий: {u.activeSessions}";

        if (securityDetailsText != null)
        {
            string linked = (u.providers != null && u.providers.Length > 0)
                ? string.Join(", ", u.providers.Select(p => p.ToUpper()))
                : "не привязаны";
            securityDetailsText.text =
                $"Никнейм: {u.username}\nEmail: {mail}\nOAuth-аккаунты: {linked}\nАктивных сессий: {u.activeSessions}";
        }

        if (currentPassInput != null)
            currentPassInput.gameObject.SetActive(u.hasPassword);

        if (deleteAccPassInput != null)
            deleteAccPassInput.gameObject.SetActive(u.hasPassword);

        if (u.providers != null)
        {
            linkGoogleButton.interactable = !u.providers.Contains("google");
            linkGithubButton.interactable = !u.providers.Contains("github");
            linkYandexButton.interactable = !u.providers.Contains("yandex");
        }
    }

    // ==================== ВХОД / РЕГИСТРАЦИЯ / КОДЫ / СБРОС ====================

    private void ToggleLoginPasswordVisibility()
    {
        _passwordVisible = !_passwordVisible;
        loginPasswordInput.contentType = _passwordVisible
            ? TMP_InputField.ContentType.Standard
            : TMP_InputField.ContentType.Password;
        loginPasswordInput.ForceLabelUpdate();
        var lbl = togglePassButton.GetComponentInChildren<TextMeshProUGUI>();
        if (lbl != null) lbl.text = _passwordVisible ? "Скрыть" : "Показать";
    }

    private void OnLoginClicked()
    {
        string login = loginInput.text.Trim();
        string pass = loginPasswordInput.text;
        if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(pass))
        {
            SetStatus("Введите логин/email и пароль", "#F87171");
            return;
        }

        SetStatus("Входим...", "#38BDF8");
        ApiManager.Instance.Login(login, pass, (ok, needsVerify, email, msg) =>
        {
            if (ok)
            {
                EnterCrudScreen();
                SetStatus("Вы вошли как " + ApiManager.Instance.CurrentUser.username, "#34D399");
            }
            else if (needsVerify)
            {
                OpenVerifyScreen(email, msg);
            }
            else
            {
                SetStatus(msg, "#F87171");
            }
        });
    }

    private void OnRegisterClicked()
    {
        string username = regUsernameInput.text.Trim();
        string email = regEmailInput.text.Trim();
        string pass = regPasswordInput.text;
        string confirm = regConfirmInput.text;

        if (username.Length < 3)
        {
            SetStatus("Никнейм должен быть от 3 символов", "#F87171");
            return;
        }
        if (!email.Contains("@") || !email.Contains("."))
        {
            SetStatus("Введите корректный email", "#F87171");
            return;
        }
        if (pass.Length < 6)
        {
            SetStatus("Пароль должен быть не короче 6 символов", "#F87171");
            return;
        }
        if (pass != confirm)
        {
            SetStatus("Пароли не совпадают", "#F87171");
            return;
        }

        SetStatus("Регистрация...", "#38BDF8");
        ApiManager.Instance.Register(username, email, pass, (ok, msg) =>
        {
            if (ok)
                OpenVerifyScreen(email, msg);
            else
                SetStatus(msg, "#F87171");
        });
    }

    private void OpenVerifyScreen(string email, string statusMsg)
    {
        _pendingEmail = email;
        verifyCodeInput.text = "";
        verifyInfoText.text = $"Мы отправили 6-значный код на:\n<b>{email}</b>";
        _resendTimer = 60f;
        SwitchAuthView("verify");
        SetStatus(statusMsg, "#38BDF8");
    }

    private void OnVerifyClicked()
    {
        string code = verifyCodeInput.text.Trim();
        if (code.Length != 6)
        {
            SetStatus("Введите ровно 6 цифр из письма", "#F87171");
            return;
        }

        SetStatus("Проверяем код...", "#38BDF8");
        ApiManager.Instance.VerifyEmail(_pendingEmail, code, (ok, msg) =>
        {
            if (ok)
            {
                EnterCrudScreen();
                SetStatus("Аккаунт подтверждён! Добро пожаловать, " + ApiManager.Instance.CurrentUser.username, "#34D399");
            }
            else
            {
                SetStatus(msg, "#F87171");
            }
        });
    }

    private void OnResendClicked()
    {
        SetStatus("Отправляем новый код...", "#38BDF8");
        ApiManager.Instance.ResendCode(_pendingEmail, "verify", (ok, msg) =>
        {
            if (ok) _resendTimer = 60f;
            SetStatus(msg, ok ? "#34D399" : "#F87171");
        });
    }

    private void OnSendResetCodeClicked()
    {
        string email = resetEmailInput.text.Trim();
        if (!email.Contains("@"))
        {
            SetStatus("Введите корректный email", "#F87171");
            return;
        }

        SetStatus("Отправляем код сброса...", "#38BDF8");
        ApiManager.Instance.ForgotPassword(email, (ok, msg) =>
        {
            SetStatus(msg, ok ? "#34D399" : "#F87171");
        });
    }

    private void OnResetSubmitClicked()
    {
        string email = resetEmailInput.text.Trim();
        string code = resetCodeInput.text.Trim();
        string newPass = resetNewPassInput.text;

        if (!email.Contains("@") || code.Length != 6)
        {
            SetStatus("Укажите email и 6-значный код из письма", "#F87171");
            return;
        }
        if (newPass.Length < 6)
        {
            SetStatus("Новый пароль должен быть не короче 6 символов", "#F87171");
            return;
        }

        SetStatus("Сохраняем новый пароль...", "#38BDF8");
        ApiManager.Instance.ResetPassword(email, code, newPass, (ok, msg) =>
        {
            if (ok)
            {
                loginInput.text = email;
                loginPasswordInput.text = "";
                SwitchAuthView("login");
            }
            SetStatus(msg, ok ? "#34D399" : "#F87171");
        });
    }

    // ==================== OAUTH 2.0 ====================

    private bool _isPollingRequest = false;

    private void StartOAuth(string provider, bool linkCurrentAccount)
    {
        SetStatus($"Открываем {provider.ToUpper()} в браузере...", "#38BDF8");
        ApiManager.Instance.InitOAuth(provider, linkCurrentAccount, (ok, state, authUrl) =>
        {
            if (!ok)
            {
                SetStatus(authUrl, "#F87171");
                return;
            }

            StopOAuthPolling();
            _activeOAuthState = state;
            _oauthLinkMode = linkCurrentAccount;

            PlayerPrefs.SetString("pending_oauth_state", state);
            PlayerPrefs.SetInt("pending_oauth_link", linkCurrentAccount ? 1 : 0);
            PlayerPrefs.Save();

            Application.OpenURL(authUrl);

            _oauthPollRoutine = StartCoroutine(OAuthPollLoop());
            SetStatus("Завершите вход в браузере и вернитесь в игру...", "#38BDF8");
        });
    }

    private IEnumerator OAuthPollLoop()
    {
        float deadline = Time.realtimeSinceStartup + 300f;
        while (!string.IsNullOrEmpty(_activeOAuthState) && Time.realtimeSinceStartup < deadline)
        {
            yield return new WaitForSecondsRealtime(1.5f);
            PollOAuthOnce();
        }
    }

    private void PollOAuthOnce()
    {
        if (string.IsNullOrEmpty(_activeOAuthState) || _isPollingRequest) return;
        string state = _activeOAuthState;
        _isPollingRequest = true;

        ApiManager.Instance.PollOAuth(state, (status, msg) =>
        {
            _isPollingRequest = false;
            if (string.IsNullOrEmpty(_activeOAuthState) || _activeOAuthState != state) return;
            if (status == "pending") return;

            StopOAuthPolling();
            if (status == "done")
            {
                if (_oauthLinkMode)
                {
                    UpdateProfileTexts();
                    SetStatus("Аккаунт успешно привязан!", "#34D399");
                }
                else
                {
                    EnterCrudScreen();
                    SetStatus("Вход выполнен: " + ApiManager.Instance.CurrentUser.username, "#34D399");
                }
            }
            else
            {
                SetStatus(msg, "#F87171");
            }
        });
    }

    private void StopOAuthPolling()
    {
        _activeOAuthState = "";
        _isPollingRequest = false;
        PlayerPrefs.DeleteKey("pending_oauth_state");
        PlayerPrefs.DeleteKey("pending_oauth_link");
        PlayerPrefs.Save();

        if (_oauthPollRoutine != null)
        {
            StopCoroutine(_oauthPollRoutine);
            _oauthPollRoutine = null;
        }
    }

    private void ResumePendingOAuth()
    {
        string savedState = PlayerPrefs.GetString("pending_oauth_state", "");
        if (string.IsNullOrEmpty(savedState)) return;

        _activeOAuthState = savedState;
        _oauthLinkMode = PlayerPrefs.GetInt("pending_oauth_link", 0) == 1;
        SetStatus("Проверяем завершённый вход...", "#38BDF8");

        PollOAuthOnce();
        _oauthPollRoutine = StartCoroutine(OAuthPollLoop());
    }
    // ==================== БЕЗОПАСНОСТЬ АККАУНТА ====================

    private void OpenSecurityModal()
    {
        currentPassInput.text = "";
        newPassInput.text = "";
        deleteAccPassInput.text = "";
        securityModal.SetActive(true);
        ApiManager.Instance.RefreshProfile(_ => UpdateProfileTexts());
    }

    private void OnChangePasswordClicked()
    {
        string cur = currentPassInput.text;
        string next = newPassInput.text;
        if (next.Length < 6)
        {
            SetStatus("Новый пароль должен быть от 6 символов", "#F87171");
            return;
        }

        ApiManager.Instance.ChangePassword(cur, next, (ok, msg) =>
        {
            if (ok)
            {
                currentPassInput.text = "";
                newPassInput.text = "";
                UpdateProfileTexts();
            }
            SetStatus(msg, ok ? "#34D399" : "#F87171");
        });
    }

    private void OnLogoutAllClicked()
    {
        ApiManager.Instance.LogoutAll((ok, msg) =>
        {
            ShowAuthScreen(true);
            SetStatus(msg, ok ? "#34D399" : "#F87171");
        });
    }

    private void OnDeleteAccountClicked()
    {
        ApiManager.Instance.DeleteAccount(deleteAccPassInput.text, (ok, msg) =>
        {
            if (ok)
                ShowAuthScreen(true);
            SetStatus(msg, ok ? "#34D399" : "#F87171");
        });
    }

    // ==================== CRUD СОХРАНЕНИЙ ====================

    public void LoadSaves()
    {
        ApiManager.Instance.GetSaves((ok, saves, msg) =>
        {
            if (!ok)
            {
                SetStatus(msg, "#F87171");
                return;
            }
            if (saves.Length == 0)
            {
                savesListText.text = "Сохранений пока нет.\nСоздайте первый слот справа →";
            }
            else
            {
                var sb = new StringBuilder();
                foreach (var s in saves)
                    sb.AppendLine($"<b>ID: {s.id}</b>  |  {s.slot_name}  |  Ур. {s.level}  |  {s.progress}%");
                savesListText.text = sb.ToString();
            }
            SetStatus("Загружено сохранений: " + saves.Length, "#38BDF8");
        });
    }

    private void OnCreateSave()
    {
        string slot = string.IsNullOrWhiteSpace(slotNameInput.text) ? "Слот 1" : slotNameInput.text.Trim();
        int.TryParse(progressInput.text, out int prog);
        ApiManager.Instance.CreateSave(slot, 1, prog, (ok, msg) =>
        {
            SetStatus(msg, ok ? "#34D399" : "#F87171");
            if (ok) LoadSaves();
        });
    }

    private void OnUpdateSave()
    {
        if (!int.TryParse(saveIdInput.text, out int id))
        {
            SetStatus("Укажите числовой ID записи", "#F87171");
            return;
        }
        string slot = string.IsNullOrWhiteSpace(slotNameInput.text) ? "Слот " + id : slotNameInput.text.Trim();
        int.TryParse(progressInput.text, out int prog);
        ApiManager.Instance.UpdateSave(id, slot, 1, prog, (ok, msg) =>
        {
            SetStatus(msg, ok ? "#34D399" : "#F87171");
            if (ok) LoadSaves();
        });
    }

    private void OnDeleteSave()
    {
        if (!int.TryParse(saveIdInput.text, out int id))
        {
            SetStatus("Укажите числовой ID записи", "#F87171");
            return;
        }
        ApiManager.Instance.DeleteSave(id, (ok, msg) =>
        {
            SetStatus(msg, ok ? "#34D399" : "#F87171");
            if (ok) LoadSaves();
        });
    }

    private void OnPlayGame()
    {
        string targetScene = string.IsNullOrEmpty(gameSceneName) ? "MainMenu" : gameSceneName;
        SceneManager.LoadScene(targetScene);
    }

    private void OnLogout()
    {
        ApiManager.Instance.Logout(() =>
        {
            ShowAuthScreen(true);
            SetStatus("Вы вышли из аккаунта", "#94A3B8");
        });
    }

    private void SetStatus(string text, string hexColor)
    {
        if (statusText == null) return;
        statusText.text = text;
        if (ColorUtility.TryParseHtmlString(hexColor, out Color c))
            statusText.color = c;
    }
}