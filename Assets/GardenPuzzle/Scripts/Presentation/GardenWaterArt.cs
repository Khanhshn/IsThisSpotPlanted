using GardenPuzzle.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace GardenPuzzle.Presentation
{
    internal sealed class GardenWaterArt : GardenStageArt
    {
        private readonly bool north,east,south,west,naturalShore;
        private readonly bool innerNW,innerNE,innerSE,innerSW;
        private readonly int seed;
        public GardenWaterArt(LevelData level,Cell cell,bool naturalShore)
        {
            name="terrain-water";seed=cell.x+cell.y*level.width;this.naturalShore=naturalShore;
            bool Water(int dx,int dy)=>level.IsWater(new Cell(cell.x+dx,cell.y+dy));
            north=Water(0,-1);east=Water(1,0);south=Water(0,1);west=Water(-1,0);
            innerNW=naturalShore&&north&&!west&&Water(-1,-1);
            innerNE=naturalShore&&east&&!north&&Water(1,-1);
            innerSE=naturalShore&&south&&!east&&Water(1,1);
            innerSW=naturalShore&&west&&!south&&Water(-1,1);
            // Bridge half the 16px cell gap on each shared edge; only shore edges receive ink.
            style.left=west?-8:0;style.right=east?-8:0;style.top=north?-8:0;style.bottom=south?-8:0;
        }
        protected override void Paint(MeshGenerationContext context)
        {
            float w=contentRect.width,h=contentRect.height;
            float radius=naturalShore?29:11;
            float tl=!north&&!west?radius:0,tr=!north&&!east?radius:0,br=!south&&!east?radius:0,bl=!south&&!west?radius:0;
            var topLeft=new Vector2(tl,0);var topRight=new Vector2(w-tr,0);
            var rightTop=new Vector2(w,tr);var rightBottom=new Vector2(w,h-br);
            var bottomRight=new Vector2(w-br,h);var bottomLeft=new Vector2(bl,h);
            var leftBottom=new Vector2(0,h-bl);var leftTop=new Vector2(0,tl);
            var p=context.painter2D;p.lineCap=LineCap.Round;p.lineJoin=LineJoin.Round;
            void Edge(Vector2 from,Vector2 to,bool adjoining)
            {
                // The boundary stays straight where neighbouring cells meet.
                if(adjoining||!naturalShore){p.LineTo(to);return;}
                var delta=to-from;
                var inward=new Vector2(-delta.y,delta.x).normalized;
                float bend=seed%3==1?-5:8;
                var middle=(from+to)*.5f+inward*bend;
                p.BezierCurveTo(from+delta*.2f,middle-delta*.16f,middle);
                p.BezierCurveTo(middle+delta*.16f,to-delta*.2f,to);
            }
            p.BeginPath();p.MoveTo(topLeft);Edge(topLeft,topRight,north);
            p.QuadraticCurveTo(new Vector2(w,0),rightTop);Edge(rightTop,rightBottom,east);
            p.QuadraticCurveTo(new Vector2(w,h),bottomRight);Edge(bottomRight,bottomLeft,south);
            p.QuadraticCurveTo(new Vector2(0,h),leftBottom);Edge(leftBottom,leftTop,west);
            p.QuadraticCurveTo(Vector2.zero,topLeft);p.ClosePath();p.fillColor=PlantArt.Hex("83B9B6");p.Fill();

            if(!north||!east||!south||!west)
            {
                p.BeginPath();
                if(!north){p.MoveTo(topLeft);Edge(topLeft,topRight,false);}
                if(!east){p.MoveTo(rightTop);Edge(rightTop,rightBottom,false);}
                if(!south){p.MoveTo(bottomRight);Edge(bottomRight,bottomLeft,false);}
                if(!west){p.MoveTo(leftBottom);Edge(leftBottom,leftTop,false);}
                if(tl>0){p.MoveTo(leftTop);p.QuadraticCurveTo(Vector2.zero,topLeft);}
                if(tr>0){p.MoveTo(topRight);p.QuadraticCurveTo(new Vector2(w,0),rightTop);}
                if(br>0){p.MoveTo(rightBottom);p.QuadraticCurveTo(new Vector2(w,h),bottomRight);}
                if(bl>0){p.MoveTo(bottomLeft);p.QuadraticCurveTo(new Vector2(0,h),leftBottom);}
                // Connect the two shore ends at a re-entrant corner across the half-cell gap.
                if(innerNW){p.MoveTo(leftTop);p.QuadraticCurveTo(new Vector2(0,-8),new Vector2(-8,-8));}
                if(innerNE){p.MoveTo(topRight);p.QuadraticCurveTo(new Vector2(w+8,0),new Vector2(w+8,-8));}
                if(innerSE){p.MoveTo(rightBottom);p.QuadraticCurveTo(new Vector2(w,h+8),new Vector2(w+8,h+8));}
                if(innerSW){p.MoveTo(bottomLeft);p.QuadraticCurveTo(new Vector2(-8,h),new Vector2(-8,h+8));}
                if(naturalShore){p.strokeColor=PlantArt.Hex("8BA674");p.lineWidth=9;p.Stroke();}
                p.strokeColor=PlantArt.Hex("658E83");p.lineWidth=naturalShore?2.5f:1.3f;p.Stroke();
            }
            for(int i=0;i<26;i++)
            {
                float x=12+(i*37+seed*17)%(Mathf.Max(1,(int)w-24));float y=12+(i*29+seed*23)%(Mathf.Max(1,(int)h-24));
                Oval(p,x,y,.45f,.45f,new Color(.26f,.45f,.43f,.20f));
            }
            for(int i=0;i<3;i++)
            {
                float x=w*(.22f+i*.24f),y=h*(.22f+((i+seed)%3)*.28f);
                p.BeginPath();p.MoveTo(new Vector2(x,y));p.QuadraticCurveTo(new Vector2(x+7,y-2),new Vector2(x+15,y));
                p.strokeColor=new Color(.87f,.94f,.79f,.64f);p.lineWidth=1.2f;p.Stroke();
            }
        }
    }
}
