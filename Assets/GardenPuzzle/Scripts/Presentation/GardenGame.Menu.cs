using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace GardenPuzzle.Presentation
{
    public sealed partial class GardenGame
    {
        private const string MenuSaveKey = "GardenPuzzle.MenuV1";
        [Serializable]
        private sealed class MenuPreferences
        {
            public bool plantNames = true, celebrations = true, clickToPlant = true;
            public bool muted;
            public int master = 100, effects = 100, dragThreshold = 6, fps = 60;
            public int displayMode = 2;
        }
        private MenuPreferences preferences = new MenuPreferences();
        private VisualElement menuPage;
        private Action paperBack;

        private void LoadMenuPreferences()
        {
            var saved = PlayerPrefs.GetString(MenuSaveKey, "");
            if(!string.IsNullOrEmpty(saved))
            {
                try { preferences = JsonUtility.FromJson<MenuPreferences>(saved) ?? new MenuPreferences(); }
                catch(ArgumentException) { preferences = new MenuPreferences(); }
            }
            preferences.master = Mathf.Clamp(preferences.master, 0, 100);
            preferences.effects = Mathf.Clamp(preferences.effects, 0, 100);
            preferences.dragThreshold = Mathf.Clamp(preferences.dragThreshold, 3, 20);
            preferences.displayMode = Mathf.Clamp(preferences.displayMode, 0, 2);
            if(preferences.fps != 30 && preferences.fps != 60 && preferences.fps != 120)preferences.fps = 60;
            preferences.muted = sounds.Muted;
            ApplyMenuPreferences(!string.IsNullOrEmpty(saved));
        }

        private void ApplyMenuPreferences(bool applyDisplay)
        {
            if(sounds.Muted != preferences.muted)sounds.ToggleMute();
            sounds.SetVolume(preferences.master / 100f, preferences.effects / 100f);
            Application.targetFrameRate = preferences.fps;
#if !UNITY_EDITOR
            QualitySettings.vSyncCount = 0;
            if(applyDisplay)
                Screen.fullScreenMode = preferences.displayMode == 0 ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;
#endif
        }

        private void OpenPaperMenu()
        {
            CancelDrag();
            root.Q("paper-menu")?.RemoveFromHierarchy();
            modalOpen = true;
            var viewport = root.Q(className: "game-viewport");
            if(viewport != null)viewport.style.display = DisplayStyle.None;
            var backdrop = Box("garden-menu-backdrop");backdrop.name = "paper-menu";root.Add(backdrop);
            backdrop.Add(new GardenPaperArt());
            var stage = Box("garden-menu-stage");backdrop.Add(stage);
            backdrop.RegisterCallback<GeometryChangedEvent>(_ => FitMenu(backdrop, stage));
            FitMenu(backdrop, stage);
            stage.Add(new GardenMenuArt());
            menuPage = Box("garden-menu-page");stage.Add(menuPage);
            ShowMenuHome();
        }

        private static void FitMenu(VisualElement backdrop, VisualElement stage)
        {
            float width = backdrop.contentRect.width, height = backdrop.contentRect.height;
            if(width <= 0 || height <= 0)return;
            float scale = Mathf.Min(width / 1440f, height / 900f);
            stage.style.scale = new Scale(new Vector3(scale, scale, 1));
            stage.style.left = (width - 1440f) / 2;
            stage.style.top = (height - 900f) / 2;
        }

        private static Button PaperButton(string label, Action action, string name = null)
        {
            var button = Button(label, action, "paper-button");button.name = name;
            return button;
        }

        private void ShowMenuHome()
        {
            var props=menuPage.parent.Q<GardenMenuArt>();if(props!=null)props.style.display=DisplayStyle.Flex;
            menuPage.Clear();paperBack = ClosePaperMenu;
            var home = Box("menu-home");menuPage.Add(home);
            home.Add(Text("is this spot", "garden-title-intro"));
            home.Add(Text("planted?", "garden-title"));
            var underline = Box("title-underline");home.Add(underline);
            home.Add(Text("Mỗi người bạn, một góc vườn.", "garden-tagline"));
            var play = PaperButton("Vào vườn", () => OpenChapterMap(), "resume");play.AddToClassList("mint");home.Add(play);
            home.Add(PaperButton("Giới thiệu", ShowGardenCredits, "menu-credits"));
            home.Add(PaperButton("Cài đặt", () => ShowGardenSettings(), "menu-settings"));
            home.Add(PaperButton("Thoát", QuitGarden, "menu-exit"));
            var help = PaperButton("Cách chơi  ↗", ShowMenuHelp, "menu-help");help.AddToClassList("paper-link");menuPage.Add(help);
            play.Focus();
        }

        private void ClosePaperMenu() { paperBack = null;modalOpen = false;Refresh(); }

        private VisualElement PaperSheet(string title, Action backAction = null)
        {
            menuPage.Clear();paperBack = backAction ?? ShowMenuHome;root.Focus();
            var back = PaperButton("↑", paperBack, "menu-back");back.AddToClassList("paper-back");back.tooltip = "Về menu · Esc";menuPage.Add(back);
            var sheet = Box("settings-sheet");menuPage.Add(sheet);
            var spine = Box("settings-spine");sheet.Add(spine);
            for(int i = 0;i < 3;i++) {var stitch = Box("settings-stitch");stitch.style.top = 145 + i * 133;sheet.Add(stitch);}
            if(!string.IsNullOrEmpty(title))sheet.Add(Text(title, "paper-heading"));
            return sheet;
        }

        private void ShowMenuHelp()
        {
            var sheet = PaperSheet("Một chỗ vừa ý cho mọi cây");sheet.AddToClassList("paper-help");
            sheet.Add(Text("01   Chọn một người bạn", "help-heading"));
            sheet.Add(Text("Nhấp cây để đọc tính cách và những mong muốn của bạn ấy.", "paper-copy"));
            sheet.Add(Text("02   Tìm một góc vườn", "help-heading"));
            sheet.Add(Text("Kéo cây vào cỏ hoặc đất phân bón. Thả lên cây khác để đổi chỗ; kéo về khay để gỡ.\nPhân bón và cạnh giun cho 3/3 dinh dưỡng; 8 ô quanh phân bón cho 1/3.\nÔ cỏ thường là 0/3. Đạt hoặc vượt mức cây cần đều được tính.", "paper-copy"));
            sheet.Add(Text("03   Cả vườn cùng vui", "help-heading"));
            sheet.Add(Text("Mỗi yêu cầu đã đạt được 1 điểm. Đạt ít nhất 1/3 để nhận sao bạc và qua màn,\nkhông cần đặt hết cây. Đạt 100% nhận sao vàng Hoàn hảo. Chơi lại để nâng sao!", "paper-copy"));
            AddPaperConfirm("Đã hiểu", ShowMenuHome);
        }

        private void ShowGardenCredits()
        {
            var sheet = PaperSheet("is this spot planted?");
            sheet.Add(Text("MỘT KHU VƯỜN NHỎ. NHỮNG TÍNH CÁCH LỚN.", "credits-kicker"));
            sheet.Add(Text("Một trò chơi xếp cây vào nơi mà ai cũng thấy vừa ý.\nChậm lại một chút, thử một chỗ khác, rồi cùng nhau lớn lên.", "paper-copy"));
            var friends = Box("credits-friends");sheet.Add(friends);
            foreach(var species in new[]{"tulip", "duong", "cuc"})friends.Add(new PlantArt(species, 1){style = {width = 110, height = 130}});
            sheet.Add(Text("Chữ: Caprasimo & Itim · SIL Open Font License\nCảm ơn bạn đã ghé thăm khu vườn.", "paper-copy"));
            AddPaperConfirm("Về menu", ShowMenuHome);
        }

        private void AddPaperConfirm(string label, Action action)
        {
            var confirm = PaperButton(label, action, "settings-confirm");confirm.AddToClassList("paper-confirm");menuPage.Add(confirm);
        }

        private void ShowGardenSettings(MenuPreferences draft = null, int tab = 0)
        {
            if(draft == null) {draft = JsonUtility.FromJson<MenuPreferences>(JsonUtility.ToJson(preferences));draft.muted = sounds.Muted;}
            var sheet = PaperSheet(null);sheet.name = "settings-sheet";
            var tabs = Box("settings-tabs");sheet.Add(tabs);
            var tabNames = new[]{"Trò chơi", "Hình ảnh", "Âm thanh", "Điều khiển"};
            for(int i = 0;i < tabNames.Length;i++)
            {
                int chosen = i;
                var button = PaperButton(tabNames[i], () => ShowGardenSettings(draft, chosen), "settings-tab-" + i);
                button.EnableInClassList("mint", tab == i);tabs.Add(button);
            }
            sheet.Add(Box("settings-rule"));
            var rows = Box("settings-rows");sheet.Add(rows);
            switch(tab)
            {
                case 0:
                    AddSettingToggle(rows, "Hoạt ảnh cây", draft.celebrations, value => draft.celebrations = value, "celebrations");
                    var reset = PaperButton("Xóa tiến trình…", () => ShowResetConfirmation(draft), "reset-progress");
                    reset.AddToClassList("reset-progress");rows.Add(reset);
                    rows.Add(Text("Bố trí đang chơi được giữ khi mở menu.", "settings-note"));
                    break;
                case 1:
                    AddSettingChoice(rows, "Chế độ hiển thị", new List<string>{"Toàn màn hình", "Cửa sổ"}, draft.displayMode == 0 ? 0 : 1,
                        value => draft.displayMode = value == 0 ? 0 : 2, "display-mode");
                    AddSettingChoice(rows, "Giới hạn FPS", new List<string>{"30", "60", "120"}, draft.fps == 30 ? 0 : draft.fps == 120 ? 2 : 1,
                        value => draft.fps = new[]{30, 60, 120}[value], "frame-limit");
                    rows.Add(Text("Giao diện tự co theo kích thước cửa sổ.\nChế độ hiển thị áp dụng trong bản game Windows.", "settings-note"));
                    break;
                case 2:
                    AddSettingSlider(rows, "Âm lượng tổng", draft.master, 0, 100, value => draft.master = value, "master-volume");
                    AddSettingSlider(rows, "Hiệu ứng trồng cây", draft.effects, 0, 100, value => draft.effects = value, "effects-volume");
                    rows.Add(Text(sounds.Muted ? "Âm thanh đang tắt từ thanh công cụ trong vườn." : "Âm thanh nhỏ cho những khoảnh khắc trong vườn.", "settings-note"));
                    var mute = new Toggle("Tắt âm thanh"){value = draft.muted};mute.name = "mute-audio";mute.AddToClassList("paper-mute");
                    mute.RegisterValueChangedCallback(evt => {draft.muted = evt.newValue;});rows.Add(mute);
                    break;
                case 3:
                    AddSettingSlider(rows, "Ngưỡng kéo chuột", draft.dragThreshold, 3, 20, value => draft.dragThreshold = value, "drag-threshold");
                    AddSettingToggle(rows, "Nhấp ô đất để trồng", draft.clickToPlant, value => draft.clickToPlant = value, "click-to-plant");
                    rows.Add(Text("Esc   Quay lại / Hủy kéo\nCtrl + Z   Hoàn tác bước vừa rồi", "settings-note"));
                    break;
            }
            var defaults = PaperButton("Khôi phục mặc định", () => ShowGardenSettings(new MenuPreferences(), tab), "settings-defaults");
            defaults.AddToClassList("paper-defaults");menuPage.Add(defaults);
            AddPaperConfirm("Xác nhận", () =>
            {
                preferences = draft;
                PlayerPrefs.SetString(MenuSaveKey, JsonUtility.ToJson(preferences));PlayerPrefs.Save();
                ApplyMenuPreferences(true);ShowMenuHome();
            });
        }

        private static VisualElement SettingRow(VisualElement parent, string label)
        {
            var row = Box("settings-row");parent.Add(row);row.Add(Text(label, "setting-label"));return row;
        }
        private static void AddSettingToggle(VisualElement parent, string label, bool value, Action<bool> changed, string name)
        {
            var row = SettingRow(parent, label);
            var toggle = new Toggle{value = value, name = name};toggle.AddToClassList("paper-toggle");row.Add(toggle);
            toggle.tooltip = label;toggle.RegisterValueChangedCallback(evt => changed(evt.newValue));
        }
        private static void AddSettingSlider(VisualElement parent, string label, int value, int low, int high, Action<int> changed, string name)
        {
            var row = SettingRow(parent, label);var control = Box("setting-slider-wrap");row.Add(control);
            var slider = new SliderInt(low, high){value = value, name = name};slider.AddToClassList("paper-slider");control.Add(slider);
            var number = Text(value.ToString(), "slider-number");control.Add(number);slider.tooltip = label;
            slider.RegisterValueChangedCallback(evt => {number.text = evt.newValue.ToString();changed(evt.newValue);});
        }
        private static void AddSettingChoice(VisualElement parent, string label, List<string> choices, int selected, Action<int> changed, string name)
        {
            var row = SettingRow(parent, label);
            var choice = new DropdownField(choices, selected){name = name};choice.AddToClassList("paper-choice");row.Add(choice);
            choice.tooltip = label;choice.RegisterValueChangedCallback(_ => changed(choice.index));
        }

        private void ShowResetConfirmation(MenuPreferences draft)
        {
            var sheet = PaperSheet("Bắt đầu lại khu vườn?", () => ShowGardenSettings(draft));
            sheet.Add(Text("Tất cả màn đã mở sẽ bị khóa lại.\nTiến trình hiện tại sẽ bị xóa. Bạn chắc chứ?", "paper-copy"));
            var cancel = PaperButton("Giữ khu vườn", () => ShowGardenSettings(draft), "cancel-reset");sheet.Add(cancel);
            paperBack = () => ShowGardenSettings(draft);
            AddPaperConfirm("Xóa và bắt đầu lại", () =>
            {
                foreach(var level in catalog.levels){PlayerPrefs.DeleteKey(SaveKey+"Score."+level.id);PlayerPrefs.DeleteKey(SaveKey+"ScoreTotal."+level.id);}
                unlocked=0;completedLevels=0;PlayerPrefs.SetInt(SaveKey+"Completed",0);LoadLevel(0);OpenPaperMenu();
            });
        }

        private void QuitGarden()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
