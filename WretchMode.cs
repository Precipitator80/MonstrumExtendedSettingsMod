// ~Beginning Of File
// I have absolutely no idea what I'm doing I'm just tweaking code from sparky and hoping for the best -Jelly
using System.Collections.Generic;
using UnityEngine;
using System;
using System.Collections;
using UnityEngine.Experimental.Director;
using On;

namespace MonstrumExtendedSettingsMod
{

    public partial class ExtendedSettingsModScript
    {
        /*----------------------------------------------------------------------------------------------------*/
        // ~Wretch
        public class Wretch : MESMMonster
        {
            
            public static MESMMonster CreateWretch(MonsterSelection monsterSelection)
            {

                MESMMonster mESMMonster = CreateMESMMonster(monsterSelection, Monster.MonsterTypeEnum.Brute);
                mESMMonster.gameObject.AddComponent<Wretch>();
                return mESMMonster;
            }

            protected override void Awake()
            {
                base.Awake();
                mState = monster.GetComponent<MState>();

                //// Brute Wretch
                this.gameObject.name = "Wretch";
                monster.monsterType = "Wretch";
                
                // FSM Stuff
                FSMState leapState = monster.gameObject.AddComponent<MLeapState>();
                if (ModSettings.logDebugText)
                {
                    Debug.Log("-----\nWretch FSM information BEFORE adding MLeapState:");
                }
                foreach (FSMState state in mState.Fsm.States)
                {
                    if (ModSettings.logDebugText)
                    {
                        Debug.Log("-----\nOne of Wretch's states is: " + state);
                        foreach (FSMTransition transition in state.transitions)
                        {
                            Debug.Log("Transitions from this are: " + transition.name);
                        }
                    }

                    // Add state transitions to other states going to MLeapState
                    Type stateType = state.GetType();
                    if (stateType == typeof(MWanderState) || stateType == typeof(MIdleState) || stateType == typeof(MSearchingState) || stateType == typeof(MDestroyState))
                    {
                        state.AddTransition("Leap", leapState);
                    }

                    // Add state transitions to MLurkState going to other states
                    if (stateType == typeof(MChasingState))
                    {
                        leapState.AddTransition("Chase", state);
                    }
                    if (stateType == typeof(MDestroyState))
                    {
                        leapState.AddTransition("Destroy", state);
                    }
                }

                // Model Loading
                WretchMode.LoadWretchModel();
                // Music Loading
                WretchMode.LoadWretchMusic();

                
                if (true)
                {
                    // Create Simple Wretch
                    GameObject simpleWretchGO = Instantiate(WretchMode.wretchPrefab);
                    simpleWretchGO.SetActive(true);
                    simpleWretchGO.transform.SetParent(this.gameObject.transform, false);
                    SkinnedMeshRenderer wretchSkinnedMeshRenderer = simpleWretchGO.GetComponentInChildren<SkinnedMeshRenderer>();
                    wretchSkinnedMeshRenderer.enabled = true;

                    Animator wretchAnimator = simpleWretchGO.GetComponent<Animator>();
                    wretchAnimator.enabled = false;
                    

                    AnimationLayerController wretchLayerController = this.gameObject.GetComponentInChildren<AnimationLayerController>();

                    wretchLayerController.HeadLayer = 0;
                    wretchLayerController.RoomSearchLayer = 0;
                    wretchLayerController.RightArmLayer = 0;
                    wretchLayerController.LeftArmLayer = 0;
                    wretchLayerController.DoorOpenLayer = 1;
                    wretchLayerController.AttackLayer = 3;
                    wretchLayerController.UpperBodyLayer = 2;

                    Animator monsterAnimator = this.gameObject.GetComponentInChildren<Animator>();
                    /*
                    foreach (AnimationClip bruteClip in monsterAnimator.runtimeAnimatorController.animationClips)
                    {
                        foreach (AnimationClip wretchClip in WretchMode.wretchAnimatorOCPrefab.animationClips)
                        {
                            if (wretchClip.name.Contains(bruteClip.name))
                            {
                                wretchClip.wrapMode = bruteClip.wrapMode;
                                if (wretchClip.events.Length == 0)
                                {
                                    for (int eventIndex = 0; eventIndex < bruteClip.events.Length; eventIndex++)
                                    {
                                        // Add the event to Wretch's animation.
                                        AnimationEvent bruteEvent = bruteClip.events[eventIndex];

                                        AnimationEvent wretchEvent = new AnimationEvent();
                                        wretchEvent.functionName = bruteEvent.functionName;
                                        wretchEvent.intParameter = bruteEvent.intParameter;
                                        wretchEvent.floatParameter = bruteEvent.floatParameter;
                                        wretchEvent.stringParameter = bruteEvent.stringParameter;
                                        wretchEvent.objectReferenceParameter = bruteEvent.objectReferenceParameter;
                                        float scaledBruteTime = bruteEvent.time / bruteClip.length; // Scale the event to Wretch's animation.
                                        wretchEvent.time = wretchClip.length * scaledBruteTime;
                                        wretchClip.AddEvent(wretchEvent);
                                    }
                                }
                            }
                        }
                    }
                    */

                    monsterAnimator.runtimeAnimatorController = WretchMode.wretchAnimatorController;
                    monsterAnimator.avatar = wretchAnimator.avatar;
                    Debug.Log("Does Brute use root motion? " + monsterAnimator.applyRootMotion);
                    monsterAnimator.applyRootMotion = true;
                    SkinnedMeshRenderer monsterSMR = this.gameObject.GetComponentInChildren<SkinnedMeshRenderer>();

                    monsterSMR.sharedMesh = wretchSkinnedMeshRenderer.sharedMesh; // I don't think it is recommended to edit anything using sharedMesh. Does this break other Brute models?
                    monsterSMR.bones = wretchSkinnedMeshRenderer.bones;
                    monsterSMR.material = wretchSkinnedMeshRenderer.material;
                    monsterSMR.materials = wretchSkinnedMeshRenderer.materials;
                    monsterSMR.rootBone = wretchSkinnedMeshRenderer.rootBone;
                    monsterSMR.localBounds = wretchSkinnedMeshRenderer.localBounds;
                    monsterSMR.lightProbeUsage = wretchSkinnedMeshRenderer.lightProbeUsage;

                    BaseFeatures.DisableMonsterParticles(this.gameObject);

                    // Adjust Wretch's collider to reduce the chance of getting stuck.
                    // There is other code around colliders like MovementControl.CheckForStairs, so there might be a better solution to this.
                    monster.MainCollider.radius = 0.22f; // Use a thinner collider to reduce the chance of getting stuck.
                    monster.MainCollider.center += new Vector3(0f, 0.15f, 0f); // Raise collider center slightly to prevent getting stuck at the bottom of stairs.

                    // Wretch Eyes
                    MeshRenderer eyeLMR = Utilities.RecursiveTransformSearch(monster.gameObject.transform, "Head").gameObject.GetComponentInChildren<MeshRenderer>();
                    MeshRenderer eyeRMR = Utilities.RecursiveTransformSearch(monster.gameObject.transform, "Head").gameObject.GetComponentInChildren<MeshRenderer>();

                    Material eyeLM = eyeLMR.material;
                    Material eyeRM = eyeRMR.material;
                    eyeLM.SetColor("_EmissionColor", Color.red * 5f);
                    eyeRM.SetColor("_EmissionColor", Color.red * 5f);
                    wretchEyes = new Material[] { eyeLM, eyeRM };

                    // Brute Eyes
                    // Set Brute light positions to fit Wretch.
                    Vector3 eyeOffset = 0.075f * Vector3.forward;
                    Debug.Log("Wretch eye offset: " + eyeOffset);
                    GameObject cameraTransformGameObject = new GameObject("Wretch Camera Transform");
                    cameraTransformGameObject.transform.SetParent(eyeLMR.transform.parent);
                    cameraTransformGameObject.transform.localPosition = Vector3.zero;
                    monster.EyeVision.GetComponentInChildren<FollowTransform2>().TranToFollow = cameraTransformGameObject.transform;
                }
            }

            void Update()
            {

            }

            Light[] bruteEyes;
            Material[] wretchEyes;
            public float aggroTimer;
            static float upperLimit = 0.84f;
            MState mState;
        }

        /*----------------------------------------------------------------------------------------------------*/
        // ~WretchMode
        private static class WretchMode
        {
            private static bool wretchInGame;

            // #WretchModeAfterGenerationInitialisation
            public static void WretchModeAfterGenerationInitialisation()
            {
                wretchInGame = false;
                if (ModSettings.numberOfMonsters == 1 && References.Monster.GetComponent<Monster>().monsterType.Equals("Wretch"))
                {
                    wretchInGame = true;
                }
                else if (ModSettings.numberOfMonsters > 1)
                {
                    foreach (Monster monster in ManyMonstersMode.monsterListMonsterComponents) // MMM is forced when Wretch is used.
                    {
                        if (monster.monsterType.Equals("Wretch"))
                        {
                            wretchInGame = true;
                            break;
                        }
                    }
                }

                if (!wretchInGame)
                {
                    return;
                }

                if (wretchAudioClips != null)
                {
                    foreach (AudioClip audioClip in wretchAudioClips)
                    {
                        string path = "Music/";
                        if (audioClip.name.Contains("ChaseCool"))
                        {
                            path += "Cooldown";
                        }
                        else if (audioClip.name.Contains("ChaseLoop"))
                        {
                            path += "HighAlert";
                        }
                        else if (audioClip.name.Contains("HideCool"))
                        {
                            path += "Cooldown/AfterHide";
                        }
                        else if (audioClip.name.Contains("HideLoop"))
                        {
                            path += "Hiding";
                        }
                        else if (audioClip.name.Contains("WanderLoop"))
                        {
                            path += "NoAlert";
                        }

                        AudioLibrary audioLibrary = Instantiate(AudioSystem.GetLibraryFromName(path + "/Brute"));
                        audioLibrary.clips = new List<AudioClip>();
                        audioLibrary.AddClip(audioClip);

                        AudioSystem.instance.libraries.Add(path + "/Wretch", audioLibrary);

                        // Also make a sub theme for the high alert theme.
                        if (path.Contains("HighAlert"))
                        {
                            AudioSystem.instance.libraries.Add("Music/SubEvent/Wretch", audioLibrary);
                        }
                    }

                    /*
                    string[] musicTypes = new string[] { "Cooldown/AfterHide", "Cooldown", "NoAlert", "Hiding", "HighAlert", "SubEvent" };
                    foreach (string monsterName in ModSettings.monsterNames)
                    {
                        foreach (string musicType in musicTypes)
                        {
                            string path = "Music/" + musicType + "/" + monsterName;
                            AudioLibrary audioLibrary = AudioSystem.GetLibraryFromName(path);
                            if (audioLibrary != null)
                            {
                                Debug.Log("Library clips for " + path + ":");
                                foreach (AudioClip audioClip in audioLibrary.clips)
                                {
                                    Debug.Log(audioClip);
                                }
                            }
                            else
                            {
                                Debug.Log("No library for " + path);
                            }
                        }
                    }
                    */
                }
            }

            // #InitialiseWretchMode
            public static void InitialiseWretchMode()
            {
                if (!ModSettings.enableMultiplayer)
                {
                    //On.FootStepManager.SetUpStep += new On.FootStepManager.hook_SetUpStep(HookFootStepManagerSetUpStep);
                }
                On.Monster.TeleportTo += new On.Monster.hook_TeleportTo(HookMonsterTeleportTo);
                //On.AnimationControl.ChangeAnimationValues += new On.AnimationControl.hook_ChangeAnimationValues(HookChangeAnimationValues);
            }
            private static void HookMonsterTeleportTo(On.Monster.orig_TeleportTo orig, Monster monster, Vector3 TPToHere)
            {
                if (monster.MonsterType == Monster.MonsterTypeEnum.Hunter)
                {
                    monster.GetEars.MoveBackToOriginal();
                }
                ((MonoBehaviour)monster).transform.position = TPToHere;
            }

            /*----------------------------------------------------------------------------------------------------*/
            // #WretchCreatorProofOfConcept

            public static RuntimeAnimatorController wretchAnimatorController;
            public static GameObject wretchPrefab;
            public static List<AudioClip> wretchAudioClips;

            public static void LoadWretchModel()
            {
                try
                {
                    if (wretchPrefab == null)
                    {
                        UnityEngine.Object[] wretchAssetBundleObjects = Utilities.LoadAssetBundle("protowretch");

                        try
                        {
                            foreach (UnityEngine.Object wretchObject in wretchAssetBundleObjects)
                            {
                                Debug.Log("Wretch object from asset bundle is called " + wretchObject.name + " and has type " + wretchObject.GetType());

                                try
                                {
                                    if (wretchObject.GetType() == typeof(GameObject))
                                    {
                                        wretchPrefab = (GameObject)wretchObject;
                                    }
                                    
                                    else if (wretchObject.GetType() == typeof(RuntimeAnimatorController))
                                    {
                                        wretchAnimatorController = (RuntimeAnimatorController)wretchObject;
                                    }
                                    
                                    
                                }
                                catch (Exception e)
                                {
                                    Debug.Log("Error while loading Wretch object:\n" + e.ToString());
                                }
                            }
                        }
                        catch
                        {
                            Debug.Log("Error when trying to analyse objects from Wretch Asset Bundle");
                        }
                    }
                }
                catch
                {
                    Debug.Log("Error assigning Wretch Asset Bundle");
                }
            }

            public static void LoadWretchMusic()
            {
                try
                {
                    if (wretchAudioClips == null)
                    {
                        UnityEngine.Object[] wretchAssetBundleObjects = Utilities.LoadAssetBundle("wretchmusic");
                        try
                        {
                            foreach (UnityEngine.Object wretchObject in wretchAssetBundleObjects)
                            {
                                Debug.Log("Wretch object from asset bundle is called " + wretchObject.name + " and has type " + wretchObject.GetType());

                                try
                                {
                                    if (wretchAudioClips == null)
                                    {
                                        wretchAudioClips = new List<AudioClip>();
                                    }
                                    wretchAudioClips.Add((AudioClip)wretchObject);
                                }
                                catch (Exception e)
                                {
                                    Debug.Log("Error while loading Wretch object:\n" + e.ToString());
                                }
                            }
                        }
                        catch
                        {
                            Debug.Log("Error when trying to analyse objects from Wretch Asset Bundle");
                        }
                    }
                }
                catch
                {
                    Debug.Log("Error assigning Wretch Asset Bundle");
                }
            }

            /*----------------------------------------------------------------------------------------------------*/
            // @Wretch Utility Functions
        }
        public class MLeapState : MState
        {
            Wretch wretch;
            float minLeapRange;
            float maxLeapRange;
            float leapSpeed;
            Vector3 leapStartPos;
            Vector3 leapEndPos;
            float leapProgress;

            MLeapState()
            {
                minLeapRange = ModSettings.wretchLeapMinimumDistanceToPlayer;
                maxLeapRange = ModSettings.wretchLeapMaximumDistanceToPlayer;
                leapSpeed = ModSettings.wretchLeapSpeed;
            }

            public void Start()
            {
                wretch = monster.gameObject.GetComponent<Wretch>();
            }

            public override void OnEnter()
            {
                leapProgress = 0f;
                leapStartPos = monster.transform.position;
                leapEndPos = References.player.transform.position;
                
                base.OnEnter();
                typeofState = FSMState.StateTypes.Chase;
                if (Vector3.Distance(References.player.transform.position, monster.transform.position) < minLeapRange)
                {
                    base.SendEvent("Chase");
                }
            }

            public override void OnUpdate()
            {
                base.OnUpdate();
                leapProgress = Mathf.Clamp(leapProgress + (Time.deltaTime / leapSpeed), 0f, 1f);
                monster.transform.position = Vector3.Lerp(leapStartPos, leapEndPos, leapProgress);
                StateChanges();

            }

            public override void OnExit()
            {
                base.monster.PreviousWasDestroy = false;
                base.monster.PreviousWasClimb = false;
            }

            private void StateChanges()
            {
                if (leapProgress == 1f)
                {
                    base.SendEvent("Chase");
                }
                else
                {
                    if (base.monster != null && base.monster.MoveControl != null)
                    {
                        base.monster.MoveControl.MaxSpeed = 100f;
                    }
                    if (base.monster.IsMonsterDestroying)
                    {
                        base.SendEvent("Destroy");
                    }
                }
            }
        }
    }
}
// ~End Of File