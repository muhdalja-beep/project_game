using UnityEngine;

public enum GameState { Menu, Playing, GameOver }

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public GameState State { get; private set; }
    public int Score => Mathf.FloorToInt(distance) + humanPoints;
    public int ZombieCount => horde.Count;

    float distance;
    int humanPoints;
    GameObject world;
    PlayerMovement player;
    ZombieController horde;
    UIManager ui;
    Camera cam;

    // Game dibuat otomatis saat Play ditekan, tanpa perlu menyusun scene.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        if (Instance == null) new GameObject("GameManager").AddComponent<GameManager>();
    }

    void Awake()
    {
        Instance = this;
        cam = Camera.main;
        if (cam == null)
        {
            cam = new GameObject("Main Camera").AddComponent<Camera>();
            cam.tag = "MainCamera";
            cam.gameObject.AddComponent<AudioListener>();
        }
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.5f, 0.78f, 0.95f);
        if (FindLight() == false)
        {
            var sun = new GameObject("Sun").AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.transform.rotation = Quaternion.Euler(50, -30, 0);
        }
        ui = gameObject.AddComponent<UIManager>();
        ui.Build(this);
        ShowMenu();
    }

    bool FindLight() => RenderSettings.sun != null || GameObject.Find("Directional Light") != null;

    void BuildWorld()
    {
        if (world != null) { world.SetActive(false); Destroy(world); }
        world = new GameObject("World");
        distance = 0;
        humanPoints = 0;

        var p = new GameObject("Player");
        p.transform.SetParent(world.transform);
        player = p.AddComponent<PlayerMovement>();
        horde = p.AddComponent<ZombieController>();
        horde.Init(world.transform, 3);
        world.AddComponent<LevelSpawner>().Init(p.transform);
        MoveCamera();
    }

    public void ShowMenu() { BuildWorld(); State = GameState.Menu; ui.Show(State); }
    public void StartGame() { State = GameState.Playing; ui.Show(State); }
    public void Restart() { BuildWorld(); StartGame(); }

    public void ExitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void CollectHuman()
    {
        if (State != GameState.Playing) return;
        horde.Add(1);
        humanPoints += 10;
    }

    public void HitObstacle(int damage)
    {
        if (State != GameState.Playing) return;
        horde.Remove(damage);
        if (horde.Count <= 0) { State = GameState.GameOver; ui.Show(State); }
    }

    void Update()
    {
        if (State == GameState.Playing) distance = Mathf.Max(distance, player.transform.position.z);
        ui.UpdateHud(Score, ZombieCount);
    }

    void LateUpdate() => MoveCamera();

    void MoveCamera()
    {
        Vector3 p = player.transform.position;
        cam.transform.position = new Vector3(p.x * 0.3f, 8f, p.z - 13f);
        cam.transform.rotation = Quaternion.Euler(24, 0, 0);
    }
}
