using SkiaSharp;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Controls.Compatibility;
using Microsoft.Maui.Controls;
using Microsoft.Maui;
using SkiaSharp.Views.Maui.Controls;
using SkiaSharp.Views.Maui;

namespace verzorgingsgravenzande.Controls
{
    public class ExactBorder : Microsoft.Maui.Controls.Grid
    {
        #region Bindings

        public static readonly BindableProperty CornerRadiusProperty =
            BindableProperty.Create(nameof(CornerRadius), typeof(int), typeof(ExactBorder), 2, propertyChanged: Redraw);

        public int CornerRadius
        {
            set => SetValue(CornerRadiusProperty, value);
            get => (int)GetValue(CornerRadiusProperty);
        }

        public static readonly BindableProperty ShowBackgroundProperty =
          BindableProperty.Create(nameof(ShowBackground), typeof(bool), typeof(ExactBorder), true, propertyChanged: Redraw);

        public bool ShowBackground
        {
            set => SetValue(ShowBackgroundProperty, value);
            get => (bool)GetValue(ShowBackgroundProperty);
        }

        public static readonly BindableProperty ShadowOffSetProperty =
            BindableProperty.Create(nameof(ShadowOffset), typeof(int), typeof(ExactBorder), 2, propertyChanged: Redraw);

        public int ShadowOffset
        {
            set => SetValue(ShadowOffSetProperty, value);
            get => (int)GetValue(ShadowOffSetProperty);
        }

        public static readonly BindableProperty FillColorProperty =
            BindableProperty.Create(nameof(FillColor), typeof(Color), typeof(ExactBorder), Colors.White, propertyChanged: Redraw);

        public Color FillColor
        {
            set => SetValue(FillColorProperty, value);
            get => (Color)GetValue(FillColorProperty);
        }

        public static readonly BindableProperty ShadowColorProperty =
            BindableProperty.Create(nameof(ShadowColor), typeof(Color), typeof(ExactBorder), Colors.LightGray, propertyChanged: Redraw);

        public Color ShadowColor
        {
            set => SetValue(ShadowColorProperty, value);
            get => (Color)GetValue(ShadowColorProperty);
        }

        public static readonly BindableProperty BorderColorProperty =
            BindableProperty.Create(nameof(BorderColor), typeof(Color), typeof(ExactBorder), // TODO Xamarin.Forms.Color.Accent is not longer supported. For more details see https://learn.microsoft.com/en-us/dotnet/maui/migration/forms-projects#color-changes
            App.Current.Resources["AccentColor"], propertyChanged: Redraw);

        public Color BorderColor
        {
            set => SetValue(BorderColorProperty, value);
            get => (Color)GetValue(BorderColorProperty);
        }

        public static readonly BindableProperty BorderWidthProperty =
            BindableProperty.Create(nameof(BorderWidth), typeof(int), typeof(ExactBorder), 2, propertyChanged: Redraw);

        public int BorderWidth
        {
            get => (int)GetValue(BorderWidthProperty);
            set => SetValue(BorderWidthProperty, value);
        }

        public static readonly BindableProperty HasBorderProperty =
            BindableProperty.Create(nameof(HasBorder), typeof(bool), typeof(ExactBorder), false, propertyChanged: Redraw);

        public bool HasBorder
        {
            get => (bool)GetValue(HasBorderProperty);
            set => SetValue(HasBorderProperty, value);
        }

        public static readonly BindableProperty HasShadowProperty =
            BindableProperty.Create(nameof(HasShadow), typeof(bool), typeof(ExactBorder), false, propertyChanged: Redraw);

        public bool HasShadow
        {
            get => (bool)GetValue(HasShadowProperty);
            set => SetValue(HasShadowProperty, value);
        }

        public static readonly BindableProperty ShadowHasIndentProperty =
            BindableProperty.Create(nameof(ShadowHasIndent), typeof(bool), typeof(ExactBorder), true, propertyChanged: Redraw);

        public bool ShadowHasIndent
        {
            get => (bool)GetValue(ShadowHasIndentProperty);
            set => SetValue(ShadowHasIndentProperty, value);
        }

        #endregion

        #region Fields

        protected readonly SKCanvasView _background;

        #endregion

        #region constructor

        public ExactBorder()
        {
            BackgroundColor = Colors.Transparent;

            _background = new SKCanvasView();
            _background.PaintSurface += OnCanvasViewPaintSurface;

            SetDynamicResource(FillColorProperty, "CellBackground");
            SetDynamicResource(BorderColorProperty, "NeutralMedium");

            Children.Add(_background);
        }

        #endregion

        #region Public Functions

        public void InvalidateSurface()
        {
            _background.InvalidateSurface();
        }

        #endregion

        #region Private Helpers

        private static void Redraw(BindableObject bindable, object oldValue, object newValue)
        {
            var control = bindable as ExactBorder;
            control?.InvalidateSurface();
        }

        private void OnCanvasViewPaintSurface(object sender, SKPaintSurfaceEventArgs args)
        {
            var surface = args.Surface;
            var canvas = surface.Canvas;
            canvas.Clear();

            if(!ShowBackground)
            {
                return;
            }
                            
            var info = args.Info;
            var dpiFactor = (float)(info.Width / (sender as SKCanvasView)?.Width);

            var correctedStrokeWidth = 0;
            var correctedCornerRadius = CornerRadius * dpiFactor;

            var correctedWidth = info.Width;
            var correctedHeight = info.Height;
            var correctedShadowOffset = 0;

            if (HasBorder)
            {
                correctedStrokeWidth = (int)(BorderWidth * dpiFactor);
                correctedWidth -= (2 * (int)correctedStrokeWidth);
                correctedHeight -= (2 * (int)correctedStrokeWidth);
            }

           
            
            SKPaint paint = new SKPaint
            {
                IsAntialias = true,
                Style = SKPaintStyle.Fill,
                Color = FillColor.ToSKColor()
            };

            if (HasShadow)
            {
                correctedShadowOffset = (int)(ShadowOffset * dpiFactor);
                correctedHeight -= correctedShadowOffset;

                paint.Color = ShadowColor.ToSKColor();
                canvas.DrawRoundRect
                (
                    correctedStrokeWidth + (ShadowHasIndent ? correctedShadowOffset : 0),
                    correctedStrokeWidth + correctedShadowOffset,
                    correctedWidth - (ShadowHasIndent ? 2 * correctedShadowOffset : 0),
                    correctedHeight,
                    correctedCornerRadius,
                    correctedCornerRadius,
                    paint
                );

                paint.Color = FillColor.ToSKColor();
            }

            canvas.DrawRoundRect(correctedStrokeWidth, correctedStrokeWidth, correctedWidth, correctedHeight, correctedCornerRadius, correctedCornerRadius, paint);

            if (HasBorder)
            {
                paint.Style = SKPaintStyle.Stroke;
                paint.Color = BorderColor.ToSKColor();
                paint.StrokeWidth = correctedStrokeWidth;
                paint.IsStroke = true;

                canvas.DrawRoundRect(correctedStrokeWidth, correctedStrokeWidth, correctedWidth, correctedHeight, correctedCornerRadius, correctedCornerRadius, paint);
            }
        }

        #endregion
    }
}
