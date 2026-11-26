using UnityEngine;

[CreateAssetMenu(fileName = "CustomProjectSettings", menuName = "Geometry Slide/Custom Project Settings", order = 1)]
public class CustomProjectSettings : ScriptableObject
{
    [Header("Game Mode Defaults")]
    [Tooltip("If true, Infinite Run is selected by default on startup.")]
    public bool defaultInfiniteRun = true;
    public float timedModeDurationSeconds = 60f;

    [Header("UI Text Strings")]
    public string gameTitle = "Geometry Slide";
    public string infiniteModeLabel = "Infinite Run";
    public string timedModeLabel = "1-Minute Run";
    public string startButtonText = "Start";
    public string coinsTextPrefix = "Coins Collected:";
    public string infiniteTimerText = "Time in Seconds:";
    public string timedModeTimerText = "Seconds Remaining:";

    [Header("Theme Colors")]
    public Color canvasBackgroundColor = Color.white;
    public Color primaryPanelYellow = new Color32(255, 230, 41, 255);      // #FFE629
    public Color panelHighlightBevel = new Color32(255, 245, 130, 255);    // #FFF582
    public Color panelShadowBevel = new Color32(230, 190, 20, 255);        // #E6BE14
    public Color cornerBoxCyan = new Color32(41, 242, 235, 255);           // #29F2EB
    public Color cornerDiamondGray = new Color32(150, 150, 150, 255);      // #969696
    public Color outlineAndTextBlack = Color.black;

    [Header("Borders & Corner Radii (px)")]
    public float mainOutlineWidth = 4f;
    public float diamondOutlineWidth = 2.5f;
    public float panelCornerRadius = 6f;
    public float cornerIconRadius = 12f;

    [Header("Layout Positions & Sizes (% of Screen)")]
    public Vector2 titleBannerSizePercent = new Vector2(54f, 16f);
    public float titleBannerTopPercent = 27f;

    public Vector2 modeBoxPositionPercent = new Vector2(12f, 60f);
    public Vector2 modeBoxSizePercent = new Vector2(19f, 31f);

    public Vector2 startButtonPositionPercent = new Vector2(41f, 70f);
    public Vector2 startButtonSizePercent = new Vector2(18f, 17f);

    public float hudLeftPercent = 3.5f;
    public float coinsHudTopPercent = 17.5f;
    public float timerHudTopPercent = 32f;
    public Vector2 hudBoxSizePercent = new Vector2(22.5f, 12f);

    public float cornerIconSizePx = 96f;
    public float cornerIconMarginPx = 12f;
}