using System.Collections.Generic;
using GardenPuzzle.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace GardenPuzzle.Presentation
{
    public sealed class WormArt : VisualElement
    {
        private readonly List<Vector2[]> paths=new List<Vector2[]>();

        public WormArt(LevelData level,float pitch)
        {
            pickingMode=PickingMode.Ignore;name="earthworm";
            var remaining=new List<WormEdge>(level.worms);
            while(remaining.Count>0)
            {
                var start=remaining[0].a;
                foreach(var edge in remaining)
                {
                    if(Degree(remaining,edge.a)==1){start=edge.a;break;}
                    if(Degree(remaining,edge.b)==1){start=edge.b;break;}
                }
                var points=new List<Vector2>{new Vector2(start.x*pitch,start.y*pitch)};
                var at=start;
                while(true)
                {
                    int next=remaining.FindIndex(edge=>edge.a.Equals(at)||edge.b.Equals(at));
                    if(next<0)break;
                    var edge=remaining[next];remaining.RemoveAt(next);
                    at=edge.a.Equals(at)?edge.b:edge.a;points.Add(new Vector2(at.x*pitch,at.y*pitch));
                }
                paths.Add(points.ToArray());
                var end=points[points.Count-1];var direction=end-points[points.Count-2];
                var head=new Image{image=Resources.Load<Texture2D>("Garden/Art/WormHead-v1"),uv=new Rect(.20f,.12f,.59f,.72f),scaleMode=ScaleMode.StretchToFill,pickingMode=PickingMode.Ignore};
                head.name="worm-head";head.style.position=Position.Absolute;head.style.width=77;head.style.height=48;
                head.style.left=end.x-14;head.style.top=end.y-24;
                head.style.transformOrigin=new TransformOrigin(Length.Percent(18),Length.Percent(50),0);
                head.style.rotate=new Rotate(Angle.Degrees(Mathf.Atan2(direction.y,direction.x)*Mathf.Rad2Deg));Add(head);
            }
            generateVisualContent+=Draw;
        }

        private static int Degree(List<WormEdge> edges,Cell at)
        {
            int count=0;foreach(var edge in edges)if(edge.a.Equals(at)||edge.b.Equals(at))count++;return count;
        }

        private void Draw(MeshGenerationContext context)
        {
            var p=context.painter2D;p.lineCap=LineCap.Round;p.lineJoin=LineJoin.Round;
            foreach(var points in paths)
            {
                SmoothPath(p,points);p.strokeColor=PlantArt.Hex("3D3B58");p.lineWidth=22;p.Stroke();
                SmoothPath(p,points);p.strokeColor=PlantArt.Hex("E99E91");p.lineWidth=16;p.Stroke();
                // Small rings stay away from the rounded bends and follow the same logical edges.
                for(int i=1;i<points.Length;i++)
                {
                    var direction=(points[i]-points[i-1]).normalized;var normal=new Vector2(-direction.y,direction.x);
                    float length=Vector2.Distance(points[i],points[i-1]);
                    for(float d=40;d<length-30;d+=24)
                    {
                        var center=points[i-1]+direction*d;
                        p.BeginPath();p.MoveTo(center-normal*6);p.QuadraticCurveTo(center+direction*3,center+normal*6);
                        p.strokeColor=PlantArt.Hex("B97379");p.lineWidth=1.5f;p.Stroke();
                    }
                }
            }
        }

        private static void SmoothPath(Painter2D p,Vector2[] points)
        {
            p.BeginPath();p.MoveTo(points[0]);
            for(int i=1;i<points.Length-1;i++)
            {
                var before=points[i]+(points[i-1]-points[i]).normalized*26;
                var after=points[i]+(points[i+1]-points[i]).normalized*26;
                p.LineTo(before);p.QuadraticCurveTo(points[i],after);
            }
            p.LineTo(points[points.Length-1]);
        }
    }
}
