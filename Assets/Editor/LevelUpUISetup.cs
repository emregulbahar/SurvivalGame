using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;
using SurvivalGame.UI;

namespace SurvivalGame.EditorTools
{
    /// <summary>
    /// Tools > Survival Game > Setup Level Up UI menüsünden çalıştırılır.
    /// Canvas, EventSystem (Input System uyumlu), level-up paneli ve 3 silah kartını
    /// otomatik oluşturup LevelUpUI component'ini bunlara bağlar. Elle Unity UI kurmana gerek kalmaz.
    /// Tekrar çalıştırılırsa var olan paneli bozmaz, sadece yeniden bağlar (idempotent).
    /// </summary>
    public static class LevelUpUISetup
    {
        [MenuItem("Tools/Survival Game/Setup Level Up UI")]
        public static void Setup()
        {
            EnsureEventSystem();

            Canvas canvas = Object.FindFirstObjectByType<Canvas>();
            if (canvas == null)
                canvas = CreateCanvas();

            Transform existingPanel = canvas.transform.Find("LevelUpPanel");
            GameObject panel;
            LevelUpCard[] cards;

            if (existingPanel != null)
            {
                panel = existingPanel.gameObject;
                Transform container = panel.transform.Find("CardContainer");
                cards = container.GetComponentsInChildren<LevelUpCard>(true);
                Debug.Log("Setup Level Up UI: panel zaten vardı, mevcut olan yeniden kullanıldı.");
            }
            else
            {
                panel = CreatePanel(canvas.transform);
                GameObject cardContainer = CreateCardContainer(panel.transform);
                cards = new LevelUpCard[3];
                for (int i = 0; i < cards.Length; i++)
                    cards[i] = CreateCard(cardContainer.transform, i);
            }

            GameObject controllerObject = GameObject.Find("LevelUpController");
            if (controllerObject == null)
                controllerObject = new GameObject("LevelUpController");

            LevelUpUI levelUpUI = controllerObject.GetComponent<LevelUpUI>();
            if (levelUpUI == null)
                levelUpUI = controllerObject.AddComponent<LevelUpUI>();

            var so = new SerializedObject(levelUpUI);
            so.FindProperty("panel").objectReferenceValue = panel;
            SerializedProperty cardsProp = so.FindProperty("cards");
            cardsProp.arraySize = cards.Length;
            for (int i = 0; i < cards.Length; i++)
                cardsProp.GetArrayElementAtIndex(i).objectReferenceValue = cards[i];
            so.ApplyModifiedProperties();

            panel.SetActive(false);
            EditorUtility.SetDirty(controllerObject);

            Debug.Log("Setup Level Up UI: tamamlandı. LevelUpController objesindeki 'Weapon Pool' listesine silahlarını sürükle.");
        }

        private static void EnsureEventSystem()
        {
            if (Object.FindFirstObjectByType<EventSystem>() != null)
                return;

            var go = new GameObject("EventSystem");
            go.AddComponent<EventSystem>();
            go.AddComponent<InputSystemUIInputModule>();
        }

        private static Canvas CreateCanvas()
        {
            var go = new GameObject("Canvas");
            Canvas canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            CanvasScaler scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);

            go.AddComponent<GraphicRaycaster>();
            return canvas;
        }

        private static GameObject CreatePanel(Transform parent)
        {
            var panel = new GameObject("LevelUpPanel", typeof(RectTransform));
            panel.transform.SetParent(parent, false);
            RectTransform rt = panel.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            Image bg = panel.AddComponent<Image>();
            bg.color = new Color(0f, 0f, 0f, 0.75f);

            GameObject title = CreateText(panel.transform, "Title", "Seviye Atladın! Bir Silah Seç", 42);
            RectTransform titleRt = title.GetComponent<RectTransform>();
            titleRt.anchorMin = new Vector2(0.5f, 1f);
            titleRt.anchorMax = new Vector2(0.5f, 1f);
            titleRt.pivot = new Vector2(0.5f, 1f);
            titleRt.anchoredPosition = new Vector2(0f, -80f);
            titleRt.sizeDelta = new Vector2(900f, 80f);

            return panel;
        }

        private static GameObject CreateCardContainer(Transform parent)
        {
            var container = new GameObject("CardContainer", typeof(RectTransform));
            container.transform.SetParent(parent, false);
            RectTransform rt = container.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = new Vector2(900f, 300f);

            HorizontalLayoutGroup layout = container.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = 30f;
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;

            return container;
        }

        private static LevelUpCard CreateCard(Transform parent, int index)
        {
            var card = new GameObject($"Card{index}", typeof(RectTransform));
            card.transform.SetParent(parent, false);
            RectTransform rt = card.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(260f, 300f);

            Image bg = card.AddComponent<Image>();
            bg.color = new Color(0.15f, 0.15f, 0.15f, 0.95f);

            Button button = card.AddComponent<Button>();
            button.targetGraphic = bg;

            var iconObj = new GameObject("Icon", typeof(RectTransform));
            iconObj.transform.SetParent(card.transform, false);
            Image icon = iconObj.AddComponent<Image>();
            icon.preserveAspect = true;
            RectTransform iconRt = iconObj.GetComponent<RectTransform>();
            iconRt.anchorMin = new Vector2(0.5f, 1f);
            iconRt.anchorMax = new Vector2(0.5f, 1f);
            iconRt.pivot = new Vector2(0.5f, 1f);
            iconRt.anchoredPosition = new Vector2(0f, -20f);
            iconRt.sizeDelta = new Vector2(140f, 140f);

            GameObject nameObj = CreateText(card.transform, "Name", "Weapon", 28);
            RectTransform nameRt = nameObj.GetComponent<RectTransform>();
            nameRt.anchorMin = new Vector2(0.5f, 0f);
            nameRt.anchorMax = new Vector2(0.5f, 0f);
            nameRt.pivot = new Vector2(0.5f, 0f);
            nameRt.anchoredPosition = new Vector2(0f, 20f);
            nameRt.sizeDelta = new Vector2(240f, 60f);

            LevelUpCard levelUpCard = card.AddComponent<LevelUpCard>();
            var so = new SerializedObject(levelUpCard);
            so.FindProperty("icon").objectReferenceValue = icon;
            so.FindProperty("nameText").objectReferenceValue = nameObj.GetComponent<Text>();
            so.FindProperty("button").objectReferenceValue = button;
            so.ApplyModifiedProperties();

            return levelUpCard;
        }

        private static GameObject CreateText(Transform parent, string name, string content, int fontSize)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            Text text = go.AddComponent<Text>();
            text.text = content;
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = fontSize;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.white;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Truncate;
            return go;
        }
    }
}
