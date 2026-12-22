using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.IO;

namespace Cyvatar.src
{
    public static class GraphicManager
    {
        public static SpriteBatch Screen { get; set; }
        public static ContentManager Content { get; set; }
        public static string BaseImagePath = Path.Combine(Directory.GetCurrentDirectory(), "Content", "Images");
        private static GraphicsDevice GameGraphicsDevice { get => GameSceneManager.GameGraphicsDevice; }

        /// <summary>
        /// Helper to draw colored rectangles (since MonoGame has no built-in DrawRectangle with color).
        /// </summary>
        private static Texture2D Pixel 
        { 
            get 
            {
                if (_pixel == null)
                {
                    _pixel = new Texture2D(Screen.GraphicsDevice, 1, 1);
                    _pixel.SetData(new[] { Color.White });
                }

                return _pixel;
            }
        }
        private static Texture2D _pixel;
        
        /// <summary>
        /// Display a single colored pixel.
        /// </summary>
        /// <param name="coo"></param>
        /// <param name="color"></param>
        public static void Draw(Vector2 coo, Color color)
        {
            Screen.Draw(Pixel, coo, color);
        }

        /// <summary>
        /// Display an image on the Screen.
        /// </summary>
        /// <param name="image">The image to be displayed.</param>
        /// <param name="coo">The coordinates where the top-left corner of the image will be displayed (pixel, pixel)</param>
        public static void Draw(Texture2D image, Vector2 coo)
        {
            Screen.Draw(image, coo, Color.White);
        }

        /// <summary>
        /// Display an image on the Screen.
        /// </summary>
        /// <param name="image">The image to be displayed.</param>
        /// <param name="coo">The coordinates where the top-left corner of the image will be displayed (pixel, pixel)</param>
        /// <param name="color">The custom color mask.</param>
        public static void Draw(Texture2D image, Vector2 coo, Color color)
        {
            Screen.Draw(image, coo, color);
        }

        public static void Draw(Texture2D image, Vector2 coo, float angle, bool inDegrees = true)
        {
            Screen.Draw(
                image,
                coo,
                null,
                Color.White,
                inDegrees ? MathHelper.ToRadians(angle) : angle,
                new Vector2(image.Width / 2f, image.Height / 2f),
                1f,  // scale
                SpriteEffects.None,
                0f  // layer depth
            );
        }

        public static Texture2D ResizeTexture(Texture2D originalTexture, Vector2 newSize)
        {
            int width = (int)newSize.X;
            int height = (int)newSize.Y;

            Texture2D resized = new Texture2D(
                GameGraphicsDevice,
                width,
                height
            );

            Color[] originalData = new Color[originalTexture.Width * originalTexture.Height];
            originalTexture.GetData(originalData);

            Color[] resizedData = new Color[width * height];

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    int srcX = x * originalTexture.Width / width;
                    int srcY = y * originalTexture.Height / height;

                    resizedData[y * width + x] =
                        originalData[srcY * originalTexture.Width + srcX];
                }
            }
            resized.SetData(resizedData);

            return resized;
        }

        public static Texture2D ResizeTexture(Texture2D originalTexture, float scale)
        {
            Vector2 newSize = new Vector2((originalTexture.Width * scale), (originalTexture.Height * scale));
            return ResizeTexture(originalTexture, newSize);
        }

        public static Texture2D RotateTexture(Texture2D originalTexture, float angleDegrees)
        {
            float angle = MathHelper.ToRadians(angleDegrees);
            int originalWidth = originalTexture.Width;
            int originalHeight = originalTexture.Height;
            float cosA = (float)Math.Cos(angle);
            float sinA = (float)Math.Sin(angle);

            float cos = Math.Abs(cosA);
            float sin = Math.Abs(sinA);

            int newWidth = (int)(Math.Ceiling(originalWidth*cos + originalHeight*sin));
            int newHeight = (int)(Math.Ceiling(originalWidth * sin + originalHeight * cos));

            Color[] originalColorData = new Color[originalWidth * originalHeight];
            originalTexture.GetData(originalColorData);

            Color[] newColorData = new Color[newWidth * newHeight];

            float originX = originalWidth * 0.5f;
            float originY = originalHeight * 0.5f;
            float newOriginX = newWidth * 0.5f;
            float newOriginY = newHeight * 0.5f;

            for (int y=0; y<newHeight; y++)
            {
                for (int x = 0; x < newWidth; x++)
                {
                    // Translate so that the center is at (0, 0)
                    float dx = x - newOriginX;
                    float dy = y - newOriginY;

                    // Inverse rotation to find the corresponding source pixel
                    float srcX = dx*cosA + dy*sinA + originX;
                    float srcY = -dx*sinA + dy*cosA + originY;

                    // Nearest-neighbor sampling
                    int sX = (int)Math.Round(srcX);
                    int sY = (int)Math.Round(srcY);

                    if (sX >= 0 && sX < originalWidth && sY >= 0 && sX < originalHeight)
                        newColorData[y * newWidth + x] = originalColorData[sY * originalWidth + sX];
                    else
                        newColorData[y * newWidth + x] = Color.Transparent;
                }
            }

            Texture2D newTexture = new Texture2D(GameGraphicsDevice, newWidth, newHeight);
            newTexture.SetData(newColorData);

            return newTexture;
        }

        /// <summary>
        /// Called by Scenes to load images.
        /// </summary>
        /// <param name="path">Relative Path to the Image. It automatically starts the Path from the Content/Image/ directory.</param>
        /// <param name="size">The required Width and Height of the Image. When given, the image is rescaled to have this size.</param>
        /// <param name="scale">When given, the image is scaled up to this percentage size. 1.0 = 100%; 0.5 = 50%; etc.</param>
        /// <returns>The Loaded image.</returns>
        public static Texture2D LoadImage(string path, Vector2? size = null, float scale=1.0f)
        {
            Texture2D image = Texture2D.FromFile(GameGraphicsDevice, Path.Combine(BaseImagePath, path));

            if (size != null)
                return ResizeTexture(image, size.Value);
            else if (scale != 1.0f)
                return ResizeTexture(image, scale);

            return image;
        }

        public static void DrawRectangle(Rectangle rect, Color color)
        {
            Screen.Draw(Pixel, rect, color);
        }

        public static void DrawEmptyRectangle(Rectangle rectangle, int thickness, Color color)
        {
            Screen.Draw(Pixel, new Rectangle(rectangle.X, rectangle.Y, rectangle.Width, thickness), color);                          // top
            Screen.Draw(Pixel, new Rectangle(rectangle.X, rectangle.Bottom - thickness, rectangle.Width, thickness), color);         // bottom
            Screen.Draw(Pixel, new Rectangle(rectangle.X, rectangle.Y, thickness, rectangle.Height), color);                         // left
            Screen.Draw(Pixel, new Rectangle(rectangle.Right - thickness, rectangle.Y, thickness, rectangle.Height), color);         // right
        }

        public static SpriteFont LoadFont(string fontName)
        {
           SpriteFont font = Content.Load<SpriteFont>(fontName);
            return font;
        }

        /// <summary>
        /// Displays Text on the screen, inside the limits of a given rectangle.
        /// </summary>
        /// <param name="font">Font of the Text.</param>
        /// <param name="text">The text that will be written on the screen.</param>
        /// <param name="area">Informs the bounds of the text and the position of where the text will be on the screen.</param>
        /// <param name="color">Color of the Text.</param>
        /// <param name="padding">The mount of empty space surrounding the text.</param>
        public static void DrawPaddedText
            (
                string text,
                SpriteFont font,
                Rectangle area,
                Color color,
                int padding = 0
            )
        {
            Vector2 textSize = font.MeasureString(text);

            // Available space inside the rectangle
            float availableWidth = area.Width - padding * 2;
            float availableHeight = area.Height - padding * 2;

            // Scale text down if necessary
            float scale = Math.Min(
                1f,
                Math.Min(
                    availableWidth / textSize.X,
                    availableHeight / textSize.Y
                )
            );

            Vector2 position = new Vector2(
                area.X + (area.Width - textSize.X * scale) / 2f,
                area.Y + (area.Height - textSize.Y * scale) / 2f
            );

            Screen.DrawString(
                font,
                text,
                position,
                color,
                0f,
                Vector2.Zero,
                scale,
                SpriteEffects.None,
                0f
            );
        }

        public static void DrawCenteredText(
                string text,
                SpriteFont font,
                Rectangle area,
                Color color,
                int padding = 5,
                float scale = 1f
            )
        {
            Vector2 textSize = font.MeasureString(text) * scale;

            // Available area after padding
            int availableWidth = area.Width - padding * 2;
            int availableHeight = area.Height - padding * 2;

            // Center the text inside the padded area
            Vector2 position = new Vector2(
                area.X + padding + (availableWidth - textSize.X) / 2f,
                area.Y + padding + (availableHeight - textSize.Y) / 2f
            );

            Screen.DrawString(font, text, position, color, 0f,
                Vector2.Zero, scale, SpriteEffects.None, 0f);
        }

        /// <summary>
        /// Creates Circle Textures That can be stored at one point and reused. 
        /// Saves processing power at the cost of some memory. 
        /// It is the preferred approach if a lot of circles need to be drawn.
        /// </summary>
        /// <param name="radius"></param>
        /// <returns></returns>
        public static Texture2D CreateCircleTexture(int radius)
        {
            int diameter = radius * 2;
            Texture2D texture = new Texture2D(GameGraphicsDevice, diameter, diameter);

            Color[] colorData = new Color[diameter * diameter];

            for (int y = 0; y < diameter; y++)
            {
                for (int x = 0; x < diameter; x++)
                {
                    float dx = x - radius;
                    float dy = y - radius;

                    if (dx * dx + dy * dy <= radius * radius)
                        colorData[y * diameter + x] = Color.White;
                    else
                        colorData[y * diameter + x] = Color.Transparent;
                }
            }

            texture.SetData(colorData);
            return texture;
        }

        public static void DrawCircle(Vector2 center, float radius, Color color)
        {
            int r = (int)radius;

            for (int y = -r; y <= r; y++)
            {
                float x = MathF.Sqrt(radius * radius - y * y);

                Rectangle line = new Rectangle(
                    (int)(center.X - x),
                    (int)(center.Y + y),
                    (int)(x * 2) + 1,
                    1
                );

                Screen.Draw(_pixel, line, color);
            }
        }
    }
}