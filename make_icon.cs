// 黑色打字猫 图标生成器(v7.3): WPF 渲染圆角方形底+圆润可爱猫头, 再打包多尺寸 .ico
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using SD = System.Drawing;

internal class IconMaker
{
    private const int Canvas = 512;

    private static System.Windows.Media.Color Hex(string s)
    {
        return (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(s);
    }
    private static SolidColorBrush Solid(string s)
    {
        var b = new SolidColorBrush(Hex(s));
        b.Freeze();
        return b;
    }

    // 圆角三角耳; side=-1 左 1 右
    private static PathGeometry EarGeo(int side)
    {
        double sign = side;
        var tip = new Point(256 + sign * 106, 105);
        var outer = new Point(256 + sign * 161, 222);
        var inner = new Point(256 + sign * 46, 202);
        var fig = new PathFigure { StartPoint = tip, IsClosed = true };
        // 用二次贝塞尔让三个角都圆润
        fig.Segments.Add(new QuadraticBezierSegment(outer, Mid(tip, outer), true));
        fig.Segments.Add(new QuadraticBezierSegment(inner, Mid(outer, inner), true));
        fig.Segments.Add(new QuadraticBezierSegment(tip, Mid(inner, tip), true));
        var g = new PathGeometry();
        g.Figures.Add(fig);
        return g;
    }
    private static Point Mid(Point a, Point b) { return new Point((a.X + b.X) / 2, (a.Y + b.Y) / 2); }

    private static UIElement BuildVisual()
    {
        var grid = new Grid { Width = Canvas, Height = Canvas };
        // 圆角方形背景(温暖奶油渐变)
        var bg = new Border { CornerRadius = new CornerRadius(112) };
        var bgGrad = new LinearGradientBrush
        {
            StartPoint = new Point(0, 0), EndPoint = new Point(0, 1)
        };
        bgGrad.GradientStops.Add(new GradientStop(Hex("#FCF7EE"), 0));
        bgGrad.GradientStops.Add(new GradientStop(Hex("#EADFC8"), 1));
        bg.Background = bgGrad;
        grid.Children.Add(bg);

        var cat = new Canvas();
        // 头下方软投影
        var shGrad = new RadialGradientBrush();
        shGrad.GradientStops.Add(new GradientStop(System.Windows.Media.Color.FromArgb(70, 60, 45, 30), 0));
        shGrad.GradientStops.Add(new GradientStop(System.Windows.Media.Color.FromArgb(0, 60, 45, 30), 1));
        cat.Children.Add(new Ellipse { Width = 300, Height = 42, Fill = shGrad, Margin = new Thickness(106, 392, 0, 0) });

        // 耳朵(先画, 头部盖住耳根)
        var fur = new SolidColorBrush();
        var furGrad = new RadialGradientBrush();
        furGrad.Center = new Point(0.42, 0.3);
        furGrad.GradientOrigin = new Point(0.42, 0.28);
        furGrad.RadiusX = 0.8; furGrad.RadiusY = 0.74;
        furGrad.GradientStops.Add(new GradientStop(Hex("#2C2C31"), 0));
        furGrad.GradientStops.Add(new GradientStop(Hex("#1B1B1F"), 0.55));
        furGrad.GradientStops.Add(new GradientStop(Hex("#121214"), 1));
        var earL = new System.Windows.Shapes.Path { Data = EarGeo(-1), Fill = furGrad };
        var earR = new System.Windows.Shapes.Path { Data = EarGeo(1), Fill = furGrad };
        cat.Children.Add(earL); cat.Children.Add(earR);
        // 内耳(粉色, 缩小)
        var innerPink = Solid("#C97A86");
        var inL = new System.Windows.Shapes.Path { Data = EarGeo(-1), Fill = innerPink,
            RenderTransform = new ScaleTransform(0.5, 0.55, 150, 160) };
        var inR = new System.Windows.Shapes.Path { Data = EarGeo(1), Fill = innerPink,
            RenderTransform = new ScaleTransform(0.5, 0.55, 362, 160) };
        cat.Children.Add(inL); cat.Children.Add(inR);

        // 头部(圆润大椭圆, 体积渐变)
        cat.Children.Add(new Ellipse { Width = 310, Height = 286, Fill = furGrad, Margin = new Thickness(101, 143, 0, 0) });

        // 眼睛(黄绿径向渐变)
        double[] eyeX = { 202, 310 };
        foreach (double ex in eyeX)
        {
            var eyeGrad = new RadialGradientBrush();
            eyeGrad.GradientStops.Add(new GradientStop(Hex("#DCE76A"), 0));
            eyeGrad.GradientStops.Add(new GradientStop(Hex("#C2D44C"), 0.7));
            eyeGrad.GradientStops.Add(new GradientStop(Hex("#AEC03E"), 1));
            cat.Children.Add(new Ellipse { Width = 100, Height = 100, Fill = eyeGrad,
                Margin = new Thickness(ex - 50, 230, 0, 0) });
            // 黑色竖瞳
            cat.Children.Add(new Ellipse { Width = 28, Height = 54, Fill = Solid("#121214"),
                Margin = new Thickness(ex - 14, 253, 0, 0) });
            // 双高光
            cat.Children.Add(new Ellipse { Width = 22, Height = 28, Fill = Solid("#FFFFFF"), Opacity = 0.92,
                Margin = new Thickness(ex - 22, 244, 0, 0) });
            cat.Children.Add(new Ellipse { Width = 11, Height = 13, Fill = Solid("#FFFFFF"), Opacity = 0.8,
                Margin = new Thickness(ex + 10, 278, 0, 0) });
        }
        // 腮红
        foreach (double bx in new double[] { 150, 362 })
            cat.Children.Add(new Ellipse { Width = 52, Height = 34, Fill = Solid("#F2A6B2"), Opacity = 0.55,
                Margin = new Thickness(bx - 26, 330, 0, 0) });
        // 小粉鼻
        cat.Children.Add(new Ellipse { Width = 22, Height = 16, Fill = Solid("#E08A98"),
            Margin = new Thickness(245, 336, 0, 0) });
        // w 嘴(浅色细描边)
        var mouth = new PathGeometry();
        var mf = new PathFigure { StartPoint = new Point(240, 360) };
        mf.Segments.Add(new QuadraticBezierSegment(new Point(256, 372), new Point(256, 360), true));
        mf.Segments.Add(new QuadraticBezierSegment(new Point(272, 372), new Point(272, 360), true));
        mouth.Figures.Add(mf);
        cat.Children.Add(new System.Windows.Shapes.Path
        {
            Data = mouth, Stroke = Solid("#5C5C66"), StrokeThickness = 3
        });

        grid.Children.Add(cat);
        return grid;
    }

    private static BitmapSource RenderMaster()
    {
        UIElement v = BuildVisual();
        v.Measure(new Size(Canvas, Canvas));
        v.Arrange(new Rect(0, 0, Canvas, Canvas));
        v.UpdateLayout();
        var rtb = new RenderTargetBitmap(Canvas, Canvas, 96, 96, PixelFormats.Pbgra32);
        rtb.Render(v);
        return rtb;
    }

    private static byte[] PngBytes(BitmapSource src, int size)
    {
        BitmapSource b = src;
        if (size != Canvas)
        {
            double f = (double)size / Canvas;
            b = new TransformedBitmap(src, new ScaleTransform(f, f));
        }
        using (var ms = new MemoryStream())
        {
            var enc = new PngBitmapEncoder();
            enc.Frames.Add(BitmapFrame.Create(b));
            enc.Save(ms);
            return ms.ToArray();
        }
    }

    // WPF 位图转 GDI(经 PNG 中转, 保持流存活)
    private static SD.Bitmap ToGdi(byte[] png)
    {
        var ms = new MemoryStream(png);
        return (SD.Bitmap)SD.Image.FromStream(ms);
    }

    // 传统 BMP(DIB)条目: 32bpp XOR + 全0 AND mask
    private static byte[] BmpBytes(byte[] png)
    {
        using (SD.Bitmap bmp = ToGdi(png))
        using (var ab = new SD.Bitmap(bmp.Width, bmp.Height, SD.Imaging.PixelFormat.Format32bppArgb))
        {
            using (SD.Graphics g = SD.Graphics.FromImage(ab))
            {
                g.Clear(SD.Color.Transparent);
                g.DrawImage(bmp, 0, 0, ab.Width, ab.Height);
            }
            int size = ab.Width;
            int andRow = ((size + 31) / 32) * 4;
            var data = ab.LockBits(new SD.Rectangle(0, 0, size, size),
                SD.Imaging.ImageLockMode.ReadOnly, SD.Imaging.PixelFormat.Format32bppArgb);
            var row = new byte[size * 4];
            using (var ms = new MemoryStream())
            using (var bw = new BinaryWriter(ms))
            {
                bw.Write((uint)40);
                bw.Write(size); bw.Write(size * 2);
                bw.Write((short)1); bw.Write((short)32);
                bw.Write((uint)0); bw.Write((uint)(size * size * 4));
                bw.Write(0); bw.Write(0); bw.Write(0); bw.Write(0);
                for (int y = size - 1; y >= 0; y--)
                {
                    System.Runtime.InteropServices.Marshal.Copy(
                        new IntPtr(data.Scan0.ToInt64() + y * data.Stride), row, 0, size * 4);
                    bw.Write(row);
                }
                ab.UnlockBits(data);
                bw.Write(new byte[andRow * size]);
                return ms.ToArray();
            }
        }
    }

    // 直接用指定图片作为图标底图(等比缩放到 512 画布)
    private static BitmapSource LoadImage(string path)
    {
        var bmp = BitmapFrame.Create(new Uri(path), BitmapCreateOptions.None, BitmapCacheOption.OnLoad);
        var tb = new TransformedBitmap(bmp, new ScaleTransform(512.0 / bmp.PixelWidth, 512.0 / bmp.PixelHeight));
        tb.Freeze();
        return tb;
    }

    [STAThread]
    public static void Main(string[] args)
    {
        BitmapSource master = (args.Length > 0 && File.Exists(args[0])) ? LoadImage(args[0]) : RenderMaster();
        int[] sizes = { 16, 32, 48, 64, 128, 256 };
        var datas = new List<byte[]>();
        foreach (int z in sizes)
        {
            byte[] png = PngBytes(master, z);
            datas.Add(z <= 48 ? BmpBytes(png) : png);
        }
        // 第 2 个参数可指定输出目录, 否则用 exe 所在目录
        string outDir = (args.Length > 1 && Directory.Exists(args[1])) ? args[1] : AppDomain.CurrentDomain.BaseDirectory;
        string outPath = System.IO.Path.Combine(outDir, "黑色打字猫.ico");
        using (var fs = new FileStream(outPath, FileMode.Create, FileAccess.Write))
        using (var w = new BinaryWriter(fs))
        {
            w.Write((ushort)0); w.Write((ushort)1); w.Write((ushort)sizes.Length);
            int offset = 6 + 16 * sizes.Length;
            for (int i = 0; i < sizes.Length; i++)
            {
                int z = sizes[i];
                w.Write((byte)(z >= 256 ? 0 : z));
                w.Write((byte)(z >= 256 ? 0 : z));
                w.Write((byte)0); w.Write((byte)0);
                w.Write((ushort)1); w.Write((ushort)32);
                w.Write((uint)datas[i].Length); w.Write((uint)offset);
                offset += datas[i].Length;
            }
            foreach (byte[] p in datas) w.Write(p);
        }
        Console.WriteLine("ICO written: " + outPath);
        string shotDir = System.IO.Path.Combine(outDir, "开发资料", "_shots");
        if (Directory.Exists(shotDir))
            File.WriteAllBytes(System.IO.Path.Combine(shotDir, "icon_256_preview.png"), PngBytes(master, 256));
    }
}
