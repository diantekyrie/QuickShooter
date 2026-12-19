using UnityEngine;
using UnityEngine.InputSystem;

// Tracks the round and draws a compact combat HUD and mouse reticle.
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public int Score { get; private set; }
    public float Elapsed { get; private set; }
    public bool IsGameOver { get; private set; }
    public int RelicsRecovered { get; private set; }
    public int Level { get; private set; } = 1;
    public bool IsChoosingPowerUp { get; private set; }

    PlayerController player;
    Transform objective;
    GUIStyle label;
    GUIStyle value;
    GUIStyle title;
    string message;
    Color messageColor;
    float messageUntil;
    bool choosingFromDrop;
    PowerUpKind offeredPower;

    void Awake()
    {
        Instance = this;
        Cursor.visible = false;
    }

    void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
            Cursor.visible = true;
            Time.timeScale = 1f;
        }
    }

    public void Init(PlayerController player) => this.player = player;
    public void SetObjective(Transform target) => objective = target;

    public void RecoverRelic()
    {
        RelicsRecovered++;
        AddScore(150);
        if (RelicsRecovered % 2 == 0)
        {
            Level++;
            BeginPowerChoice(false, PowerUpKind.Spread);
        }
        else ShowMessage("RELIC SECURED   +150", new Color(1f, 0.87f, 0.48f));
    }

    public void OfferWeaponPower(PowerUpKind kind)
    {
        if (player.ActivePower.HasValue && player.ActivePower.Value != kind)
        {
            BeginPowerChoice(true, kind);
            return;
        }
        player.EquipWeapon(kind);
        ShowMessage(PowerUp.NameOf(kind) + " EQUIPPED", PowerUp.ColorOf(kind));
    }

    void BeginPowerChoice(bool fromDrop, PowerUpKind offered)
    {
        choosingFromDrop = fromDrop;
        offeredPower = offered;
        IsChoosingPowerUp = true;
        Time.timeScale = 0f;
        Cursor.visible = true;
    }

    void ChoosePower(PowerUpKind kind)
    {
        if (!IsChoosingPowerUp) return;
        bool keptCurrent = choosingFromDrop && player.ActivePower == kind;
        player.EquipWeapon(kind);
        IsChoosingPowerUp = false;
        Time.timeScale = 1f;
        Cursor.visible = false;
        string prefix = choosingFromDrop
            ? keptCurrent ? "KEPT " : "EQUIPPED "
            : "LEVEL " + Level.ToString("00") + "  /  ";
        ShowMessage(prefix + PowerUp.NameOf(kind), PowerUp.ColorOf(kind));
    }

    void Update()
    {
        if (IsGameOver)
        {
            var kb = Keyboard.current;
            if (kb != null && kb.rKey.wasPressedThisFrame) Restart();
            return;
        }
        if (IsChoosingPowerUp)
        {
            var kb = Keyboard.current;
            if (kb != null)
            {
                if (kb.digit1Key.wasPressedThisFrame)
                    ChoosePower(choosingFromDrop ? player.ActivePower.Value : PowerUpKind.Spread);
                else if (kb.digit2Key.wasPressedThisFrame)
                    ChoosePower(choosingFromDrop ? offeredPower : PowerUpKind.Rapid);
            }
            return;
        }
        Elapsed += Time.deltaTime;
    }

    public void AddScore(int amount)
    {
        if (!IsGameOver) Score += amount;
    }

    public void GameOver()
    {
        IsGameOver = true;
        Cursor.visible = true;
    }

    public void ShowMessage(string content, Color color)
    {
        message = content;
        messageColor = color;
        messageUntil = Time.time + 2f;
    }

    void Restart()
    {
        Destroy(gameObject);
        GameBootstrap.Build();
        Cursor.visible = false;
    }

    static void Box(Rect rect, Color color)
    {
        GUI.color = color;
        GUI.DrawTexture(rect, Texture2D.whiteTexture);
        GUI.color = Color.white;
    }

    void Text(Rect rect, string content, GUIStyle style, Color color)
    {
        style.normal.textColor = color;
        GUI.Label(rect, content, style);
    }

    void OnGUI()
    {
        if (label == null)
        {
            label = new GUIStyle(GUI.skin.label)
            {
                fontSize = 13,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleLeft
            };
            value = new GUIStyle(label) { fontSize = 27 };
            title = new GUIStyle(label)
            {
                fontSize = 40,
                alignment = TextAnchor.MiddleCenter
            };
        }

        float left = 22f;
        float right = Screen.width - 22f;
        float top = 18f;
        Color glass = new Color(0.025f, 0.065f, 0.085f, 0.9f);
        Color muted = new Color(0.59f, 0.72f, 0.75f);

        // Three compact instrument panels leave the arena visible.
        Box(new Rect(left, top, 222f, 76f), glass);
        Box(new Rect(left, top, 3f, 76f), Palette.Player);
        Text(new Rect(left + 15f, top + 8f, 190f, 20f), "OPERATIVE / ARMOR", label, muted);
        if (player != null)
        {
            for (int i = 0; i < player.maxHealth; i++)
                Box(new Rect(left + 15f + i * 39f, top + 40f, 31f, 16f),
                    i < player.Health ? Palette.Player : new Color(0.19f, 0.3f, 0.33f));

            // Weapon power is kept until a health pip is lost.
            var power = player.ActivePower;
            Color powerColor = power.HasValue ? PowerUp.ColorOf(power.Value) : muted;
            Box(new Rect(left, top + 84f, 222f, 42f), glass);
            Box(new Rect(left, top + 84f, 3f, 42f), powerColor);
            label.alignment = TextAnchor.MiddleLeft;
            Text(new Rect(left + 13f, top + 85f, 200f, 20f),
                power.HasValue ? "POWER  /  " + PowerUp.NameOf(power.Value) : "POWER  /  NONE",
                label, powerColor);
            Text(new Rect(left + 13f, top + 104f, 200f, 18f),
                "KEPT UNTIL ARMOR LOSS", label, muted);
        }

        float scoreWidth = 190f;
        float scoreX = Screen.width * 0.5f - scoreWidth * 0.5f;
        Box(new Rect(scoreX, top, scoreWidth, 76f), glass);
        label.alignment = TextAnchor.MiddleCenter;
        value.alignment = TextAnchor.MiddleCenter;
        Text(new Rect(scoreX, top + 5f, scoreWidth, 21f), "SCORE", label, muted);
        Text(new Rect(scoreX, top + 28f, scoreWidth, 37f), Score.ToString("000000"), value, Palette.Bullet);

        Box(new Rect(right - 167f, top, 167f, 76f), glass);
        Text(new Rect(right - 167f, top + 5f, 167f, 21f), "SURVIVAL", label, muted);
        Text(new Rect(right - 167f, top + 28f, 167f, 37f), Elapsed.ToString("000.0") + "s", value, Color.white);

        // Bottom control strip doubles as a quick instruction card.
        float stripWidth = Mathf.Min(460f, Screen.width - 44f);
        float stripX = Screen.width * 0.5f - stripWidth * 0.5f;
        Box(new Rect(stripX, Screen.height - 49f, stripWidth, 31f), glass);
        label.alignment = TextAnchor.MiddleCenter;
        Text(new Rect(stripX, Screen.height - 48f, stripWidth, 29f),
            "WASD  MOVE     •     MOUSE  AIM     •     CLICK / SPACE  FIRE", label, muted);

        // A field objective turns each survival run into a small expedition.
        float missionX = Screen.width - 250f;
        float missionY = Screen.height - 119f;
        Box(new Rect(missionX, missionY, 228f, 61f), glass);
        Box(new Rect(missionX, missionY, 3f, 61f), new Color(1f, 0.78f, 0.38f));
        label.alignment = TextAnchor.MiddleLeft;
        Text(new Rect(missionX + 13f, missionY + 2f, 205f, 20f),
            "LEVEL " + Level.ToString("00") + "  /  RELIC " + (RelicsRecovered + 1).ToString("00"),
            label, new Color(1f, 0.87f, 0.48f));
        float distance = player != null && objective != null
            ? Vector2.Distance(player.transform.position, objective.position) : 0f;
        Text(new Rect(missionX + 13f, missionY + 22f, 205f, 20f),
            "FOUND " + RelicsRecovered.ToString("00") + "    •    " + Mathf.RoundToInt(distance) + "m AWAY",
            label, muted);
        Box(new Rect(missionX + 13f, missionY + 49f, 201f, 4f), new Color(0.19f, 0.3f, 0.33f));
        Box(new Rect(missionX + 13f, missionY + 49f, 201f * (RelicsRecovered % 2) / 2f, 4f),
            new Color(1f, 0.78f, 0.38f));

        DrawReticle();

        if (Time.time < messageUntil)
        {
            label.alignment = TextAnchor.MiddleCenter;
            Box(new Rect(Screen.width * 0.5f - 125f, 105f, 250f, 34f), glass);
            Text(new Rect(Screen.width * 0.5f - 125f, 105f, 250f, 34f), message, label, messageColor);
        }

        if (IsGameOver)
        {
            Box(new Rect(0f, 0f, Screen.width, Screen.height), new Color(0.01f, 0.025f, 0.035f, 0.8f));
            float cx = Screen.width * 0.5f;
            float cy = Screen.height * 0.5f;
            Box(new Rect(cx - 245f, cy - 116f, 490f, 232f), glass);
            Box(new Rect(cx - 245f, cy - 116f, 490f, 4f), Palette.Enemy);
            Text(new Rect(cx - 230f, cy - 92f, 460f, 66f), "MISSION FAILED", title, Palette.Enemy);
            Text(new Rect(cx - 220f, cy - 14f, 440f, 36f),
                "SCORE  " + Score.ToString("N0") + "     •     RELICS  " + RelicsRecovered.ToString("00"),
                label, Color.white);
            Text(new Rect(cx - 220f, cy + 49f, 440f, 38f), "PRESS R TO REDEPLOY", label, Palette.Player);
        }
        else if (IsChoosingPowerUp) DrawPowerChoice(glass, muted);
    }

    void DrawPowerChoice(Color glass, Color muted)
    {
        Box(new Rect(0f, 0f, Screen.width, Screen.height), new Color(0.01f, 0.025f, 0.035f, 0.83f));
        float cx = Screen.width * 0.5f;
        float cy = Screen.height * 0.5f;
        Box(new Rect(cx - 275f, cy - 145f, 550f, 290f), glass);
        Box(new Rect(cx - 275f, cy - 145f, 550f, 4f), Palette.Bullet);
        title.alignment = TextAnchor.MiddleCenter;
        Text(new Rect(cx - 255f, cy - 127f, 510f, 56f),
            choosingFromDrop ? "POWER FOUND" : "LEVEL " + Level.ToString("00"), title, Palette.Bullet);
        label.alignment = TextAnchor.MiddleCenter;
        Text(new Rect(cx - 255f, cy - 67f, 510f, 30f),
            choosingFromDrop ? "KEEP YOUR POWER OR TAKE THE NEW ONE" : "CHOOSE ONE WEAPON POWER TO KEEP",
            label, Color.white);

        Rect spread = new Rect(cx - 253f, cy - 24f, 245f, 105f);
        Rect rapid = new Rect(cx + 8f, cy - 24f, 245f, 105f);
        PowerUpKind left = choosingFromDrop ? player.ActivePower.Value : PowerUpKind.Spread;
        PowerUpKind right = choosingFromDrop ? offeredPower : PowerUpKind.Rapid;
        ChoiceCard(spread, (choosingFromDrop ? "1  KEEP " : "1  ") + PowerUp.NameOf(left),
            PowerDescription(left), PowerUp.ColorOf(left), muted);
        ChoiceCard(rapid, (choosingFromDrop ? "2  TAKE " : "2  ") + PowerUp.NameOf(right),
            PowerDescription(right), PowerUp.ColorOf(right), muted);
        if (GUI.Button(spread, "", GUIStyle.none)) ChoosePower(left);
        if (GUI.Button(rapid, "", GUIStyle.none)) ChoosePower(right);
        Text(new Rect(cx - 245f, cy + 99f, 490f, 26f),
            "KEPT UNTIL YOU LOSE ONE ARMOR BAR  •  PRESS 1 OR 2", label, muted);
    }

    static string PowerDescription(PowerUpKind kind) =>
        kind == PowerUpKind.Spread ? "THREE BULLETS PER SHOT" : "DOUBLE FIRE RATE";

    void ChoiceCard(Rect rect, string heading, string detail, Color color, Color muted)
    {
        Box(rect, new Color(0.08f, 0.15f, 0.18f, 0.98f));
        Box(new Rect(rect.x, rect.y, 4f, rect.height), color);
        label.alignment = TextAnchor.MiddleCenter;
        Text(new Rect(rect.x + 8f, rect.y + 14f, rect.width - 16f, 33f), heading, label, color);
        Text(new Rect(rect.x + 8f, rect.y + 53f, rect.width - 16f, 28f), detail, label, muted);
    }

    void DrawReticle()
    {
        var mouse = Mouse.current;
        if (mouse == null || IsGameOver || IsChoosingPowerUp) return;
        Vector2 p = mouse.position.ReadValue();
        float x = p.x;
        float y = Screen.height - p.y;
        Color c = Palette.Player;
        Box(new Rect(x - 2f, y - 2f, 4f, 4f), Palette.Bullet);
        Box(new Rect(x - 1f, y - 17f, 2f, 8f), c);
        Box(new Rect(x - 1f, y + 9f, 2f, 8f), c);
        Box(new Rect(x - 17f, y - 1f, 8f, 2f), c);
        Box(new Rect(x + 9f, y - 1f, 8f, 2f), c);
    }
}
