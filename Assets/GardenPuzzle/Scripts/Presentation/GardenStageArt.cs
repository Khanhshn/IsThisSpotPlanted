using UnityEngine;
using UnityEngine.UIElements;

namespace GardenPuzzle.Presentation
{
    internal abstract class GardenStageArt : VisualElement
    {
        protected static readonly Color Ink=PlantArt.Hex("3D3B58");
        protected GardenStageArt()
        {
            pickingMode=PickingMode.Ignore;style.position=Position.Absolute;
            style.left=0;style.right=0;style.top=0;style.bottom=0;generateVisualContent+=Paint;
        }
        protected abstract void Paint(MeshGenerationContext context);
        protected static void Stroke(Painter2D p,Vector2 a,Vector2 b,Color color,float width)
        {
            p.BeginPath();p.MoveTo(a);p.LineTo(b);p.strokeColor=color;p.lineWidth=width;p.Stroke();
        }
        protected static void Shape(Painter2D p,Color fill,float stroke,params Vector2[] points)
        {
            p.BeginPath();p.MoveTo(points[0]);for(int i=1;i<points.Length;i++)p.LineTo(points[i]);p.ClosePath();
            p.fillColor=fill;p.Fill();if(stroke>0){p.strokeColor=Ink;p.lineWidth=stroke;p.Stroke();}
        }
        protected static void Oval(Painter2D p,float x,float y,float rx,float ry,Color fill,float stroke=0)
        {
            p.BeginPath();for(int i=0;i<=20;i++)
            {
                float a=i*Mathf.PI/10;var v=new Vector2(x+Mathf.Cos(a)*rx,y+Mathf.Sin(a)*ry);
                if(i==0)p.MoveTo(v);else p.LineTo(v);
            }
            p.ClosePath();p.fillColor=fill;p.Fill();if(stroke>0){p.strokeColor=Ink;p.lineWidth=stroke;p.Stroke();}
        }
    }
    internal sealed class GardenBedArt : GardenStageArt
    {
        protected override void Paint(MeshGenerationContext context)
        {
            float w=contentRect.width,h=contentRect.height;var p=context.painter2D;
            p.lineCap=LineCap.Round;p.lineJoin=LineJoin.Round;
            Shape(p,PlantArt.Hex("EBD0A0"),0,new Vector2(12,12),new Vector2(w-12,13),new Vector2(w-10,h-12),new Vector2(12,h-11));
            // Slightly uneven double strokes give the wooden bed the same printed outline as the generated art.
            foreach(var edge in new[]{new Vector4(12,14,w-12,12),new Vector4(w-12,12,w-13,h-12),new Vector4(w-13,h-12,12,h-13),new Vector4(12,h-13,12,14)})
            {
                var a=new Vector2(edge.x,edge.y);var b=new Vector2(edge.z,edge.w);
                Stroke(p,a+Vector2.down*5,b+Vector2.down*5,PlantArt.Hex("BCAA88"),24);
                Stroke(p,a,b,Ink,23);Stroke(p,a,b,PlantArt.Hex("E4BC86"),15);
                Stroke(p,a+Vector2.one*2,b+Vector2.one*2,PlantArt.Hex("F6D79E"),3);
            }
            foreach(var corner in new[]{new Vector2(13,13),new Vector2(w-13,13),new Vector2(13,h-13),new Vector2(w-13,h-13)})
            {
                Oval(p,corner.x,corner.y,16,19,PlantArt.Hex("DEB480"),4);
                Oval(p,corner.x,corner.y-3,3,3,Ink);
                Stroke(p,new Vector2(corner.x-6,corner.y+6),new Vector2(corner.x-5,corner.y+12),PlantArt.Hex("BC9269"),2);
            }
        }
    }
    internal sealed class GardenPlotArt : VisualElement
    {
        private static Texture2D fertilizer;
        public GardenPlotArt(string kind)
        {
            name="terrain-"+kind;AddToClassList("terrain-tile");pickingMode=PickingMode.Ignore;
            style.position=Position.Absolute;style.left=0;style.right=0;style.top=0;style.bottom=0;
            if(kind=="soil") return;
            if(fertilizer==null)fertilizer=Resources.Load<Texture2D>("Garden/Art/FertileSoil-v2");
            if(fertilizer==null)throw new System.InvalidOperationException("Garden terrain texture is missing: "+kind);
            style.backgroundImage=fertilizer;
        }

    }

    internal sealed class GardenLightArt : VisualElement
    {
        public GardenLightArt(Core.Cell[] region, Core.Cell cell, float pitch, bool shade)
        {
            name = "light-" + cell.x + "-" + cell.y;
            pickingMode = PickingMode.Ignore;
            style.position = Position.Absolute;
            AddToClassList("light-region");
            style.backgroundColor = shade ? new Color(.22f,.34f,.30f,.17f) : new Color(1,.92f,.48f,.14f);
            bool west = Core.LevelData.Has(region, new Core.Cell(cell.x - 1, cell.y));
            bool east = Core.LevelData.Has(region, new Core.Cell(cell.x + 1, cell.y));
            bool north = Core.LevelData.Has(region, new Core.Cell(cell.x, cell.y - 1));
            bool south = Core.LevelData.Has(region, new Core.Cell(cell.x, cell.y + 1));
            // Board coordinates make both sides land on the same pixel even when cells have layout borders.
            const float halfGap = 8;
            style.left = 24 + cell.x * pitch - (west ? halfGap : 0);
            style.top = 24 + cell.y * pitch - (north ? halfGap : 0);
            style.width = pitch - (west ? 0 : halfGap) - (east ? 0 : halfGap);
            style.height = pitch - (north ? 0 : halfGap) - (south ? 0 : halfGap);
            EnableInClassList("join-west", west);
            EnableInClassList("join-east", east);
            EnableInClassList("join-north", north);
            EnableInClassList("join-south", south);
        }
    }
    internal sealed class GardenRockArt : GardenStageArt
    {
        public GardenRockArt() {name="terrain-rock";style.left=12;style.right=12;style.top=6;style.bottom=6;}
        protected override void Paint(MeshGenerationContext context)
        {
            var p=context.painter2D;float w=contentRect.width,h=contentRect.height;
            Oval(p,w*.52f,h*.83f,w*.38f,h*.08f,new Color(.3f,.27f,.3f,.2f));
            Shape(p,PlantArt.Hex("BFC4B8"),4,new Vector2(w*.15f,h*.73f),new Vector2(w*.22f,h*.42f),new Vector2(w*.45f,h*.24f),new Vector2(w*.7f,h*.29f),new Vector2(w*.85f,h*.72f),new Vector2(w*.6f,h*.82f),new Vector2(w*.3f,h*.82f));
            Shape(p,PlantArt.Hex("DAD7BD"),0,new Vector2(w*.22f,h*.59f),new Vector2(w*.45f,h*.27f),new Vector2(w*.62f,h*.34f),new Vector2(w*.53f,h*.65f));
            for(int i=0;i<7;i++)Oval(p,w*(.3f+(i%3)*.17f),h*(.42f+(i/3)*.13f),2,2,PlantArt.Hex("8A8B91"));
        }
    }
}
