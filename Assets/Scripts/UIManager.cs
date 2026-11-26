using UnityEngine;
using UnityEngine.UIElements;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("References")]
    [SerializeField] private UIDocument uiDocument;
    [SerializeField] private CustomProjectSettings settings;

    // UI Containers
    private VisualElement _titleScreenContainer;
    private VisualElement _inGameContainer;

    // Title Screen Elements
    private Label _titleLabel;
    private Toggle _infiniteToggle;
    private Toggle _oneMinuteToggle;
    private Button _startButton;

    // In-Game HUD Elements
    private Label _coinsLabel;
    private Label _timerLabel;

    // Gameplay State
    private bool _isInfiniteRun = true;
    private int _score;
    private int _elapsedSeconds;
    private int _timeRemaining = 60;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnEnable()
    {
        if (uiDocument == null)
            uiDocument = GetComponent<UIDocument>();

        VisualElement root = uiDocument.rootVisualElement;
        if (root == null) return;

        // Query containers and elements matching CustomLayout.uxml
        _titleScreenContainer = root.Q<VisualElement>("TitleScreenContainer");
        _inGameContainer = root.Q<VisualElement>("InGameContainer");
        _titleLabel = root.Q<Label>("TitleLabel");
        _infiniteToggle = root.Q<Toggle>("InfiniteToggle");
        _oneMinuteToggle = root.Q<Toggle>("OneMinuteToggle");
        _startButton = root.Q<Button>("StartButton");
        _coinsLabel = root.Q<Label>("CoinsLabel");
        _timerLabel = root.Q<Label>("TimerLabel");

        // Apply default strings, colors, & layout from CustomProjectSettings
        if (settings != null)
        {
            if (_titleLabel != null) _titleLabel.text = settings.gameTitle;
            if (_infiniteToggle != null) _infiniteToggle.label = settings.infiniteModeLabel;
            if (_oneMinuteToggle != null) _oneMinuteToggle.label = settings.timedModeLabel;
            if (_startButton != null) _startButton.text = settings.startButtonText;
            _isInfiniteRun = settings.defaultInfiniteRun;
            _timeRemaining = Mathf.RoundToInt(settings.timedModeDurationSeconds);

            ApplySettingsStyles(root);
        }

        // Initialize startup UI state
        ApplyToggleStates(_isInfiniteRun);
        ShowTitleScreen();

        // Register listeners
        if (_infiniteToggle != null)
            _infiniteToggle.RegisterValueChangedCallback(OnInfiniteToggleChanged);

        if (_oneMinuteToggle != null)
            _oneMinuteToggle.RegisterValueChangedCallback(OnOneMinuteToggleChanged);

        if (_startButton != null)
            _startButton.clicked += OnStartButtonClicked;
    }

    private void OnDisable()
    {
        CancelInvoke();

        if (_infiniteToggle != null)
            _infiniteToggle.UnregisterValueChangedCallback(OnInfiniteToggleChanged);

        if (_oneMinuteToggle != null)
            _oneMinuteToggle.UnregisterValueChangedCallback(OnOneMinuteToggleChanged);

        if (_startButton != null)
            _startButton.clicked -= OnStartButtonClicked;
    }

    private void ApplySettingsStyles(VisualElement root)
    {
        VisualElement rootContainer = root.Q<VisualElement>("RootContainer");
        if (rootContainer != null)
            rootContainer.style.backgroundColor = settings.canvasBackgroundColor;

        // Corner icons & inner diamonds
        foreach (VisualElement corner in root.Query<VisualElement>(className: "corner-icon").ToList())
        {
            corner.style.width = settings.cornerIconSizePx;
            corner.style.height = settings.cornerIconSizePx;
            corner.style.backgroundColor = settings.cornerBoxCyan;
            corner.style.borderTopColor = corner.style.borderBottomColor =
                corner.style.borderLeftColor = corner.style.borderRightColor = settings.outlineAndTextBlack;
            corner.style.borderTopWidth = corner.style.borderBottomWidth =
                corner.style.borderLeftWidth = corner.style.borderRightWidth = settings.mainOutlineWidth;
            corner.style.borderTopLeftRadius = corner.style.borderTopRightRadius =
                corner.style.borderBottomLeftRadius = corner.style.borderBottomRightRadius = settings.cornerIconRadius;
        }

        foreach (VisualElement diamond in root.Query<VisualElement>(className: "corner-diamond").ToList())
        {
            diamond.style.backgroundColor = settings.cornerDiamondGray;
            diamond.style.borderTopColor = diamond.style.borderBottomColor =
                diamond.style.borderLeftColor = diamond.style.borderRightColor = settings.outlineAndTextBlack;
            diamond.style.borderTopWidth = diamond.style.borderBottomWidth =
                diamond.style.borderLeftWidth = diamond.style.borderRightWidth = settings.diamondOutlineWidth;
        }

        // Title Banner
        if (_titleLabel != null)
        {
            ApplyYellowBoxStyle(_titleLabel);
            _titleLabel.style.top = Length.Percent(settings.titleBannerTopPercent);
            _titleLabel.style.width = Length.Percent(settings.titleBannerSizePercent.x);
            _titleLabel.style.height = Length.Percent(settings.titleBannerSizePercent.y);
            _titleLabel.style.left = Length.Percent((100f - settings.titleBannerSizePercent.x) * 0.5f);
        }

        // Mode Selection Box
        VisualElement modeBox = root.Q<VisualElement>("ModeBox");
        if (modeBox != null)
        {
            ApplyYellowBoxStyle(modeBox);
            modeBox.style.left = Length.Percent(settings.modeBoxPositionPercent.x);
            modeBox.style.top = Length.Percent(settings.modeBoxPositionPercent.y);
            modeBox.style.width = Length.Percent(settings.modeBoxSizePercent.x);
            modeBox.style.height = Length.Percent(settings.modeBoxSizePercent.y);
        }

        // Start Button
        if (_startButton != null)
        {
            ApplyYellowBoxStyle(_startButton);
            _startButton.style.left = Length.Percent(settings.startButtonPositionPercent.x);
            _startButton.style.top = Length.Percent(settings.startButtonPositionPercent.y);
            _startButton.style.width = Length.Percent(settings.startButtonSizePercent.x);
            _startButton.style.height = Length.Percent(settings.startButtonSizePercent.y);
        }

        // In-Game HUD Cards
        VisualElement coinsCard = root.Q<VisualElement>("CoinsCard");
        if (coinsCard != null)
        {
            ApplyYellowBoxStyle(coinsCard);
            coinsCard.style.left = Length.Percent(settings.hudLeftPercent);
            coinsCard.style.top = Length.Percent(settings.coinsHudTopPercent);
            coinsCard.style.width = Length.Percent(settings.hudBoxSizePercent.x);
            coinsCard.style.height = Length.Percent(settings.hudBoxSizePercent.y);
        }

        VisualElement timerCard = root.Q<VisualElement>("TimerCard");
        if (timerCard != null)
        {
            ApplyYellowBoxStyle(timerCard);
            timerCard.style.left = Length.Percent(settings.hudLeftPercent);
            timerCard.style.top = Length.Percent(settings.timerHudTopPercent);
            timerCard.style.width = Length.Percent(settings.hudBoxSizePercent.x);
            timerCard.style.height = Length.Percent(settings.hudBoxSizePercent.y);
        }
    }

    private void ApplyYellowBoxStyle(VisualElement element)
    {
        element.style.backgroundColor = settings.primaryPanelYellow;
        element.style.color = settings.outlineAndTextBlack;
        element.style.borderTopColor = element.style.borderBottomColor =
            element.style.borderLeftColor = element.style.borderRightColor = settings.outlineAndTextBlack;
        element.style.borderTopWidth = element.style.borderBottomWidth =
            element.style.borderLeftWidth = element.style.borderRightWidth = settings.mainOutlineWidth;
        element.style.borderTopLeftRadius = element.style.borderTopRightRadius =
            element.style.borderBottomLeftRadius = element.style.borderBottomRightRadius = settings.panelCornerRadius;
    }

    private void OnInfiniteToggleChanged(ChangeEvent<bool> evt)
    {
        if (evt.newValue)
        {
            _isInfiniteRun = true;
            ApplyToggleStates(true);
        }
        else if (_isInfiniteRun)
        {
            _infiniteToggle.SetValueWithoutNotify(true);
        }
    }

    private void OnOneMinuteToggleChanged(ChangeEvent<bool> evt)
    {
        if (evt.newValue)
        {
            _isInfiniteRun = false;
            ApplyToggleStates(false);
        }
        else if (!_isInfiniteRun)
        {
            _oneMinuteToggle.SetValueWithoutNotify(true);
        }
    }

    private void ApplyToggleStates(bool infiniteSelected)
    {
        if (_infiniteToggle != null)
            _infiniteToggle.SetValueWithoutNotify(infiniteSelected);

        if (_oneMinuteToggle != null)
            _oneMinuteToggle.SetValueWithoutNotify(!infiniteSelected);
    }

    private void OnStartButtonClicked()
    {
        int selectedModeIndex = _isInfiniteRun ? 0 : 1;
        StartGame(selectedModeIndex);
    }

    private void StartGame(int selectedModeIndex)
    {
        _isInfiniteRun = (selectedModeIndex == 0);
        _score = 0;
        _elapsedSeconds = 0;
        _timeRemaining = settings != null ? Mathf.RoundToInt(settings.timedModeDurationSeconds) : 60;

        if (_titleScreenContainer != null)
            _titleScreenContainer.AddToClassList("hidden");

        if (_inGameContainer != null)
            _inGameContainer.RemoveFromClassList("hidden");

        string coinsPrefix = settings != null ? settings.coinsTextPrefix : "Coins Collected:";
        if (_coinsLabel != null)
            _coinsLabel.text = $"{coinsPrefix} {_score}";

        UpdateTime();

        CancelInvoke(nameof(Timer));
        InvokeRepeating(nameof(Timer), 1f, 1f);

        GameManager.Instance.gameOver = false;
        GameManager.Instance.startGame = true;
    }

    public void UpdateScore(int update)
    {
        _score += update;
        string coinsPrefix = settings != null ? settings.coinsTextPrefix : "Coins Collected:";
        if (_coinsLabel != null)
            _coinsLabel.text = $"{coinsPrefix} {_score}";
    }

    private void UpdateTime()
    {
        if (_timerLabel == null) return;

        if (_isInfiniteRun)
        {
            string infinitePrefix = settings != null ? settings.infiniteTimerText : "Time in Seconds:";
            _timerLabel.text = $"{infinitePrefix} {_elapsedSeconds}";
        }
        else
        {
            string timedPrefix = settings != null ? settings.timedModeTimerText : "Seconds Remaining:";
            _timerLabel.text = $"{timedPrefix} {_timeRemaining}";
        }
    }

    private void Timer()
    {
        if (GameManager.Instance.gameOver)
        {
            CancelInvoke(nameof(Timer));
            return;
        }

        if (_isInfiniteRun)
        {
            _elapsedSeconds++;
            UpdateTime();
        }
        else
        {
            _timeRemaining--;
            if (_timeRemaining < 0)
            {
                CancelInvoke(nameof(Timer));
                GameOver();
            }
            else
            {
                UpdateTime();
            }
        }
    }

    public void GameOver()
    {
        if (_timerLabel != null)
            _timerLabel.text = "Game Over";

        GameManager.Instance.gameOver = true;
    }

    public void ShowTitleScreen()
    {
        CancelInvoke(nameof(Timer));

        if (_titleScreenContainer != null)
            _titleScreenContainer.RemoveFromClassList("hidden");

        if (_inGameContainer != null)
            _inGameContainer.AddToClassList("hidden");
    }
}