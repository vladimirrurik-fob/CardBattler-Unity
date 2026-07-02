using System.Collections.Generic;
using CardBattler.Presentation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CardBattler.Editor
{
    /// <summary>
    /// One-shot scene/prefab builder for the card battler. Menu: Tools/CardBattler/Build Scene.
    /// Imports the spec art (background + 8 hero portraits), builds the CardView prefab with a
    /// portrait, builds the Battle scene with the board background, and wires every reference.
    /// Idempotent: recreates the prefab and scene each run.
    /// </summary>
    public static class SceneBuilder
    {
        private const string PrefabPath = "Assets/_Project/Prefabs/CardView.prefab";
        private const string ScenePath = "Assets/_Project/Scenes/Battle.unity";
        private const string SpritesDir = "Assets/_Project/Sprites";
        private const string BackgroundPath = SpritesDir + "/Background.png";

        // HeroType enum order (Devourer..Electro) -> portrait asset name.
        private static readonly string[] PortraitNames =
            { "Devourer", "Huntress", "DumbOrc", "LordVamp", "Paladin", "IceMage", "Meditator", "Electro" };

        private static readonly Font Font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        [MenuItem("Tools/CardBattler/Build Scene")]
        public static void Build()
        {
            EnsureFolder("Assets/_Project/Prefabs");
            EnsureFolder("Assets/_Project/Scenes");
            ImportSprites();
            AssetDatabase.Refresh();

            var portraits = LoadPortraits();
            var background = AssetDatabase.LoadAssetAtPath<Sprite>(BackgroundPath);
            var prefab = BuildCardPrefab();

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            BuildScene(prefab, portraits, background);
            EditorSceneManager.SaveScene(scene, ScenePath);

            Debug.Log("[CardBattler] Scene + prefab (with art) built at " + ScenePath);
        }

        private static void ImportSprites()
        {
            foreach (var name in System.IO.Directory.GetFiles(SpritesDir, "*.png"))
            {
                var path = name.Replace('\\', '/');
                if (AssetImporter.GetAtPath(path) is TextureImporter ti)
                {
                    ti.textureType = TextureImporterType.Sprite;
                    ti.spriteImportMode = SpriteImportMode.Single;
                    ti.mipmapEnabled = false;
                    ti.SaveAndReimport();
                }
            }
        }

        private static Sprite[] LoadPortraits()
        {
            var sprites = new Sprite[PortraitNames.Length];
            for (int i = 0; i < PortraitNames.Length; i++)
                sprites[i] = AssetDatabase.LoadAssetAtPath<Sprite>($"{SpritesDir}/Portrait_{PortraitNames[i]}.png");
            return sprites;
        }

        private static GameObject BuildCardPrefab()
        {
            var card = new GameObject("CardView", typeof(RectTransform), typeof(CanvasGroup), typeof(Image));
            var border = card.GetComponent<Image>();
            border.color = new Color(1f, 1f, 1f, 0.85f);
            var rt = (RectTransform)card.transform;
            rt.sizeDelta = new Vector2(150, 210);
            var cardView = card.AddComponent<CardView>();
            card.AddComponent<CardClickInput>();

            // Active frame (green highlight), behind everything.
            var activeFrame = MakeImage("ActiveFrame", card.transform, new Color(0.2f, 1f, 0.3f, 0.9f));
            var afr = (RectTransform)activeFrame.transform;
            afr.anchorMin = Vector2.zero; afr.anchorMax = Vector2.one;
            afr.offsetMin = new Vector2(-8, -8); afr.offsetMax = new Vector2(8, 8);
            activeFrame.transform.SetAsFirstSibling();
            activeFrame.SetActive(false);

            // Hero portrait (per-card avatar), square in the upper portion.
            var portrait = MakeImage("Portrait", card.transform, Color.white);
            Layout(portrait, new Vector2(0.06f, 0.27f), new Vector2(0.94f, 0.87f));
            var prImg = portrait.GetComponent<Image>();
            prImg.raycastTarget = false;

            var name = MakeText("Name", card.transform, 17, TextAnchor.UpperCenter);
            Layout(name, new Vector2(0.05f, 0.88f), new Vector2(0.95f, 1.0f));

            var hp = MakeText("Hp", card.transform, 30, TextAnchor.MiddleCenter);
            Layout(hp, new Vector2(0.45f, 0.02f), new Vector2(0.95f, 0.22f));

            var atk = MakeText("Atk", card.transform, 19, TextAnchor.MiddleCenter);
            Layout(atk, new Vector2(0.05f, 0.02f), new Vector2(0.40f, 0.22f));

            var frozen = MakeImage("Frozen", card.transform, new Color(0.4f, 0.7f, 1f, 0.9f));
            Layout(frozen, new Vector2(0.78f, 0.82f), new Vector2(0.96f, 0.98f));
            frozen.SetActive(false);

            var shield = MakeImage("Shield", card.transform, new Color(1f, 0.85f, 0.3f, 0.9f));
            Layout(shield, new Vector2(0.04f, 0.82f), new Vector2(0.22f, 0.98f));
            shield.SetActive(false);

            // Wire CardView private serialized fields.
            var so = new SerializedObject(cardView);
            so.FindProperty("_border").objectReferenceValue = border;
            so.FindProperty("_portrait").objectReferenceValue = prImg;
            so.FindProperty("_nameLabel").objectReferenceValue = name.GetComponent<Text>();
            so.FindProperty("_hpLabel").objectReferenceValue = hp.GetComponent<Text>();
            so.FindProperty("_atkLabel").objectReferenceValue = atk.GetComponent<Text>();
            so.FindProperty("_activeFrame").objectReferenceValue = activeFrame.GetComponent<Image>();
            so.FindProperty("_frozenIcon").objectReferenceValue = frozen;
            so.FindProperty("_shieldIcon").objectReferenceValue = shield;
            so.ApplyModifiedPropertiesWithoutUndo();

            var prefab = PrefabUtility.SaveAsPrefabAsset(card, PrefabPath);
            Object.DestroyImmediate(card);
            return prefab;
        }

        private static void BuildScene(GameObject cardPrefab, Sprite[] portraits, Sprite background)
        {
            var camGo = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            var cam = camGo.GetComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.06f, 0.07f, 0.10f);
            camGo.transform.position = new Vector3(0, 0, -10);

            var esGo = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

            var canvasGo = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);

            // Board background, full-screen, behind everything.
            var bgGo = new GameObject("Background", typeof(RectTransform), typeof(Image));
            bgGo.transform.SetParent(canvasGo.transform, false);
            var bgImg = bgGo.GetComponent<Image>();
            bgImg.sprite = background;
            bgImg.type = Image.Type.Simple;
            bgImg.raycastTarget = false;
            var brt = (RectTransform)bgGo.transform;
            brt.anchorMin = Vector2.zero; brt.anchorMax = Vector2.one;
            brt.offsetMin = Vector2.zero; brt.offsetMax = Vector2.zero;
            bgGo.transform.SetAsFirstSibling();

            var playerRow = MakeRow(canvasGo.transform, "PlayerRow", new Vector2(0.5f, 0.16f));
            var enemyRow = MakeRow(canvasGo.transform, "EnemyRow", new Vector2(0.5f, 0.84f));

            // Winner panel (disabled)
            var panelGo = new GameObject("WinnerPanel", typeof(RectTransform), typeof(Image));
            panelGo.transform.SetParent(canvasGo.transform, false);
            panelGo.GetComponent<Image>().color = new Color(0, 0, 0, 0.6f);
            var pr = (RectTransform)panelGo.transform;
            pr.anchorMin = Vector2.zero; pr.anchorMax = Vector2.one; pr.offsetMin = Vector2.zero; pr.offsetMax = Vector2.zero;
            var label = MakeText("WinnerLabel", panelGo.transform, 56, TextAnchor.MiddleCenter);
            Layout(label, Vector2.zero, Vector2.one);
            label.GetComponent<Text>().text = "";
            panelGo.SetActive(false);

            // BattleSceneView (prefab + rows + panel + portraits)
            var sceneViewGo = new GameObject("BattleSceneView");
            var sceneView = sceneViewGo.AddComponent<BattleSceneView>();
            var svSo = new SerializedObject(sceneView);
            svSo.FindProperty("_cardPrefab").objectReferenceValue = cardPrefab.GetComponent<CardView>();
            svSo.FindProperty("_playerRow").objectReferenceValue = playerRow;
            svSo.FindProperty("_enemyRow").objectReferenceValue = enemyRow;
            svSo.FindProperty("_winnerPanel").objectReferenceValue = panelGo;
            svSo.FindProperty("_winnerLabel").objectReferenceValue = label.GetComponent<Text>();
            var arr = svSo.FindProperty("_portraits");
            arr.arraySize = portraits.Length;
            for (int i = 0; i < portraits.Length; i++)
                arr.GetArrayElementAtIndex(i).objectReferenceValue = portraits[i];
            svSo.ApplyModifiedPropertiesWithoutUndo();

            new GameObject("AttackAnimator").AddComponent<AttackAnimator>();
            new GameObject("LifetimeScope").AddComponent<BattleLifetimeScope>();
        }

        private static RectTransform MakeRow(Transform parent, string name, Vector2 anchor)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(HorizontalLayoutGroup));
            go.transform.SetParent(parent, false);
            var hlg = go.GetComponent<HorizontalLayoutGroup>();
            hlg.spacing = 24f;
            hlg.childControlWidth = false;
            hlg.childControlHeight = false;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = false;
            hlg.childAlignment = TextAnchor.MiddleCenter;
            var rrt = (RectTransform)go.transform;
            rrt.anchorMin = anchor; rrt.anchorMax = anchor;
            rrt.sizeDelta = new Vector2(1300, 250);
            rrt.anchoredPosition = Vector2.zero;
            return rrt;
        }

        private static GameObject MakeText(string name, Transform parent, int size, TextAnchor anchor)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            var t = go.GetComponent<Text>();
            t.font = Font; t.fontSize = size; t.alignment = anchor;
            t.color = Color.white; t.raycastTarget = false;
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            // Outline-ish readability via a shadow behind the text.
            var sh = go.AddComponent<Shadow>();
            sh.effectColor = new Color(0, 0, 0, 0.85f);
            sh.effectDistance = new Vector2(1.5f, -1.5f);
            return go;
        }

        private static GameObject MakeImage(string name, Transform parent, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var img = go.GetComponent<Image>();
            img.color = color; img.raycastTarget = false;
            return go;
        }

        private static void Layout(GameObject go, Vector2 anchorMin, Vector2 anchorMax)
        {
            var lrt = (RectTransform)go.transform;
            lrt.anchorMin = anchorMin; lrt.anchorMax = anchorMax;
            lrt.offsetMin = Vector2.zero; lrt.offsetMax = Vector2.zero;
        }

        private static void EnsureFolder(string path)
        {
            if (!AssetDatabase.IsValidFolder(path))
            {
                var parent = System.IO.Path.GetDirectoryName(path).Replace('\\', '/');
                var leaf = System.IO.Path.GetFileName(path);
                if (!AssetDatabase.IsValidFolder(parent)) EnsureFolder(parent);
                AssetDatabase.CreateFolder(parent, leaf);
            }
        }
    }
}
