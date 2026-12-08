using UnityEngine;
using UnityEngine.UIElements;

namespace GardenPuzzle.Presentation
{
    public sealed class PlantFrameImage : VisualElement
    {
        public Texture2D image { get; private set; }
        public Rect uv { get; private set; }
        private Vector2 alignment;
        public Rect FrameRect=>new Rect(contentRect.x+alignment.x*contentRect.width,contentRect.y+alignment.y*contentRect.height,contentRect.width,contentRect.height);

        public PlantFrameImage()
        {
            pickingMode=PickingMode.Ignore;generateVisualContent+=Draw;
        }
        internal void SetFrame(Texture2D texture,Rect source,Vector2 offset)
        {
            image=texture;uv=source;alignment=offset;MarkDirtyRepaint();
        }
        private void Draw(MeshGenerationContext context)
        {
            if(image==null||contentRect.width<=0||contentRect.height<=0)return;
            // Texture coordinates and their padding correction enter the render chain together.
            var rect=FrameRect;var mesh=context.Allocate(4,6,image);if(mesh.vertexCount==0)return;
            mesh.SetNextVertex(new Vertex{position=new Vector3(rect.xMin,rect.yMin,Vertex.nearZ),tint=Color.white,uv=new Vector2(uv.xMin,uv.yMax)});
            mesh.SetNextVertex(new Vertex{position=new Vector3(rect.xMax,rect.yMin,Vertex.nearZ),tint=Color.white,uv=new Vector2(uv.xMax,uv.yMax)});
            mesh.SetNextVertex(new Vertex{position=new Vector3(rect.xMax,rect.yMax,Vertex.nearZ),tint=Color.white,uv=new Vector2(uv.xMax,uv.yMin)});
            mesh.SetNextVertex(new Vertex{position=new Vector3(rect.xMin,rect.yMax,Vertex.nearZ),tint=Color.white,uv=new Vector2(uv.xMin,uv.yMin)});
            mesh.SetNextIndex(0);mesh.SetNextIndex(1);mesh.SetNextIndex(2);mesh.SetNextIndex(2);mesh.SetNextIndex(3);mesh.SetNextIndex(0);
        }
    }
}
