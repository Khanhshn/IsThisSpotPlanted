using UnityEngine;
using UnityEngine.UIElements;

namespace GardenPuzzle.Presentation
{
    public sealed partial class GardenGame
    {
        private static readonly Rect SueTrail = new Rect(98,66,864,576);
        // Centers of the printed level stops, in source-image pixels.
        private static readonly Vector2[] SueTrailStops =
        {
            new Vector2(398,147), new Vector2(642,235), new Vector2(973,209), new Vector2(1181,396),
            new Vector2(1358,541), new Vector2(1287,720), new Vector2(1008,880), new Vector2(574,778),
            new Vector2(269,653), new Vector2(331,467)
        };
        private int LevelNumber=>catalog.ChapterLevels(state.Level.chapterId).IndexOf(levelIndex)+1;

        private void OpenChapterMap(int chapterIndex=-1)
        {
            if(root.Q("paper-menu")==null)OpenPaperMenu();
            if(chapterIndex<0)chapterIndex=catalog.ChapterIndex(levelIndex);
            var props=menuPage.parent.Q<GardenMenuArt>();if(props!=null)props.style.display=DisplayStyle.None;
            menuPage.Clear();paperBack=ShowMenuHome;root.Focus();
            var viewport=Box("chapter-viewport");menuPage.Add(viewport);
            int currentChapter=chapterIndex;
            var page=BuildChapterPage(currentChapter);viewport.Add(page);
            var previous=PaperButton("←",null,"chapter-prev");
            var next=PaperButton("→",null,"chapter-next");
            previous.clicked+=()=>Slide(-1);
            next.clicked+=()=>Slide(1);
            previous.AddToClassList("chapter-arrow");previous.AddToClassList("chapter-arrow-left");previous.tooltip="Chương trước";
            next.AddToClassList("chapter-arrow");next.AddToClassList("chapter-arrow-right");next.tooltip="Chương sau";
            menuPage.Add(previous);menuPage.Add(next);
            var back=PaperButton("↓",ShowMenuHome,"chapter-back");back.AddToClassList("chapter-back");back.tooltip="Về menu · Esc";menuPage.Add(back);
            UpdateArrows();FocusChapter();

            void UpdateArrows()
            {
                previous.SetEnabled(currentChapter>0);
                next.SetEnabled(currentChapter+1<catalog.chapters.Length);
            }

            void FocusChapter()
            {
                var play=page.Q<Button>("chapter-continue");
                if(play.enabledSelf)play.Focus();
                else if(previous.enabledSelf)previous.Focus();
                else next.Focus();
            }

            void Slide(int direction)
            {
                int destination=currentChapter+direction;
                if(viewport.childCount!=1||destination<0||destination>=catalog.chapters.Length)return;
                var outgoing=page;
                currentChapter=destination;
                page=BuildChapterPage(destination);
                float distance=viewport.layout.width*direction;
                var incoming=page;
                incoming.style.translate=new Translate(distance,0);
                viewport.Insert(0,incoming);
                UpdateArrows();

                double start=Time.unscaledTimeAsDouble;
                IVisualElementScheduledItem animation=null;
                animation=incoming.schedule.Execute(()=>
                {
                    float elapsed=Mathf.Clamp01((float)((Time.unscaledTimeAsDouble-start)/.36));
                    float offset=Mathf.SmoothStep(0,distance,elapsed);
                    outgoing.style.translate=new Translate(-offset,0);
                    incoming.style.translate=new Translate(distance-offset,0);
                    if(elapsed<1)return;
                    animation.Pause();
                    outgoing.RemoveFromHierarchy();
                    FocusChapter();
                }).Every(16);
            }
        }

        private VisualElement BuildChapterPage(int chapterIndex)
        {
            var page=Box("chapter-page");
            var chapter=catalog.chapters[chapterIndex];var indices=catalog.ChapterLevels(chapter.id);
            bool pond=chapter.id=="sue";
            var map=Box("chapter-sheet");map.name="chapter-map";page.Add(map);
            map.Add(new GardenChapterPaper());
            var illustration=new Image{image=Resources.Load<Texture2D>("Garden/Art/"+chapter.mapArt),scaleMode=ScaleMode.ScaleToFit,pickingMode=PickingMode.Ignore};
            illustration.AddToClassList("chapter-illustration");map.Add(illustration);
            if(pond)
            {
                illustration.style.left=SueTrail.x;illustration.style.top=SueTrail.y;
                illustration.style.width=SueTrail.width;illustration.style.height=SueTrail.height;
                illustration.style.right=StyleKeyword.Auto;illustration.style.bottom=StyleKeyword.Auto;
                var entry=new Image
                {
                    image=Resources.Load<Texture2D>("Garden/Art/ProgressStickers-v1"),
                    uv=new Rect(0,0,.5f,1),scaleMode=ScaleMode.ScaleToFit,pickingMode=PickingMode.Ignore
                };
                var center=PlaceOnSueTrail(new Vector2(160,292));
                entry.style.position=Position.Absolute;entry.style.left=center.x-13;entry.style.top=center.y-13;
                entry.style.width=26;entry.style.height=26;map.Add(entry);
            }
            else map.Add(new GardenChapterRoute());
            map.Add(Text("CHƯƠNG "+(chapterIndex+1),"chapter-kicker"));
            map.Add(Text(chapter.title,"chapter-title"));
            int complete=0;
            for(int i=0;i<indices.Count;i++)
            {
                int destination=indices[i];bool done=destination<completedLevels,locked=destination>unlocked;
                if(done)complete++;
                var node=PaperButton((i+1).ToString("00"),()=>ChooseLevel(destination),"map-level-"+(i+1).ToString("00"));
                node.AddToClassList("chapter-node");node.EnableInClassList("completed",done);node.EnableInClassList("current",destination==levelIndex);
                node.SetEnabled(!locked);node.tooltip=locked?"Hoàn thành màn trước để mở":catalog.levels[destination].title;
                if(pond)
                {
                    var center=PlaceOnSueTrail(SueTrailStops[i]);
                    node.AddToClassList("pond-node");node.style.left=center.x-23;node.style.top=center.y-21;
                }
                else
                {
                    var at=GardenChapterRoute.Nodes[i];node.style.left=at.x*1060-31;node.style.top=at.y*680-31;
                }
                node.style.rotate=new Rotate(Angle.Degrees(i%2==0?-3:3));map.Add(node);
                if(locked)
                {
                    var lockArt=new ChapterLockArt();
                    if(pond){lockArt.style.left=27;lockArt.style.top=24;}
                    node.Add(lockArt);
                }
                else if(done)
                {
                    var rating=Core.GardenState.Rate(BestScore(destination),catalog.levels[destination].RequirementCount);
                    var star=new GardenRatingArt(rating);star.AddToClassList(rating==Core.LevelRating.Gold?"gold-star":"silver-star");
                    star.AddToClassList("chapter-star");node.Add(star);
                }
            }
            var footer=Box("chapter-footer");page.Add(footer);
            footer.Add(Text(complete+" / "+indices.Count+(pond?" hồ hoàn thành":" luống hoàn thành"),"chapter-progress"));
            footer.Add(Text((chapterIndex+1)+" / "+catalog.chapters.Length,"chapter-page-number"));
            int continueIndex=state.Level.chapterId==chapter.id&&levelIndex<=unlocked?levelIndex:indices[0];
            bool chapterLocked=continueIndex>unlocked;
            var play=PaperButton(chapterLocked?"Chương đang khóa":complete==indices.Count?"Ghé lại":
                "Tiếp tục · "+(pond?"Hồ ":"Luống ")+(indices.IndexOf(continueIndex)+1).ToString("00"),()=>ChooseLevel(continueIndex),"chapter-continue");
            play.AddToClassList("chapter-continue");play.AddToClassList("mint");play.SetEnabled(!chapterLocked);page.Add(play);
            if(chapterLocked)play.tooltip="Hoàn thành chương trước để mở";
            return page;

            void ChooseLevel(int destination)
            {
                if(page.parent?.childCount==1)StartMappedLevel(destination);
            }
        }

        private static Vector2 PlaceOnSueTrail(Vector2 pixel)=>SueTrail.position+
            new Vector2(pixel.x*SueTrail.width/1536,pixel.y*SueTrail.height/1024);

        private void StartMappedLevel(int index)
        {
            if(index>unlocked)return;
            if(index==levelIndex)ClosePaperMenu();else LoadLevel(index);
        }
    }
}
