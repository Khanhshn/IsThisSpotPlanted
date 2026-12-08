using UnityEngine;
using UnityEngine.UIElements;

namespace GardenPuzzle.Presentation
{
    internal sealed class GardenChapterPaper : GardenStageArt
    {
        protected override void Paint(MeshGenerationContext context)
        {
            var p=context.painter2D;float w=contentRect.width,h=contentRect.height;
            p.lineJoin=LineJoin.Round;p.lineCap=LineCap.Round;
            p.BeginPath();p.MoveTo(new Vector2(20,32));
            p.BezierCurveTo(new Vector2(w*.2f,14),new Vector2(w*.26f,65),new Vector2(w*.34f,43));
            p.BezierCurveTo(new Vector2(w*.53f,14),new Vector2(w*.60f,2),new Vector2(w*.69f,18));
            p.LineTo(new Vector2(w-20,38));p.LineTo(new Vector2(w-17,h-33));
            p.BezierCurveTo(new Vector2(w*.78f,h-48),new Vector2(w*.73f,h-60),new Vector2(w*.66f,h-39));
            p.BezierCurveTo(new Vector2(w*.4f,h+3),new Vector2(w*.3f,h+2),new Vector2(20,h-25));p.ClosePath();
            p.fillColor=PlantArt.Hex("FFE7B7");p.Fill();p.strokeColor=new Color(.3f,.25f,.3f,.18f);p.lineWidth=17;p.Stroke();
            p.strokeColor=Ink;p.lineWidth=4;p.Stroke();
            for(int i=1;i<3;i++)for(float y=68;y<h-52;y+=24)
                Stroke(p,new Vector2(w*i/3f,y),new Vector2(w*i/3f,y+9),new Color(.65f,.53f,.37f,.22f),4);
        }
    }

    internal sealed class GardenChapterRoute : GardenStageArt
    {
        internal static readonly Vector2[] Nodes={new Vector2(.25f,.39f),new Vector2(.38f,.33f),new Vector2(.50f,.42f),new Vector2(.63f,.32f),new Vector2(.77f,.43f),new Vector2(.72f,.57f),new Vector2(.58f,.54f),new Vector2(.47f,.64f),new Vector2(.34f,.56f),new Vector2(.45f,.79f)};
        protected override void Paint(MeshGenerationContext context)
        {
            var p=context.painter2D;p.lineCap=LineCap.Round;p.lineJoin=LineJoin.Round;
            for(int i=1;i<Nodes.Length;i++)
            {
                var a=Vector2.Scale(Nodes[i-1],contentRect.size);var b=Vector2.Scale(Nodes[i],contentRect.size);
                var delta=b-a;var normal=new Vector2(-delta.y,delta.x).normalized;
                var control=(a+b)*.5f+normal*(i%2==0?17:-17);
                p.BeginPath();p.MoveTo(a);p.QuadraticCurveTo(control,b);p.strokeColor=Ink;p.lineWidth=17;p.Stroke();
                for(float t=.08f;t<1;t+=.12f)
                {
                    var at=(1-t)*(1-t)*a+2*(1-t)*t*control+t*t*b;
                    Oval(p,at.x,at.y,2,2,PlantArt.Hex("FFE7B7"));
                }
            }
        }
    }

    internal sealed class ChapterLockArt : GardenStageArt
    {
        public ChapterLockArt(){style.left=39;style.top=38;style.right=-4;style.bottom=-3;}
        protected override void Paint(MeshGenerationContext context)
        {
            var p=context.painter2D;p.lineWidth=3;p.strokeColor=Ink;p.lineCap=LineCap.Round;
            p.BeginPath();p.MoveTo(new Vector2(6,11));p.LineTo(new Vector2(6,7));p.BezierCurveTo(new Vector2(6,0),new Vector2(18,0),new Vector2(18,7));p.LineTo(new Vector2(18,11));p.Stroke();
            Shape(p,PlantArt.Hex("A7A99C"),2,new Vector2(3,10),new Vector2(21,10),new Vector2(21,25),new Vector2(3,25));
            Oval(p,12,17,2,3,Ink);
        }
    }
}
