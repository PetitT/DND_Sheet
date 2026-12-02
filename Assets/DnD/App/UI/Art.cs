using UnityEngine;
using UnityEngine.UIElements;

namespace DnD.App
{
    /// <summary>
    /// Vector ornaments drawn with Painter2D. They take their colors from USS: the stroke uses the
    /// element's `color`, and fills use the custom property `--fill`, so all styling stays in App.uss.
    /// </summary>
    public abstract class Ornament : VisualElement
    {
        static readonly CustomStyleProperty<Color> FillProperty = new CustomStyleProperty<Color>("--fill");
        static readonly CustomStyleProperty<float> StrokeProperty = new CustomStyleProperty<float>("--stroke");

        protected Color Fill { get; private set; } = Color.clear;
        protected float Stroke { get; private set; } = 1.5f;
        protected Color Ink => resolvedStyle.color;

        protected Ornament()
        {
            pickingMode = PickingMode.Ignore;
            generateVisualContent += Draw;
            RegisterCallback<CustomStyleResolvedEvent>(e =>
            {
                if (e.customStyle.TryGetValue(FillProperty, out var fill)) Fill = fill;
                if (e.customStyle.TryGetValue(StrokeProperty, out var stroke)) Stroke = stroke;
                MarkDirtyRepaint();
            });
        }

        protected abstract void Draw(MeshGenerationContext mgc);

        protected Painter2D Pen(MeshGenerationContext mgc)
        {
            var p = mgc.painter2D;
            p.strokeColor = Ink;
            p.fillColor = Fill;
            p.lineWidth = Stroke;
            p.lineJoin = LineJoin.Round;
            p.lineCap = LineCap.Round;
            return p;
        }
    }

    /// <summary>A horizontal rule with a center diamond and end dots: ——•——◆——•——</summary>
    public class Divider : Ornament
    {
        public Divider() => AddToClassList("divider");

        protected override void Draw(MeshGenerationContext mgc)
        {
            var r = contentRect;
            if (r.width < 20) return;
            var p = Pen(mgc);
            float y = r.height / 2, cx = r.width / 2, d = 4.5f;
            p.BeginPath();
            p.MoveTo(new Vector2(4, y));
            p.LineTo(new Vector2(cx - d - 5, y));
            p.MoveTo(new Vector2(cx + d + 5, y));
            p.LineTo(new Vector2(r.width - 4, y));
            p.Stroke();

            p.fillColor = Ink;
            p.BeginPath();
            p.MoveTo(new Vector2(cx, y - d));
            p.LineTo(new Vector2(cx + d, y));
            p.LineTo(new Vector2(cx, y + d));
            p.LineTo(new Vector2(cx - d, y));
            p.ClosePath();
            p.Fill();
            Dot(p, new Vector2(2, y), 1.8f);
            Dot(p, new Vector2(r.width - 2, y), 1.8f);
        }

        static void Dot(Painter2D p, Vector2 c, float radius)
        {
            p.BeginPath();
            p.Arc(c, radius, Angle.Degrees(0), Angle.Degrees(360));
            p.Fill();
        }
    }

    /// <summary>Scroll-like flourishes in the four corners of its parent (place it absolutely over a card).</summary>
    public class CornerFlourish : Ornament
    {
        public CornerFlourish() => AddToClassList("corner-flourish");

        protected override void Draw(MeshGenerationContext mgc)
        {
            var r = contentRect;
            if (r.width < 40 || r.height < 40) return;
            var p = Pen(mgc);
            Corner(p, new Vector2(0, 0), 1, 1);
            Corner(p, new Vector2(r.width, 0), -1, 1);
            Corner(p, new Vector2(0, r.height), 1, -1);
            Corner(p, new Vector2(r.width, r.height), -1, -1);
        }

        static void Corner(Painter2D p, Vector2 o, float sx, float sy)
        {
            Vector2 P(float x, float y) => new Vector2(o.x + x * sx, o.y + y * sy);
            const float len = 18, inset = 4;
            p.BeginPath();
            p.MoveTo(P(inset, inset + len));
            p.LineTo(P(inset, inset));
            p.LineTo(P(inset + len, inset));
            p.Stroke();
            // Inner curl.
            p.BeginPath();
            p.MoveTo(P(inset + 4, inset + 11));
            p.BezierCurveTo(P(inset + 4, inset + 5), P(inset + 5, inset + 4), P(inset + 11, inset + 4));
            p.Stroke();
            p.fillColor = p.strokeColor;
            p.BeginPath();
            p.Arc(P(inset + 8, inset + 8), 1.6f, Angle.Degrees(0), Angle.Degrees(360));
            p.Fill();
        }
    }

    /// <summary>A twenty-sided die seen face-on, with the character level in the middle.</summary>
    public class D20Badge : Ornament
    {
        readonly Label number;

        public D20Badge(string text)
        {
            AddToClassList("d20");
            number = new Label(text);
            number.AddToClassList("d20-number");
            number.pickingMode = PickingMode.Ignore;
            Add(number);
        }

        protected override void Draw(MeshGenerationContext mgc)
        {
            var r = contentRect;
            float cx = r.width / 2, cy = r.height / 2, rad = Mathf.Min(r.width, r.height) / 2 - Stroke;
            var hex = new Vector2[6];
            for (int i = 0; i < 6; i++)
            {
                float a = Mathf.Deg2Rad * (-90 + 60 * i);
                hex[i] = new Vector2(cx + rad * Mathf.Cos(a), cy + rad * Mathf.Sin(a));
            }
            // Inner face: a triangle pointing up, as on a d20 resting on a face.
            float ir = rad * 0.58f;
            var tri = new Vector2[3];
            for (int i = 0; i < 3; i++)
            {
                float a = Mathf.Deg2Rad * (-90 + 120 * i);
                tri[i] = new Vector2(cx + ir * Mathf.Cos(a), cy + ir * Mathf.Sin(a) + rad * 0.06f);
            }

            var p = Pen(mgc);
            p.BeginPath();
            p.MoveTo(hex[0]);
            for (int i = 1; i < 6; i++) p.LineTo(hex[i]);
            p.ClosePath();
            p.Fill();
            p.Stroke();

            p.lineWidth = Stroke * 0.7f;
            p.BeginPath();
            p.MoveTo(tri[0]);
            p.LineTo(tri[1]);
            p.LineTo(tri[2]);
            p.ClosePath();
            p.Stroke();
            // Facet edges from the inner face to the outer corners.
            int[][] links = { new[] { 0, 0 }, new[] { 0, 1 }, new[] { 0, 5 }, new[] { 1, 1 }, new[] { 1, 2 }, new[] { 1, 3 }, new[] { 2, 3 }, new[] { 2, 4 }, new[] { 2, 5 } };
            p.BeginPath();
            foreach (var l in links)
            {
                p.MoveTo(tri[l[0]]);
                p.LineTo(hex[l[1]]);
            }
            p.Stroke();
        }
    }

    /// <summary>Small line icons on a 24x24 grid, scaled to the element's size.</summary>
    public class Icon : Ornament
    {
        public enum Kind { Shield, Scroll, Star, Sword, Sparkle, Book, Back, Dots, Plus }

        readonly Kind kind;

        public Icon(Kind kind)
        {
            this.kind = kind;
            AddToClassList("icon");
        }

        protected override void Draw(MeshGenerationContext mgc)
        {
            var r = contentRect;
            float s = Mathf.Min(r.width, r.height) / 24f;
            var off = new Vector2((r.width - 24 * s) / 2, (r.height - 24 * s) / 2);
            Vector2 P(float x, float y) => off + new Vector2(x * s, y * s);
            var p = Pen(mgc);
            p.lineWidth = Stroke * Mathf.Max(1f, s);
            p.fillColor = Ink;

            switch (kind)
            {
                case Kind.Shield:
                    p.BeginPath();
                    p.MoveTo(P(12, 2.5f));
                    p.LineTo(P(20, 5.5f));
                    p.LineTo(P(20, 11));
                    p.BezierCurveTo(P(20, 16), P(16.5f, 19.8f), P(12, 21.5f));
                    p.BezierCurveTo(P(7.5f, 19.8f), P(4, 16), P(4, 11));
                    p.LineTo(P(4, 5.5f));
                    p.ClosePath();
                    p.Stroke();
                    p.BeginPath();
                    p.MoveTo(P(12, 6.5f)); p.LineTo(P(12, 18));
                    p.MoveTo(P(7.5f, 10.5f)); p.LineTo(P(16.5f, 10.5f));
                    p.Stroke();
                    break;

                case Kind.Scroll:
                    p.BeginPath();
                    p.MoveTo(P(7, 4));
                    p.LineTo(P(19, 4));
                    p.BezierCurveTo(P(21.5f, 4), P(21.5f, 8), P(19, 8));
                    p.LineTo(P(17, 8));
                    p.LineTo(P(17, 18));
                    p.BezierCurveTo(P(17, 20.5f), P(15.5f, 21), P(14, 21));
                    p.LineTo(P(5, 21));
                    p.BezierCurveTo(P(2.5f, 21), P(2.5f, 17), P(5, 17));
                    p.LineTo(P(7, 17));
                    p.LineTo(P(7, 4));
                    p.Stroke();
                    p.BeginPath();
                    p.MoveTo(P(10, 9)); p.LineTo(P(14, 9));
                    p.MoveTo(P(10, 12)); p.LineTo(P(14, 12));
                    p.MoveTo(P(10, 15)); p.LineTo(P(13, 15));
                    p.Stroke();
                    break;

                case Kind.Star:
                    p.BeginPath();
                    for (int i = 0; i < 10; i++)
                    {
                        float a = Mathf.Deg2Rad * (-90 + 36 * i);
                        float rad = i % 2 == 0 ? 9.5f : 4f;
                        var pt = P(12 + rad * Mathf.Cos(a), 12.5f + rad * Mathf.Sin(a));
                        if (i == 0) p.MoveTo(pt); else p.LineTo(pt);
                    }
                    p.ClosePath();
                    p.Stroke();
                    break;

                case Kind.Sword:
                    p.BeginPath();
                    p.MoveTo(P(20.5f, 3.5f));
                    p.LineTo(P(20, 7));
                    p.LineTo(P(10, 17));
                    p.LineTo(P(7, 14));
                    p.LineTo(P(17, 4));
                    p.ClosePath();
                    p.Stroke();
                    p.BeginPath();
                    p.MoveTo(P(5, 12.5f)); p.LineTo(P(11.5f, 19));
                    p.MoveTo(P(8, 16)); p.LineTo(P(4.5f, 19.5f));
                    p.Stroke();
                    p.BeginPath();
                    p.Arc(P(3.8f, 20.2f), 1.6f * s, Angle.Degrees(0), Angle.Degrees(360));
                    p.Fill();
                    break;

                case Kind.Sparkle:
                    Sparkle(p, P, 11, 13, 9);
                    Sparkle(p, P, 19, 5, 3.5f);
                    break;

                case Kind.Book:
                    p.BeginPath();
                    p.MoveTo(P(12, 6.5f));
                    p.BezierCurveTo(P(9, 4.5f), P(5.5f, 4.5f), P(3, 5.5f));
                    p.LineTo(P(3, 19));
                    p.BezierCurveTo(P(5.5f, 18), P(9, 18), P(12, 20));
                    p.BezierCurveTo(P(15, 18), P(18.5f, 18), P(21, 19));
                    p.LineTo(P(21, 5.5f));
                    p.BezierCurveTo(P(18.5f, 4.5f), P(15, 4.5f), P(12, 6.5f));
                    p.ClosePath();
                    p.Stroke();
                    p.BeginPath();
                    p.MoveTo(P(12, 6.5f)); p.LineTo(P(12, 20));
                    p.Stroke();
                    break;

                case Kind.Back:
                    p.BeginPath();
                    p.MoveTo(P(15, 4.5f)); p.LineTo(P(7.5f, 12)); p.LineTo(P(15, 19.5f));
                    p.Stroke();
                    break;

                case Kind.Dots:
                    foreach (var x in new[] { 5f, 12f, 19f })
                    {
                        p.BeginPath();
                        p.Arc(P(x, 12), 1.9f * s, Angle.Degrees(0), Angle.Degrees(360));
                        p.Fill();
                    }
                    break;

                case Kind.Plus:
                    p.BeginPath();
                    p.MoveTo(P(12, 5)); p.LineTo(P(12, 19));
                    p.MoveTo(P(5, 12)); p.LineTo(P(19, 12));
                    p.Stroke();
                    break;
            }
        }

        static void Sparkle(Painter2D p, System.Func<float, float, Vector2> P, float cx, float cy, float r)
        {
            float k = r * 0.18f;
            p.BeginPath();
            p.MoveTo(P(cx, cy - r));
            p.QuadraticCurveTo(P(cx + k, cy - k), P(cx + r, cy));
            p.QuadraticCurveTo(P(cx + k, cy + k), P(cx, cy + r));
            p.QuadraticCurveTo(P(cx - k, cy + k), P(cx - r, cy));
            p.QuadraticCurveTo(P(cx - k, cy - k), P(cx, cy - r));
            p.ClosePath();
            p.Fill();
        }
    }
}
