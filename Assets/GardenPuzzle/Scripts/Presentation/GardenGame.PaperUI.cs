using UnityEngine.UIElements;

namespace GardenPuzzle.Presentation
{
    public sealed partial class GardenGame
    {
        private void BuildTray(VisualElement parent,bool pond)
        {
            tray=Box("tray");tray.name="plant-tray";parent.Add(tray);
            rightTray=null;
            int index=0;
            int count=state.Level.plants.Length;
            int perRow=count>5?(count+1)/2:count;
            VisualElement waitingRow=null;
            bool crowded=count>6;
            bool packed=count>8;
            float size=pond?92:packed?84:crowded?94:count>4?116:128;
            if(pond)
            {
                tray.AddToClassList("pond-waiting");
                tray.style.top=403+(state.Level.height*Pitch+32)/2;
                tray.style.height=count>5?204:102;
            }
            else
            {
                tray.AddToClassList("waiting-left");
                rightTray=Box("tray");rightTray.name="plant-tray-right";rightTray.AddToClassList("waiting-right");parent.Add(rightTray);
                if(crowded){tray.style.top=packed?160:180;rightTray.style.top=packed?160:180;}
                if(packed){tray.style.height=480;rightTray.style.height=480;}
            }
            foreach(var plant in state.Level.plants)
            {
                var card=Box("plant-card");card.EnableInClassList("selected",selected==plant.id);card.name="plant-"+plant.id;
                card.style.height=size+10;
                bool planted=state.Positions.ContainsKey(plant.id);
                if(pond)
                {
                    if(index%perRow==0){waitingRow=Box("pond-waiting-row");tray.Add(waitingRow);}
                    var spot=Box("pond-waiting-spot");waitingRow.Add(spot);
                    var marker=Box("pond-waiting-mark");marker.pickingMode=PickingMode.Ignore;spot.Add(marker);
                    spot.Add(card);
                }
                else (index%2==0?tray:rightTray).Add(card);
                if(planted)card.style.visibility=Visibility.Hidden;
                var art=new PlantArt(plant.species,Mood(plant),false,preferences.celebrations){style={width=size,height=size}};card.Add(art);
                art.Wear(plant.accessory);
                card.tooltip=plant.IsPad?"Lá lily · thả lên nước trống":plant.NeedsWater?plant.name+" · trồng trực tiếp trên nước":
                    pond?plant.name+" · trồng trên cỏ hoặc lá lily":"Kéo vào ô cỏ";
                string id=plant.id;card.RegisterCallback<PointerDownEvent>(evt=>BeginDrag(evt,id));
                plantElements.Add(new System.Collections.Generic.KeyValuePair<string,VisualElement>(plant.id,card));
                index++;
            }
        }

        private void BuildNutritionMeter(VisualElement top,Core.PlantData plant)
        {
            int required=0;
            foreach(var rule in plant.rules)if(rule.kind=="nutrition")required=System.Math.Max(required,rule.minNutrition);
            if(required==0&&state.Level.chapterId=="sue")return;
            bool planted=state.Positions.TryGetValue(plant.id,out var cell);
            int available=planted?Core.GardenRules.NutritionAt(state.Level,cell):0;
            var meter=Box("nutrition-meter");meter.name="nutrition-meter";top.Add(meter);
            meter.tooltip=planted?"Ô hiện tại có "+available+"/3 dinh dưỡng.":"Trồng cây để xem dinh dưỡng của ô.";
            meter.Add(Text(required==0?"Dinh dưỡng · không yêu cầu":"Dinh dưỡng · cần ≥"+required+"/3","nutrition-caption"));
            var points=Box("nutrition-points");meter.Add(points);
            for(int i=1;i<=3;i++)
            {
                var point=Box("nutrition-point");point.EnableInClassList("filled",planted&&i<=available);
                point.EnableInClassList("required",i==required);points.Add(point);
            }
            points.Add(Text(planted?available+"/3":"—/3","nutrition-value"));
        }

        private void BuildNotebook(VisualElement parent)
        {
            var book=Box("notebook");book.name="confirmation-book";parent.Add(book);
            for(int i=0;i<6;i++)
            {
                var ring=Box("book-ring");ring.style.left=24+i*44;ring.style.top=-16;ring.pickingMode=PickingMode.Ignore;book.Add(ring);
            }
            book.Add(Text((state.Level.chapterId=="sue"?"Hồ ":"Luống ")+LevelNumber.ToString("00"),"book-heading"));
            var finish=Button("Xác nhận",Complete);finish.name="finish";finish.AddToClassList("primary");
            finish.SetEnabled(state.CanPass);book.Add(finish);
            var progress=Box("book-progress");progress.name="requirement-progress";book.Add(progress);
            progress.tooltip="Sao bạc từ "+state.SilverThreshold+" / "+state.TotalRequirements+" yêu cầu. Sao vàng khi đạt toàn bộ.";
            var fill=Box("book-progress-fill");fill.style.width=Length.Percent(state.TotalRequirements==0?0:100f*state.SatisfiedRequirements/state.TotalRequirements);progress.Add(fill);
            progress.Add(Box("book-silver-mark"));
            progress.Add(Text(state.SatisfiedRequirements+" / "+state.TotalRequirements,"progress-count"));
            var stickers=UnityEngine.Resources.Load<UnityEngine.Texture2D>("Garden/Art/ProgressStickers-v1");
            for(int i=0;i<2;i++)
            {
                VisualElement sticker=i==0?new Image{image=stickers,uv=new UnityEngine.Rect(0,0,.5f,1),scaleMode=UnityEngine.ScaleMode.ScaleToFit,pickingMode=PickingMode.Ignore}:new GardenRatingArt(state.Rating);
                sticker.AddToClassList("progress-sticker");sticker.AddToClassList(i==0?"sticker-leaf":"sticker-star");progress.Add(sticker);
            }
        }

        private void ShowMenu()
        {
            if(modalOpen)return;
            OpenPaperMenu();
        }
    }
}
