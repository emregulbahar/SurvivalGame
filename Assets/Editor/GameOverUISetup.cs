using UnityEditor;
using UnityEditor.Events;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;
using SurvivalGame.UI;

namespace SurvivalGame.EditorTools
{
    /// <summary>
    /// Tools > Survival Game > Setup Game Over UI menüsünden çalıştırılır.
    /// Canvas (varsa mevcut olanı kullanır), "Öldün" paneli ve "Tekrar Dene" butonunu
    /// otomatik oluşturup GameOverUI component'ine bağlar. Elle Unity UI kurmana gerek kalmaz.
    /// Tekrar çalıştırılırsa var olan paneli bozmaz, sadece yeniden bağlar (idempotent).
    /// </summary>
    public static class GameOverUISetup
    {
        [MenuItem("Tools/Survival Game/Setup Game Over UI")]
        public static void Setup()
        {
            EnsureEventSystem();

            Canvas canvas = Object.FindFirstObjectByType<Canvas>();
            if (canvas == null)
                canvas = CreateCanvas();

            Transform existingPanel = canvas.transform.Find("GameOverPanel");
            GameObject panel;
            Button retryButton;

            if (existingPanel != null)
            {
                panel = existingPanel.gameObject;
                retryButton = panel.GetComponentInChildren<Button>(true);
                Debug.Log("Setup Game Over UI: panel zaten vardı, mevcut olan yeniden kullanıldı.");
            }
            else
            {
                panel = CreatePanel(canvas.transform, out retryButton);
            }

            GameObject controllerObject = GameObject.Find("GameOverController");
            if (controllerObject == null)
                controllerObject = new GameObject("GameOverController");

            GameOverUI gameOverUI = controllerObject.GetComponent<GameOverUI>();
            if (gameOverUI == null)
                gameOverUI = controllerObject.AddComponent<GameOverUI>();

            var so = new SerializedObject(gameOverUI);
            so.FindProperty("panel").objectReferenceValue = panel;
            so.ApplyModifiedProperties();

            Undo.RecordObject(retryButton, "Wire Retry Button");
            while (retryButton.onClick.GetPersistentEventCount() > 0)
                UnityEventTools.RemovePersistentListener(retryButton.onClick, 0);
            UnityEventTools.AddPersistentListener(retryButton.onClick, gameOverUI.Retry);
            EditorUtility.SetDirty(retryButton);

            panel.SetActive(false);
            EditorUtility.SetDirty(controllerObject);

            Debug.Log("Setup Game Over UI: tamamlandı.");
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

        private static GameObject CreatePanel(Transform parent, out Button retryButton)
        {
            var panel = new GameObject("GameOverPanel", typeof(RectTransform));
            panel.transform.SetParent(parent, false);
            RectTransform rt = panel.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            Image bg = panel.AddComponent<Image>();
            bg.color = new Color(0f, 0f, 0f, 0.85f);

            GameObject title = CreateText(panel.transform, "Title", "Öldün", 64);
            RectTransform titleRt = title.GetComponent<RectTransform>();
            titleRt.anchorMin = new Vector2(0.5f, 0.5f);
            titleRt.anchorMax = new Vector2(0.5f, 0.5f);
            titleRt.pivot = new Vector2(0.5f, 0.5f);
            titleRt.anchoredPosition = new Vector2(0f, 60f);
            titleRt.sizeDelta = new Vector2(600f, 100f);

            var buttonObj = new GameObject("RetryButton", typeof(RectTransform));
            buttonObj.transform.SetParent(panel.transform, false);
            RectTransform btnRt = buttonObj.GetComponent<RectTransform>();
            btnRt.anchorMin = new Vector2(0.5f, 0.5f);
            btnRt.anchorMax = new Vector2(0.5f, 0.5f);
            btnRt.pivot = new Vector2(0.5f, 0.5f);
            btnRt.anchoredPosition = new Vector2(0f, -40f);
            btnRt.sizeDelta = new Vector2(260f, 70f);

            Image btnBg = buttonObj.AddComponent<Image>();
            btnBg.color = new Color(0.2f, 0.6f, 0.2f, 1f);

            retryButton = buttonObj.AddComponent<Button>();
            retryButton.targetGraphic = btnBg;

            GameObject btnText = CreateText(buttonObj.transform, "Text", "Tekrar Dene", 32);
            RectTransform btnTextRt = btnText.GetComponent<RectTransform>();
            btnTextRt.anchorMin = Vector2.zero;
            btnTextRt.anchorMax = Vector2.one;
            btnTextRt.offsetMin = Vector2.zero;
            btnTextRt.offsetMax = Vector2.zero;

            return panel;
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
            return go;
        }
    }
}
