using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Reflection;
using System.Windows.Forms;

namespace EczaneOtomasyonu_1
{
    public static class UiTema
    {
        // Referans görsel renk paleti
        public static readonly Color SidebarBg = Color.FromArgb(18, 43, 81);            // #122B51
        public static readonly Color SidebarHover = Color.FromArgb(30, 58, 106);        // #1E3A6A
        public static readonly Color SidebarActiveStart = Color.FromArgb(37, 109, 235); // #256DEB
        public static readonly Color SidebarActiveEnd = Color.FromArgb(26, 86, 219);    // #1A56DB
        public static readonly Color SidebarText = Color.FromArgb(226, 232, 240);       // #E2E8F0
        public static readonly Color SidebarMutedText = Color.FromArgb(180, 198, 224);

        public static readonly Color PageBg = Color.FromArgb(243, 246, 250);            // #F3F6FA
        public static readonly Color CardBg = Color.White;
        public static readonly Color CardBorder = Color.FromArgb(226, 232, 240);        // #E2E8F0
        public static readonly Color CardShadow = Color.FromArgb(16, 15, 38, 76);

        public static readonly Color TitleText = Color.FromArgb(15, 38, 76);            // #0F264C
        public static readonly Color BodyText = Color.FromArgb(30, 41, 59);             // #1E293B
        public static readonly Color MutedText = Color.FromArgb(100, 116, 139);         // #64748B
        public static readonly Color SubtleText = Color.FromArgb(148, 163, 184);        // #94A3B8
        public static readonly Color InputBorder = Color.FromArgb(203, 213, 225);       // #CBD5E1
        public static readonly Color InputBg = Color.White;

        // DataGridView renkleri (yüksek kontrast)
        public static readonly Color GridHeaderBg = Color.FromArgb(241, 245, 249);      // #F1F5F9
        public static readonly Color GridHeaderText = Color.FromArgb(51, 65, 85);       // #334155
        public static readonly Color GridRowBg = Color.White;
        public static readonly Color GridAltRowBg = Color.FromArgb(248, 250, 252);      // #F8FAFC
        public static readonly Color GridRowText = Color.FromArgb(30, 41, 59);          // #1E293B
        public static readonly Color GridLine = Color.FromArgb(232, 238, 245);          // #E8EEF5
        public static readonly Color GridSelectBg = Color.FromArgb(219, 234, 254);      // #DBEAFE
        public static readonly Color GridSelectText = Color.FromArgb(15, 38, 76);       // #0F264C

        // KPI kart temaları
        public static readonly Color KpiBlueStart = Color.FromArgb(247, 250, 255);
        public static readonly Color KpiBlueEnd = Color.FromArgb(236, 244, 255);
        public static readonly Color KpiBlueBorder = Color.FromArgb(215, 231, 253);
        public static readonly Color KpiBlueIconBg = Color.FromArgb(144, 194, 252);
        public static readonly Color KpiBlueAccent = Color.FromArgb(37, 99, 235);

        public static readonly Color KpiTealStart = Color.FromArgb(245, 253, 252);
        public static readonly Color KpiTealEnd = Color.FromArgb(230, 249, 247);
        public static readonly Color KpiTealBorder = Color.FromArgb(202, 240, 237);
        public static readonly Color KpiTealIconBg = Color.FromArgb(138, 224, 220);
        public static readonly Color KpiTealAccent = Color.FromArgb(13, 148, 136);

        public static readonly Color KpiGreenStart = Color.FromArgb(244, 253, 249);
        public static readonly Color KpiGreenEnd = Color.FromArgb(228, 248, 239);
        public static readonly Color KpiGreenBorder = Color.FromArgb(200, 238, 222);
        public static readonly Color KpiGreenIconBg = Color.FromArgb(148, 232, 196);
        public static readonly Color KpiGreenAccent = Color.FromArgb(16, 185, 129);

        // CRUD buton renkleri
        public static readonly Color BtnEkle = Color.FromArgb(16, 185, 129);            // #10B981
        public static readonly Color BtnGuncelle = Color.FromArgb(37, 99, 235);         // #2563EB
        public static readonly Color BtnSil = Color.FromArgb(239, 68, 68);              // #EF4444
        public static readonly Color BtnTemizle = Color.FromArgb(100, 116, 139);        // #64748B

        // Durum rozeti renkleri
        public static readonly Color ActiveBadgeBg = Color.FromArgb(230, 250, 243);
        public static readonly Color ActiveBadgeBorder = Color.FromArgb(184, 238, 219);
        public static readonly Color ActiveBadgeDot = Color.FromArgb(16, 185, 129);
        public static readonly Color ActiveBadgeText = Color.FromArgb(15, 118, 110);

        public static readonly Color WarningAccent = Color.FromArgb(239, 68, 68);
        public static readonly Color WarningBadgeBg = Color.FromArgb(254, 236, 236);
        public static readonly Color WarningBadgeText = Color.FromArgb(220, 38, 38);

        public static readonly Color LinkBlue = Color.FromArgb(37, 99, 235);

        public static void DoubleBufferAc(Control ctrl)
        {
            if (ctrl == null) return;
            try
            {
                PropertyInfo prop = typeof(Control).GetProperty("DoubleBuffered",
                    BindingFlags.Instance | BindingFlags.NonPublic);
                prop?.SetValue(ctrl, true, null);
            }
            catch
            {
            }
        }

        public static GraphicsPath YuvarlakDikdortgen(RectangleF rect, float radius)
        {
            GraphicsPath path = new GraphicsPath();
            if (radius <= 0f)
            {
                path.AddRectangle(rect);
                return path;
            }

            float d = radius * 2f;
            if (d > rect.Width) d = rect.Width;
            if (d > rect.Height) d = rect.Height;

            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        public static void YumusakCizimAyarla(Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
        }

        public static void KartCiz(Graphics g, int width, int height, Color bgStart, Color bgEnd, Color borderColor, float radius = 12f)
        {
            YumusakCizimAyarla(g);
            RectangleF shadowRect = new RectangleF(1f, 3f, width - 3f, height - 4f);
            using (GraphicsPath sp = YuvarlakDikdortgen(shadowRect, radius))
            using (SolidBrush sb = new SolidBrush(CardShadow))
            {
                g.FillPath(sb, sp);
            }

            RectangleF cardRect = new RectangleF(1f, 1f, width - 3f, height - 5f);
            using (GraphicsPath cp = YuvarlakDikdortgen(cardRect, radius))
            {
                using (LinearGradientBrush bg = new LinearGradientBrush(cardRect, bgStart, bgEnd, LinearGradientMode.ForwardDiagonal))
                {
                    g.FillPath(bg, cp);
                }
                using (Pen borderPen = new Pen(borderColor, 1f))
                {
                    g.DrawPath(borderPen, cp);
                }
            }
        }

        public static void KpiKartUygula(Panel pnl, Color bgStart, Color bgEnd, Color borderColor, Color iconCircleColor, string iconTipi)
        {
            DoubleBufferAc(pnl);
            pnl.BackColor = Color.Transparent;
            pnl.BorderStyle = BorderStyle.None;
            pnl.Paint += (s, e) =>
            {
                Graphics g = e.Graphics;
                KartCiz(g, pnl.Width, pnl.Height, bgStart, bgEnd, borderColor, 12f);

                // Sol üst yuvarlak ikon rozeti
                RectangleF circleRect = new RectangleF(20f, 18f, 44f, 44f);
                using (SolidBrush cb = new SolidBrush(Color.FromArgb(180, iconCircleColor)))
                {
                    g.FillEllipse(cb, circleRect);
                }
                using (SolidBrush inner = new SolidBrush(iconCircleColor))
                {
                    g.FillEllipse(inner, 23f, 21f, 38f, 38f);
                }

                // İkon çizimi (sol üst daire)
                if (iconTipi == "ilac")
                {
                    IlacIkonuCiz(g, 33f, 31f, 18f, Color.White, 2f);
                    // Sağ alt dekoratif ikon
                    IlacIkonuCiz(g, pnl.Width - 68f, pnl.Height - 62f, 44f, Color.FromArgb(175, 206, 252), 2.5f);
                }
                else if (iconTipi == "hasta")
                {
                    KullaniciIkonuCiz(g, 33f, 30f, 18f, Color.White);
                    // Sağ alt dekoratif grup ikonu
                    GrupIkonuCiz(g, pnl.Width - 78f, pnl.Height - 62f, 54f, Color.FromArgb(148, 224, 222));
                }
                else if (iconTipi == "satis")
                {
                    SepetIkonuCiz(g, 31f, 30f, 20f, Color.FromArgb(16, 185, 129), 2f);
                    // Sağ alt dekoratif grafik ikonu
                    GrafikIkonuCiz(g, pnl.Width - 68f, pnl.Height - 64f, 44f, Color.FromArgb(16, 185, 129));
                }
            };
            pnl.Resize += (s, e) => pnl.Invalidate();
        }

        public static void BeyazKartPanelUygula(Panel pnl, float radius = 12f)
        {
            DoubleBufferAc(pnl);
            pnl.BackColor = Color.Transparent;
            pnl.BorderStyle = BorderStyle.None;
            pnl.Paint += (s, e) =>
            {
                KartCiz(e.Graphics, pnl.Width, pnl.Height, CardBg, CardBg, CardBorder, radius);
            };
        }

        public static void LogoCiz(Graphics g, int x, int y, int size)
        {
            YumusakCizimAyarla(g);
            Color crossBlue = Color.FromArgb(30, 120, 240);
            float arm = size * 0.36f;
            float offset = (size - arm) / 2f;

            using (GraphicsPath hBar = YuvarlakDikdortgen(new RectangleF(x, y + offset, size, arm), 5f))
            using (GraphicsPath vBar = YuvarlakDikdortgen(new RectangleF(x + offset, y, arm, size), 5f))
            using (SolidBrush b = new SolidBrush(crossBlue))
            {
                g.FillPath(b, hBar);
                g.FillPath(b, vBar);
            }

            // Ortada beyaz havan (eczane sembolü)
            float cx = x + size / 2f;
            float cy = y + size / 2f;
            using (SolidBrush wb = new SolidBrush(Color.White))
            using (Pen wp = new Pen(Color.White, 2.2f))
            {
                wp.StartCap = LineCap.Round;
                wp.EndCap = LineCap.Round;
                // Havan tokmağı
                g.DrawLine(wp, cx + 1f, cy - 1f, cx + size * 0.16f, cy - size * 0.18f);
                // Havan kasesi
                RectangleF bowl = new RectangleF(cx - size * 0.18f, cy - size * 0.04f, size * 0.36f, size * 0.24f);
                g.FillPie(wb, bowl.X, bowl.Y - bowl.Height * 0.45f, bowl.Width, bowl.Height * 1.4f, 0, 180);
                // Taban çizgisi
                g.DrawLine(wp, cx - size * 0.10f, cy + size * 0.21f, cx + size * 0.10f, cy + size * 0.21f);
            }
        }

        public static void IkonCiz(Graphics g, string tipi, float x, float y, float size, Color color)
        {
            YumusakCizimAyarla(g);
            switch (tipi)
            {
                case "home":
                    EvIkonuCiz(g, x, y, size, color);
                    break;
                case "pill":
                    IlacIkonuCiz(g, x, y, size, color, 1.8f);
                    break;
                case "user":
                    KullaniciIkonuCiz(g, x, y, size, color);
                    break;
                case "receipt":
                    ReceteIkonuCiz(g, x, y, size, color);
                    break;
                case "truck":
                    KamyonIkonuCiz(g, x, y, size, color);
                    break;
                case "cart":
                    SepetIkonuCiz(g, x, y, size, color, 1.8f);
                    break;
                case "grid":
                    KategoriIkonuCiz(g, x, y, size, color);
                    break;
                case "file":
                    DetayIkonuCiz(g, x, y, size, color);
                    break;
                case "warning":
                    UyariIkonuCiz(g, x, y, size, color);
                    break;
                case "calendar":
                    TakvimIkonuCiz(g, x, y, size, color);
                    break;
                case "chart":
                    GrafikIkonuCiz(g, x, y, size, color);
                    break;
            }
        }

        private static void EvIkonuCiz(Graphics g, float x, float y, float s, Color c)
        {
            using (SolidBrush b = new SolidBrush(c))
            {
                PointF[] roof = {
                    new PointF(x + s * 0.5f, y + s * 0.06f),
                    new PointF(x + s * 0.04f, y + s * 0.48f),
                    new PointF(x + s * 0.96f, y + s * 0.48f)
                };
                g.FillPolygon(b, roof);
                g.FillRectangle(b, x + s * 0.20f, y + s * 0.44f, s * 0.60f, s * 0.48f);
            }
            using (SolidBrush door = new SolidBrush(SidebarActiveEnd))
            {
                g.FillRectangle(door, x + s * 0.41f, y + s * 0.63f, s * 0.18f, s * 0.29f);
            }
        }

        private static void IlacIkonuCiz(Graphics g, float x, float y, float s, Color c, float penWidth)
        {
            GraphicsState state = g.Save();
            g.TranslateTransform(x + s / 2f, y + s / 2f);
            g.RotateTransform(-42f);
            float w = s * 0.92f;
            float h = s * 0.46f;
            RectangleF pill = new RectangleF(-w / 2f, -h / 2f, w, h);
            using (GraphicsPath path = YuvarlakDikdortgen(pill, h / 2f))
            {
                using (SolidBrush light = new SolidBrush(Color.FromArgb(145, c)))
                {
                    g.FillPath(light, path);
                }
                g.SetClip(new RectangleF(-w / 2f, -h / 2f, w / 2f, h));
                using (SolidBrush solid = new SolidBrush(c))
                {
                    g.FillPath(solid, path);
                }
                g.ResetClip();
            }
            g.Restore(state);
        }

        private static void KullaniciIkonuCiz(Graphics g, float x, float y, float s, Color c)
        {
            using (SolidBrush b = new SolidBrush(c))
            {
                g.FillEllipse(b, x + s * 0.28f, y + s * 0.08f, s * 0.44f, s * 0.44f);
                g.FillPie(b, x + s * 0.10f, y + s * 0.52f, s * 0.80f, s * 0.72f, 180, 180);
            }
        }

        private static void GrupIkonuCiz(Graphics g, float x, float y, float s, Color c)
        {
            using (SolidBrush soft = new SolidBrush(Color.FromArgb(170, c)))
            using (SolidBrush main = new SolidBrush(c))
            {
                // Sol küçük kullanıcı
                g.FillEllipse(soft, x + s * 0.05f, y + s * 0.26f, s * 0.24f, s * 0.28f);
                g.FillPie(soft, x - s * 0.02f, y + s * 0.56f, s * 0.38f, s * 0.46f, 180, 180);
                // Sağ küçük kullanıcı
                g.FillEllipse(soft, x + s * 0.70f, y + s * 0.26f, s * 0.24f, s * 0.28f);
                g.FillPie(soft, x + s * 0.63f, y + s * 0.56f, s * 0.38f, s * 0.46f, 180, 180);
                // Orta ana kullanıcı
                g.FillEllipse(main, x + s * 0.33f, y + s * 0.12f, s * 0.34f, s * 0.38f);
                g.FillPie(main, x + s * 0.20f, y + s * 0.52f, s * 0.60f, s * 0.62f, 180, 180);
            }
        }

        private static void ReceteIkonuCiz(Graphics g, float x, float y, float s, Color c)
        {
            using (GraphicsPath doc = YuvarlakDikdortgen(new RectangleF(x + s * 0.16f, y + s * 0.08f, s * 0.68f, s * 0.84f), 2.5f))
            using (SolidBrush b = new SolidBrush(c))
            {
                g.FillPath(b, doc);
            }
            using (Pen p = new Pen(SidebarBg, 1.5f))
            {
                p.StartCap = LineCap.Round;
                p.EndCap = LineCap.Round;
                g.DrawLine(p, x + s * 0.30f, y + s * 0.32f, x + s * 0.70f, y + s * 0.32f);
                g.DrawLine(p, x + s * 0.30f, y + s * 0.52f, x + s * 0.70f, y + s * 0.52f);
                g.DrawLine(p, x + s * 0.30f, y + s * 0.70f, x + s * 0.56f, y + s * 0.70f);
            }
        }

        private static void DetayIkonuCiz(Graphics g, float x, float y, float s, Color c)
        {
            using (Pen p = new Pen(c, 1.8f))
            using (SolidBrush b = new SolidBrush(c))
            {
                g.DrawPath(p, YuvarlakDikdortgen(new RectangleF(x + s * 0.14f, y + s * 0.08f, s * 0.72f, s * 0.84f), 2.5f));
                p.StartCap = LineCap.Round;
                p.EndCap = LineCap.Round;
                g.DrawLine(p, x + s * 0.30f, y + s * 0.32f, x + s * 0.70f, y + s * 0.32f);
                g.DrawLine(p, x + s * 0.30f, y + s * 0.52f, x + s * 0.70f, y + s * 0.52f);
                g.DrawLine(p, x + s * 0.30f, y + s * 0.72f, x + s * 0.56f, y + s * 0.72f);
            }
        }

        private static void KamyonIkonuCiz(Graphics g, float x, float y, float s, Color c)
        {
            using (SolidBrush b = new SolidBrush(c))
            {
                g.FillRectangle(b, x + s * 0.06f, y + s * 0.24f, s * 0.54f, s * 0.44f);
                PointF[] cab = {
                    new PointF(x + s * 0.62f, y + s * 0.34f),
                    new PointF(x + s * 0.82f, y + s * 0.34f),
                    new PointF(x + s * 0.94f, y + s * 0.50f),
                    new PointF(x + s * 0.94f, y + s * 0.68f),
                    new PointF(x + s * 0.62f, y + s * 0.68f)
                };
                g.FillPolygon(b, cab);
                g.FillEllipse(b, x + s * 0.16f, y + s * 0.60f, s * 0.22f, s * 0.22f);
                g.FillEllipse(b, x + s * 0.66f, y + s * 0.60f, s * 0.22f, s * 0.22f);
            }
            using (SolidBrush hub = new SolidBrush(SidebarBg))
            {
                g.FillEllipse(hub, x + s * 0.22f, y + s * 0.66f, s * 0.10f, s * 0.10f);
                g.FillEllipse(hub, x + s * 0.72f, y + s * 0.66f, s * 0.10f, s * 0.10f);
            }
        }

        private static void SepetIkonuCiz(Graphics g, float x, float y, float s, Color c, float penWidth)
        {
            using (Pen p = new Pen(c, penWidth))
            using (SolidBrush b = new SolidBrush(c))
            {
                p.StartCap = LineCap.Round;
                p.EndCap = LineCap.Round;
                p.LineJoin = LineJoin.Round;
                PointF[] handle = {
                    new PointF(x + s * 0.06f, y + s * 0.16f),
                    new PointF(x + s * 0.22f, y + s * 0.16f),
                    new PointF(x + s * 0.34f, y + s * 0.64f),
                    new PointF(x + s * 0.84f, y + s * 0.64f),
                    new PointF(x + s * 0.94f, y + s * 0.28f),
                    new PointF(x + s * 0.26f, y + s * 0.28f)
                };
                g.DrawLines(p, handle);
                g.FillEllipse(b, x + s * 0.32f, y + s * 0.74f, s * 0.16f, s * 0.16f);
                g.FillEllipse(b, x + s * 0.70f, y + s * 0.74f, s * 0.16f, s * 0.16f);
            }
        }

        private static void KategoriIkonuCiz(Graphics g, float x, float y, float s, Color c)
        {
            float cell = s * 0.36f;
            float gap = s * 0.12f;
            float sx = x + (s - (cell * 2 + gap)) / 2f;
            float sy = y + (s - (cell * 2 + gap)) / 2f;
            using (SolidBrush b = new SolidBrush(c))
            {
                g.FillPath(b, YuvarlakDikdortgen(new RectangleF(sx, sy, cell, cell), 2f));
                g.FillPath(b, YuvarlakDikdortgen(new RectangleF(sx + cell + gap, sy, cell, cell), 2f));
                g.FillPath(b, YuvarlakDikdortgen(new RectangleF(sx, sy + cell + gap, cell, cell), 2f));
                g.FillPath(b, YuvarlakDikdortgen(new RectangleF(sx + cell + gap, sy + cell + gap, cell, cell), 2f));
            }
        }

        private static void UyariIkonuCiz(Graphics g, float x, float y, float s, Color c)
        {
            PointF[] tri = {
                new PointF(x + s * 0.5f, y + s * 0.08f),
                new PointF(x + s * 0.06f, y + s * 0.90f),
                new PointF(x + s * 0.94f, y + s * 0.90f)
            };
            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddPolygon(tri);
                using (SolidBrush b = new SolidBrush(c))
                using (Pen jp = new Pen(c, 2.5f))
                {
                    jp.LineJoin = LineJoin.Round;
                    g.DrawPath(jp, path);
                    g.FillPath(b, path);
                }
            }
            using (Pen wp = new Pen(Color.White, 2.2f))
            using (SolidBrush wb = new SolidBrush(Color.White))
            {
                wp.StartCap = LineCap.Round;
                wp.EndCap = LineCap.Round;
                g.DrawLine(wp, x + s * 0.5f, y + s * 0.36f, x + s * 0.5f, y + s * 0.63f);
                g.FillEllipse(wb, x + s * 0.44f, y + s * 0.72f, s * 0.12f, s * 0.12f);
            }
        }

        private static void TakvimIkonuCiz(Graphics g, float x, float y, float s, Color c)
        {
            using (Pen p = new Pen(c, 1.5f))
            {
                g.DrawPath(p, YuvarlakDikdortgen(new RectangleF(x + 1, y + 3, s - 2, s - 4), 2f));
                g.DrawLine(p, x + 1, y + s * 0.40f, x + s - 1, y + s * 0.40f);
                g.DrawLine(p, x + s * 0.30f, y + 1, x + s * 0.30f, y + 5);
                g.DrawLine(p, x + s * 0.70f, y + 1, x + s * 0.70f, y + 5);
            }
            using (SolidBrush b = new SolidBrush(c))
            {
                g.FillRectangle(b, x + s * 0.24f, y + s * 0.54f, 2.5f, 2.5f);
                g.FillRectangle(b, x + s * 0.48f, y + s * 0.54f, 2.5f, 2.5f);
                g.FillRectangle(b, x + s * 0.70f, y + s * 0.54f, 2.5f, 2.5f);
            }
        }

        private static void GrafikIkonuCiz(Graphics g, float x, float y, float s, Color c)
        {
            using (SolidBrush b = new SolidBrush(c))
            {
                float bw = s * 0.18f;
                g.FillPath(b, YuvarlakDikdortgen(new RectangleF(x + s * 0.10f, y + s * 0.58f, bw, s * 0.34f), 2f));
                g.FillPath(b, YuvarlakDikdortgen(new RectangleF(x + s * 0.40f, y + s * 0.40f, bw, s * 0.52f), 2f));
                g.FillPath(b, YuvarlakDikdortgen(new RectangleF(x + s * 0.70f, y + s * 0.22f, bw, s * 0.70f), 2f));
            }
            using (Pen p = new Pen(c, 2.4f))
            {
                p.StartCap = LineCap.Round;
                p.EndCap = LineCap.Round;
                g.DrawLine(p, x + s * 0.08f, y + s * 0.46f, x + s * 0.76f, y + s * 0.06f);
                g.DrawLine(p, x + s * 0.56f, y + s * 0.06f, x + s * 0.78f, y + s * 0.05f);
                g.DrawLine(p, x + s * 0.78f, y + s * 0.05f, x + s * 0.76f, y + s * 0.26f);
            }
        }

        public static void MenuButonuStille(Button btn, string text, string ikonTipi, Func<bool> aktifMi)
        {
            btn.Text = text;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = SidebarBg;
            btn.ForeColor = SidebarText;
            btn.Cursor = Cursors.Hand;
            btn.Font = new Font("Segoe UI", 10.5f, FontStyle.Regular);
            btn.TextAlign = ContentAlignment.MiddleLeft;
            DoubleBufferAc(btn);

            bool hover = false;
            btn.MouseEnter += (s, e) => { hover = true; btn.Invalidate(); };
            btn.MouseLeave += (s, e) => { hover = false; btn.Invalidate(); };

            btn.Paint += (s, e) =>
            {
                Graphics g = e.Graphics;
                YumusakCizimAyarla(g);
                g.Clear(SidebarBg);

                bool isActive = aktifMi();
                RectangleF pillRect = new RectangleF(10f, 3f, btn.Width - 20f, btn.Height - 6f);

                if (isActive)
                {
                    using (GraphicsPath path = YuvarlakDikdortgen(pillRect, 9f))
                    using (LinearGradientBrush lg = new LinearGradientBrush(pillRect, SidebarActiveStart, SidebarActiveEnd, LinearGradientMode.Horizontal))
                    {
                        g.FillPath(lg, path);
                    }
                }
                else if (hover)
                {
                    using (GraphicsPath path = YuvarlakDikdortgen(pillRect, 9f))
                    using (SolidBrush hb = new SolidBrush(SidebarHover))
                    {
                        g.FillPath(hb, path);
                    }
                }

                Color fg = isActive ? Color.White : (hover ? Color.White : SidebarText);
                IkonCiz(g, ikonTipi, 24f, (btn.Height - 19f) / 2f, 19f, fg);

                using (Font f = new Font("Segoe UI", 10.5f, isActive ? FontStyle.Bold : FontStyle.Regular))
                using (SolidBrush tb = new SolidBrush(fg))
                {
                    RectangleF textRect = new RectangleF(54f, 0f, btn.Width - 66f, btn.Height);
                    StringFormat sf = new StringFormat
                    {
                        LineAlignment = StringAlignment.Center,
                        Alignment = StringAlignment.Near,
                        Trimming = StringTrimming.EllipsisCharacter
                    };
                    g.DrawString(btn.Text, f, tb, textRect, sf);
                }
            };
        }

        public static void GridStille(DataGridView dgv)
        {
            DoubleBufferAc(dgv);
            dgv.BackgroundColor = CardBg;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = GridLine;
            dgv.RowHeadersVisible = false;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.ReadOnly = true;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersHeight = 42;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            dgv.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = GridHeaderBg,
                ForeColor = GridHeaderText,
                SelectionBackColor = GridHeaderBg,
                SelectionForeColor = GridHeaderText,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Padding = new Padding(10, 0, 10, 0),
                Alignment = DataGridViewContentAlignment.MiddleLeft
            };

            dgv.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = GridRowBg,
                ForeColor = GridRowText,
                SelectionBackColor = GridSelectBg,
                SelectionForeColor = GridSelectText,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Regular),
                Padding = new Padding(10, 0, 10, 0),
                Alignment = DataGridViewContentAlignment.MiddleLeft
            };

            dgv.RowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = GridRowBg,
                ForeColor = GridRowText,
                SelectionBackColor = GridSelectBg,
                SelectionForeColor = GridSelectText
            };

            dgv.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = GridAltRowBg,
                ForeColor = GridRowText,
                SelectionBackColor = GridSelectBg,
                SelectionForeColor = GridSelectText
            };

            dgv.RowTemplate.Height = 38;
            dgv.ForeColor = GridRowText;
        }

        public static Button YuvarlakButonOlustur(string text, int x, int y, int width, int height, Color renk, EventHandler tiklama)
        {
            Button btn = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(width, height),
                BackColor = renk,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += tiklama;
            DoubleBufferAc(btn);

            bool hover = false;
            bool down = false;
            btn.MouseEnter += (s, e) => { hover = true; btn.Invalidate(); };
            btn.MouseLeave += (s, e) => { hover = false; down = false; btn.Invalidate(); };
            btn.MouseDown += (s, e) => { down = true; btn.Invalidate(); };
            btn.MouseUp += (s, e) => { down = false; btn.Invalidate(); };

            btn.Paint += (s, e) =>
            {
                Graphics g = e.Graphics;
                YumusakCizimAyarla(g);
                g.Clear(CardBg);

                Color fill = renk;
                if (down)
                    fill = ControlPaint.Dark(renk, 0.16f);
                else if (hover)
                    fill = ControlPaint.Dark(renk, 0.08f);

                RectangleF rect = new RectangleF(0.5f, 0.5f, btn.Width - 2f, btn.Height - 2f);
                using (GraphicsPath path = YuvarlakDikdortgen(rect, 8f))
                using (SolidBrush sb = new SolidBrush(fill))
                {
                    g.FillPath(sb, path);
                }

                StringFormat sf = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center
                };
                using (SolidBrush tb = new SolidBrush(Color.White))
                {
                    g.DrawString(btn.Text, btn.Font, tb, rect, sf);
                }
            };
            return btn;
        }

        public static Label AltFormEtiket(string text, int x, int y)
        {
            return new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(51, 65, 85),
                BackColor = Color.White,
                Location = new Point(x, y),
                AutoSize = true
            };
        }

        public static TextBox AltFormTextBox(int x, int y, int width)
        {
            return new TextBox
            {
                Font = new Font("Segoe UI", 10.2f),
                ForeColor = TitleText,
                BackColor = Color.FromArgb(248, 250, 252),
                BorderStyle = BorderStyle.FixedSingle,
                Location = new Point(x, y),
                Size = new Size(width, 30)
            };
        }

        public static void AltFormBaslikKur(Form frm, string baslik, string altBaslik, string ikonTipi, Color ikonRenk, Color ikonBg)
        {
            frm.BackColor = PageBg;
            frm.ForeColor = BodyText;

            Panel pnlHeader = new Panel
            {
                Location = new Point(24, 18),
                Size = new Size(frm.ClientSize.Width - 48, 56),
                BackColor = PageBg,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            DoubleBufferAc(pnlHeader);
            pnlHeader.Paint += (s, e) =>
            {
                Graphics g = e.Graphics;
                YumusakCizimAyarla(g);
                using (GraphicsPath badge = YuvarlakDikdortgen(new RectangleF(0, 6, 44, 44), 10f))
                using (SolidBrush bb = new SolidBrush(ikonBg))
                {
                    g.FillPath(bb, badge);
                }
                IkonCiz(g, ikonTipi, 12f, 18f, 20f, ikonRenk);

                using (Font titleFont = new Font("Segoe UI", 17.5f, FontStyle.Bold))
                using (SolidBrush tb = new SolidBrush(TitleText))
                {
                    StringFormat sf = new StringFormat { LineAlignment = StringAlignment.Center, Alignment = StringAlignment.Near };
                    g.DrawString(baslik, titleFont, tb, new RectangleF(56f, 0f, pnlHeader.Width - 60f, pnlHeader.Height), sf);
                }
            };
            pnlHeader.Resize += (s, e) => pnlHeader.Invalidate();
            frm.Controls.Add(pnlHeader);
        }

        public static Panel AltFormKartOlustur(Form frm, int y, int height)
        {
            Panel pnl = new Panel
            {
                Location = new Point(24, y),
                Size = new Size(frm.ClientSize.Width - 48, height),
                BackColor = PageBg,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                Padding = new Padding(1)
            };
            DoubleBufferAc(pnl);
            pnl.Paint += (s, e) =>
            {
                KartCiz(e.Graphics, pnl.Width, pnl.Height, CardBg, CardBg, CardBorder, 12f);
            };
            pnl.Resize += (s, e) => pnl.Invalidate();
            return pnl;
        }

        public static Panel AltFormGridKartiOlustur(Form frm, DataGridView dgv, int y, int bottomMargin = 20)
        {
            Panel pnlGridCard = new Panel
            {
                Location = new Point(24, y),
                Size = new Size(frm.ClientSize.Width - 48, frm.ClientSize.Height - y - bottomMargin),
                BackColor = PageBg,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };
            DoubleBufferAc(pnlGridCard);
            pnlGridCard.Paint += (s, e) =>
            {
                KartCiz(e.Graphics, pnlGridCard.Width, pnlGridCard.Height, CardBg, CardBg, CardBorder, 12f);
            };
            pnlGridCard.Resize += (s, e) => pnlGridCard.Invalidate();

            GridStille(dgv);
            dgv.Location = new Point(12, 12);
            dgv.Size = new Size(pnlGridCard.Width - 24, pnlGridCard.Height - 26);
            dgv.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            pnlGridCard.Controls.Add(dgv);
            return pnlGridCard;
        }
    }
}
