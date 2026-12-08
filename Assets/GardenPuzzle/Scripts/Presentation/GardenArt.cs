using UnityEngine;
using UnityEngine.UIElements;

namespace GardenPuzzle.Presentation
{
    public enum PlantMotion { Waiting, Dragged, Happy, Unhappy }

    public sealed class PlantArt : VisualElement
    {
        public string Species { get; set; }
        public int Mood { get; set; }
        public PlantMotion Motion { get; private set; }
        public bool IsCelebrating => reacting && reactionHappy;
        public bool IsBlinking { get; private set; }
        private static Texture2D atlas, dragEyes, miaFlowers, pondPlants;
        private Vector2 frameAlignment;
        private readonly PlantFrameImage body;
        private readonly VisualElement shadow;
        private readonly Label cue;
        private readonly bool animate, celebrateOnAttach;
        private IVisualElementScheduledItem tick;
        private bool dragging, reacting, reactionHappy;
        private float reactionStart, phase, tilt;
        private int frame = -1;
        private static int sequence;
        private static readonly string[] SpeciesOrder = { "gai", "duong", "cuc", "xi", "dau", "oai" };
        private static readonly string[] MiaSpecies = { "tulip", "loa_ken", "hoa_giay" };
        private static readonly string[] PondSpecies =
        {
            "lotus", "bach_thuy_tien", "lan_y", "hong_mon", "marsh_marigold", "hoa_tim", "thanh_tu", "xa_can", "lily_pad"
        };
        private const float GroundLine=311f/323.8f;
        // Last opaque pixel and silhouette centers in each legacy frame, excluding its 8px gutter.
        private static readonly float[,] LegacyFeet={{210,210,209,210,210,210},{198,199,197,198,198,198},{202,201,201,202,201,202},{188,188,187,189,188,189},{192,193,192,194,194,193}};
        private static readonly float[,] LegacyCenters={{126,117.5f,114.5f,116,113.5f,113.5f},{126,117.5f,114.5f,116,114,113.5f},{125,117.5f,115,116,114.5f,113.5f},{125,117.5f,115,115.5f,113.5f,113.5f},{125.5f,117.5f,114.5f,116,114.5f,113.5f}};
        // Alpha bounds measured in 323px windows of the 971x1619 sheet; UV cells have fractional pixel edges.
        private static readonly float[,] MiaCenters = {{170.5f,153,139.5f},{170.5f,153,140},{170.5f,153,140},{171,153,139.5f},{171.5f,153,140}};
        private static readonly float[,] MiaFeet = {{311,311,311},{301,301,302},{293,293,293},{286,286,287},{278,278,278}};

        public PlantArt(string species, int mood = 0, bool celebrate = false, bool animate = true)
        {
            Species=species;Mood=mood;this.animate=animate;celebrateOnAttach=celebrate;
            pickingMode=PickingMode.Ignore;phase=(sequence++ % 23)*.37f;
            if(atlas==null)atlas=Resources.Load<Texture2D>("Garden/Art/PlantExpressions-v1");
            if(atlas==null)throw new System.InvalidOperationException("Garden plant expression atlas is missing.");
            shadow=new VisualElement();shadow.AddToClassList("plant-shadow");shadow.pickingMode=PickingMode.Ignore;Add(shadow);
            body=new PlantFrameImage();
            body.style.position=Position.Absolute;body.style.left=0;body.style.right=0;body.style.top=0;body.style.bottom=0;Add(body);
            cue=new Label("✦"){pickingMode=PickingMode.Ignore};cue.AddToClassList("plant-reaction-cue");Add(cue);
            ShowFrame(mood>0?3:mood<0?4:0);
            RegisterCallback<AttachToPanelEvent>(_ => StartMotion());
            RegisterCallback<DetachFromPanelEvent>(_ => {tick?.Pause();tick=null;});
        }
        private void StartMotion()
        {
            if(celebrateOnAttach && Mood>0 && !reacting)React(true);
            UpdateMotion();
            if(animate)tick=schedule.Execute(UpdateMotion).Every(40);
        }
        public void SetDragging(bool value)
        {
            dragging=value;reacting=false;UpdateMotion();
        }
        public void Wear(string accessory)
        {
            if (string.IsNullOrEmpty(accessory)) return;
            var texture = Resources.Load<Texture2D>("Garden/Art/Accessories/" + accessory);
            if (texture == null) return;

            bool tie = accessory == "teal-tie";
            var decoration = new Image { name = "accessory-" + accessory, image = texture,
                scaleMode = ScaleMode.ScaleToFit, pickingMode = PickingMode.Ignore };
            decoration.style.position = Position.Absolute;
            decoration.style.width = Length.Percent(tie ? 23 : 31);
            decoration.style.height = Length.Percent(tie ? 23 : 26);
            decoration.style.left = Length.Percent(tie ? 38.5f : 60);
            decoration.style.top = Length.Percent(tie ? 69 : 10);
            body.Add(decoration);
        }
        public void SetDragTilt(float horizontalDelta) {tilt=Mathf.Clamp(horizontalDelta*.65f,-14,14);}
        public void React(bool happy)
        {
            if(!animate)return;
            reactionHappy=happy;reacting=true;reactionStart=Time.realtimeSinceStartup;UpdateMotion();
        }
        private void ShowFrame(int row)
        {
            int pondColumn=System.Array.IndexOf(PondSpecies,Species);
            if(pondColumn>=0)
            {
                int pondFrame=100+row*PondSpecies.Length+pondColumn;
                if(frame==pondFrame)return;
                if(pondPlants==null)pondPlants=Resources.Load<Texture2D>("Garden/Art/SuePondPlants-v1");
                if(pondPlants==null)throw new System.InvalidOperationException("Sue's pond plant atlas is missing.");
                frame=pondFrame;
                float width=1f/PondSpecies.Length;
                frameAlignment=new Vector2(0,GroundLine-154f/160);
                body.SetFrame(pondPlants,new Rect(pondColumn*width,1-(row+1)/5f,width,1/5f),frameAlignment);
                return;
            }
            int flower=System.Array.IndexOf(MiaSpecies,Species);
            if(flower>=0)
            {
                int miaFrame=row*3+flower;if(frame==miaFrame)return;frame=miaFrame;
                if(miaFlowers==null)miaFlowers=Resources.Load<Texture2D>("Garden/Art/MiaFlowers-v1");
                if(miaFlowers==null)throw new System.InvalidOperationException("Mia's flower atlas is missing.");
                const float cellWidth=971f/3f,cellHeight=1619f/5f;
                float sourceCenter=MiaCenters[row,flower]+flower*323;
                float sourceFoot=MiaFeet[row,flower]+row*323;
                frameAlignment=new Vector2(((flower+.5f)*cellWidth-sourceCenter)/cellWidth,
                    (MiaFeet[0,flower]-(sourceFoot-row*cellHeight))/cellHeight);
                body.SetFrame(miaFlowers,new Rect(flower/3f,1-(row+1)/5f,1/3f,1/5f),frameAlignment);
                return;
            }
            int column=System.Array.IndexOf(SpeciesOrder,Species);if(column<0)column=5;
            int chosen=row*6+column;if(frame==chosen)return;frame=chosen;
            frameAlignment=new Vector2((114.5f-LegacyCenters[row,column])/229f,GroundLine-LegacyFeet[row,column]/221f);
            if(row==2 && column<2)
            {
                if(dragEyes==null)dragEyes=Resources.Load<Texture2D>("Garden/Art/PlantDragEyes-v2");
                if(dragEyes==null)throw new System.InvalidOperationException("Corrected plant drag sprites are missing.");
                frameAlignment=new Vector2((443.5f-(column==0?493.5f:417.5f))/887f,GroundLine-(column==0?802f:800f)/887f);
                body.SetFrame(dragEyes,new Rect(column*.5f,0,.5f,1),frameAlignment);return;
            }
            // Exclude the eight-pixel gutter where the next row's fern can bleed into this frame.
            body.SetFrame(atlas,new Rect(column/6f,1f-(row+1)/5f+8f/atlas.height,1f/6f,1f/5f-8f/atlas.height),frameAlignment);
        }
        private void UpdateMotion()
        {
            float now=Time.realtimeSinceStartup;
            float sway=animate?Mathf.Sin(now*1.6f+phase):0;
            float angle=sway*1.7f, x=0, y=0, sx=1, sy=1;
            int row=Mood>0?3:Mood<0?4:0;
            IsBlinking=false;Motion=Mood<0?PlantMotion.Unhappy:PlantMotion.Waiting;
            cue.style.opacity=0;
            if(dragging)
            {
                Motion=PlantMotion.Dragged;row=2;sx=1.06f;sy=1.12f;y=-8;angle=tilt+sway*2;
                tilt=Mathf.Lerp(tilt,0,.13f);
            }
            else if(reacting)
            {
                float progress=(now-reactionStart)/.85f;
                if(progress>=1)reacting=false;
                else
                {
                    Motion=reactionHappy?PlantMotion.Happy:PlantMotion.Unhappy;row=reactionHappy?3:4;
                    float wave=Mathf.Sin(progress*Mathf.PI*6)*(1-progress);
                    if(reactionHappy){y=-Mathf.Abs(wave)*15;angle=wave*7;sx=1+wave*.08f;sy=1-wave*.09f;}
                    else {x=wave*9;angle=wave*4;sx=1+Mathf.Abs(wave)*.06f;sy=1-Mathf.Abs(wave)*.05f;}
                    cue.text=reactionHappy?"✦":"!";cue.style.opacity=Mathf.Sin(progress*Mathf.PI);
                }
            }
            else if(animate)
            {
                sy=1+sway*.018f;sx=1-sway*.01f;
                float blink=(now+phase)%4.6f;
                IsBlinking=blink<.14f&&Mood==0;
                if(IsBlinking)row=1;
            }
            ShowFrame(row);
            float lift=Mathf.Max(0,-y);
            // Scale and sway around the visible root, so expression padding cannot lift planted feet.
            body.style.transformOrigin=new TransformOrigin(Length.Percent(50),Length.Percent(100*GroundLine),0);
            body.style.rotate=new Rotate(Angle.Degrees(angle));body.style.translate=new Translate(x,y);
            body.style.scale=new Scale(new Vector3(sx,sy,1));
            shadow.style.scale=new Scale(new Vector3(dragging ? .76f : 1-lift*.009f,dragging ? .8f : 1,1));
            shadow.style.opacity=dragging ? .22f : .36f;
        }
        public static Color Hex(string hex) {ColorUtility.TryParseHtmlString("#"+hex,out var color);return color;}
    }

}
