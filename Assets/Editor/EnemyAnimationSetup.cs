using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace SurvivalGame.EditorTools
{
    /// <summary>
    /// Tools > Survival Game > Setup Enemy Animations menüsünden çalıştırılır.
    /// Assets/Sprites/3 Enemies/1..6 altındaki RunSD/RunSU/DeathSD/DeathSU sprite sheet'lerinden
    /// her varyant için otomatik AnimationClip + AnimatorController oluşturur:
    ///   Parametreler: FacingUp (Bool), Dead (Trigger)
    ///   State'ler: RunDown/RunUp (FacingUp'a göre geçiş), Any State -> DeathDown/DeathUp (Dead + FacingUp)
    /// Tekrar çalıştırılırsa var olanları bozmadan günceller (idempotent).
    /// </summary>
    public static class EnemyAnimationSetup
    {
        private const string SpriteDir = "Assets/Sprites/3 Enemies/";
        private const string AnimDir = "Assets/Animations/Enemies/";
        private static readonly int[] Variants = { 1, 2, 3, 4, 5, 6 };

        private const float RunFrameRate = 10f;
        private const float DeathFrameRate = 8f;

        [MenuItem("Tools/Survival Game/Setup Enemy Animations")]
        public static void Setup()
        {
            foreach (int variant in Variants)
                SetupVariant(variant);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("Setup Enemy Animations: tamamlandı (1-6 arası tüm varyantlar).");
        }

        private static void SetupVariant(int variant)
        {
            string spriteDir = $"{SpriteDir}{variant}/";
            string animDir = $"{AnimDir}{variant}/";
            EnsureFolder(animDir);

            AnimationClip runDown = CreateOrLoadClip($"{animDir}RunSD.anim", $"{spriteDir}RunSD.png", RunFrameRate, loop: true);
            AnimationClip runUp = CreateOrLoadClip($"{animDir}RunSU.anim", $"{spriteDir}RunSU.png", RunFrameRate, loop: true);
            AnimationClip deathDown = CreateOrLoadClip($"{animDir}DeathSD.anim", $"{spriteDir}DeathSD.png", DeathFrameRate, loop: false);
            AnimationClip deathUp = CreateOrLoadClip($"{animDir}DeathSU.anim", $"{spriteDir}DeathSU.png", DeathFrameRate, loop: false);

            if (runDown == null || runUp == null || deathDown == null || deathUp == null)
            {
                Debug.LogError($"Enemy varyant {variant}: bazı sprite/clip bulunamadı, atlanıyor.");
                return;
            }

            string controllerPath = $"{animDir}Enemy{variant}Controller.controller";
            AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(controllerPath);
            if (controller == null)
                controller = AnimatorController.CreateAnimatorControllerAtPath(controllerPath);

            if (controller.layers.Length == 0)
                controller.AddLayer("Base Layer");

            AddParamIfMissing(controller, "FacingUp", AnimatorControllerParameterType.Bool);
            AddParamIfMissing(controller, "Dead", AnimatorControllerParameterType.Trigger);

            AnimatorStateMachine sm = controller.layers[0].stateMachine;

            AnimatorState runDownState = GetOrAddState(sm, "RunDown", runDown, new Vector3(300, 0, 0));
            AnimatorState runUpState = GetOrAddState(sm, "RunUp", runUp, new Vector3(300, 120, 0));
            AnimatorState deathDownState = GetOrAddState(sm, "DeathDown", deathDown, new Vector3(600, 0, 0));
            AnimatorState deathUpState = GetOrAddState(sm, "DeathUp", deathUp, new Vector3(600, 120, 0));

            sm.defaultState = runDownState;

            EnsureBoolTransition(runDownState, runUpState, "FacingUp", true);
            EnsureBoolTransition(runUpState, runDownState, "FacingUp", false);

            EnsureDeathTransition(sm, deathDownState, "FacingUp", false);
            EnsureDeathTransition(sm, deathUpState, "FacingUp", true);

            EditorUtility.SetDirty(controller);
            Debug.Log($"Enemy varyant {variant}: controller hazır -> {controllerPath}");
        }

        private static AnimationClip CreateOrLoadClip(string clipPath, string spritePath, float frameRate, bool loop)
        {
            Sprite[] frames = AssetDatabase.LoadAllAssetsAtPath(spritePath)
                .OfType<Sprite>()
                .OrderBy(s => s.name)
                .ToArray();

            if (frames.Length == 0)
            {
                Debug.LogError($"Setup Enemy Animations: sprite bulunamadı: {spritePath} (Sprite Mode 'Multiple' mı?)");
                return null;
            }

            AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(clipPath);
            if (clip == null)
            {
                clip = new AnimationClip();
                AssetDatabase.CreateAsset(clip, clipPath);
            }

            EditorCurveBinding binding = EditorCurveBinding.PPtrCurve(string.Empty, typeof(SpriteRenderer), "m_Sprite");
            var keyframes = new ObjectReferenceKeyframe[frames.Length];
            for (int i = 0; i < frames.Length; i++)
            {
                keyframes[i] = new ObjectReferenceKeyframe
                {
                    time = i / frameRate,
                    value = frames[i]
                };
            }

            AnimationUtility.SetObjectReferenceCurve(clip, binding, keyframes);

            AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = loop;
            AnimationUtility.SetAnimationClipSettings(clip, settings);

            EditorUtility.SetDirty(clip);
            return clip;
        }

        private static void EnsureFolder(string path)
        {
            string[] parts = path.TrimEnd('/').Split('/');
            string current = parts[0];
            for (int i = 1; i < parts.Length; i++)
            {
                string next = $"{current}/{parts[i]}";
                if (!AssetDatabase.IsValidFolder(next))
                    AssetDatabase.CreateFolder(current, parts[i]);
                current = next;
            }
        }

        private static void AddParamIfMissing(AnimatorController controller, string name, AnimatorControllerParameterType type)
        {
            if (controller.parameters.Any(p => p.name == name))
                return;

            controller.AddParameter(name, type);
        }

        private static AnimatorState GetOrAddState(AnimatorStateMachine sm, string name, AnimationClip clip, Vector3 position)
        {
            ChildAnimatorState existing = sm.states.FirstOrDefault(s => s.state.name == name);
            AnimatorState state = existing.state != null ? existing.state : sm.AddState(name, position);
            state.motion = clip;
            return state;
        }

        private static void EnsureBoolTransition(AnimatorState from, AnimatorState to, string param, bool value)
        {
            if (from.transitions.Any(t => t.destinationState == to))
                return;

            AnimatorStateTransition transition = from.AddTransition(to);
            transition.hasExitTime = false;
            transition.duration = 0f;
            transition.AddCondition(value ? AnimatorConditionMode.If : AnimatorConditionMode.IfNot, 0f, param);
        }

        private static void EnsureDeathTransition(AnimatorStateMachine sm, AnimatorState deathState, string param, bool value)
        {
            if (sm.anyStateTransitions.Any(t => t.destinationState == deathState))
                return;

            AnimatorStateTransition transition = sm.AddAnyStateTransition(deathState);
            transition.hasExitTime = false;
            transition.duration = 0f;
            transition.canTransitionToSelf = false;
            transition.AddCondition(AnimatorConditionMode.If, 0f, "Dead");
            transition.AddCondition(value ? AnimatorConditionMode.If : AnimatorConditionMode.IfNot, 0f, param);
        }
    }
}
