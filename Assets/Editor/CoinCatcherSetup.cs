using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public static class CoinCatcherSetup
{
    private const string ScenePath = "Assets/Scenes/CoinCatcher.unity";
    [MenuItem("作業工具/建立接金幣遊戲場景")]
    public static void BuildScene()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        var cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        cameraObject.transform.position = new Vector3(0, 0, -10);
        var camera = cameraObject.AddComponent<Camera>();
        camera.orthographic = true;
        camera.orthographicSize = 5f;
        camera.backgroundColor = new Color(0.08f, 0.12f, 0.2f);
        cameraObject.AddComponent<AudioListener>();

        var player = GameObject.CreatePrimitive(PrimitiveType.Cube);
        player.name = "Player";
        player.transform.position = new Vector3(0, -3.8f, 0);
        player.transform.localScale = new Vector3(1.8f, 0.55f, 0.5f);
        SetColor(player, new Color(0.2f, 0.75f, 1f), "PlayerBlue");
        player.GetComponent<BoxCollider>().isTrigger = true;
        player.AddComponent<Rigidbody>().isKinematic = true;
        player.AddComponent<PlayerMove>();
        player.AddComponent<PlayerCatcher>();

        GameObject gold = MakeCoin("金幣", 1000, new Color(1f, 0.72f, 0.05f));
        GameObject silver = MakeCoin("銀幣", 100, new Color(0.75f, 0.82f, 0.9f));
        GameObject copper = MakeCoin("銅幣", 10, new Color(0.75f, 0.36f, 0.16f));
        EnsureFolder("Assets/Prefabs");
        gold = SavePrefab(gold, "Assets/Prefabs/Gold.prefab");
        silver = SavePrefab(silver, "Assets/Prefabs/Silver.prefab");
        copper = SavePrefab(copper, "Assets/Prefabs/Copper.prefab");

        var factoryObject = new GameObject("Factory");
        var factory = factoryObject.AddComponent<Factory>();
        factory.goldPrefab = gold; factory.silverPrefab = silver; factory.copperPrefab = copper;

        var canvasObject = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280, 720);
        Text moneyText = MakeText(canvasObject.transform, "MoneyText", "金錢：0", new Vector2(0, 1), new Vector2(30, -30), TextAnchor.UpperLeft, 30);
        Text timerText = MakeText(canvasObject.transform, "TimerText", "剩餘時間：60 秒", new Vector2(1, 1), new Vector2(-30, -30), TextAnchor.UpperRight, 30);
        GameObject panel = new GameObject("GameOverPanel", typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(canvasObject.transform, false);
        RectTransform panelRect = panel.GetComponent<RectTransform>();
        panelRect.anchorMin = Vector2.zero; panelRect.anchorMax = Vector2.one;
        panelRect.offsetMin = Vector2.zero; panelRect.offsetMax = Vector2.zero;
        panel.GetComponent<Image>().color = new Color(0, 0, 0, 0.78f);
        Text overText = MakeText(panel.transform, "GameOverText", "時間到！", new Vector2(0.5f, 0.58f), Vector2.zero, TextAnchor.MiddleCenter, 56);
        Text scoreText = MakeText(panel.transform, "FinalScoreText", "最終分數：0", new Vector2(0.5f, 0.43f), Vector2.zero, TextAnchor.MiddleCenter, 36);
        panel.SetActive(false);

        var director = new GameObject("GameDirector").AddComponent<GameDirector>();
        director.moneyText = moneyText; director.timerText = timerText;
        director.gameOverPanel = panel; director.finalScoreText = scoreText; director.gameLength = 60f;

        EnsureFolder("Assets/Scenes");
        EditorSceneManager.SaveScene(scene, ScenePath);
        AssetDatabase.SaveAssets();
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        EditorUtility.DisplayDialog("場景建立完成", "已建立場景、三種金幣 Prefab、Factory 與計分倒數 UI。按 Play 開始遊戲。", "確定");
    }

    private static GameObject MakeCoin(string name, int value, Color color)
    {
        var coin = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        coin.name = name;
        coin.transform.localScale = new Vector3(0.62f, 0.62f, 0.35f);
        SetColor(coin, color, name + "Material");
        coin.GetComponent<SphereCollider>().isTrigger = true;
        var body = coin.AddComponent<Rigidbody>();
        body.useGravity = false; body.isKinematic = false; body.collisionDetectionMode = CollisionDetectionMode.Continuous;
        coin.AddComponent<DropItem>().value = value;
        coin.AddComponent<DestroyOffScreen>();
        return coin;
    }

    private static void SetColor(GameObject obj, Color color, string materialName)
    {
        EnsureFolder("Assets/Materials");
        string path = "Assets/Materials/" + materialName + ".mat";
        var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat == null)
        {
            var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            mat = new Material(shader);
            mat.color = color;
            AssetDatabase.CreateAsset(mat, path);
        }
        obj.GetComponent<Renderer>().sharedMaterial = mat;
    }

    private static GameObject SavePrefab(GameObject obj, string path)
    {
        var prefab = PrefabUtility.SaveAsPrefabAsset(obj, path);
        Object.DestroyImmediate(obj);
        return prefab;
    }

    private static Text MakeText(Transform parent, string name, string content, Vector2 anchor, Vector2 anchoredPosition, TextAnchor alignment, int size)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        go.transform.SetParent(parent, false);
        var rect = go.GetComponent<RectTransform>();
        rect.anchorMin = anchor; rect.anchorMax = anchor; rect.pivot = new Vector2(anchor.x, anchor.y);
        rect.anchoredPosition = anchoredPosition; rect.sizeDelta = new Vector2(520, 80);
        var text = go.GetComponent<Text>();
        text.text = content; text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = size; text.color = Color.white; text.alignment = alignment;
        text.horizontalOverflow = HorizontalWrapMode.Overflow; text.verticalOverflow = VerticalWrapMode.Overflow;
        return text;
    }

    private static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = System.IO.Path.GetDirectoryName(path).Replace('\\', '/');
        string name = System.IO.Path.GetFileName(path);
        if (!AssetDatabase.IsValidFolder(parent)) EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, name);
    }
}


