using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIController : MonoBehaviour
{
    [Header("HUD")]
    [SerializeField] private TMP_Text waveText;
    [SerializeField] private TMP_Text livesText;
    [SerializeField] private TMP_Text pointText;
    [SerializeField] private TMP_Text killText;

    [Header("Tower Panel")]
    [SerializeField] private GameObject towerPanel;
    [SerializeField] private TowerShopItem[] shopItems;//assign in Inspector (3 items)

    [Header("Speed Buttons")]
    [SerializeField] private Button speed1Button;//x1 button (optional)
    [SerializeField] private Button speed2Button;//x2 button (optional)
    [SerializeField] private Button speed3Button;//x3 button (optional)

    private TowerSlot activeSlot;//which slot player clicked

    [System.Serializable]
    public class TowerShopItem
    {
        public TowerData towerData;
        public GameObject towerPrefab;
        public Button buyButton;
        public TMP_Text buttonText;
        public Image towerIcon;
    }

    private void OnEnable()
    {
        Spawner.onWaveChange += updateWaveText;
        GameManager.onLivesChange += updateLivesText;
        GameManager.onPointChange += updatePoint;
        GameManager.onSpeedChange += updateSpeed;
        GameManager.onKillChange += updateKillText;
        TowerSlot.onSlotClicked += handleSlotClicked;
    }
    private void OnDisable()
    {
        Spawner.onWaveChange -= updateWaveText;
        GameManager.onLivesChange -= updateLivesText;
        GameManager.onPointChange -= updatePoint;
        GameManager.onSpeedChange -= updateSpeed;
        GameManager.onKillChange -= updateKillText;
        TowerSlot.onSlotClicked -= handleSlotClicked;
    }
    private void Start()
    {
        hideTowerPanel();
        updateSpeed(1);
        // setup buy buttons
        for (int i = 0; i < shopItems.Length; i++)
        {
            int index = i;//capture for closure
            if (shopItems[i].buyButton != null)
                shopItems[i].buyButton.onClick.AddListener(() => handleBuyTower(index));
        }

        // setup speed buttons if assigned
        if (speed1Button != null) speed1Button.onClick.AddListener(SetSpeed1);
        if (speed2Button != null) speed2Button.onClick.AddListener(SetSpeed2);
        if (speed3Button != null) speed3Button.onClick.AddListener(SetSpeed3);
    }

    // ===== HUD Updates =====
    private void updateWaveText(int currentWave)
    {
        waveText.text = $"WAVE: {currentWave + 1}";
    }
    private void updateLivesText(int lives)
    {
        livesText.text = $"HP: {lives}";
    }    
    private void updatePoint(int amount)
    {
        pointText.text = $"$: {amount}";
        // refresh buy button colors when points change
        refreshShopButtons();
    }
    private void updateKillText(int kills)
    {
        if (killText != null)
            killText.text = $"KILLS: {kills}";
    }
    private void updateSpeed(int speed)
    {

        // Update button visual highlight if 3 buttons are used
        HighlightSpeedButton(speed1Button, speed == 1);
        HighlightSpeedButton(speed2Button, speed == 2);
        HighlightSpeedButton(speed3Button, speed == 3);
    }
    private void HighlightSpeedButton(Button btn, bool isActive)
    {
        if (btn == null) return;
        ColorBlock cb = btn.colors;
        cb.normalColor = isActive ? new Color(0.2f, 0.8f, 0.2f, 1f) : Color.white;// Green if active
        btn.colors = cb;
    }

    // ===== Tower Shop =====
    private void handleSlotClicked(TowerSlot slot)
    {
        Debug.Log($"[UIController] Received slot click event from: {slot.gameObject.name}");
        activeSlot = slot;
        showTowerPanel();
    }
    public void showTowerPanel()
    {
        if (towerPanel == null)
        {
            Debug.LogError("[UIController] towerPanel is NULL! Check Inspector assignment in UIController!");
            return;
        }
        Debug.Log("[UIController] Showing Tower Panel UI");
        towerPanel.SetActive(true);
        refreshShopButtons();
    }
    public void hideTowerPanel()
    {
        if (towerPanel != null)
            towerPanel.SetActive(false);
        activeSlot = null;
    }
    private void refreshShopButtons()
    {
        if (GameManager.Instance == null) return;
        int currentPoints = GameManager.Instance.pointReward;

        for (int i = 0; i < shopItems.Length; i++)
        {
            var item = shopItems[i];
            if (item.towerData == null || item.buyButton == null) continue;

            // update button text
            if (item.buttonText != null)
                item.buttonText.text = $"Buy [{item.towerData.price}$]";

            // update icon
            if (item.towerIcon != null && item.towerData.icon != null)
                item.towerIcon.sprite = item.towerData.icon;

            // green if affordable, gray if not
            bool canAfford = currentPoints >= item.towerData.price;
            ColorBlock colors = item.buyButton.colors;
            if (canAfford)
            {
                colors.normalColor = new Color(0.2f, 0.8f, 0.2f, 1f);//green
                colors.highlightedColor = new Color(0.3f, 0.9f, 0.3f, 1f);
                item.buyButton.interactable = true;
            }
            else
            {
                colors.normalColor = new Color(0.5f, 0.5f, 0.5f, 1f);//gray
                colors.highlightedColor = new Color(0.6f, 0.6f, 0.6f, 1f);
                colors.disabledColor = new Color(0.5f, 0.5f, 0.5f, 1f);
                item.buyButton.interactable = false;
            }
            item.buyButton.colors = colors;
        }
    }
    private void handleBuyTower(int index)
    {
        if (activeSlot == null) return;
        var item = shopItems[index];

        // try spend points
        if (GameManager.Instance.SpendPoints(item.towerData.price))
        {
            // place tower at slot position
            activeSlot.PlaceTower(item.towerPrefab);
            hideTowerPanel();
        }
    }

    // ===== Speed Control =====
    public void onSpeedButtonClick()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.ToggleSpeed();
    }
    public void SetSpeed1()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.SetSpeed(1);
    }
    public void SetSpeed2()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.SetSpeed(2);
    }
    public void SetSpeed3()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.SetSpeed(3);
    }
}
