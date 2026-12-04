using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;

// Хулганаар чөлөөтэй зурдаг цонх. UI-г кодоор үүсгэнэ, Form1.Designer.cs хэрэггүй.
//   Зүүн товч дарж чирвэл зурна
//   Ctrl+Z  - сүүлийн зураасыг буцаана
//   Delete  - бүгдийг арилгана
//   Ctrl+S  - зургийг PNG болгон хадгална
public class Form1 : Form
{
    readonly List<List<Point>> strokes = new List<List<Point>>();
    List<Point>? current;

    readonly Pen pen = new Pen(Color.Black, 2f)
    {
        StartCap = LineCap.Round,
        EndCap = LineCap.Round,
        LineJoin = LineJoin.Round
    };

    public Form1()
    {
        Text = "Form1";
        ClientSize = new Size(360, 150);
        BackColor = Color.FromArgb(236, 233, 216);   // Windows XP-ийн бүдүүвч өнгө
        DoubleBuffered = true;                       // анивчихаас сэргийлнэ
        KeyPreview = true;
        Cursor = Cursors.Cross;
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (e.Button != MouseButtons.Left) return;

        current = new List<Point> { e.Location };
        strokes.Add(current);
        Invalidate();
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        if (current == null || e.Button != MouseButtons.Left) return;

        current.Add(e.Location);
        Invalidate();
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        current = null;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        DrawStrokes(e.Graphics);
    }

    void DrawStrokes(Graphics g)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        foreach (var stroke in strokes)
        {
            if (stroke.Count == 1)
            {
                // Нэг товшилт = жижиг цэг
                var p = stroke[0];
                g.FillEllipse(Brushes.Black, p.X - 1, p.Y - 1, 3, 3);
            }
            else if (stroke.Count >= 2)
            {
                g.DrawLines(pen, stroke.ToArray());
            }
        }
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);

        if (e.Control && e.KeyCode == Keys.Z)
        {
            if (strokes.Count > 0) strokes.RemoveAt(strokes.Count - 1);
            current = null;
            Invalidate();
        }
        else if (e.KeyCode == Keys.Delete)
        {
            strokes.Clear();
            current = null;
            Invalidate();
        }
        else if (e.Control && e.KeyCode == Keys.S)
        {
            SaveImage();
        }
    }

    void SaveImage()
    {
        using var dlg = new SaveFileDialog
        {
            Filter = "PNG зураг|*.png",
            FileName = "zurag.png"
        };
        if (dlg.ShowDialog() != DialogResult.OK) return;

        using var bmp = new Bitmap(ClientSize.Width, ClientSize.Height);
        using (var g = Graphics.FromImage(bmp))
        {
            g.Clear(BackColor);
            DrawStrokes(g);
        }
        bmp.Save(dlg.FileName, ImageFormat.Png);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) pen.Dispose();
        base.Dispose(disposing);
    }
}