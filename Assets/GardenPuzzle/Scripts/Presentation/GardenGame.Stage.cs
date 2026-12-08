using UnityEngine;
using UnityEngine.UIElements;

namespace GardenPuzzle.Presentation
{
    public sealed partial class GardenGame
    {
        private void BuildGardenStage()
        {
            var viewport=Box("game-viewport");root.Add(viewport);
            var backdrop=Box("garden-backdrop");backdrop.pickingMode=PickingMode.Ignore;
            var chapter=catalog.chapters[catalog.ChapterIndex(levelIndex)];
            bool pond=chapter.id=="sue";
            var screen=Box("gameplay-screen");
            string background=string.IsNullOrEmpty(chapter.backdropArt)?"GardenBackdrop-v1":chapter.backdropArt;
            backdrop.style.backgroundImage=Resources.Load<Texture2D>("Garden/Art/"+background);viewport.Add(backdrop);
            viewport.Add(screen);
            viewport.RegisterCallback<GeometryChangedEvent>(_ => FitGardenStage(viewport,screen));FitGardenStage(viewport,screen);

            var header=Box("header");screen.Add(header);
            var navigation=Box("game-navigation");header.Add(navigation);
            var menu=Button("Menu",ShowMenu);menu.name="game-menu";menu.tooltip="Tạm dừng / Menu";navigation.Add(menu);
            var map=Button("Bản đồ",()=>OpenChapterMap());map.name="game-map";navigation.Add(map);
            var toolbar=Box("toolbar");header.Add(toolbar);
            toolbar.Add(Button(sounds.Muted?"Bật âm":"Tắt âm",()=>{sounds.ToggleMute();Refresh();}));
            toolbar.Add(Button("Cách chơi",Help));
            var undo=Button("Hoàn tác",Undo);undo.name="undo";undo.SetEnabled(state.CanUndo);toolbar.Add(undo);
            toolbar.Add(Button("Đặt lại",()=>{state.Reset();Refresh();}));

            var strip=Box("level-strip");screen.Add(strip);
            var chapterLevels=catalog.ChapterLevels(state.Level.chapterId);
            for(int i=0;i<chapterLevels.Count;i++)
            {
                int destination=chapterLevels[i];var chip=Button((i+1).ToString("00"),()=>LoadLevel(destination),"level-chip");
                chip.EnableInClassList("active",destination==levelIndex);chip.SetEnabled(destination<=unlocked);strip.Add(chip);
            }
            screen.Add(Text((pond?"HỒ ":"LUỐNG ")+LevelNumber.ToString("00")+"  ·  "+state.Level.title,"stage-level-title"));
            if(pond&&LevelNumber<=2)screen.Add(Text(state.Level.introduction,"pond-hint"));
            var garden=Box("garden-area");screen.Add(garden);BuildBoard(garden,pond);
            BuildTray(screen,pond);
            var dock=Box("footer");dock.pickingMode=PickingMode.Ignore;screen.Add(dock);
            inspector=Box("inspector");dock.Add(inspector);BuildInspector();BuildNotebook(dock);
        }

        private static void FitGardenStage(VisualElement viewport,VisualElement stage)
        {
            float width=viewport.contentRect.width,height=viewport.contentRect.height;
            if(width<=0||height<=0)return;
            float scale=Mathf.Min(width/1600f,height/900f);
            stage.style.scale=new Scale(new Vector3(scale,scale,1));
            stage.style.left=(width-1600)/2;stage.style.top=(height-900)/2;
        }
    }
}
