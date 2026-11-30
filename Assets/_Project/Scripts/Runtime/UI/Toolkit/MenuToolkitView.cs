using MautKaKuva.Controls;
using MautKaKuva.Flow;
using MautKaKuva.Persistence;
using MautKaKuva.Quality;
using MautKaKuva.Vehicles;
using UnityEngine;
using UnityEngine.UIElements;

namespace MautKaKuva.UI.Toolkit
{
    public sealed class MenuToolkitView : MonoBehaviour
    {
        private const string Hidden = "hidden";
        private const string Selected = "swatch-selected";

        [SerializeField] private UIDocument document;
        [SerializeField] private Sprite deathEmblem;
        [SerializeField] private Sprite teamEmblem;
        [SerializeField] private Sprite footballEmblem;
        [SerializeField] private Sprite[] stickerSprites;

        private VisualElement root;
        private ControlPreferences preferences;
        private ICarLookStore lookStore;
        private CarLook look;
        private readonly System.Collections.Generic.List<VisualElement> paintSwatches = new System.Collections.Generic.List<VisualElement>();
        private readonly System.Collections.Generic.List<VisualElement> stickerSwatches = new System.Collections.Generic.List<VisualElement>();
        private readonly System.Collections.Generic.List<Button> settingButtons = new System.Collections.Generic.List<Button>();

        private void OnEnable()
        {
            Time.timeScale = 1f;
            GraphicsQuality.Apply();
            root = document.rootVisualElement;
            preferences = ControlPreferences.Load();
            lookStore = new PlayerPrefsCarLookStore();
            BindEmblems();
            BindMainButtons();
            BuildGarage();
            BuildSettings();
            BindDialogs();
            RefreshCoins();
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                HandleBack();
            }
        }

        private void HandleBack()
        {
            if (IsShown("quit-screen"))
            {
                Show("quit-screen", false);
            }
            else if (IsShown("garage-screen"))
            {
                Show("garage-screen", false);
            }
            else if (IsShown("settings-screen"))
            {
                Show("settings-screen", false);
            }
            else
            {
                Show("quit-screen", true);
            }
        }

        private void BindEmblems()
        {
            SetEmblem("emblem-death", deathEmblem);
            SetEmblem("emblem-team", teamEmblem);
            SetEmblem("emblem-football", footballEmblem);
        }

        private void SetEmblem(string name, Sprite sprite)
        {
            if (sprite != null)
            {
                root.Q<VisualElement>(name).style.backgroundImage = new StyleBackground(sprite);
            }
        }

        private void BindMainButtons()
        {
            root.Q<Button>("card-death").clicked += () => SceneLoader.Load(SceneNames.Gameplay);
            root.Q<Button>("card-team").clicked += () => SceneLoader.Load(SceneNames.TeamBattle);
            root.Q<Button>("card-football").clicked += () => SceneLoader.Load(SceneNames.Football);
            root.Q<Button>("btn-garage").clicked += () => SceneLoader.Load(SceneNames.Garage);
            root.Q<Button>("btn-settings").clicked += () => Show("settings-screen", true);
            root.Q<Button>("btn-lab").clicked += () => SceneLoader.Load(SceneNames.VehicleLab);
            root.Q<Button>("btn-exit").clicked += () => Show("quit-screen", true);
        }

        private void BindDialogs()
        {
            root.Q<Button>("garage-done").clicked += () => Show("garage-screen", false);
            root.Q<Button>("settings-done").clicked += () => Show("settings-screen", false);
            root.Q<Button>("quit-no").clicked += () => Show("quit-screen", false);
            root.Q<Button>("quit-yes").clicked += Application.Quit;
        }

        private void RefreshCoins()
        {
            root.Q<Label>("coins").text = "COINS  " + new PlayerPrefsVehicleInventory().Coins;
        }

        private bool IsShown(string screen)
        {
            return !root.Q<VisualElement>(screen).ClassListContains(Hidden);
        }

        private void Show(string screen, bool visible)
        {
            VisualElement element = root.Q<VisualElement>(screen);
            element.EnableInClassList(Hidden, !visible);
        }

        private void OpenGarage()
        {
            look = lookStore.Load();
            RefreshGarage();
            Show("garage-screen", true);
        }

        private void BuildGarage()
        {
            VisualElement paint = root.Q<VisualElement>("paint-grid");
            VisualElement stickers = root.Q<VisualElement>("sticker-row");

            for (int i = 0; i < CarPalette.Colors.Length; i++)
            {
                int index = i;
                Button swatch = MakeSwatch(CarPalette.Colors[i]);
                swatch.clicked += () => PickColor(index);
                paint.Add(swatch);
                paintSwatches.Add(swatch);
            }

            for (int i = 0; i < CarPalette.StickerCount; i++)
            {
                int index = i;
                Button swatch = MakeSwatch(Color.clear);
                swatch.AddToClassList("sticker-swatch");

                if (i == 0)
                {
                    swatch.text = "NONE";
                }
                else if (i - 1 < stickerSprites.Length)
                {
                    swatch.style.backgroundImage = new StyleBackground(stickerSprites[i - 1]);
                }

                swatch.clicked += () => PickSticker(index);
                stickers.Add(swatch);
                stickerSwatches.Add(swatch);
            }
        }

        private static Button MakeSwatch(Color color)
        {
            Button swatch = new Button();
            swatch.AddToClassList("swatch");

            if (color.a > 0f)
            {
                swatch.style.backgroundColor = color;
            }

            return swatch;
        }

        private void PickColor(int index)
        {
            look = look.WithColor(index);
            SaveLook();
        }

        private void PickSticker(int index)
        {
            look = look.WithSticker(index);
            SaveLook();
        }

        private void SaveLook()
        {
            lookStore.Save(look);
            RefreshGarage();
        }

        private void RefreshGarage()
        {
            root.Q<VisualElement>("preview-body").style.backgroundColor = look.Color;
            VisualElement sticker = root.Q<VisualElement>("preview-sticker");
            bool hasSticker = look.StickerIndex > 0 && look.StickerIndex <= stickerSprites.Length;
            sticker.style.display = hasSticker ? DisplayStyle.Flex : DisplayStyle.None;

            if (hasSticker)
            {
                sticker.style.backgroundImage = new StyleBackground(stickerSprites[look.StickerIndex - 1]);
            }

            for (int i = 0; i < paintSwatches.Count; i++)
            {
                paintSwatches[i].EnableInClassList(Selected, i == look.ColorIndex);
            }

            for (int i = 0; i < stickerSwatches.Count; i++)
            {
                stickerSwatches[i].EnableInClassList(Selected, i == look.StickerIndex);
            }
        }

        private void BuildSettings()
        {
            VisualElement list = root.Q<VisualElement>("settings-list");
            AddSetting(list, preferences.CycleMode);
            AddSetting(list, preferences.CycleAssist);
            AddSetting(list, preferences.ToggleAimAssist);
            AddSetting(list, preferences.ToggleLeftHanded);
            AddSetting(list, preferences.ToggleHaptics);
            AddSetting(list, GraphicsQuality.Cycle);
            RefreshSettings();
        }

        private void AddSetting(VisualElement list, System.Action action)
        {
            Button button = new Button();
            button.AddToClassList("setting");
            button.clicked += () =>
            {
                action();
                RefreshSettings();
            };
            list.Add(button);
            settingButtons.Add(button);
        }

        private void RefreshSettings()
        {
            settingButtons[0].text = "STEERING: " + (preferences.Mode == SteeringMode.Tank ? "STICK LEFT / RIGHT" : "POINT TO DRIVE");
            settingButtons[1].text = "HANDLING: " + AssistName(preferences.AssistLevel);
            settingButtons[2].text = "AIM ASSIST: " + OnOff(preferences.AimAssist);
            settingButtons[3].text = "LEFT HANDED: " + OnOff(preferences.LeftHanded);
            settingButtons[4].text = "VIBRATION: " + OnOff(preferences.HapticsEnabled);
            settingButtons[5].text = "GRAPHICS: " + GraphicsQuality.Label();
        }

        private static string OnOff(bool value)
        {
            return value ? "ON" : "OFF";
        }

        private static string AssistName(int level)
        {
            return level == 0 ? "SIMULATION" : (level == 1 ? "BALANCED" : "ARCADE");
        }
    }
}
