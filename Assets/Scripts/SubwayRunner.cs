using System.Collections.Generic;
using UnityEngine;

// 单脚本地铁跑酷：程序化生成场景，打开场景点 Play 即可玩
public class SubwayRunner : MonoBehaviour
{
    const float LANE = 2.2f, SPAWN_Z = 72f, DESPAWN_Z = -5f;
    int lane, coins, score, best;
    float px, jumpY, jumpV, slideT, speed = 14f, spawnT = 0.7f, dist;
    bool over;
    GameObject player;
    readonly List<GameObject> items = new List<GameObject>();
    Material[] m; // 0轨 1线 2人 3列车 4矮栏 5横杆 6金币

    Material Make(Color c)
    {
        var mat = new Material(Shader.Find("Standard"));
        mat.color = c;
        return mat;
    }
    GameObject Box(string n, Color c, Vector3 p, Vector3 s, int matIdx = -1)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = n;
        go.transform.position = p;
        go.transform.localScale = s;
        if (matIdx >= 0) go.GetComponent<Renderer>().sharedMaterial = m[matIdx];
        else go.GetComponent<Renderer>().sharedMaterial = Make(c);
        return go;
    }

    void Awake()
    {
        RenderSettings.ambientLight = new Color(0.55f, 0.6f, 0.75f);
        var cam = new GameObject("Main Camera").AddComponent<Camera>();
        cam.transform.position = new Vector3(0, 5.4f, -9f);
        cam.transform.LookAt(new Vector3(0, 1f, 22f));
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.06f, 0.08f, 0.15f);
        var light = new GameObject("Sun").AddComponent<Light>();
        light.type = LightType.Directional;
        light.transform.rotation = Quaternion.Euler(50, -30, 0);
        light.intensity = 1.4f;

        m = new[] {
            Make(new Color(.16f,.19f,.28f)), Make(new Color(.35f,.47f,.7f)),
            Make(new Color(.28f,.62f,1f)),   Make(new Color(.88f,.32f,.28f)),
            Make(new Color(.95f,.64f,.22f)), Make(new Color(.32f,.82f,.78f)),
            Make(new Color(1f,.84f,.3f))
        };
        Box("Ground", Color.white, new Vector3(0, -0.5f, 35), new Vector3(8f, 1, 115), 0);
        for (int i = -1; i <= 2; i++)
            Box("Line" + i, Color.white, new Vector3((i - 0.5f) * LANE, 0.01f, 35), new Vector3(.06f, .02f, 115), 1);
        for (int i = 0; i < 14; i++)
            Box("Building" + i, Color.white,
                new Vector3((i % 2 == 0 ? -1 : 1) * (5.5f + (i % 3) * 1.5f), 3 + (i * 7 % 9) * .5f, 8 + i * 6),
                new Vector3(2.5f, 6 + (i * 7 % 9), 2.5f), 0);

        player = Box("Player", Color.white, new Vector3(0, .6f, 0), new Vector3(.9f, 1.2f, .9f), 2);
        best = PlayerPrefs.GetInt("Best", 0);
    }

    void SpawnRow()
    {
        int[] lanes = { -1, 0, 1 };
        for (int i = lanes.Length - 1; i > 0; i--)
        { int j = Random.Range(0, i + 1); int t = lanes[i]; lanes[i] = lanes[j]; lanes[j] = t; }
        int count = Random.value < .45f ? 2 : 1;
        for (int i = 0; i < count; i++)
        {
            int kind = Random.Range(0, 3); // 0列车 1矮栏 2横杆
            float y = kind == 0 ? 1.3f : kind == 1 ? .35f : 1.9f;
            Vector3 size = kind == 0 ? new Vector3(1.8f, 2.6f, 4.2f)
                         : kind == 1 ? new Vector3(1.8f, .7f, .6f)
                                     : new Vector3(1.8f, .32f, .6f);
            items.Add(Box("Obs" + kind, Color.white, new Vector3(lanes[i] * LANE, y, SPAWN_Z), size, 3 + kind));
        }
        for (int i = 0; i < 4; i++)
            items.Add(Box("Coin", Color.white, new Vector3(lanes[count] * LANE, 1f, SPAWN_Z + i * 3.5f),
                          new Vector3(.45f, .45f, .45f), 6));
    }

    void Restart()
    {
        over = false; lane = 0; coins = score = 0; speed = 14f; spawnT = .7f; dist = 0;
        jumpY = jumpV = slideT = px = 0;
        foreach (var o in items) Destroy(o);
        items.Clear();
    }

    void Update()
    {
        if (over)
        {
            if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.R)) Restart();
            return;
        }
        if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A)) lane = Mathf.Max(-1, lane - 1);
        if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D)) lane = Mathf.Min(1, lane + 1);
        if ((Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.Space))
            && jumpY == 0 && slideT <= 0) jumpV = 9.5f;
        if ((Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S)) && jumpY == 0) slideT = .55f;

        float dt = Time.deltaTime;
        speed = 14f + Mathf.Min(dist / 45f, 16f);
        dist += speed * dt;
        score = Mathf.FloorToInt(dist * .5f) + coins * 10;
        px = Mathf.MoveTowards(px, lane * LANE, dt * 11f);

        if (jumpY > 0 || jumpV > 0)
        {
            jumpY += jumpV * dt;
            jumpV -= 26f * dt;
            if (jumpY <= 0) { jumpY = 0; jumpV = 0; }
        }
        if (slideT > 0) slideT = Mathf.Max(0, slideT - dt);
        float h = slideT > 0 ? .55f : 1.2f;
        player.transform.localScale = new Vector3(.9f, h, .9f);
        player.transform.position = new Vector3(px, h / 2 + jumpY, 0);

        spawnT -= dt;
        if (spawnT <= 0) { SpawnRow(); spawnT = Mathf.Max(.55f, 1.25f - dist / 9000f); }

        for (int i = items.Count - 1; i >= 0; i--)
        {
            var o = items[i];
            o.transform.position = new Vector3(o.transform.position.x, o.transform.position.y,
                                               o.transform.position.z - speed * dt);
            float z = o.transform.position.z;
            if (z < DESPAWN_Z) { Destroy(o); items.RemoveAt(i); continue; }
            if (Mathf.Abs(z) > 1.3f || Mathf.Abs(o.transform.position.x - px) > 1f) continue;
            if (o.name == "Coin")
            {
                if (jumpY < 1.6f) { coins++; Destroy(o); items.RemoveAt(i); }
                continue;
            }
            int kind = o.name == "Obs0" ? 0 : o.name == "Obs1" ? 1 : 2;
            bool hit = kind == 0 || (kind == 1 && jumpY < .7f) || (kind == 2 && slideT <= 0);
            if (hit)
            {
                over = true;
                if (score > best) { best = score; PlayerPrefs.SetInt("Best", best); }
                return;
            }
        }
    }

    void OnGUI()
    {
        GUI.color = Color.white;
        GUI.Label(new Rect(20, 16, 400, 30), "分数 " + score + "   金币 " + coins + "   最高 " + best);
        if (!over && Time.time < 4f)
            GUI.Label(new Rect(20, 48, 520, 26), "← → 换道   ↑ 跳矮栏   ↓ 滑横杆   躲开红色列车");
        if (over)
        {
            GUI.Box(new Rect(Screen.width / 2 - 160, Screen.height / 2 - 70, 320, 140), "");
            GUI.Label(new Rect(Screen.width / 2 - 140, Screen.height / 2 - 50, 280, 34), "GAME OVER");
            GUI.Label(new Rect(Screen.width / 2 - 140, Screen.height / 2 - 10, 280, 26), "分数 " + score + " · 金币 " + coins);
            GUI.Label(new Rect(Screen.width / 2 - 140, Screen.height / 2 + 25, 280, 26), "按 空格 / R 再来一局");
        }
    }
}
