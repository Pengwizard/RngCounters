using MagicUI.Core;
using Modding;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static Mono.Security.X509.X520;
using Satchel;
using System.Linq.Expressions;
using HutongGames.PlayMaker.Actions;
using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;

namespace RngCounters
{
    public class RngCountersMod : Mod
    {
        private static RngCountersMod _instance;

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

        public override string GetVersion() => GetType().Assembly.GetName().Version.ToString();

        public RngCountersMod() : base("RngCounters")
        {
            _instance = this;
        }

        public override void Initialize()
        {
            Log("Initializing");

            On.GameManager.OnNextLevelReady += onSceneChange;


            Log("Initialized");
        }

        private static string _initialText = "";
        private static string _name = "RngTextbox";
        private static Vector3 _location = new Vector3(0,0,1);
        private static GameObject rngCounter;
        private static int rngCounterNumber = 0;

        private void AddTextBox()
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

            rngCounter = nameObject;
        }

        private static void UpdateText()
        {
            var tmo = rngCounter.GetComponent<TextMeshPro>();
            rngCounterNumber += 1;
            tmo.text = _initialText + rngCounterNumber;
        }

        private void onSceneChange(On.GameManager.orig_OnNextLevelReady orig, GameManager self)
        {
            orig(self);

            if (self.sceneName == "Deepnest_32")
            {
                rngCounterNumber = 0;
                _initialText = "Times went into celling: ";
                _location = new(96f, 5.25f, -5);
                AddTextBox();

                var roofJumpAntic = GameObject.Find("Mimic Spider").LocateMyFSM("Mimic Spider").GetState("RS Jump Antic");
                roofJumpAntic.AddCustomAction(() => {
                    UpdateText();
                });
            }

            if (self.sceneName == "Fungus2_32")
            {
                rngCounterNumber = 0;
                _initialText = "Times Pancaked: ";
                _location = new(52f, 1f, -5);
                AddTextBox();

                On.HutongGames.PlayMaker.Actions.StopParticleEmitter.OnEnter += IncrementCounterForElderHu;
            } else
            {
                On.HutongGames.PlayMaker.Actions.StopParticleEmitter.OnEnter -= IncrementCounterForElderHu;
            }
        }

        private void IncrementCounterForElderHu(On.HutongGames.PlayMaker.Actions.StopParticleEmitter.orig_OnEnter orig, HutongGames.PlayMaker.Actions.StopParticleEmitter self)
        {
            try
            {
                if (self.Fsm.ActiveStateName.Contains("Mega Warp Out"))
                {
                    UpdateText();
                }
            }
            catch (Exception err)
            {
            }
            orig(self);
        }
    }
}
