namespace TestGraphicsDrawing;

public class PieChartDrawable : IDrawable
{
    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        float centerX = dirtyRect.Width / 2;
        float centerY = dirtyRect.Height / 2;
        float radius = Math.Min(centerX, centerY) - 40;

        // Pie chart data
        var segments = new (float Value, Color Color, string Label)[]
        {
            (35, Colors.CornflowerBlue, "Sales"),
            (25, Colors.Coral, "Marketing"),
            (20, Colors.MediumSeaGreen, "R&D"),
            (15, Colors.MediumPurple, "Support"),
            (5, Colors.Gold, "Other")
        };

        // Draw shadow for the pie
        canvas.SaveState();
        canvas.SetShadow(new SizeF(4, 4), 6, Colors.Gray);
        canvas.FillColor = Colors.White;
        canvas.FillCircle(centerX, centerY, radius);
        canvas.RestoreState();

        // Draw pie segments using arcs/paths
        float startAngle = 0;
        float total = segments.Sum(s => s.Value);

        foreach (var segment in segments)
        {
            float sweepAngle = (segment.Value / total) * 360;

            // Create pie slice path
            var path = new PathF();
            path.MoveTo(centerX, centerY);
            
            // Calculate arc points
            float startRad = (float)(startAngle * Math.PI / 180);
            float endRad = (float)((startAngle + sweepAngle) * Math.PI / 180);
            
            float x1 = centerX + radius * (float)Math.Cos(startRad);
            float y1 = centerY + radius * (float)Math.Sin(startRad);
            
            path.LineTo(x1, y1);
            path.AddArc(centerX - radius, centerY - radius, 
                       centerX + radius, centerY + radius, 
                       startAngle, startAngle + sweepAngle, false);
            path.Close();

            canvas.FillColor = segment.Color;
            canvas.FillPath(path);

            // Draw segment border
            canvas.StrokeColor = Colors.White;
            canvas.StrokeSize = 2;
            canvas.DrawPath(path);

            startAngle += sweepAngle;
        }

        // Draw center circle (donut hole effect)
        canvas.FillColor = Colors.White;
        canvas.FillCircle(centerX, centerY, radius * 0.4f);
        canvas.StrokeColor = Colors.LightGray;
        canvas.StrokeSize = 1;
        canvas.DrawCircle(centerX, centerY, radius * 0.4f);

        // Draw title text
        canvas.FontColor = Colors.DarkSlateGray;
        canvas.FontSize = 20;
        canvas.Font = Microsoft.Maui.Graphics.Font.Default;
        canvas.DrawString("Budget Distribution", 0, 10, dirtyRect.Width, 30,
            HorizontalAlignment.Center, VerticalAlignment.Center);

        // Draw center text
        canvas.FontSize = 16;
        canvas.FontColor = Colors.DimGray;
        canvas.DrawString("2024", centerX - 30, centerY - 10, 60, 20,
            HorizontalAlignment.Center, VerticalAlignment.Center);

        // Draw legend with rectangles and text
        float legendX = 20;
        float legendY = dirtyRect.Height - 80;
        float boxSize = 14;
        float legendSpacing = 70;

        for (int i = 0; i < segments.Length; i++)
        {
            float x = legendX + (i * legendSpacing);
            
            // Legend color box (rectangle)
            canvas.FillColor = segments[i].Color;
            canvas.FillRoundedRectangle(x, legendY, boxSize, boxSize, 3);
            canvas.StrokeColor = Colors.DarkGray;
            canvas.StrokeSize = 1;
            canvas.DrawRoundedRectangle(x, legendY, boxSize, boxSize, 3);

            // Legend label text
            canvas.FontColor = Colors.DimGray;
            canvas.FontSize = 11;
            canvas.DrawString(segments[i].Label, x, legendY + boxSize + 4, 
                HorizontalAlignment.Left);
        }

        // Draw decorative lines
        canvas.StrokeColor = Colors.LightGray;
        canvas.StrokeSize = 1;
        canvas.StrokeDashPattern = new float[] { 4, 2 };
        canvas.DrawLine(20, legendY - 15, dirtyRect.Width - 20, legendY - 15);

        // Draw outer border rectangle
        canvas.StrokeDashPattern = null;
        canvas.StrokeColor = Colors.Silver;
        canvas.StrokeSize = 2;
        canvas.DrawRoundedRectangle(5, 5, dirtyRect.Width - 10, dirtyRect.Height - 10, 10);
    }
}
