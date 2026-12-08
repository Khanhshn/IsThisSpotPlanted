using UnityEngine;
using UnityEngine.UIElements;

namespace GardenPuzzle.Presentation
{
    // Original vector artwork, kept sharp as the paper canvas scales.
    public sealed class GardenMenuArt : VisualElement
    {
        public GardenMenuArt()
        {
            AddToClassList("garden-menu-art");pickingMode = PickingMode.Ignore;
            Prop("seeds", 85, -100, 195, 255, -23);
            Prop("pot", 1100, -100, 175, 225, 18);
            Prop("hose", 1240, 30, 340, 270, -8);
            Prop("watering", -145, 615, 370, 315, -20);
            Prop("trowel", 1290, 700, 150, 330, -40);
        }

        private void Prop(string kind, float x, float y, float width, float height, float angle)
        {
            var prop = new GardenPropArt(kind);
            prop.style.position = Position.Absolute;prop.style.left = x;prop.style.top = y;
            prop.style.width = width;prop.style.height = height;prop.style.rotate = new Rotate(Angle.Degrees(angle));
            Add(prop);
        }

    }

    internal sealed class GardenPaperArt : VisualElement
    {
        public GardenPaperArt()
        {
            AddToClassList("garden-paper-grain");pickingMode = PickingMode.Ignore;
            generateVisualContent += DrawPaper;
        }
        private void DrawPaper(MeshGenerationContext context)
        {
            float width = contentRect.width, height = contentRect.height;
            if(width <= 0 || height <= 0)return;
            float step = Mathf.Max(7, width / 256);
            int columns = Mathf.CeilToInt(width / step), rows = Mathf.CeilToInt(height / step);
            // Keep each mesh below UI Toolkit's 16-bit vertex limit.
            for(int start = 0;start < rows;start += 28)
            {
                int end = Mathf.Min(rows, start + 28);
                var mesh = context.Allocate(columns * (end - start) * 8, columns * (end - start) * 18);
                for(int y = start;y < end;y++)for(int x = 0;x < columns;x++)
                {
                    float jitter = ((x * 13 + y * 7) % 11) / 11f;
                    float px = x * step + (y % 2) * step * .5f, py = y * step;
                    float edge = Mathf.Clamp01(Vector2.Distance(new Vector2(px / width, py / height), new Vector2(.5f, .43f)) * 1.7f);
                    var tint = new Color32(89, 73, 88, (byte)(Mathf.Lerp(16, 57, edge) + jitter * 7));
                    float radius = 1.35f + jitter * .35f;
                    ushort index = (ushort)(((y - start) * columns + x) * 8);
                    for(int vertex = 0;vertex < 8;vertex++)
                    {
                        float angle = vertex * Mathf.PI / 4;
                        mesh.SetNextVertex(new Vertex{position = new Vector3(px + Mathf.Cos(angle) * radius, py + Mathf.Sin(angle) * radius, Vertex.nearZ), tint = tint});
                    }
                    for(int triangle = 1;triangle < 7;triangle++)
                    {
                        mesh.SetNextIndex(index);mesh.SetNextIndex((ushort)(index + triangle));mesh.SetNextIndex((ushort)(index + triangle + 1));
                    }
                }
            }
        }
    }

    internal sealed class GardenPropArt : VisualElement
    {
        private readonly string kind;
        private Painter2D painter;
        private Vector2 size;
        private static readonly Color Ink = PlantArt.Hex("3D3B58");
        private static readonly Color Mint = PlantArt.Hex("77AA91");
        private static readonly Color Cream = PlantArt.Hex("FFE7B6");
        private static readonly Color Terra = PlantArt.Hex("D98976");
        private static readonly Color Lavender = PlantArt.Hex("A59BC5");

        public GardenPropArt(string kind)
        {
            this.kind = kind;pickingMode = PickingMode.Ignore;
            generateVisualContent += Draw;
        }
        private Vector2 P(float x, float y) => new Vector2(x * size.x / 200, y * size.y / 200);
        private void Poly(Color fill, params Vector2[] points)
        {
            painter.BeginPath();painter.MoveTo(P(points[0].x, points[0].y));
            for(int i = 1;i < points.Length;i++)painter.LineTo(P(points[i].x, points[i].y));
            painter.ClosePath();painter.fillColor = fill;painter.Fill();painter.strokeColor = Ink;painter.lineWidth = 4.5f;painter.Stroke();
        }
        private void Oval(float x, float y, float rx, float ry, Color fill, bool outline = true)
        {
            painter.BeginPath();painter.MoveTo(P(x + rx, y));
            for(int i = 1;i <= 32;i++) {float angle = i * Mathf.PI * 2 / 32;painter.LineTo(P(x + Mathf.Cos(angle) * rx, y + Mathf.Sin(angle) * ry));}
            painter.ClosePath();painter.fillColor = fill;painter.Fill();
            if(outline) {painter.strokeColor = Ink;painter.lineWidth = 4.5f;painter.Stroke();}
        }
        private void Line(float x1, float y1, float x2, float y2, Color color, float width = 4)
        {
            painter.BeginPath();painter.MoveTo(P(x1, y1));painter.LineTo(P(x2, y2));painter.strokeColor = color;painter.lineWidth = width;painter.Stroke();
        }
        private void Curve(Vector2 a, Vector2 b, Vector2 c, Vector2 d, Color color, float width)
        {
            painter.BeginPath();painter.MoveTo(P(a.x, a.y));painter.BezierCurveTo(P(b.x, b.y), P(c.x, c.y), P(d.x, d.y));
            painter.strokeColor = color;painter.lineWidth = width;painter.Stroke();
        }
        private void Sprout(float x, float y)
        {
            Line(x, y, x, y - 40, Ink, 5);
            Oval(x - 12, y - 30, 15, 7, Mint);Oval(x + 13, y - 43, 16, 8, Mint);
        }
        private void Draw(MeshGenerationContext context)
        {
            painter = context.painter2D;size = contentRect.size;
            painter.lineCap = LineCap.Round;painter.lineJoin = LineJoin.Round;
            switch(kind)
            {
                case "seeds":
                    Poly(Cream, new Vector2(24, 12), new Vector2(173, 15), new Vector2(170, 184), new Vector2(22, 180));
                    Poly(Mint, new Vector2(24, 12), new Vector2(173, 15), new Vector2(172, 43), new Vector2(24, 41));
                    Line(35, 167, 157, 170, Ink, 3);Sprout(98, 140);
                    Oval(98, 143, 26, 6, Terra, false);
                    for(int i = 0;i < 3;i++)Oval(74 + i * 23, 63, 4, 3, Ink, false);
                    break;
                case "pot":
                    Sprout(98, 103);Sprout(120, 80);
                    Poly(Terra, new Vector2(48, 105), new Vector2(153, 105), new Vector2(139, 181), new Vector2(63, 181));
                    Poly(Terra, new Vector2(41, 98), new Vector2(159, 98), new Vector2(158, 119), new Vector2(43, 119));
                    Line(70, 135, 76, 166, Cream, 5);
                    break;
                case "watering":
                    Oval(58, 87, 38, 39, Mint);Oval(58, 87, 22, 24, Cream);
                    Poly(Mint, new Vector2(105, 112), new Vector2(143, 97), new Vector2(176, 49), new Vector2(190, 60), new Vector2(157, 125), new Vector2(121, 145));
                    Poly(Mint, new Vector2(63, 78), new Vector2(130, 78), new Vector2(144, 171), new Vector2(55, 171));
                    Oval(97, 78, 34, 8, Ink);Oval(97, 75, 35, 7, Mint);
                    Poly(Mint, new Vector2(166, 43), new Vector2(186, 38), new Vector2(199, 63), new Vector2(188, 77));
                    Line(80, 101, 75, 147, Cream, 6);
                    for(int i = 0;i < 3;i++)Line(179 + i * 6, 49 + i * 7, 181 + i * 6, 52 + i * 7, Ink, 3);
                    break;
                case "trowel":
                    Poly(Lavender, new Vector2(78, 13), new Vector2(120, 13), new Vector2(125, 74), new Vector2(114, 83), new Vector2(87, 82), new Vector2(77, 73));
                    Oval(100, 27, 9, 5, Cream);Line(100, 83, 101, 117, Ink, 12);
                    Poly(Mint, new Vector2(78, 113), new Vector2(123, 113), new Vector2(139, 145), new Vector2(102, 195), new Vector2(64, 145));
                    Line(102, 124, 102, 177, Cream, 5);
                    break;
                case "hose":
                    Curve(new Vector2(0, 35), new Vector2(73, 80), new Vector2(61, 4), new Vector2(114, 31), Ink, 14);
                    Curve(new Vector2(114, 31), new Vector2(181, 70), new Vector2(8, 110), new Vector2(65, 148), Ink, 14);
                    Curve(new Vector2(65, 148), new Vector2(160, 211), new Vector2(209, 60), new Vector2(123, 81), Ink, 14);
                    Curve(new Vector2(123, 81), new Vector2(60, 112), new Vector2(161, 178), new Vector2(211, 168), Ink, 14);
                    Curve(new Vector2(0, 35), new Vector2(73, 80), new Vector2(61, 4), new Vector2(114, 31), Mint, 7);
                    Curve(new Vector2(114, 31), new Vector2(181, 70), new Vector2(8, 110), new Vector2(65, 148), Mint, 7);
                    Curve(new Vector2(65, 148), new Vector2(160, 211), new Vector2(209, 60), new Vector2(123, 81), Mint, 7);
                    Curve(new Vector2(123, 81), new Vector2(60, 112), new Vector2(161, 178), new Vector2(211, 168), Mint, 7);
                    Poly(Terra, new Vector2(1, 29), new Vector2(24, 39), new Vector2(20, 54), new Vector2(-4, 44));
                    break;
            }
        }
    }
}
