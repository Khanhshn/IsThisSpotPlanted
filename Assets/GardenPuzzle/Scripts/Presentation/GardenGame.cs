using System;
using System.Collections.Generic;
using GardenPuzzle.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace GardenPuzzle.Presentation
{
    [RequireComponent(typeof(UIDocument))]
    public sealed partial class GardenGame : MonoBehaviour
    {
        // The redesigned campaign keeps its progress separate from the original eight-level prototype.
        private const string SaveKey = "GardenPuzzle.ProgressV2.";
        private const float Pitch = 150f;
        private LevelCatalog catalog;
        private GardenState state;
        private VisualElement root, inspector, tray, rightTray, ghost;
        private PlantArt draggedArt, draggedPassenger;
        private string droppedPlant;
        private readonly HashSet<string> unhappyReactions = new HashSet<string>();
        private readonly Dictionary<Cell, VisualElement> cells = new Dictionary<Cell, VisualElement>();
        private readonly List<KeyValuePair<string, VisualElement>> plantElements = new List<KeyValuePair<string, VisualElement>>();
        private int levelIndex, unlocked, completedLevels, pointerId;
        private string selected, dragId, targetPlant, layer = "Tất cả";
        private Vector2 dragStart;
        private bool moving, modalOpen;
        private GardenSounds sounds;
        private readonly HashSet<string> happyPlants = new HashSet<string>();
        private readonly HashSet<string> celebratingPlants = new HashSet<string>();
#if UNITY_EDITOR
        public GardenState ValidationState => state;
        public int ValidationLevelIndex => levelIndex;
        public void ValidationLoadLevel(int index) => LoadLevel(index);
        public void ValidationLoadScenario(LevelData level)
        {
            CancelDrag();happyPlants.Clear();celebratingPlants.Clear();state=new GardenState(level);
            selected=level.plants[0].id;targetPlant=null;layer="Tất cả";modalOpen=false;Refresh();
        }
#endif

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Bootstrap()
        {
            if (FindAnyObjectByType<GardenGame>() != null) return;
            var host = new GameObject("Garden Puzzle");
            var document = host.AddComponent<UIDocument>();
            var panel = Resources.Load<PanelSettings>("Garden/GardenPanel");
            if (panel == null)
            {
                panel = ScriptableObject.CreateInstance<PanelSettings>();
                panel.scaleMode = PanelScaleMode.ScaleWithScreenSize;
                panel.referenceResolution = new Vector2Int(1440, 900);
                panel.screenMatchMode = PanelScreenMatchMode.MatchWidthOrHeight;
                panel.match = 1f;
                panel.themeStyleSheet = Resources.Load<ThemeStyleSheet>("Garden/DefaultTheme");
            }
            document.panelSettings = panel;
            host.AddComponent<GardenGame>();
        }

        private void OnEnable()
        {
            var data = Resources.Load<TextAsset>("Garden/Levels");
            if (data == null) throw new InvalidOperationException("Garden/Levels.json is missing.");
            catalog = JsonUtility.FromJson<LevelCatalog>(data.text);
            if(catalog==null)throw new InvalidOperationException("The level catalog is empty.");
            catalog.Validate();
            sounds = GetComponent<GardenSounds>();
            if (sounds == null) sounds = gameObject.AddComponent<GardenSounds>();
            var document = GetComponent<UIDocument>();
            document.panelSettings.screenMatchMode = PanelScreenMatchMode.MatchWidthOrHeight;
            document.panelSettings.match = 1f;
            root = document.rootVisualElement;
            root.style.flexGrow = 1;
            root.focusable = true;
            root.style.unityFontDefinition = FontDefinition.FromFont(Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"));
            var stylesheet = Resources.Load<StyleSheet>("Garden/Garden");
            if (stylesheet == null) throw new InvalidOperationException("Garden stylesheet is missing.");
            if (!root.styleSheets.Contains(stylesheet)) root.styleSheets.Add(stylesheet);
            var menuStyles = Resources.Load<StyleSheet>("Garden/Menu");
            if(menuStyles != null && !root.styleSheets.Contains(menuStyles))root.styleSheets.Add(menuStyles);
            var gameplayStyles = Resources.Load<StyleSheet>("Garden/Gameplay");
            if(gameplayStyles == null)throw new InvalidOperationException("Garden gameplay styles are missing.");
            if(!root.styleSheets.Contains(gameplayStyles))root.styleSheets.Add(gameplayStyles);
            root.RegisterCallback<PointerMoveEvent>(PointerMove);
            root.RegisterCallback<PointerUpEvent>(PointerUp);
            root.RegisterCallback<PointerCaptureOutEvent>(CaptureOut);
            root.RegisterCallback<KeyDownEvent>(KeyDown);
            completedLevels=Mathf.Clamp(PlayerPrefs.GetInt(SaveKey+"Completed",0),0,catalog.levels.Length);
            unlocked=Mathf.Min(completedLevels,catalog.levels.Length-1);
            LoadMenuPreferences();
            LoadLevel(Mathf.Clamp(PlayerPrefs.GetInt(SaveKey + "LastLevel", 0), 0, unlocked));
            ShowMenu();
        }

        private void OnDisable()
        {
            if (root == null) return;
            CancelDrag();
            root.UnregisterCallback<PointerMoveEvent>(PointerMove);
            root.UnregisterCallback<PointerUpEvent>(PointerUp);
            root.UnregisterCallback<PointerCaptureOutEvent>(CaptureOut);
            root.UnregisterCallback<KeyDownEvent>(KeyDown);
            root.Clear();
        }

        private static VisualElement Box(string css)
        {
            var element = new VisualElement();element.AddToClassList(css);return element;
        }
        private static Label Text(string text,string css = null)
        {
            var label = new Label(text);if(css != null) label.AddToClassList(css);return label;
        }
        private static Button Button(string text,Action action,string css = "button")
        {
            var button = new Button(action) { text = text };button.AddToClassList(css);return button;
        }
        private void LoadLevel(int index)
        {
            CancelDrag();happyPlants.Clear();celebratingPlants.Clear();levelIndex = index;state = new GardenState(catalog.levels[index]);
            selected = state.Level.plants[0].id;targetPlant = null;layer = "Tất cả";modalOpen = false;
            PlayerPrefs.SetInt(SaveKey + "LastLevel", index);PlayerPrefs.Save();Refresh();
        }
        private void Refresh()
        {
            CancelDrag();
            celebratingPlants.Clear();unhappyReactions.Clear();
            foreach (var plant in state.Level.plants)
            {
                bool happy = Mood(plant) == 1;
                if(!happy && state.Positions.ContainsKey(plant.id) && (happyPlants.Contains(plant.id) || droppedPlant == plant.id))unhappyReactions.Add(plant.id);
                if (happy && !happyPlants.Contains(plant.id)) celebratingPlants.Add(plant.id);
                if (happy) happyPlants.Add(plant.id); else happyPlants.Remove(plant.id);
            }
            root.Clear();cells.Clear();plantElements.Clear();
            BuildGardenStage();
            droppedPlant = null;
        }

        private void Undo()
        {
            CancelDrag();
            if(state.Undo())Refresh();
        }

        private void BuildBoard(VisualElement parent,bool pond)
        {
            var level=state.Level;
            var grid=Box("board");grid.style.width=level.width*Pitch+32;grid.style.height=level.height*Pitch+32;grid.style.flexShrink=0;parent.Add(grid);
            if(!pond)
            {
                grid.Add(new GardenBedArt{name="garden-frame"});
                var lawn=Box("garden-lawn");lawn.pickingMode=PickingMode.Ignore;
                lawn.style.backgroundImage=Resources.Load<Texture2D>("Garden/Art/GrassLawn-v3");grid.Add(lawn);
            }
            foreach(var at in level.sun) grid.Add(new GardenLightArt(level.sun, at, Pitch, false));
            foreach(var at in level.shade) grid.Add(new GardenLightArt(level.shade, at, Pitch, true));
            for(int y=0;y<level.height;y++) for(int x=0;x<level.width;x++)
            {
                var coordinate=new Cell(x,y);var slot=Box("cell");cells.Add(coordinate,slot);grid.Add(slot);
                slot.AddToClassList("soil-"+((x+y)%4));
                slot.name="cell-"+x+"-"+y;
                // Explicit positions keep the logical grid independent of Yoga's wrapping and border rounding.
                slot.style.position=Position.Absolute;slot.style.marginLeft=0;slot.style.marginRight=0;
                slot.style.marginTop=0;slot.style.marginBottom=0;
                slot.style.left=24+x*Pitch;slot.style.top=24+y*Pitch;
                slot.style.width=Pitch-16;slot.style.height=Pitch-16;
                bool water=level.IsWater(coordinate),fertilizer=LevelData.Has(level.fertilizer,coordinate);
                slot.tooltip=water?"Ô nước":coordinate+" · Dinh dưỡng "+GardenRules.NutritionAt(level,coordinate)+"/3";
                if(water)
                {
                    slot.Add(new GardenWaterArt(level,coordinate,pond));
                    var landing=Box("water-drop-cue");landing.pickingMode=PickingMode.Ignore;slot.Add(landing);
                }
                else if(level.IsPlantable(coordinate))
                {
                    slot.Add(new GardenPlotArt(fertilizer ? "fertilizer" : "soil"));
                }
                slot.EnableInClassList("fertilizer",fertilizer);
                bool sun=LevelData.Has(level.sun,coordinate),shade=LevelData.Has(level.shade,coordinate);
                slot.EnableInClassList("sun",sun);
                slot.EnableInClassList("shade",shade);
                if(sun||shade)
                {
                    var cue=Box("light-drop-cue");
                    cue.pickingMode=PickingMode.Ignore;
                    slot.Add(cue);
                }
                if(water) slot.AddToClassList("water");
                if(!water&&!level.IsPlantable(coordinate))
                {
                    slot.AddToClassList("rocks");slot.Add(new GardenRockArt());
                    continue;
                }
                slot.EnableInClassList("layer",LayerContains(coordinate));
                var occupant=state.At(coordinate);
                var pad=state.PadAt(coordinate);
                if(pad!=null)
                {
                    var baseArt=CreateBoardPlant(level.FindPlant(pad),132,132);
                    baseArt.AddToClassList("floating-pad");slot.Add(baseArt);
                    var handle=Box("pad-handle");handle.name="pad-handle-"+pad;
                    if(occupant==null)handle.AddToClassList("empty-pad");
                    handle.tooltip="Kéo mép dưới lá lily để mang theo cây phía trên";
                    handle.RegisterCallback<PointerDownEvent>(evt=>BeginDrag(evt,pad));
                    slot.Add(handle);plantElements.Add(new KeyValuePair<string,VisualElement>(pad,handle));
                }
                if(occupant!=null)
                {
                    var plant=level.FindPlant(occupant);
                    slot.EnableInClassList("selected",selected==occupant);slot.EnableInClassList("target",targetPlant==occupant);
                    float size=pad==null?132:110;
                    var art=CreateBoardPlant(plant,size,size);
                    if(pad!=null)art.AddToClassList("pad-passenger");
                    slot.Add(art);
                    if(pad!=null)slot.Q("pad-handle-"+pad).BringToFront();
                    string id=occupant;slot.RegisterCallback<PointerDownEvent>(evt=>BeginDrag(evt,id));
                    plantElements.Add(new KeyValuePair<string,VisualElement>(plant.id,pad==null?slot:art));
                }
                else
                {
                    slot.RegisterCallback<ClickEvent>(evt=>{if(preferences.clickToPlant&&!modalOpen&&selected!=null&&state.Place(selected,coordinate)){sounds.Place();droppedPlant=selected;Refresh();}});
                }
            }
            if(level.worms.Length>0)
            {
                var worm=new WormArt(level,Pitch);worm.style.position=Position.Absolute;worm.style.left=16;worm.style.top=16;
                worm.style.width=level.width*Pitch;worm.style.height=level.height*Pitch;grid.Add(worm);
            }
        }
        private PlantArt CreateBoardPlant(PlantData plant,float width,float height)
        {
            var art=new PlantArt(plant.species,Mood(plant),!plant.IsPad && preferences.celebrations && celebratingPlants.Contains(plant.id),preferences.celebrations)
            {name="board-art-"+plant.id,style={width=width,height=height,marginBottom=7}};
            if(!plant.IsPad && unhappyReactions.Contains(plant.id))art.React(false);
            art.Wear(plant.accessory);
            return art;
        }
        private int Mood(PlantData plant) => !state.Positions.ContainsKey(plant.id)?0:GardenRules.PlantHappy(state.Level,state.Positions,plant)?1:-1;
        private bool LayerContains(Cell cell)
        {
            switch(layer)
            {
                case "Ẩm":return GardenRules.Near(state.Level.water,cell,1);
                case "Nắng":return LevelData.Has(state.Level.sun,cell);
                case "Bóng mát":return LevelData.Has(state.Level.shade,cell);
                case "Giun":return GardenRules.TouchesWorm(state.Level,cell);
                case "Dinh dưỡng":return GardenRules.NutritionAt(state.Level,cell)>0;
                case "Mùi":return GardenRules.Near(state.Level.fertilizer,cell,2);
                default:return false;
            }
        }
        private void BuildInspector()
        {
            inspector.Clear();var plant=state.Level.FindPlant(selected);
            if(plant==null)return;
            var top=Box("inspector-top");inspector.Add(top);
            var name=Text(plant.name,"plant-name");
            if(!string.IsNullOrEmpty(plant.accessory))name.AddToClassList("accessory-name");
            top.Add(name);
            BuildNutritionMeter(top,plant);
            inspector.Add(Text("“"+plant.quote+"”","quote"));
            var requests=new ScrollView(ScrollViewMode.Vertical);requests.AddToClassList("requests");inspector.Add(requests);
            if(plant.rules.Length==0)requests.Add(Text("Tớ ở đâu cũng được. Chỉ cần được trồng thôi!","requirement"));
            foreach(var rule in plant.rules)
            {
                var result=GardenRules.Evaluate(state.Level,state.Positions,plant.id,rule);
                var status=result==RequirementStatus.Satisfied?"✓":result==RequirementStatus.Unsatisfied?"!":"○";
                var row=Button(status+"  "+GardenCopy.Requirement(state.Level,rule),()=>
                {layer=GardenCopy.LayerFor(rule);targetPlant=rule.target;Refresh();},"requirement");
                row.tooltip=result==RequirementStatus.Satisfied?"Đã đạt":result==RequirementStatus.Unsatisfied?"Chưa đạt":"Đang chờ trồng cây";
                row.EnableInClassList("happy",result==RequirementStatus.Satisfied);row.EnableInClassList("unhappy",result==RequirementStatus.Unsatisfied);
                requests.Add(row);
            }
        }

        private void BeginDrag(PointerDownEvent evt,string plantId)
        {
            if(evt.button!=0||modalOpen||dragId!=null)return;
            selected=plantId;targetPlant=null;
            foreach(var pair in plantElements)pair.Value.EnableInClassList("selected",pair.Key==plantId);
            BuildInspector();dragId=plantId;pointerId=evt.pointerId;dragStart=evt.position;moving=false;
            root.CapturePointer(pointerId);root.Focus();evt.StopPropagation();
        }
        private void PointerMove(PointerMoveEvent evt)
        {
            if(dragId==null||evt.pointerId!=pointerId)return;
            if(!moving && Vector2.Distance(dragStart,evt.position)<preferences.dragThreshold)return;
            if(!moving)
            {
                moving=true;root.Q(className:"board").AddToClassList("is-dragging");
                ghost=Box("drag-ghost");ghost.pickingMode=PickingMode.Ignore;
                var plant=state.Level.FindPlant(dragId);
                draggedArt=new PlantArt(plant.species,0,false,preferences.celebrations);
                draggedArt.style.width=146;draggedArt.style.height=146;draggedArt.SetDragging(true);ghost.Add(draggedArt);root.Add(ghost);
                draggedArt.Wear(plant.accessory);
                if(plant.IsPad && state.Positions.TryGetValue(dragId,out var source))
                {
                    string passenger=state.At(source);
                    if(passenger!=null)
                    {
                        draggedPassenger=new PlantArt(state.Level.FindPlant(passenger).species,0,false,preferences.celebrations)
                        {name="drag-passenger",style={position=Position.Absolute,left=18,top=0,width=110,height=115}};
                        draggedPassenger.Wear(state.Level.FindPlant(passenger).accessory);
                        draggedPassenger.SetDragging(true);ghost.Add(draggedPassenger);
                        root.Q("board-art-"+passenger).style.opacity=.22f;
                    }
                }
                foreach(var pair in plantElements)if(pair.Key==dragId)pair.Value.style.opacity=.22f;
                var padArt=root.Q("board-art-"+dragId);if(plant.IsPad&&padArt!=null)padArt.style.opacity=.22f;
            }
            var local=root.WorldToLocal(evt.position);ghost.style.left=local.x-73;ghost.style.top=local.y-104;
            draggedArt.SetDragTilt(evt.deltaPosition.x);
            draggedPassenger?.SetDragTilt(evt.deltaPosition.x);
            foreach(var pair in cells)
            {
                bool hovering=pair.Value.worldBound.Contains(evt.position);
                pair.Value.EnableInClassList("drop-target",hovering);
                pair.Value.EnableInClassList("water-landing",hovering&&state.Level.IsWater(pair.Key)&&state.CanPlace(dragId,pair.Key));
            }
        }
        private void PointerUp(PointerUpEvent evt)
        {
            if(dragId==null||evt.pointerId!=pointerId)return;
            string plantId=dragId;bool changed=false, valid=false, wasMoving=moving;
            if(moving)
            {
                foreach(var pair in cells)
                    if(pair.Value.worldBound.Contains(evt.position))
                    {
                        valid=state.CanPlace(plantId,pair.Key);changed=state.Place(plantId,pair.Key);break;
                    }
                bool inTray=tray.worldBound.Contains(evt.position)||(rightTray!=null&&rightTray.worldBound.Contains(evt.position));
                if(!valid&&inTray){changed=state.Remove(plantId);valid=true;}
            }
            CancelDrag();
            if(changed){sounds.Place();droppedPlant=plantId;Refresh();}
            else if(wasMoving)
            {
                foreach(var pair in plantElements)
                    if(pair.Key==plantId)pair.Value.Q<PlantArt>()?.React(valid&&Mood(state.Level.FindPlant(plantId))>=0);
            }
            evt.StopPropagation();
        }
        private void CancelDrag()
        {
            if(dragId!=null && state!=null && state.Level.FindPlant(dragId).IsPad && state.Positions.TryGetValue(dragId,out var at))
            {
                var art=root?.Q("board-art-"+dragId);if(art!=null)art.style.opacity=StyleKeyword.Null;
                string passenger=state.At(at);
                if(passenger!=null){art=root?.Q("board-art-"+passenger);if(art!=null)art.style.opacity=StyleKeyword.Null;}
            }
            dragId=null;moving=false;ghost?.RemoveFromHierarchy();ghost=null;draggedArt=null;draggedPassenger=null;
            foreach(var pair in plantElements)pair.Value.style.opacity=StyleKeyword.Null;
            foreach(var pair in cells){pair.Value.RemoveFromClassList("drop-target");pair.Value.RemoveFromClassList("water-landing");}
            root?.Q(className:"board")?.RemoveFromClassList("is-dragging");
            if(root!=null&&root.HasPointerCapture(pointerId))root.ReleasePointer(pointerId);
        }

        private void CaptureOut(PointerCaptureOutEvent evt) { if(dragId!=null)CancelDrag(); }
        private void KeyDown(KeyDownEvent evt)
        {
            if(evt.keyCode==KeyCode.Escape) {CancelDrag();if(modalOpen){if(root.Q("paper-menu")!=null && paperBack!=null)paperBack();else {modalOpen=false;Refresh();}}evt.StopPropagation();}
            if(evt.ctrlKey&&evt.keyCode==KeyCode.Z&&!modalOpen) {CancelDrag();if(state.Undo())Refresh();evt.StopPropagation();}
        }
        private void ShowModal(string title,string message,string actionText,Action action)
        {
            CancelDrag();modalOpen=true;
            var backdrop=Box("modal-backdrop");root.Add(backdrop);
            var modal=Box("modal");backdrop.Add(modal);modal.Add(Text(title,"modal-title"));modal.Add(Text(message,"modal-text"));
            var okay=Button(actionText,action);okay.AddToClassList("primary");modal.Add(okay);okay.Focus();
        }
        private void Help()
        {
            if(state.Level.chapterId=="sue")
            {
                ShowModal("Hồ nhỏ của Sue","Thả lá lily lên một ô nước trống. Lá đỡ được một cây bờ hồ. Sen, bách thủy tiên và hoa tím bờ hồ đứng trực tiếp trên nước.\n\nKéo mép dưới lá lily để di chuyển cả lá và cây phía trên. Kéo thân hoa để chỉ nhấc cây.\n\nMỗi yêu cầu đạt được một điểm. Từ 1/3 nhận sao bạc, đạt đủ nhận sao vàng.","Bắt đầu trồng",()=>{modalOpen=false;Refresh();});
                return;
            }
            ShowModal("Chào mừng đến khu vườn!","Nhấp cây để đọc mong muốn, rồi kéo cây vào cỏ hoặc đất phân bón.\n\nPhân bón và ô chung cạnh giun cho 3/3 dinh dưỡng; 8 ô quanh phân bón cho 1/3, cỏ thường là 0/3. Đạt hoặc vượt mức cây cần đều được tính.\n\nMỗi yêu cầu đạt được tính 1 điểm. Từ 1/3 tổng yêu cầu nhận sao bạc và qua màn dù chưa đặt hết cây. Đạt 100% nhận sao vàng Hoàn hảo!\n\nThả lên cây khác để đổi chỗ, kéo về khay để gỡ cây. Có thể hoàn tác và chơi lại để nâng sao.","Bắt đầu trồng",()=>{modalOpen=false;Refresh();});
        }
        private void Complete()
        {
            if(!state.CanPass||modalOpen)return;
            sounds.Celebrate();
            PlayerPrefs.SetInt(ScoreKey(levelIndex),Mathf.Max(BestScore(levelIndex),state.SatisfiedRequirements));
            PlayerPrefs.SetInt(ScoreTotalKey(levelIndex),state.TotalRequirements);
            completedLevels=Mathf.Max(completedLevels,levelIndex+1);unlocked=Mathf.Min(completedLevels,catalog.levels.Length-1);
            PlayerPrefs.SetInt(SaveKey+"Completed",completedLevels);PlayerPrefs.Save();
            ShowLevelResult();
        }
    }
}
