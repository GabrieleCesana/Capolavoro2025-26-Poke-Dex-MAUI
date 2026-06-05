using PokeDex.MAUI.Models;

namespace PokeDex.MAUI.Views;

public class StatRadarDrawable : IDrawable
{
    private const int Vertices = 6;
    private const float MaxValue = 255f;
    private static readonly float[] GridLevels = [50, 100, 150, 200, 255];
    private static readonly float StartAngle = -90f;

    public IReadOnlyList<StatDto> Stats { get; set; } = [];
    public Color FillColor { get; set; } = Color.FromArgb("#7AC74C");
    public Color GridColor { get; set; } = Colors.Gray;

    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        var cx = dirtyRect.Center.X;
        var cy = dirtyRect.Center.Y;
        var radius = Math.Min(dirtyRect.Width, dirtyRect.Height) * 0.42f;
        var labelOffset = radius * 0.22f;

        DrawGrid(canvas, cx, cy, radius);

        if (Stats.Count == Vertices)
        {
            DrawDataPolygon(canvas, cx, cy, radius);
        }

        DrawLabels(canvas, cx, cy, radius + labelOffset);
    }

    private void DrawGrid(ICanvas canvas, float cx, float cy, float radius)
    {
        canvas.StrokeColor = GridColor;
        canvas.StrokeSize = 1;
        canvas.StrokeDashPattern = [4, 4];
        canvas.StrokeLineCap = LineCap.Round;

        foreach (var level in GridLevels)
        {
            var r = (level / MaxValue) * radius;
            DrawPolygon(canvas, cx, cy, r);
        }

        canvas.StrokeDashPattern = null;
        canvas.StrokeSize = 1.5f;

        for (var i = 0; i < Vertices; i++)
        {
            var angle = StartAngle + (360f / Vertices) * i;
            var rad = angle * MathF.PI / 180f;
            var x = cx + radius * MathF.Cos(rad);
            var y = cy + radius * MathF.Sin(rad);
            canvas.DrawLine(cx, cy, x, y);
        }
    }

    private void DrawDataPolygon(ICanvas canvas, float cx, float cy, float radius)
    {
        var points = new PointF[Vertices];

        for (var i = 0; i < Vertices; i++)
        {
            var value = Stats[i].BaseValue;
            var r = (value / MaxValue) * radius;
            var angle = StartAngle + (360f / Vertices) * i;
            var rad = angle * MathF.PI / 180f;
            points[i] = new PointF(
                cx + r * MathF.Cos(rad),
                cy + r * MathF.Sin(rad));
        }

        var path = new PathF();
        path.MoveTo(points[0]);
        for (var i = 1; i < points.Length; i++)
        {
            path.LineTo(points[i]);
        }
        path.Close();

        canvas.FillColor = FillColor.WithAlpha(0.35f);
        canvas.FillPath(path);

        canvas.StrokeColor = FillColor;
        canvas.StrokeSize = 2.5f;
        canvas.StrokeLineJoin = LineJoin.Round;
        canvas.DrawPath(path);

        for (var i = 0; i < points.Length; i++)
        {
            canvas.FillColor = FillColor;
            canvas.FillCircle(points[i].X, points[i].Y, 4);
        }
    }

    private void DrawLabels(ICanvas canvas, float cx, float cy, float radius)
    {
        canvas.FontSize = 12;
        canvas.FontColor = GridColor;

        for (var i = 0; i < Vertices; i++)
        {
            var angle = StartAngle + (360f / Vertices) * i;
            var rad = angle * MathF.PI / 180f;
            var x = cx + radius * MathF.Cos(rad);
            var y = cy + radius * MathF.Sin(rad);

            var label = i < Stats.Count ? Stats[i].AbbreviatedName : "—";

            var offsetX = MathF.Cos(rad) * 8;
            var offsetY = MathF.Sin(rad) * 8;

            var ha = Math.Abs(offsetX) < 1 ? HorizontalAlignment.Center
                : offsetX > 0 ? HorizontalAlignment.Left
                : HorizontalAlignment.Right;

            canvas.DrawString(label, x + offsetX, y + offsetY, ha);
        }
    }

    private static void DrawPolygon(ICanvas canvas, float cx, float cy, float radius)
    {
        var path = new PathF();
        for (var i = 0; i < Vertices; i++)
        {
            var angle = StartAngle + (360f / Vertices) * i;
            var rad = angle * MathF.PI / 180f;
            var x = cx + radius * MathF.Cos(rad);
            var y = cy + radius * MathF.Sin(rad);

            if (i == 0)
            {
                path.MoveTo(x, y);
            }
            else
            {
                path.LineTo(x, y);
            }
        }
        path.Close();
        canvas.DrawPath(path);
    }
}
