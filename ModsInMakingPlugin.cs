using BepInEx;
using UnityEngine;

// Keep the template's [BepInAutoPlugin] or [BepInPlugin(...)] attribute here!
[BepInPlugin("com.yourname.silksongsmash", "Silksong Smash", "1.0.0")]
public partial class YourModPlugin : BaseUnityPlugin
{
    private bool _showMenu = false;
    private GameObject? _activeDummy;

    private void Awake()
    {
        Logger.LogInfo("Silksong Smash prototype loaded! Press F8 in-game.");
    }

    private void Update()
    {
        // Press F8 in-game to toggle the debug menu
        if (Input.GetKeyDown(KeyCode.F8))
        {
            _showMenu = !_showMenu;
        }
    }

    private void OnGUI()
    {
        if (!_showMenu) return;

        GUI.Box(new Rect(20, 20, 220, 110), "Smash Prototype");

        if (GUI.Button(new Rect(35, 50, 190, 30), "Spawn Dummy"))
        {
            SpawnDummy();
        }

        if (_activeDummy != null)
        {
            var dummy = _activeDummy.GetComponent<SmashDummy>();
            GUI.Label(new Rect(35, 85, 190, 20), $"Dummy %: {dummy.DamagePercent:F0}%");
        }
    }

    private void SpawnDummy()
    {
        if (_activeDummy != null)
        {
            Destroy(_activeDummy);
        }

        // Spawn slightly in front of the main camera center if we don't have HeroController yet
        Vector3 spawnPos = Camera.main != null
            ? new Vector3(Camera.main.transform.position.x + 2f, Camera.main.transform.position.y, 0f)
            : Vector3.zero;

        _activeDummy = new GameObject("SmashDummy");
        _activeDummy.transform.position = spawnPos;

        // Visible white square so we can see it immediately
        var sr = _activeDummy.AddComponent<SpriteRenderer>();
        var tex = Texture2D.whiteTexture;
        sr.sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 1f);
        sr.color = Color.red;
        _activeDummy.transform.localScale = new Vector3(1f, 1.5f, 1f);

        // Physics
        var rb = _activeDummy.AddComponent<Rigidbody2D>();
        rb.freezeRotation = true;
        rb.gravityScale = 1f;

        _activeDummy.AddComponent<BoxCollider2D>();
        _activeDummy.AddComponent<SmashDummy>();

        Logger.LogInfo($"Spawned SmashDummy at {spawnPos}");
    }
}