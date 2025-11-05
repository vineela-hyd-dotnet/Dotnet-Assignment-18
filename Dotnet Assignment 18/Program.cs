using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace ParallelImageResizing
{//
    class Program
    {
        static void Main(string[] args)
        {
            string inputFolder = @"C:\Images";      
            string outputFolder = @"C:\Images\Output";    

            if (!Directory.Exists(outputFolder))
                Directory.CreateDirectory(outputFolder);

            string[] imageFiles = Directory.GetFiles(inputFolder, "*.*", SearchOption.AllDirectories);

            Console.WriteLine($"Found {imageFiles.Length} images. Starting parallel processing...");

            Parallel.ForEach(imageFiles, imagePath =>
            {
                try
                {
                    using (System.Drawing.Image image = System.Drawing.Image.FromFile(imagePath))
                    {
                        int thumbWidth = 150;
                        int thumbHeight = 150;

                        using (System.Drawing.Image thumb = image.GetThumbnailImage(thumbWidth, thumbHeight, () => false, IntPtr.Zero))
                        {
                            string fileName = Path.GetFileNameWithoutExtension(imagePath);
                            string outputPath = Path.Combine(outputFolder, $"{fileName}_thumb.jpg");
                            thumb.Save(outputPath, ImageFormat.Jpeg);
                            Console.WriteLine($"Processed: {fileName}");
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error processing {imagePath}: {ex.Message}");
                }
            });

            Console.WriteLine("All images processed successfully!");
        }
    }
}
