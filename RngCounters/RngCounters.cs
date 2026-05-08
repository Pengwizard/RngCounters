using MagicUI.Core;
using MagicUI.Elements;
using Modding;
using Satchel;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace RngCounters
{
    public class Settings
    {
        public bool Enabled = true;
        public bool ColorGradient = false;
        public bool ArchorToArena = true;
        public bool GoodRNGMessage = true;
    }

    public partial class RngCountersMod : Mod, IGlobalSettings<Settings>
    {
        public static int gradientIncreaseModifier = 1;
        public static Color[] gradients = new Color[] {
            new Color(000, 255, 000),
            new Color(000, 255, 000),
            new Color(000, 255, 000),
            new Color(000, 255, 000),
            new Color(125, 125, 000),
            new Color(125, 125, 000),
            new Color(125, 125, 000),
            new Color(125, 125, 000),
            new Color(255, 000, 000),
        };

        public static string[] goodRNGMessages = new string[] {
            "Pog Champ RNG",
            //"WOW! *Wojak pointing meme* Good RNG!",
            //"Pedro Moment",
            //"*clicks tongue* nice",
            "horse Pog",
            ":horse:",
            ":buhflipexplode:",
            //"Crazy Aura"
        };

        private static RngCountersMod _instance;
        public static Settings GS { get; set; } = new Settings();
        private LayoutRoot layout;


        internal static RngCountersMod Instance
        {
            get
            {
                if (_instance == null)
                {
                    throw new InvalidOperationException($"An instance of {nameof(RngCountersMod)} was never constructed");
                }
                return _instance;
            }
        }

        public override string GetVersion() => "1.2.0";

        public RngCountersMod() : base("RngCounters")
        {
            _instance = this;
        }

        public override List<(string, string)> GetPreloadNames()
        {
            return new List<(string, string)> {
                ("Dream_Final_Boss", "Boss Control/white_solid"),
                ("Dream_Final_Boss", "Boss Control/Boss Title")
            };
        }

        public override void Initialize(Dictionary<string, Dictionary<string, GameObject>> preloadedObjects)
        {
            Log("Initializing");

            On.GameManager.OnNextLevelReady += onSceneChange;
            FullScreenTitleDrop.InitializePrefabs(preloadedObjects);

            Log("Initialized");
        }

        public void Unload()
        {
            On.GameManager.OnNextLevelReady -= onSceneChange;

            if (layout != null)
            {
                layout.Destroy();
                layout = null;
            }
        }

        private static string _initialText = "";
        private static string _name = "RngTextbox";
        private static Vector3 _location = new Vector3(0,0,1);
        private static GameObject rngCounter;
        private static TextObject uiRngCounter;
        private static int rngCounterNumber = 0;


        private void AddTextBox()
        {
            if (layout != null)
            {
                layout.Destroy();
                layout = null;
            }

            if (GS.ArchorToArena)
            {
                var nameObject = new GameObject(_name);

                nameObject.transform.position = _location + Vector3.up * 1.25f;
                // nameObject.transform.SetParent(playerContainer.transform);
                nameObject.transform.localScale = new Vector3(0.25f, 0.25f, nameObject.transform.localScale.z);

                nameObject.AddComponent<KeepWorldScalePositive>();

                // Add a TextMeshPro component to it, so we can render text
                var textMeshObject = nameObject.AddComponent<TextMeshPro>();
                textMeshObject.text = _initialText + rngCounterNumber;
                textMeshObject.alignment = TextAlignmentOptions.Center;
                // textMeshObject.font = font;
                textMeshObject.fontSize = 22;
                textMeshObject.outlineWidth = 0.2f;
                textMeshObject.outlineColor = Color.black;
                if (GS.ColorGradient)
                {
                    textMeshObject.color = gradients[0];
                }
                else
                {
                    textMeshObject.color = Color.white;
                }

                rngCounter = nameObject;
                uiRngCounter = null;
            } else
            {
                rngCounter = null;
                layout = new(true, "RNG Counter layout");


                uiRngCounter = new TextObject(layout)
                {
                    HorizontalAlignment = HorizontalAlignment.Right,
                    VerticalAlignment = VerticalAlignment.Bottom,
                    FontSize = 22,
                    Font = UI.TrajanBold,
                    Text = _initialText + rngCounterNumber
                };

                if (GS.ColorGradient)
                {
                    uiRngCounter.ContentColor = gradients[0];
                }
                else
                {
                    uiRngCounter.ContentColor = Color.white;
                }
            }
        }

        private static void UpdateText()
        {
            rngCounterNumber += 1;
            if (rngCounter != null)
            {
                var tmo = rngCounter.GetComponent<TextMeshPro>();
                tmo.text = _initialText + rngCounterNumber;
                if (GS.ColorGradient)
                {
                    tmo.color = gradients[Math.Min(8, (int)(rngCounterNumber / gradientIncreaseModifier))];
                }
            }

            if (uiRngCounter != null)
            {
                uiRngCounter.Text = _initialText + rngCounterNumber;
                if (GS.ColorGradient)
                {
                    uiRngCounter.ContentColor = gradients[Math.Min(8, (int)(rngCounterNumber / gradientIncreaseModifier))];
                }
            }
        }

        private void onSceneChange(On.GameManager.orig_OnNextLevelReady orig, GameManager self)
        {
            orig(self);

            if (!GS.Enabled)
            {
                return;
            }

            if (uiRngCounter != null)
            {
                uiRngCounter.Text = "";
            }

            // Nosk
            if (self.sceneName == "Deepnest_32")
            {
                rngCounterNumber = 0;
                _initialText = "Celling Jumps: ";
                _location = new(96f, 2f, -5);
                AddTextBox();

                var roofJumpAntic = GameObject.Find("Mimic Spider").LocateMyFSM("Mimic Spider").GetState("Roof Drop");
                roofJumpAntic.AddCustomAction(() => {
                    UpdateText();
                });

                var gwn = GameObject.Find("Battle Scene").LocateMyFSM("Battle Scene");

                if (GS.GoodRNGMessage)
                {
                    FullScreenTitleDrop.SetupTitleUp(
                        gwn, goodRNGMessages[UnityEngine.Random.Range(0, goodRNGMessages.Length)], "Set Activation", "Wait",
                        1.25f, 1.25f, 1f, 1f,
                        Color.black, Color.green,
                        "BOSS DEATH",
                        () => { return rngCounterNumber <= 4; });
                }
            }

            // Elder Hu
            if (self.sceneName == "Fungus2_32")
            {
                gradientIncreaseModifier = 2;
                rngCounterNumber = 0;
                _initialText = "Pancakes: ";
                _location = new(52f, 1f, -5);
                AddTextBox();

                On.HutongGames.PlayMaker.Actions.Wait.OnEnter += IncrementCounterForElderHu;

                var gwn = GameObject.Find("Ghost Warrior NPC").LocateMyFSM("Appear");

                if (GS.GoodRNGMessage)
                {
                    FullScreenTitleDrop.SetupTitleUp(
                        gwn, goodRNGMessages[UnityEngine.Random.Range(0, goodRNGMessages.Length)], "Reappear", "",
                        1.25f, 1.25f, 1f, 1f,
                        Color.black, Color.green,
                        "FINISHED",
                        () => { return rngCounterNumber <= 4; },
                        "");
                }
            } else
            {
                On.HutongGames.PlayMaker.Actions.Wait.OnEnter -= IncrementCounterForElderHu;
            }


            if (self.sceneName == "Fungus1_35")
            {
                rngCounterNumber = -1;
                _initialText = "Teleports: ";
                _location = new(50f, 1f, -5);
                AddTextBox();

                On.HutongGames.PlayMaker.Actions.ActivateGameObject.OnEnter += IncrementCounterForNoEyes;

                var gwn = GameObject.Find("Ghost Warrior NPC").LocateMyFSM("Appear");

                if (GS.GoodRNGMessage)
                {
                    FullScreenTitleDrop.SetupTitleUp(
                        gwn, goodRNGMessages[UnityEngine.Random.Range(0, goodRNGMessages.Length)], "Reappear", "",
                        1.25f, 1.25f, 1f, 1f,
                        Color.black, Color.green,
                        "FINISHED",
                        () => { return rngCounterNumber <= 4; },
                        "");
                }
            } else
            {
                On.HutongGames.PlayMaker.Actions.ActivateGameObject.OnEnter -= IncrementCounterForNoEyes;
            }
        }

        private void IncrementCounterForElderHu(On.HutongGames.PlayMaker.Actions.Wait.orig_OnEnter orig, HutongGames.PlayMaker.Actions.Wait self)
        {
            try
            {
                if (self.Fsm.ActiveStateName.Contains("M 3"))
                {
                    UpdateText();
                }
            }
            catch (Exception err)
            {
            }
            orig(self);
        }

        private void IncrementCounterForNoEyes(On.HutongGames.PlayMaker.Actions.ActivateGameObject.orig_OnEnter orig, HutongGames.PlayMaker.Actions.ActivateGameObject self)
        {
            try
            {
                if (self.Fsm.Name.Contains("Movement") && self.Fsm.GameObject.name.ToLower().Contains("warrior no eyes") && self.gameObject.GameObject.Name == "Warp")
                {
                    Log($"Inside no eyes movement {self.gameObject.GameObject.Name}");
                    UpdateText();
                }
            }
            catch (Exception err)
            {
            }
            orig(self);
        }

        public void OnLoadGlobal(Settings s)
        {
            GS = s;
        }

        public Settings OnSaveGlobal()
        {
            return GS;
        }
    }
}
