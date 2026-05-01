using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections.Generic;

/// <summary>
/// Attach to a single empty GameObject in an empty scene.
/// Procedurally builds the entire level.  All parameters are
/// derived from the current level number via a log2 difficulty
/// curve, so level 1 is trivially easy and difficulty grows
/// smoothly without a hard cap.
/// </summary>
public class LevelGenerator : MonoBehaviour
{
    // ── Theme ──────────────────────────────────────────────────────────────

    struct LevelTheme
    {
        public string name;
        public Color floor, wall, obstacle, player, coin, danger, goal, sky;
        public Color lightColor;
        public float lightIntensity;
    }

    static readonly LevelTheme[] Themes = new[]
    {
        new LevelTheme {
            name = "CYBERPUNK",
            floor = new Color(0.10f,0.13f,0.30f), wall = new Color(0.14f,0.19f,0.42f),
            obstacle = new Color(0.12f,0.16f,0.36f), player = new Color(0.00f,0.90f,1.00f),
            coin = new Color(1.00f,0.90f,0.00f), danger = new Color(1.00f,0.20f,0.10f),
            goal = new Color(0.15f,1.00f,0.55f), sky = new Color(0.04f,0.06f,0.16f),
            lightColor = new Color(0.85f,0.90f,1.00f), lightIntensity = 1.3f,
        },
        new LevelTheme {
            name = "INFERNO",
            floor = new Color(0.30f,0.08f,0.03f), wall = new Color(0.38f,0.12f,0.05f),
            obstacle = new Color(0.25f,0.07f,0.03f), player = new Color(1.00f,0.55f,0.05f),
            coin = new Color(1.00f,1.00f,0.85f), danger = new Color(0.70f,0.00f,0.90f),
            goal = new Color(1.00f,0.90f,0.10f), sky = new Color(0.12f,0.04f,0.02f),
            lightColor = new Color(1.00f,0.70f,0.40f), lightIntensity = 1.4f,
        },
        new LevelTheme {
            name = "ARCTIC",
            floor = new Color(0.20f,0.35f,0.50f), wall = new Color(0.25f,0.42f,0.60f),
            obstacle = new Color(0.18f,0.32f,0.46f), player = new Color(0.90f,0.97f,1.00f),
            coin = new Color(1.00f,0.88f,0.15f), danger = new Color(1.00f,0.15f,0.08f),
            goal = new Color(0.05f,1.00f,0.70f), sky = new Color(0.06f,0.12f,0.22f),
            lightColor = new Color(0.80f,0.92f,1.00f), lightIntensity = 1.5f,
        },
        new LevelTheme {
            name = "VOID",
            floor = new Color(0.18f,0.07f,0.32f), wall = new Color(0.24f,0.10f,0.42f),
            obstacle = new Color(0.15f,0.06f,0.28f), player = new Color(1.00f,0.10f,0.85f),
            coin = new Color(0.20f,1.00f,0.40f), danger = new Color(1.00f,0.55f,0.05f),
            goal = new Color(0.30f,0.60f,1.00f), sky = new Color(0.06f,0.02f,0.12f),
            lightColor = new Color(0.80f,0.60f,1.00f), lightIntensity = 1.2f,
        },
        new LevelTheme {
            name = "MATRIX",
            floor = new Color(0.04f,0.22f,0.08f), wall = new Color(0.06f,0.30f,0.12f),
            obstacle = new Color(0.03f,0.18f,0.07f), player = new Color(0.20f,1.00f,0.30f),
            coin = new Color(1.00f,0.95f,0.10f), danger = new Color(1.00f,0.08f,0.02f),
            goal = new Color(0.95f,0.95f,1.00f), sky = new Color(0.02f,0.08f,0.03f),
            lightColor = new Color(0.60f,1.00f,0.65f), lightIntensity = 1.3f,
        },
        new LevelTheme {
            name = "SUNSET",
            floor = new Color(0.35f,0.18f,0.10f), wall = new Color(0.45f,0.22f,0.12f),
            obstacle = new Color(0.28f,0.15f,0.08f), player = new Color(1.00f,0.80f,0.20f),
            coin = new Color(1.00f,1.00f,1.00f), danger = new Color(0.10f,0.40f,1.00f),
            goal = new Color(1.00f,0.30f,0.60f), sky = new Color(0.14f,0.07f,0.04f),
            lightColor = new Color(1.00f,0.75f,0.45f), lightIntensity = 1.4f,
        },
        new LevelTheme {
            name = "OCEAN",
            floor = new Color(0.05f,0.20f,0.40f), wall = new Color(0.07f,0.27f,0.52f),
            obstacle = new Color(0.04f,0.17f,0.35f), player = new Color(1.00f,0.95f,0.30f),
            coin = new Color(1.00f,0.60f,0.10f), danger = new Color(1.00f,0.15f,0.30f),
            goal = new Color(0.30f,1.00f,0.90f), sky = new Color(0.02f,0.08f,0.18f),
            lightColor = new Color(0.60f,0.85f,1.00f), lightIntensity = 1.3f,
        },
        new LevelTheme {
            name = "NEON",
            floor = new Color(0.06f,0.06f,0.06f), wall = new Color(0.10f,0.10f,0.10f),
            obstacle = new Color(0.08f,0.08f,0.08f), player = new Color(0.00f,1.00f,0.80f),
            coin = new Color(1.00f,0.00f,0.70f), danger = new Color(1.00f,0.90f,0.00f),
            goal = new Color(0.00f,0.70f,1.00f), sky = new Color(0.02f,0.02f,0.02f),
            lightColor = new Color(0.60f,1.00f,0.90f), lightIntensity = 1.2f,
        },
        new LevelTheme {
            name = "DESERT",
            floor = new Color(0.42f,0.30f,0.10f), wall = new Color(0.52f,0.36f,0.14f),
            obstacle = new Color(0.36f,0.26f,0.09f), player = new Color(0.20f,0.85f,1.00f),
            coin = new Color(1.00f,0.80f,0.00f), danger = new Color(0.85f,0.15f,0.05f),
            goal = new Color(0.20f,1.00f,0.50f), sky = new Color(0.18f,0.12f,0.04f),
            lightColor = new Color(1.00f,0.90f,0.60f), lightIntensity = 1.6f,
        },
    };

    // ── Difficulty state ───────────────────────────────────────────────────

    int   level;
    float s;              // log2(level) — the core difficulty scalar
    LevelTheme theme;

    float arenaHalf;
    int   coinCount;
    int   obstacleCount;
    int   dangerCount;
    float dangerSpeed;
    float dangerRange;
    float playerSpeed;

    // Player geometry constants (shared between spawn & coin placement)
    const float PlayerY      = 0.7f;
    const float PlayerRadius = 0.375f;  // scale 0.75, default sphere radius 0.5

    List<Vector2> usedSpots = new List<Vector2>();

    // ── Bootstrap ──────────────────────────────────────────────────────────

    void Awake()
    {
        if (GameManager.Instance == null)
            new GameObject("GameManager").AddComponent<GameManager>();

        if (FindObjectOfType<EventSystem>() == null)
        {
            var es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<StandaloneInputModule>();
        }

        // Clear old scene objects so we build everything fresh from code.
        foreach (var go in FindObjectsOfType<GameObject>())
        {
            if (go.transform.parent != null) continue;
            if (go == this.gameObject) continue;
            if (go.GetComponent<GameManager>() != null) continue;
            if (go.GetComponent<EventSystem>()  != null) continue;
            Destroy(go);
        }
    }

    void Start()
    {
        level = GameManager.Instance.CurrentLevel;

        // ── Difficulty curve: s = log2(level).
        //    Level 1 → s=0 (tutorial-easy), doubles every power-of-two levels.
        //    s=0 at L1, s=1 at L2, s=2 at L4, s=3 at L8, s=4 at L16 ...
        s = level > 1 ? Mathf.Log(level, 2f) : 0f;

        ComputeDifficulty();

        // Seed random AFTER computing difficulty so theme pick is also seeded.
        Random.InitState(level * 73856093);
        theme = Themes[Random.Range(0, Themes.Length)];

        ApplyLighting();
        BuildArena();
        SpawnObstacles();
        SpawnCoins();
        SpawnDangers();
        SpawnGoal();

        var player = SpawnPlayer();
        SetupCamera(player.transform);
        new GameObject("UIManager").AddComponent<UIManager>();

        GameManager.Instance.InitLevel(coinCount);
    }

    // ── Difficulty formula ─────────────────────────────────────────────────

    void ComputeDifficulty()
    {
        // Arena grows quickly at first, then plateaus around level 64.
        arenaHalf = Mathf.Lerp(10f, 30f, Mathf.Clamp01(s / 7f));

        // Coins needed — starts at 5, grows to 30 max.
        coinCount = Mathf.Clamp(Mathf.RoundToInt(5f + s * 3.5f), 5, 30);

        // Obstacles — 0 at level 1 (tutorial), ramps up fast.
        // Introduces clusters / wall types at higher levels (see SpawnObstacles).
        obstacleCount = Mathf.Clamp(Mathf.RoundToInt(s * 7f), 0, 55);

        // Dangers — none at level 1, appear from level 2.
        dangerCount = Mathf.Clamp(Mathf.RoundToInt(s * 2.2f), 0, 25);

        // Danger speed and patrol range
        dangerSpeed = Mathf.Clamp(0.8f + s * 0.85f, 0.8f, 11f);
        dangerRange = Mathf.Clamp(2.0f + s * 0.55f, 2.0f,  9f);

        // Player gets slightly faster to compensate (feel of improvement)
        playerSpeed = Mathf.Clamp(10f + s * 0.45f, 10f, 14f);
    }

    // ── Lighting ───────────────────────────────────────────────────────────

    void ApplyLighting()
    {
        RenderSettings.fog   = false;
        RenderSettings.ambientMode  = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = theme.sky + Color.white * 0.18f;

        var lightGO = new GameObject("DirectionalLight");
        lightGO.transform.rotation = Quaternion.Euler(52f, -28f, 0f);
        var dl       = lightGO.AddComponent<Light>();
        dl.type      = LightType.Directional;
        dl.color     = theme.lightColor;
        dl.intensity = theme.lightIntensity;
        dl.shadows   = LightShadows.Soft;
    }

    // ── Arena ──────────────────────────────────────────────────────────────

    void BuildArena()
    {
        // Floor
        var floor = Prim(PrimitiveType.Cube, "Floor");
        floor.transform.position   = new Vector3(0, -0.5f, 0);
        floor.transform.localScale = new Vector3(arenaHalf * 2f, 1f, arenaHalf * 2f);
        Mat(floor, theme.floor, 0.05f, 0.55f);

        // Four surrounding walls
        float wallH = 4f, wallT = 1f;
        float side  = arenaHalf * 2f + wallT * 2f;
        Wall(new Vector3(0,                      wallH*.5f,  arenaHalf+wallT*.5f), new Vector3(side,  wallH, wallT));
        Wall(new Vector3(0,                      wallH*.5f, -arenaHalf-wallT*.5f), new Vector3(side,  wallH, wallT));
        Wall(new Vector3( arenaHalf+wallT*.5f,   wallH*.5f, 0),                    new Vector3(wallT, wallH, arenaHalf*2f));
        Wall(new Vector3(-arenaHalf-wallT*.5f,   wallH*.5f, 0),                    new Vector3(wallT, wallH, arenaHalf*2f));
    }

    void Wall(Vector3 pos, Vector3 scale)
    {
        var w = Prim(PrimitiveType.Cube, "Wall");
        w.transform.position   = pos;
        w.transform.localScale = scale;
        Mat(w, theme.wall, 0.1f, 0.5f, theme.wall * 0.25f);
    }

    // ── Obstacles ──────────────────────────────────────────────────────────
    // New structure types unlock as the level rises:
    //   s < 1  (L<2):   only cube pillars
    //   s >= 1 (L>=2):  + cylinder pillars
    //   s >= 2 (L>=4):  + L-shaped double pillars
    //   s >= 3 (L>=8):  + wall segments (long thin blockers)
    //   s >= 4 (L>=16): + cluster groups (3 cubes in a triangle)
    //   s >= 5 (L>=32): + archways (passage under a raised cube)

    void SpawnObstacles()
    {
        int typeMax = 1;
        if (s >= 1f) typeMax = 2;
        if (s >= 2f) typeMax = 3;
        if (s >= 3f) typeMax = 4;
        if (s >= 4f) typeMax = 5;
        if (s >= 5f) typeMax = 6;

        for (int i = 0; i < obstacleCount; i++)
        {
            var pos = RandomSpot(2.5f, 4.5f);
            usedSpots.Add(pos);

            int type = Random.Range(0, typeMax);
            switch (type)
            {
                case 0: ObstaclePillar(pos);    break;
                case 1: ObstacleCylinder(pos);  break;
                case 2: ObstacleLShape(pos);    break;
                case 3: ObstacleWall(pos);      break;
                case 4: ObstacleCluster(pos);   break;
                case 5: ObstacleArchway(pos);   break;
            }
        }
    }

    void ObstaclePillar(Vector2 p)
    {
        var o = Prim(PrimitiveType.Cube, "Obstacle");
        float h = Random.Range(1.2f, 2.5f + s * 0.3f);
        float w = Random.Range(0.7f, 1.8f);
        o.transform.position   = new Vector3(p.x, h * .5f, p.y);
        o.transform.localScale = new Vector3(w, h, w);
        o.transform.rotation   = Quaternion.Euler(0, Random.Range(0f, 90f), 0);
        Mat(o, theme.obstacle, 0.2f, 0.55f, theme.obstacle * 0.5f);
    }

    void ObstacleCylinder(Vector2 p)
    {
        var o = Prim(PrimitiveType.Cylinder, "Obstacle");
        float h = Random.Range(1.5f, 3.5f);
        float r = Random.Range(0.4f, 1.1f);
        o.transform.position   = new Vector3(p.x, h * .5f, p.y);
        o.transform.localScale = new Vector3(r, h * .5f, r);
        Mat(o, theme.obstacle, 0.25f, 0.6f, theme.obstacle * 0.45f);
    }

    void ObstacleLShape(Vector2 p)
    {
        float h   = Random.Range(1.5f, 3f);
        float len = Random.Range(1.8f, 3.2f);
        float w   = Random.Range(0.6f, 1.2f);
        float ang = Random.Range(0f, 360f);
        var rot   = Quaternion.Euler(0, ang, 0);

        var a = Prim(PrimitiveType.Cube, "Obstacle");
        a.transform.position   = new Vector3(p.x, h*.5f, p.y) + rot * new Vector3(len*.5f, 0, 0);
        a.transform.localScale = new Vector3(len, h, w);
        a.transform.rotation   = rot;
        Mat(a, theme.obstacle, 0.2f, 0.55f, theme.obstacle * 0.5f);

        var b = Prim(PrimitiveType.Cube, "Obstacle");
        b.transform.position   = new Vector3(p.x, h*.5f, p.y) + rot * new Vector3(0, 0, len*.5f);
        b.transform.localScale = new Vector3(w, h, len);
        b.transform.rotation   = rot;
        Mat(b, theme.obstacle, 0.2f, 0.55f, theme.obstacle * 0.5f);
    }

    void ObstacleWall(Vector2 p)
    {
        float h    = Random.Range(2f, 4f);
        float len  = Random.Range(3f, 5f + s * 0.4f);
        bool  horiz = Random.value > 0.5f;

        var o = Prim(PrimitiveType.Cube, "Obstacle");
        o.transform.position   = new Vector3(p.x, h*.5f, p.y);
        o.transform.localScale = horiz ? new Vector3(len, h, 0.5f) : new Vector3(0.5f, h, len);
        Mat(o, theme.obstacle, 0.15f, 0.5f, theme.obstacle * 0.4f);
    }

    // Three pillars in a triangle — forces the player to go around
    void ObstacleCluster(Vector2 p)
    {
        float r = Random.Range(0.9f, 1.6f);
        for (int k = 0; k < 3; k++)
        {
            float ang = k * 120f * Mathf.Deg2Rad + Random.Range(0f, 60f) * Mathf.Deg2Rad;
            var cp    = new Vector2(p.x + Mathf.Cos(ang) * r, p.y + Mathf.Sin(ang) * r);
            ObstaclePillar(cp);
        }
    }

    // Two pillars with a raised crossbar — walkable underneath
    void ObstacleArchway(Vector2 p)
    {
        float h   = Random.Range(2f, 3.5f);
        float gap = Random.Range(1.5f, 2.5f);
        float w   = 0.5f;
        float ang = Random.Range(0f, 180f);
        var rot   = Quaternion.Euler(0, ang, 0);

        Vector3 centre = new Vector3(p.x, 0f, p.y);

        var left = Prim(PrimitiveType.Cube, "Obstacle");
        left.transform.position   = centre + rot * new Vector3(-gap*.5f, h*.5f, 0);
        left.transform.localScale = new Vector3(w, h, w);
        Mat(left, theme.obstacle, 0.2f, 0.55f, theme.obstacle * 0.5f);

        var right = Prim(PrimitiveType.Cube, "Obstacle");
        right.transform.position   = centre + rot * new Vector3(gap*.5f, h*.5f, 0);
        right.transform.localScale = new Vector3(w, h, w);
        Mat(right, theme.obstacle, 0.2f, 0.55f, theme.obstacle * 0.5f);

        var top = Prim(PrimitiveType.Cube, "Obstacle");
        top.transform.position   = centre + rot * new Vector3(0, h - w*.5f, 0);
        top.transform.localScale = new Vector3(gap + w, w, w * 1.5f);
        top.transform.rotation   = rot;
        Mat(top, theme.obstacle, 0.2f, 0.55f, theme.obstacle * 0.5f);
    }

    // ── Coins ──────────────────────────────────────────────────────────────

    void SpawnCoins()
    {
        // Coin centre at PlayerY so the ball always passes through them.
        // Trigger radius 0.9 local × scale 0.60 = 0.54 world.
        // Player world radius 0.375 → combined reach 0.915. Very forgiving.
        const float coinScale = 0.60f;
        const float triggerR  = 0.90f;

        for (int i = 0; i < coinCount; i++)
        {
            var pos = RandomSpot(2f, 3f);
            usedSpots.Add(pos);

            var coin = Prim(PrimitiveType.Sphere, "Coin");
            coin.transform.position   = new Vector3(pos.x, PlayerY, pos.y);
            coin.transform.localScale = Vector3.one * coinScale;
            Mat(coin, theme.coin, 1f, 0.95f, theme.coin * 1.0f);
            coin.tag = "coin";

            Destroy(coin.GetComponent<SphereCollider>());
            var sc      = coin.AddComponent<SphereCollider>();
            sc.isTrigger = true;
            sc.radius    = triggerR;

            coin.AddComponent<CoinPickup>();
        }
    }

    // ── Dangers ────────────────────────────────────────────────────────────
    // Movement type unlocks:
    //   s < 2  (L<4):   horizontal/forward oscillation only
    //   s >= 2 (L>=4):  + diagonal oscillation
    //   s >= 3 (L>=8):  + circular orbit
    //   s >= 5 (L>=32): orbit dangers can travel faster orbits

    void SpawnDangers()
    {
        for (int i = 0; i < dangerCount; i++)
        {
            var pos = RandomSpot(3f, 5f);
            usedSpots.Add(pos);
            SpawnOneDanger(pos);
        }
    }

    void SpawnOneDanger(Vector2 pos2)
    {
        int moveTypeCount = 1;
        if (s >= 2f) moveTypeCount = 2;
        if (s >= 3f) moveTypeCount = 3;
        int moveChoice = Random.Range(0, moveTypeCount);

        var danger = Prim(PrimitiveType.Sphere, "Danger");
        danger.transform.position   = new Vector3(pos2.x, PlayerY, pos2.y);
        danger.transform.localScale = Vector3.one * 1.1f;
        Mat(danger, theme.danger, 0.3f, 0.65f, theme.danger * 0.8f);
        danger.tag = "danger";

        Destroy(danger.GetComponent<SphereCollider>());
        var sc      = danger.AddComponent<SphereCollider>();
        sc.isTrigger = true;
        sc.radius    = 0.55f;

        var rb         = danger.AddComponent<Rigidbody>();
        rb.isKinematic = true;

        var dz = danger.AddComponent<DangerZone>();
        dz.speed = dangerSpeed;

        switch (moveChoice)
        {
            case 0: // Axis-aligned oscillation
                dz.moveType    = DangerZone.MoveType.Oscillate;
                dz.moveAxis    = Random.value > 0.5f ? Vector3.right : Vector3.forward;
                dz.moveDistance = dangerRange;
                break;

            case 1: // Diagonal oscillation — any angle in the XZ plane
                dz.moveType    = DangerZone.MoveType.Oscillate;
                float ang      = Random.Range(0f, 360f) * Mathf.Deg2Rad;
                dz.moveAxis    = new Vector3(Mathf.Cos(ang), 0f, Mathf.Sin(ang));
                dz.moveDistance = dangerRange;
                break;

            case 2: // Circular orbit around the spawn point
                float orbitR = Mathf.Min(dangerRange, arenaHalf - 2f - pos2.magnitude);
                orbitR = Mathf.Max(1.2f, orbitR);

                float startAng = Random.Range(0f, Mathf.PI * 2f);
                dz.moveType        = DangerZone.MoveType.Orbit;
                dz.orbitCenter     = new Vector3(pos2.x, PlayerY, pos2.y);
                dz.orbitRadius     = orbitR;
                dz.orbitSpeed      = dangerSpeed * 0.55f;
                dz.orbitStartAngle = startAng;

                // Start at the orbit edge, not the centre
                danger.transform.position = dz.orbitCenter + new Vector3(
                    Mathf.Cos(startAng) * orbitR, 0f, Mathf.Sin(startAng) * orbitR);
                break;
        }
    }

    // ── Goal zone ──────────────────────────────────────────────────────────

    void SpawnGoal()
    {
        var pos = new Vector3(arenaHalf - 2.5f, 0f, arenaHalf - 2.5f);

        var disc = Prim(PrimitiveType.Cylinder, "Goal");
        disc.transform.position   = pos;
        disc.transform.localScale = new Vector3(2.8f, 0.08f, 2.8f);
        Mat(disc, theme.goal, 0.5f, 0.9f, theme.goal * 1.4f);

        Destroy(disc.GetComponent<CapsuleCollider>());
        var col      = disc.AddComponent<BoxCollider>();
        col.isTrigger = true;
        col.size     = new Vector3(1f, 6f, 1f);

        disc.AddComponent<GoalZone>();
        disc.AddComponent<Rotation>().SetSpeeds(0, 50f, 0);

        // Glowing pillar
        var beacon = Prim(PrimitiveType.Cylinder, "GoalBeacon");
        beacon.transform.position   = pos + Vector3.up * 3f;
        beacon.transform.localScale = new Vector3(0.18f, 3f, 0.18f);
        Mat(beacon, theme.goal, 0.5f, 0.9f, theme.goal * 1.8f);
        Destroy(beacon.GetComponent<CapsuleCollider>());

        // Spinning cap
        var cap = Prim(PrimitiveType.Cube, "GoalCap");
        cap.transform.position   = pos + Vector3.up * 6.3f;
        cap.transform.localScale = Vector3.one * 0.7f;
        Mat(cap, theme.goal, 0.5f, 0.9f, theme.goal * 2.2f);
        cap.AddComponent<Rotation>().SetSpeeds(30f, 60f, 15f);
        Destroy(cap.GetComponent<BoxCollider>());
    }

    // ── Player ─────────────────────────────────────────────────────────────

    GameObject SpawnPlayer()
    {
        var spawn = new Vector3(-(arenaHalf - 2.5f), PlayerY, -(arenaHalf - 2.5f));

        var player = Prim(PrimitiveType.Sphere, "Player");
        player.transform.position   = spawn;
        player.transform.localScale = Vector3.one * (PlayerRadius * 2f);
        Mat(player, theme.player, 0.6f, 0.95f, theme.player * 0.45f);
        player.tag = "Player";

        var rb          = player.AddComponent<Rigidbody>();
        rb.mass          = 1f;
        rb.drag          = 0.8f;
        rb.angularDrag   = 0.8f;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.constraints   = RigidbodyConstraints.FreezeRotation;

        var pc         = player.AddComponent<PlayerController>();
        pc.speed       = playerSpeed;
        pc.spawnPosition = spawn;

        return player;
    }

    // ── Camera ─────────────────────────────────────────────────────────────

    void SetupCamera(Transform target)
    {
        var camGO = new GameObject("Main Camera");
        camGO.tag = "MainCamera";
        var cam = camGO.AddComponent<Camera>();
        cam.backgroundColor = theme.sky;
        cam.clearFlags      = CameraClearFlags.SolidColor;
        camGO.AddComponent<AudioListener>();

        var cc        = camGO.AddComponent<CameraController>();
        cc.target     = target;
        cc.offset     = new Vector3(0, 13f, -10f);
        cc.smoothSpeed = 6f;

        camGO.transform.position = target.position + cc.offset;
        camGO.transform.LookAt(target.position + Vector3.up);

        var fader  = camGO.AddComponent<WallOcclusionFader>();
        fader.player = target;
    }

    // ── Utilities ──────────────────────────────────────────────────────────

    // Returns a 2-D XZ position that is:
    //   • inside the arena with a margin
    //   • at least safeRadius away from the origin (player spawn corner)
    //   • at least minGap away from every previously registered spot
    Vector2 RandomSpot(float minGap, float safeRadius)
    {
        float margin = 1.5f;
        for (int attempt = 0; attempt < 150; attempt++)
        {
            float x = Random.Range(-arenaHalf + margin, arenaHalf - margin);
            float z = Random.Range(-arenaHalf + margin, arenaHalf - margin);
            var   c = new Vector2(x, z);

            // Keep a buffer around player spawn (bottom-left corner)
            var spawnCorner = new Vector2(-(arenaHalf - 2.5f), -(arenaHalf - 2.5f));
            if (Vector2.Distance(c, spawnCorner) < safeRadius) continue;

            // Keep a buffer around goal (top-right corner)
            var goalCorner = new Vector2(arenaHalf - 2.5f, arenaHalf - 2.5f);
            if (Vector2.Distance(c, goalCorner) < 3f) continue;

            bool tooClose = false;
            foreach (var sp in usedSpots)
                if (Vector2.Distance(c, sp) < minGap) { tooClose = true; break; }

            if (!tooClose) return c;
        }
        // Fallback: any valid interior position
        return new Vector2(
            Random.Range(-arenaHalf + margin, arenaHalf - margin),
            Random.Range(-arenaHalf + margin, arenaHalf - margin));
    }

    GameObject Prim(PrimitiveType t, string name)
    {
        var go = GameObject.CreatePrimitive(t);
        go.name = name;
        return go;
    }

    void Mat(GameObject go, Color color, float metallic, float smoothness, Color? emission = null)
    {
        var m = new Material(Shader.Find("Standard"));
        m.color = color;
        m.SetFloat("_Metallic",   metallic);
        m.SetFloat("_Glossiness", smoothness);
        if (emission.HasValue)
        {
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", emission.Value);
        }
        go.GetComponent<Renderer>().material = m;
    }
}
