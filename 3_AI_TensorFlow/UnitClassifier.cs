using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using OpenCvSharp;
using TensorFlow;

namespace SC2AI
{
    public class UnitClassifier
    {
        private TFModelLoader _modelLoader;
        private string[] _classNames = { "Marine", "Baneling", "Zergling", "Carrier", "Mothership", "Tempest", "Hydralisk", "Ultralisk" };
        
        public UnitClassifier(string modelPath)
        {
            _modelLoader = new TFModelLoader(modelPath);
        }
        
        public List<(string name, float confidence, Rectangle bounds)> Detect(Bitmap screenshot)
        {
            List<(string, float, Rectangle)> results = new List<(string, float, Rectangle)>();
            
            using(Mat mat = BitmapToMat(screenshot))
            {
                Mat resized = new Mat();
                Cv2.Resize(mat, resized, new OpenCvSharp.Size(640, 640));
                
                float[,,,] input = new float[1, 640, 640, 3];
                for(int y = 0; y < 640; y++)
                {
                    for(int x = 0; x < 640; x++)
                    {
                        Vec3b pixel = resized.At<Vec3b>(y, x);
                        input[0, y, x, 0] = pixel.Item2 / 255.0f;
                        input[0, y, x, 1] = pixel.Item1 / 255.0f;
                        input[0, y, x, 2] = pixel.Item0 / 255.0f;
                    }
                }
                
                var tensor = TFTensor.Create(input);
                var session = _modelLoader.GetSession();
                var graph = _modelLoader.GetGraph();
                
                var runner = session.GetRunner();
                runner.AddInput(graph["input_tensor"][0], tensor);
                runner.Fetch(graph["detection_boxes"][0]);
                runner.Fetch(graph["detection_scores"][0]);
                runner.Fetch(graph["detection_classes"][0]);
                
                var outputs = runner.Run();
                
                float[,] boxes = (float[,])outputs[0].GetValue();
                float[] scores = (float[])outputs[1].GetValue();
                float[] classes = (float[])outputs[2].GetValue();
                
                for(int i = 0; i < scores.Length; i++)
                {
                    if(scores[i] > 0.5f)
                    {
                        int classId = (int)classes[i];
                        string name = classId < _classNames.Length ? _classNames[classId] : "Unknown";
                        Rectangle rect = new Rectangle(
                            (int)(boxes[i, 1] * screenshot.Width),
                            (int)(boxes[i, 0] * screenshot.Height),
                            (int)((boxes[i, 3] - boxes[i, 1]) * screenshot.Width),
                            (int)((boxes[i, 2] - boxes[i, 0]) * screenshot.Height)
                        );
                        results.Add((name, scores[i], rect));
                    }
                }
            }
            return results;
        }
        
        private Mat BitmapToMat(Bitmap bitmap)
        {
            BitmapData bmpData = bitmap.LockBits(new Rectangle(0, 0, bitmap.Width, bitmap.Height), ImageLockMode.ReadOnly, bitmap.PixelFormat);
            Mat mat = new Mat(bitmap.Height, bitmap.Width, MatType.CV_8UC4, bmpData.Scan0, bmpData.Stride);
            bitmap.UnlockBits(bmpData);
            return mat;
        }
    }
}
