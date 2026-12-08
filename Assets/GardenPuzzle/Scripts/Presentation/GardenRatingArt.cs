using GardenPuzzle.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace GardenPuzzle.Presentation
{
    internal sealed class GardenRatingArt : GardenStageArt
    {
        private readonly LevelRating rating;
        private readonly bool rays;
        public GardenRatingArt(LevelRating rating,bool rays=false)
        {
            this.rating=rating;this.rays=rays;
            style.left=StyleKeyword.Null;style.right=StyleKeyword.Null;style.top=StyleKeyword.Null;style.bottom=StyleKeyword.Null;
        }
        protected override void Paint(MeshGenerationContext context)
        {
            var p=context.painter2D;p.lineJoin=LineJoin.Round;p.lineCap=LineCap.Round;
            float size=Mathf.Min(contentRect.width,contentRect.height),radius=size*.36f;
            var center=new Vector2(contentRect.width*.5f,contentRect.height*.56f);
            var points=new Vector2[10];var shadow=new Vector2[10];
            for(int i=0;i<10;i++)
            {
                float angle=(-90+i*36)*Mathf.Deg2Rad,r=i%2==0?radius:radius*.49f;
                points[i]=center+new Vector2(Mathf.Cos(angle)*r,Mathf.Sin(angle)*r);
                shadow[i]=points[i]+new Vector2(size*.035f,size*.04f);
            }
            Shape(p,Ink,0,shadow);
            Color color=PlantArt.Hex(rating==LevelRating.Gold?"FFB400":rating==LevelRating.Silver?"B7BFCC":"DDD3B5");
            Shape(p,color,Mathf.Max(1.6f,size*.035f),points);
            if(rating!=LevelRating.None)
            {
                Oval(p,center.x-radius*.11f,center.y-radius*.61f,radius*.07f,radius*.11f,PlantArt.Hex("FFE9B8"));
                Oval(p,center.x-radius*.50f,center.y-radius*.18f,radius*.12f,radius*.055f,PlantArt.Hex("FFE9B8"));
            }
            if(rays&&rating==LevelRating.Gold)
                for(int i=0;i<5;i++)
                {
                    float a=(-150+i*30)*Mathf.Deg2Rad;var direction=new Vector2(Mathf.Cos(a),Mathf.Sin(a));
                    var from=center+direction*radius*1.26f;var to=center+direction*radius*1.48f;
                    Stroke(p,from,to,Ink,size*.052f);Stroke(p,from,to,color,size*.023f);
                }
        }
    }
}
