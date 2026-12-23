using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class AuthUiBuilder
{
    [MenuItem("Tools/Build Auth & CRUD UI")]
    public static void Build()
    {
        var canvas = Object.FindAnyObjectByType<Canvas>();
        if (canvas == null)
        {
            Debug.LogError("На сцене не найден Canvas!");
            return;
        }

        // Оставляем ровно один ApiManager
        foreach (var root in SceneManager.GetActiveScene().GetRootGameObjects())
        {
            if (root.name.StartsWith("ApiManager") && root.GetComponent<ApiManager>() == null)
                Object.DestroyImmediate(root);
        }
        if (Object.FindAnyObjectByType<ApiManager>() == null)
        {
            var apiGo = new GameObject("ApiManager");
            apiGo.AddComponent<ApiManager>();
        }

        for (int i = canvas.transform.childCount - 1; i >= 0; i--)
        {
            var child = canvas.transform.GetChild(i);
            if (child.name == "AuthPanel" || child.name == "CrudPanel" || child.name == "StatusText")
                Object.DestroyImmediate(child.gameObject);
        }

        TMP_FontAsset font = null;
        string[] guids = AssetDatabase.FindAssets("RuFont SDF t:TMP_FontAsset");
        if (guids.Length > 0)
            font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(AssetDatabase.GUIDToAssetPath(guids[0]));
        if (font == null)
            font = TMP_Settings.defaultFontAsset;

        Color colBackdrop = Hex("#0D0B1AF5");
        Color colCard = Hex("#16122BFC");
        Color colInput = Hex("#0B0816FF");
        Color colCyan = Hex("#38BDF8CC");
        Color colIndigo = Hex("#6366F1CC");
        Color colPink = Hex("#EC4899FF");
        Color colSecondary = Hex("#231E42FF");
        Color colUpdate = Hex("#4F46E5FF");
        Color colDelete = Hex("#DC2626FF");
        Color colPlay = Hex("#10B981FF");
        Color colMuted = Hex("#94A3B8FF");

        // ==================== 1. AUTH PANEL ====================
        var authPanel = CreateFullPanel(canvas.transform, "AuthPanel", colBackdrop);
        var authCard = CreateCard(authPanel.transform, "AuthCard", new Vector2(0, -30), new Vector2(820, 910), colCard, colIndigo);
        var cardLayout = AddVLayout(authCard, 16, new RectOffset(44, 44, 28, 28));
        cardLayout.childAlignment = TextAnchor.UpperCenter;

        CreateLabel(authCard.transform, "Title", "АВТОРИЗАЦИЯ", 38, FontStyles.Bold, Color.white, TextAlignmentOptions.Center, new Vector2(720, 48), font);

        // Вкладки Вход / Регистрация
        var tabsRow = CreateRow(authCard.transform, "TabsRow", new Vector2(720, 64), 16);
        var loginTabBtn = CreateButton(tabsRow, "LoginTabButton", "Вход", new Vector2(352, 64), colPink, colCyan, font, 28);
        var registerTabBtn = CreateButton(tabsRow, "RegisterTabButton", "Регистрация", new Vector2(352, 64), colSecondary, colIndigo, font, 28);

        // Контейнер переключаемых форм
        var viewsRoot = new GameObject("ViewsContainer", typeof(RectTransform));
        viewsRoot.transform.SetParent(authCard.transform, false);
        viewsRoot.GetComponent<RectTransform>().sizeDelta = new Vector2(720, 500);

        // --- Вид 1: Вход ---
        var loginView = CreateViewBox(viewsRoot.transform, "LoginView", 18);
        var loginInput = CreateInput(loginView.transform, "LoginInput", "Никнейм или Email", new Vector2(720, 74), colInput, colIndigo, font);

        var passRow = CreateRow(loginView.transform, "PassRow", new Vector2(720, 74), 12);
        var loginPassInput = CreateInput(passRow, "LoginPasswordInput", "Пароль", new Vector2(548, 74), colInput, colIndigo, font, true);
        var togglePassBtn = CreateButton(passRow, "TogglePassButton", "Показать", new Vector2(160, 74), colSecondary, colIndigo, font, 22);

        var loginSubmitBtn = CreateButton(loginView.transform, "LoginSubmitButton", "Войти", new Vector2(720, 76), colPink, colCyan, font, 30);
        var forgotBtn = CreateButton(loginView.transform, "ForgotPasswordButton", "Забыли пароль?", new Vector2(360, 48), Hex("#16122B00"), Hex("#00000000"), font, 24);
        forgotBtn.GetComponentInChildren<TextMeshProUGUI>().color = Hex("#38BDF8FF");

        // --- Вид 2: Регистрация ---
        var registerView = CreateViewBox(viewsRoot.transform, "RegisterView", 14);
        var regUserInput = CreateInput(registerView.transform, "RegUsernameInput", "Никнейм (от 3 символов)", new Vector2(720, 68), colInput, colIndigo, font);
        var regEmailInput = CreateInput(registerView.transform, "RegEmailInput", "Email (придёт 6-значный код)", new Vector2(720, 68), colInput, colIndigo, font);
        var regPassInput = CreateInput(registerView.transform, "RegPasswordInput", "Пароль (от 6 символов)", new Vector2(720, 68), colInput, colIndigo, font, true);
        var regConfirmInput = CreateInput(registerView.transform, "RegConfirmInput", "Повторите пароль", new Vector2(720, 68), colInput, colIndigo, font, true);
        var regSubmitBtn = CreateButton(registerView.transform, "RegisterSubmitButton", "Создать аккаунт", new Vector2(720, 74), colPink, colCyan, font, 30);

        // --- Вид 3: Подтверждение Email ---
        var verifyView = CreateViewBox(viewsRoot.transform, "VerifyView", 18);
        var verifyInfo = CreateLabel(verifyView.transform, "VerifyInfoText", "Код отправлен на почту", 26, FontStyles.Normal, Color.white, TextAlignmentOptions.Center, new Vector2(720, 76), font);
        var verifyCodeInput = CreateInput(verifyView.transform, "VerifyCodeInput", "Введите 6-значный код", new Vector2(460, 80), colInput, colCyan, font);
        verifyCodeInput.characterLimit = 6;
        verifyCodeInput.contentType = TMP_InputField.ContentType.IntegerNumber;
        var verifySubmitBtn = CreateButton(verifyView.transform, "VerifySubmitButton", "Подтвердить почту", new Vector2(720, 74), colPink, colCyan, font, 30);
        var resendBtn = CreateButton(verifyView.transform, "ResendCodeButton", "Отправить код снова", new Vector2(460, 60), colSecondary, colIndigo, font, 24);
        var verifyBackBtn = CreateButton(verifyView.transform, "VerifyBackButton", "← Назад ко входу", new Vector2(320, 48), Hex("#16122B00"), Hex("#00000000"), font, 24);
        verifyBackBtn.GetComponentInChildren<TextMeshProUGUI>().color = colMuted;

        // --- Вид 4: Сброс пароля ---
        var resetView = CreateViewBox(viewsRoot.transform, "ResetView", 12);
        var resetEmailRow = CreateRow(resetView.transform, "ResetEmailRow", new Vector2(720, 68), 12);
        var resetEmailInput = CreateInput(resetEmailRow, "ResetEmailInput", "Ваш Email", new Vector2(478, 68), colInput, colIndigo, font);
        var sendResetBtn = CreateButton(resetEmailRow, "SendResetCodeButton", "Выслать код", new Vector2(230, 68), colUpdate, colCyan, font, 24);

        var resetCodeInput = CreateInput(resetView.transform, "ResetCodeInput", "6-значный код из письма", new Vector2(720, 68), colInput, colIndigo, font);
        resetCodeInput.characterLimit = 6;
        resetCodeInput.contentType = TMP_InputField.ContentType.IntegerNumber;
        var resetNewPassInput = CreateInput(resetView.transform, "ResetNewPassInput", "Новый пароль (от 6 символов)", new Vector2(720, 68), colInput, colIndigo, font, true);
        var resetSubmitBtn = CreateButton(resetView.transform, "ResetSubmitButton", "Сохранить новый пароль", new Vector2(720, 72), colPink, colCyan, font, 28);
        var resetBackBtn = CreateButton(resetView.transform, "ResetBackButton", "← Назад ко входу", new Vector2(320, 46), Hex("#16122B00"), Hex("#00000000"), font, 24);
        resetBackBtn.GetComponentInChildren<TextMeshProUGUI>().color = colMuted;

        // --- OAuth блок внизу карточки ---
        var oauthFooter = new GameObject("OAuthFooter", typeof(RectTransform), typeof(VerticalLayoutGroup));
        oauthFooter.transform.SetParent(authCard.transform, false);
        oauthFooter.GetComponent<RectTransform>().sizeDelta = new Vector2(720, 130);
        var ofLayout = oauthFooter.GetComponent<VerticalLayoutGroup>();
        ofLayout.spacing = 14;
        ofLayout.childAlignment = TextAnchor.MiddleCenter;
        ofLayout.childControlWidth = false; ofLayout.childControlHeight = false;
        ofLayout.childForceExpandWidth = false; ofLayout.childForceExpandHeight = false;

        CreateLabel(oauthFooter.transform, "OAuthDivider", "— или войти через —", 24, FontStyles.Normal, colMuted, TextAlignmentOptions.Center, new Vector2(720, 34), font);
        var oauthRow = CreateRow(oauthFooter.transform, "OAuthRow", new Vector2(720, 70), 18);
        var googleBtn = CreateButton(oauthRow, "GoogleButton", "Google", new Vector2(228, 70), Hex("#1E293BFF"), Hex("#60A5FACC"), font, 26);
        var githubBtn = CreateButton(oauthRow, "GitHubButton", "GitHub", new Vector2(228, 70), Hex("#18181BFF"), Hex("#A1A1AACC"), font, 26);
        var yandexBtn = CreateButton(oauthRow, "YandexButton", "Яндекс", new Vector2(228, 70), Hex("#7F1D1DFF"), Hex("#F87171CC"), font, 26);

        // ==================== 2. CRUD PANEL ====================
        var crudPanel = CreateFullPanel(canvas.transform, "CrudPanel", colBackdrop);

        // Верхняя плашка профиля
        var topBar = CreateCard(crudPanel.transform, "TopProfileBar", new Vector2(0, 425), new Vector2(1690, 74), colCard, colIndigo);
        var profileBadge = CreateLabel(topBar.transform, "ProfileBadgeText", "Игрок: ...", 26, FontStyles.Bold, Color.white, TextAlignmentOptions.MidlineLeft, new Vector2(1150, 56), font);
        var pbRt = profileBadge.rectTransform;
        pbRt.anchorMin = new Vector2(0, 0.5f); pbRt.anchorMax = new Vector2(0, 0.5f);
        pbRt.pivot = new Vector2(0, 0.5f); pbRt.anchoredPosition = new Vector2(28, 0);

        var secBtn = CreateButton(topBar.transform, "SecurityButton", "Безопасность", new Vector2(230, 54), colUpdate, colCyan, font, 24);
        var sbRt = secBtn.GetComponent<RectTransform>();
        sbRt.anchorMin = new Vector2(1, 0.5f); sbRt.anchorMax = new Vector2(1, 0.5f);
        sbRt.pivot = new Vector2(1, 0.5f); sbRt.anchoredPosition = new Vector2(-190, 0);

        var logoutBtn = CreateButton(topBar.transform, "LogoutButton", "Выйти", new Vector2(150, 54), colSecondary, colIndigo, font, 24);
        var loRt = logoutBtn.GetComponent<RectTransform>();
        loRt.anchorMin = new Vector2(1, 0.5f); loRt.anchorMax = new Vector2(1, 0.5f);
        loRt.pivot = new Vector2(1, 0.5f); loRt.anchoredPosition = new Vector2(-24, 0);

        // Левая карточка — список сохранений
        var savesCard = CreateCard(crudPanel.transform, "SavesCard", new Vector2(-435, -45), new Vector2(820, 810), colCard, colCyan);
        var savesHeader = CreateLabel(savesCard.transform, "Header", "МОИ СОХРАНЕНИЯ", 32, FontStyles.Bold, Hex("#38BDF8FF"), TextAlignmentOptions.MidlineLeft, new Vector2(760, 54), font);
        var shRt = savesHeader.rectTransform;
        shRt.anchorMin = new Vector2(0, 1); shRt.anchorMax = new Vector2(1, 1);
        shRt.offsetMin = new Vector2(32, -74); shRt.offsetMax = new Vector2(-32, -20);

        var savesListGo = new GameObject("SavesListText", typeof(RectTransform), typeof(TextMeshProUGUI));
        savesListGo.transform.SetParent(savesCard.transform, false);
        var slRt = savesListGo.GetComponent<RectTransform>();
        slRt.anchorMin = Vector2.zero; slRt.anchorMax = Vector2.one;
        slRt.offsetMin = new Vector2(32, 28); slRt.offsetMax = new Vector2(-32, -90);
        var savesListText = savesListGo.GetComponent<TextMeshProUGUI>();
        if (font != null) savesListText.font = font;
        savesListText.text = "Загрузка...";
        savesListText.fontSize = 28;
        savesListText.color = Color.white;
        savesListText.alignment = TextAlignmentOptions.TopLeft;

        // Правая карточка — управление CRUD
        var ctrlCard = CreateCard(crudPanel.transform, "ControlsCard", new Vector2(435, -45), new Vector2(820, 810), colCard, colIndigo);
        var ctrlLayout = AddVLayout(ctrlCard, 20, new RectOffset(40, 40, 32, 32));
        ctrlLayout.childAlignment = TextAnchor.MiddleCenter;

        CreateLabel(ctrlCard.transform, "Header", "УПРАВЛЕНИЕ (CRUD)", 32, FontStyles.Bold, Color.white, TextAlignmentOptions.Center, new Vector2(720, 50), font);
        var saveIdInput = CreateInput(ctrlCard.transform, "SaveIdInput", "ID записи (для изменения / удаления)", new Vector2(720, 74), colInput, colIndigo, font);
        var slotNameInput = CreateInput(ctrlCard.transform, "SlotNameInput", "Название слота", new Vector2(720, 74), colInput, colIndigo, font);
        var progressInput = CreateInput(ctrlCard.transform, "ProgressInput", "Прогресс (0-100)", new Vector2(720, 74), colInput, colIndigo, font);

        var row1 = CreateRow(ctrlCard.transform, "Row1", new Vector2(720, 78), 20);
        var createBtn = CreateButton(row1, "CreateButton", "Создать", new Vector2(350, 78), colPink, colCyan, font, 28);
        var refreshBtn = CreateButton(row1, "RefreshButton", "Обновить", new Vector2(350, 78), colSecondary, colCyan, font, 28);

        var row2 = CreateRow(ctrlCard.transform, "Row2", new Vector2(720, 78), 20);
        var updateBtn = CreateButton(row2, "UpdateButton", "Изменить", new Vector2(350, 78), colUpdate, colCyan, font, 28);
        var deleteBtn = CreateButton(row2, "DeleteButton", "Удалить", new Vector2(350, 78), colDelete, Hex("#FCA5A5AA"), font, 28);

        var playBtn = CreateButton(ctrlCard.transform, "PlayButton", "Играть", new Vector2(720, 82), colPlay, colCyan, font, 32);

        // ==================== 3. МОДАЛЬНОЕ ОКНО БЕЗОПАСНОСТИ ====================
        var secModal = CreateFullPanel(crudPanel.transform, "SecurityModal", Hex("#05040AE8"));
        var secCard = CreateCard(secModal.transform, "SecurityCard", new Vector2(0, -20), new Vector2(880, 860), colCard, colCyan);
        var secLayout = AddVLayout(secCard, 16, new RectOffset(44, 44, 28, 28));
        secLayout.childAlignment = TextAnchor.UpperCenter;

        CreateLabel(secCard.transform, "SecTitle", "БЕЗОПАСНОСТЬ АККАУНТА", 34, FontStyles.Bold, Hex("#38BDF8FF"), TextAlignmentOptions.Center, new Vector2(780, 48), font);
        var secDetails = CreateLabel(secCard.transform, "SecurityDetailsText", "Загрузка профиля...", 24, FontStyles.Normal, Color.white, TextAlignmentOptions.Center, new Vector2(780, 125), font);

        var linkRow = CreateRow(secCard.transform, "LinkOAuthRow", new Vector2(780, 62), 16);
        var linkGoogleBtn = CreateButton(linkRow, "LinkGoogleButton", "+ Google", new Vector2(248, 62), Hex("#1E293BFF"), Hex("#60A5FACC"), font, 24);
        var linkGithubBtn = CreateButton(linkRow, "LinkGitHubButton", "+ GitHub", new Vector2(248, 62), Hex("#18181BFF"), Hex("#A1A1AACC"), font, 24);
        var linkYandexBtn = CreateButton(linkRow, "LinkYandexButton", "+ Яндекс", new Vector2(248, 62), Hex("#7F1D1DFF"), Hex("#F87171CC"), font, 24);

        var curPassInput = CreateInput(secCard.transform, "CurrentPassInput", "Текущий пароль", new Vector2(780, 68), colInput, colIndigo, font, true);
        var newPassInput = CreateInput(secCard.transform, "NewPassInput", "Новый пароль (от 6 символов)", new Vector2(780, 68), colInput, colIndigo, font, true);
        var changePassBtn = CreateButton(secCard.transform, "ChangePassButton", "Сохранить пароль", new Vector2(780, 68), colUpdate, colCyan, font, 26);

        var logoutAllBtn = CreateButton(secCard.transform, "LogoutAllButton", "Завершить все сессии на всех устройствах", new Vector2(780, 64), colSecondary, colIndigo, font, 24);

        var delRow = CreateRow(secCard.transform, "DeleteAccRow", new Vector2(780, 68), 14);
        var delAccPassInput = CreateInput(delRow, "DeleteAccPassInput", "Пароль для удаления", new Vector2(446, 68), colInput, colDelete, font, true);
        var delAccBtn = CreateButton(delRow, "DeleteAccButton", "Удалить аккаунт", new Vector2(320, 68), colDelete, Hex("#FCA5A5AA"), font, 24);

        var closeSecBtn = CreateButton(secCard.transform, "CloseSecurityButton", "Закрыть", new Vector2(320, 58), colSecondary, colCyan, font, 26);

        // ==================== 4. STATUS TEXT (САМЫЙ ВЕРХ) ====================
        var statusText = CreateLabel(canvas.transform, "StatusText", "", 30, FontStyles.Bold, Hex("#38BDF8FF"), TextAlignmentOptions.Center, new Vector2(1700, 56), font);
        var stRt = statusText.rectTransform;
        stRt.anchorMin = new Vector2(0.5f, 1f);
        stRt.anchorMax = new Vector2(0.5f, 1f);
        stRt.pivot = new Vector2(0.5f, 0.5f);
        stRt.anchoredPosition = new Vector2(0f, -38f);

        // ==================== 5. ПРИВЯЗКА К AuthCrudUI ====================
        var ui = canvas.GetComponent<AuthCrudUI>();
        if (ui == null) ui = canvas.gameObject.AddComponent<AuthCrudUI>();

        ui.authPanel = authPanel;
        ui.crudPanel = crudPanel;
        ui.statusText = statusText;

        ui.loginTabButton = loginTabBtn;
        ui.registerTabButton = registerTabBtn;
        ui.loginView = loginView;
        ui.registerView = registerView;
        ui.verifyView = verifyView;
        ui.resetView = resetView;
        ui.oauthFooter = oauthFooter;

        ui.loginInput = loginInput;
        ui.loginPasswordInput = loginPassInput;
        ui.togglePassButton = togglePassBtn;
        ui.loginSubmitButton = loginSubmitBtn;
        ui.forgotPasswordButton = forgotBtn;

        ui.regUsernameInput = regUserInput;
        ui.regEmailInput = regEmailInput;
        ui.regPasswordInput = regPassInput;
        ui.regConfirmInput = regConfirmInput;
        ui.registerSubmitButton = regSubmitBtn;

        ui.verifyInfoText = verifyInfo;
        ui.verifyCodeInput = verifyCodeInput;
        ui.verifySubmitButton = verifySubmitBtn;
        ui.resendCodeButton = resendBtn;
        ui.verifyBackButton = verifyBackBtn;

        ui.resetEmailInput = resetEmailInput;
        ui.sendResetCodeButton = sendResetBtn;
        ui.resetCodeInput = resetCodeInput;
        ui.resetNewPassInput = resetNewPassInput;
        ui.resetSubmitButton = resetSubmitBtn;
        ui.resetBackButton = resetBackBtn;

        ui.googleButton = googleBtn;
        ui.githubButton = githubBtn;
        ui.yandexButton = yandexBtn;

        ui.profileBadgeText = profileBadge;
        ui.savesListText = savesListText;
        ui.saveIdInput = saveIdInput;
        ui.slotNameInput = slotNameInput;
        ui.progressInput = progressInput;
        ui.createButton = createBtn;
        ui.refreshButton = refreshBtn;
        ui.updateButton = updateBtn;
        ui.deleteButton = deleteBtn;
        ui.playButton = playBtn;
        ui.securityButton = secBtn;
        ui.logoutButton = logoutBtn;

        ui.securityModal = secModal;
        ui.securityDetailsText = secDetails;
        ui.linkGoogleButton = linkGoogleBtn;
        ui.linkGithubButton = linkGithubBtn;
        ui.linkYandexButton = linkYandexBtn;
        ui.currentPassInput = curPassInput;
        ui.newPassInput = newPassInput;
        ui.changePassButton = changePassBtn;
        ui.logoutAllButton = logoutAllBtn;
        ui.deleteAccPassInput = delAccPassInput;
        ui.deleteAccButton = delAccBtn;
        ui.closeSecurityButton = closeSecBtn;

        crudPanel.SetActive(false);

        EditorUtility.SetDirty(ui);
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();

        Debug.Log("Готово! Полный интерфейс авторизации (Email-коды, Сброс пароля, OAuth, Безопасность, CRUD) собран и сохранён.");
    }

    private static Color Hex(string hex)
    {
        ColorUtility.TryParseHtmlString(hex, out Color c);
        return c;
    }

    private static GameObject CreateFullPanel(Transform parent, string name, Color bg)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
        go.GetComponent<Image>().color = bg;
        return go;
    }

    private static GameObject CreateCard(Transform parent, string name, Vector2 pos, Vector2 size, Color bg, Color border)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Outline));
        go.transform.SetParent(parent, false);
        var rt = go.GetComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        go.GetComponent<Image>().color = bg;
        var outline = go.GetComponent<Outline>();
        outline.effectColor = border;
        outline.effectDistance = new Vector2(3f, -3f);
        return go;
    }

    private static GameObject CreateViewBox(Transform parent, string name, float spacing)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(VerticalLayoutGroup));
        go.transform.SetParent(parent, false);
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
        var vl = go.GetComponent<VerticalLayoutGroup>();
        vl.spacing = spacing;
        vl.childAlignment = TextAnchor.MiddleCenter;
        vl.childControlWidth = false; vl.childControlHeight = false;
        vl.childForceExpandWidth = false; vl.childForceExpandHeight = false;
        return go;
    }

    private static VerticalLayoutGroup AddVLayout(GameObject go, float spacing, RectOffset padding)
    {
        var vl = go.AddComponent<VerticalLayoutGroup>();
        vl.spacing = spacing;
        vl.padding = padding;
        vl.childControlWidth = false;
        vl.childControlHeight = false;
        vl.childForceExpandWidth = false;
        vl.childForceExpandHeight = false;
        return vl;
    }

    private static Transform CreateRow(Transform parent, string name, Vector2 size, float spacing)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(HorizontalLayoutGroup));
        go.transform.SetParent(parent, false);
        go.GetComponent<RectTransform>().sizeDelta = size;
        var hl = go.GetComponent<HorizontalLayoutGroup>();
        hl.spacing = spacing;
        hl.childAlignment = TextAnchor.MiddleCenter;
        hl.childControlWidth = false;
        hl.childControlHeight = false;
        hl.childForceExpandWidth = false;
        hl.childForceExpandHeight = false;
        return go.transform;
    }

    private static TextMeshProUGUI CreateLabel(Transform parent, string name, string text, float size, FontStyles style, Color color, TextAlignmentOptions align, Vector2 rectSize, TMP_FontAsset font)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        go.GetComponent<RectTransform>().sizeDelta = rectSize;
        var tmp = go.GetComponent<TextMeshProUGUI>();
        if (font != null) tmp.font = font;
        tmp.text = text;
        tmp.fontSize = size;
        tmp.fontStyle = style;
        tmp.color = color;
        tmp.alignment = align;
        return tmp;
    }

    private static TMP_InputField CreateInput(Transform parent, string name, string placeholder, Vector2 size, Color bg, Color border, TMP_FontAsset font, bool isPassword = false)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Outline));
        go.SetActive(false);
        go.transform.SetParent(parent, false);
        go.GetComponent<RectTransform>().sizeDelta = size;
        var img = go.GetComponent<Image>();
        img.color = bg;

        var outline = go.GetComponent<Outline>();
        outline.effectColor = border;
        outline.effectDistance = new Vector2(2f, -2f);

        var area = new GameObject("Text Area", typeof(RectTransform), typeof(RectMask2D));
        area.transform.SetParent(go.transform, false);
        var areaRt = area.GetComponent<RectTransform>();
        areaRt.anchorMin = Vector2.zero; areaRt.anchorMax = Vector2.one;
        areaRt.offsetMin = new Vector2(20, 8); areaRt.offsetMax = new Vector2(-20, -8);

        var phGo = new GameObject("Placeholder", typeof(RectTransform), typeof(TextMeshProUGUI));
        phGo.transform.SetParent(area.transform, false);
        var phRt = phGo.GetComponent<RectTransform>();
        phRt.anchorMin = Vector2.zero; phRt.anchorMax = Vector2.one;
        phRt.offsetMin = Vector2.zero; phRt.offsetMax = Vector2.zero;
        var ph = phGo.GetComponent<TextMeshProUGUI>();
        if (font != null) ph.font = font;
        ph.text = placeholder;
        ph.fontSize = 26;
        ph.color = Hex("#94A3B899");
        ph.alignment = TextAlignmentOptions.MidlineLeft;

        var txtGo = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
        txtGo.transform.SetParent(area.transform, false);
        var txtRt = txtGo.GetComponent<RectTransform>();
        txtRt.anchorMin = Vector2.zero; txtRt.anchorMax = Vector2.one;
        txtRt.offsetMin = Vector2.zero; txtRt.offsetMax = Vector2.zero;
        var txt = txtGo.GetComponent<TextMeshProUGUI>();
        if (font != null) txt.font = font;
        txt.text = "";
        txt.fontSize = 26;
        txt.color = Color.white;
        txt.alignment = TextAlignmentOptions.MidlineLeft;

        var input = go.AddComponent<TMP_InputField>();
        input.targetGraphic = img;
        input.textViewport = areaRt;
        input.textComponent = txt;
        input.placeholder = ph;
        if (font != null) input.fontAsset = font;
        input.pointSize = 26;
        input.caretColor = Color.white;
        input.selectionColor = Hex("#EC489966");
        if (isPassword) input.contentType = TMP_InputField.ContentType.Password;

        go.SetActive(true);
        return input;
    }

    private static Button CreateButton(Transform parent, string name, string label, Vector2 size, Color bg, Color border, TMP_FontAsset font, float fontSize = 28)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button), typeof(Outline));
        go.transform.SetParent(parent, false);
        go.GetComponent<RectTransform>().sizeDelta = size;

        var img = go.GetComponent<Image>();
        img.color = Color.white;

        var btn = go.GetComponent<Button>();
        btn.targetGraphic = img;
        var cb = btn.colors;
        cb.normalColor = bg;
        cb.highlightedColor = Color.Lerp(bg, Color.white, 0.15f);
        cb.pressedColor = Color.Lerp(bg, Color.black, 0.25f);
        cb.selectedColor = bg;
        cb.colorMultiplier = 1f;
        btn.colors = cb;

        var outline = go.GetComponent<Outline>();
        outline.effectColor = border;
        outline.effectDistance = new Vector2(2f, -2f);

        var txtGo = new GameObject("Text (TMP)", typeof(RectTransform), typeof(TextMeshProUGUI));
        txtGo.transform.SetParent(go.transform, false);
        var txtRt = txtGo.GetComponent<RectTransform>();
        txtRt.anchorMin = Vector2.zero; txtRt.anchorMax = Vector2.one;
        txtRt.offsetMin = new Vector2(10, 4); txtRt.offsetMax = new Vector2(-10, -4);

        var tmp = txtGo.GetComponent<TextMeshProUGUI>();
        if (font != null) tmp.font = font;
        tmp.text = label;
        tmp.fontSize = fontSize;
        tmp.fontStyle = FontStyles.Bold;
        tmp.color = Color.white;
        tmp.alignment = TextAlignmentOptions.Center;

        return btn;
    }
}