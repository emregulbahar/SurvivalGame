using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace SurvivalGame.EditorTools
{
    /// <summary>
    /// Tools > Survival Game > Setup Player Animations menüsünden çalıştırılır.
    /// Walk1/2/3.png ve Death1/2/3.png sprite sheet'lerindeki frame'leri okuyup
    /// ilgili .anim clip'lerine otomatik olarak yerleştirir, sonra
    /// PlayerAnimatonController.controller içinde state/parametre/transition kurar.
    /// Elle Animator penceresinde uğraşmak yerine bunu çalıştırman yeterli.
    /// Tekrar çalıştırılırsa var olan parametre/state'leri tekrar oluşturmaz (idempotent).
    /// </summary>
    public static class PlayerAnimationSetup
    {
        private const string SpriteDir = "Assets/Sprites/Player/";
        private const string AnimDir = "Assets/Animations/Player/";
        private const string ControllerPath = AnimDir + "PlayerAnimatonController.controller";

        private const float WalkFrameRate = 8f;
        private const float DeathFrameRate = 6f;

        [MenuItem("Tools/Survival Game/Setup Player Animations")]
        public static void Setup()
        {
            AnimationClip walk1 = PopulateClip("Walk1", WalkFrameRate, loop: true);
            AnimationClip walk2 = PopulateClip("Walk2", WalkFrameRate, loop: true);
            AnimationClip walk3 = PopulateClip("Walk3", WalkFrameRate, loop: true);
            AnimationClip death1 = PopulateClip("Death1", DeathFrameRate, loop: false);
            AnimationClip death2 = PopulateClip("Death2", DeathFrameRate, loop: false);
            AnimationClip death3 = PopulateClip("Death3", DeathFrameRate, loop: false);

            if (walk1 == null || walk2 == null || walk3 == null || death1 == null || death2 == null || death3 == null)
            {
                Debug.LogError("Setup Player Animations: bazı .anim dosyaları bulunamadı, işlem durduruldu.");
                return;
            }

            AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
            if (controller == null)
            {
                Debug.LogError($"Setup Player Animations: controller bulunamadı: {ControllerPath}");
                return;
            }

            if (controller.layers.Length == 0)
                controller.AddLayer("Base Layer");

            AnimatorStateMachine sm = controller.layers[0].stateMachine;

            AddParamIfMissing(controller, "Dead", AnimatorControllerParameterType.Trigger);
            AddParamIfMissing(controller, "DeathIndex", AnimatorControllerParameterType.Int);
            AddParamIfMissing(controller, "Speed", AnimatorControllerParameterType.Float);

            AnimatorState walk1State = GetOrAddState(sm, "Walk1", walk1, new Vector3(300, 0, 0));
            AnimatorState walk2State = GetOrAddState(sm, "Walk2", walk2, new Vector3(300, 100, 0));
            AnimatorState walk3State = GetOrAddState(sm, "Walk3", walk3, new Vector3(300, 200, 0));
            AnimatorState death1State = GetOrAddState(sm, "Death1", death1, new Vector3(600, 0, 0));
            AnimatorState death2State = GetOrAddState(sm, "Death2", death2, new Vector3(600, 100, 0));
            AnimatorState death3State = GetOrAddState(sm, "Death3", death3, new Vector3(600, 200, 0));

            sm.defaultState = walk1State;

            // Walk1 -> Walk2 -> Walk3 -> Walk1: her klip bir tur bitince otomatik sıradakine geçer.
            EnsureLoopTransition(walk1State, walk2State);
            EnsureLoopTransition(walk2State, walk3State);
            EnsureLoopTransition(walk3State, walk1State);

            // Any State -> DeathX: Dead trigger ateşlenince DeathIndex'e göre doğru ölüm animasyonuna geçer.
            EnsureAnyStateDeathTransition(sm, death1State, 0);
            EnsureAnyStateDeathTransition(sm, death2State, 1);
            EnsureAnyStateDeathTransition(sm, death3State, 2);

            EditorUtility.SetDirty(controller);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("Setup Player Animations: tamamlandı. Walk1/2/3 döngüsü ve Death1/2/3 (DeathIndex ile) kuruldu.");
        }

        private static AnimationClip PopulateClip(string baseName, float frameRate, bool loop)
        {
            string clipPath = $"{AnimDir}{baseName}.anim";
            string spritePath = $"{SpriteDir}{baseName}.png";

            AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(clipPath);
            if (clip == null)
            {
                Debug.LogError($"Setup Player Animations: clip bulunamadı: {clipPath}");
                return null;
            }

            Sprite[] frames = AssetDatabase.LoadAllAssetsAtPath(spritePath)
                .OfType<Sprite>()
                .OrderBy(s => s.name)
                .ToArray();

            if (frames.Length == 0)
            {
                Debug.LogError($"Setup Player Animations: sprite frame bulunamadı: {spritePath} (Sprite Mode 'Multiple' mı?)");
                return null;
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

        private static void EnsureLoopTransition(AnimatorState from, AnimatorState to)
        {
            if (from.transitions.Any(t => t.destinationState == to))
                return;

            AnimatorStateTransition transition = from.AddTransition(to);
            transition.hasExitTime = true;
            transition.exitTime = 1f;
            transition.hasFixedDuration = true;
            transition.duration = 0f;
        }

        private static void EnsureAnyStateDeathTransition(AnimatorStateMachine sm, AnimatorState deathState, int deathIndex)
        {
            if (sm.anyStateTransitions.Any(t => t.destinationState == deathState))
                return;

            AnimatorStateTransition transition = sm.AddAnyStateTransition(deathState);
            transition.hasExitTime = false;
            transition.duration = 0f;
            transition.canTransitionToSelf = false;
            transition.AddCondition(AnimatorConditionMode.If, 0f, "Dead");
            transition.AddCondition(AnimatorConditionMode.Equals, deathIndex, "DeathIndex");
        }
    }
}
