using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Attached to the camera. Every frame it casts a ray from the camera
/// toward the player and smoothly fades any wall that intersects that
/// line of sight, so coins or the player behind it stay visible.
/// </summary>
public class WallOcclusionFader : MonoBehaviour
{
    public Transform player;

    const float FadeAlpha  = 0.12f;  // how transparent an occluding wall becomes
    const float FadeSpeed  = 7f;     // lerp speed (higher = snappier fade)

    struct WallInfo
    {
        public GameObject go;
        public Collider   col;
        public Material   mat;
    }

    Camera           cam;
    List<WallInfo>   walls = new List<WallInfo>();

    // ── Setup ──────────────────────────────────────────────────────────────

    void Start()
    {
        cam = GetComponent<Camera>();

        // Collect all wall objects and switch their per-instance material to
        // Fade mode once so we can control alpha freely at runtime.
        foreach (var go in FindObjectsOfType<GameObject>())
        {
            if (go.name != "Wall") continue;
            var r = go.GetComponent<Renderer>();
            var c = go.GetComponent<Collider>();
            if (r == null || c == null) continue;

            // Each wall already has a unique material instance from LevelGenerator,
            // so modifying it here only affects that one wall.
            EnableFadeMode(r.material);

            Color col = r.material.color;
            col.a = 1f;
            r.material.color = col;

            walls.Add(new WallInfo { go = go, col = c, mat = r.material });
        }
    }

    // ── Per-frame occlusion check ──────────────────────────────────────────

    void Update()
    {
        if (player == null || cam == null) return;

        // Cast from the camera toward the player's centre.
        Vector3 from = cam.transform.position;
        Vector3 to   = player.position;
        Vector3 dir  = to - from;
        float   dist = dir.magnitude;

        // Collect all walls the ray passes through.
        var hits      = Physics.RaycastAll(from, dir / dist, dist);
        var occluding = new HashSet<Collider>();
        foreach (var h in hits)
            if (h.collider.gameObject.name == "Wall")
                occluding.Add(h.collider);

        // Smoothly lerp each wall's alpha toward the desired value.
        foreach (var w in walls)
        {
            float target = occluding.Contains(w.col) ? FadeAlpha : 1f;
            Color c = w.mat.color;
            c.a = Mathf.Lerp(c.a, target, FadeSpeed * Time.deltaTime);
            w.mat.color = c;
        }
    }

    // ── Material helper ────────────────────────────────────────────────────

    // Switches a Standard-shader material into Fade (alpha-blend) mode.
    // Must be called once per material before setting its alpha.
    static void EnableFadeMode(Material m)
    {
        m.SetFloat("_Mode",    2);  // Fade
        m.SetInt("_SrcBlend",  (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
        m.SetInt("_DstBlend",  (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        m.SetInt("_ZWrite",    0);
        m.DisableKeyword("_ALPHATEST_ON");
        m.EnableKeyword("_ALPHABLEND_ON");
        m.DisableKeyword("_ALPHAPREMULTIPLY_ON");
        m.renderQueue = 3000;
    }
}
