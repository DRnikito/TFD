using Emgu.CV;
using Emgu.CV.CvEnum;
using Emgu.CV.OCR;
using Emgu.CV.Structure;
using Emgu.CV.UI;
using Emgu.CV.Util;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace TFD
{
    public partial class Form1 : Form
    {
        private Image<Bgr, byte> sourceImage;
        private Image<Bgr, byte> resultImage;
        private VideoCapture capture;
        private Timer timer;
        private Emgu.CV.OCR.Tesseract ocr;
        private CascadeClassifier faceCascade;
        private List<Rectangle> textRegions = new List<Rectangle>();
        private Image<Bgra, byte> maskImage;

        private string tessdataPath = Path.Combine(Application.StartupPath, "tessdata");
        private string cascadePath = Path.Combine(Application.StartupPath, "haarcascades", "haarcascade_frontalface_default.xml");

        public Form1()
        {
            InitializeComponent();
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            // Настройка ImageBox
            imageBox1.SizeMode = PictureBoxSizeMode.Zoom;
            imageBox2.SizeMode = PictureBoxSizeMode.Zoom;

            // Инициализация Timer
            timer = new Timer();
            timer.Interval = 33; // ~30 FPS
            timer.Tick += Timer_Tick;

            // Инициализация OCR с полным именем класса
            try
            {
                if (Directory.Exists(tessdataPath))
                {
                    ocr = new Emgu.CV.OCR.Tesseract(tessdataPath, "eng", OcrEngineMode.TesseractLstmCombined);
                    MessageBox.Show("OCR инициализирован успешно!");
                }
                else
                {
                    MessageBox.Show($"Папка tessdata не найдена: {tessdataPath}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка инициализации OCR: {ex.Message}");
            }

            // Инициализация детектора лиц
            try
            {
                faceCascade = new CascadeClassifier(cascadePath);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки каскада: {ex.Message}");
            }

            // Загрузка маски (опционально)
            try
            {
                string maskPath = Path.Combine(Application.StartupPath, "masks", "mask.png");
                if (File.Exists(maskPath))
                {
                    Mat maskMat = CvInvoke.Imread(maskPath, ImreadModes.Unchanged);
                    maskImage = maskMat.ToImage<Bgra, byte>();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Маска не найдена: {ex.Message}");
            }
        }

        #region Загрузка изображения
        private void btnLoadImage_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.tiff";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                sourceImage?.Dispose();
                sourceImage = new Image<Bgr, byte>(openFileDialog.FileName);
                imageBox1.Image = sourceImage.Resize(640, 480, Inter.Linear);
                textRegions.Clear();
                listBoxRegions.Items.Clear();
            }
        }
        #endregion

        #region Поиск текста
        private void btnFindText_Click(object sender, EventArgs e)
        {
            if (sourceImage == null) return;

            try
            {
                FindTextRegions(sourceImage);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка поиска текста: {ex.Message}");
            }
        }

        private void FindTextRegions(Image<Bgr, byte> image)
        {
            // Преобразование в серое изображение и пороговое преобразование
            var thresh = image.Convert<Gray, byte>();
            thresh._ThresholdBinaryInv(new Gray(128), new Gray(255));
            thresh._Dilate(5);

            // Поиск контуров
            VectorOfVectorOfPoint contours = new VectorOfVectorOfPoint();
            CvInvoke.FindContours(thresh, contours, null, RetrType.List, ChainApproxMethod.ChainApproxSimple);

            resultImage?.Dispose();
            resultImage = image.Copy();
            textRegions.Clear();
            listBoxRegions.Items.Clear();

            // Обработка контуров
            for (int i = 0; i < contours.Size; i++)
            {
                double area = CvInvoke.ContourArea(contours[i], false);
                if (area > 50) // Игнорирование маленьких контуров
                {
                    Rectangle rect = CvInvoke.BoundingRectangle(contours[i]);

                    // Фильтрация по соотношению сторон (текст обычно горизонтальный)
                    double aspectRatio = (double)rect.Width / rect.Height;
                    if (aspectRatio > 1.5 && rect.Width > 30 && rect.Height > 10)
                    {
                        resultImage.Draw(rect, new Bgr(Color.Blue), 2);
                        textRegions.Add(rect);
                        listBoxRegions.Items.Add($"Регион {i}: {rect.Width}x{rect.Height} at ({rect.X}, {rect.Y})");
                    }
                }
            }

            imageBox2.Image = resultImage.Resize(640, 480, Inter.Linear);
            thresh.Dispose();
        }
        #endregion

        #region Распознавание текста
        private void btnRecognizeText_Click(object sender, EventArgs e)
        {
            if (sourceImage == null || textRegions.Count == 0 || ocr == null) return;

            try
            {
                RecognizeTextInRegions();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка распознавания: {ex.Message}");
            }
        }

        private void RecognizeTextInRegions()
        {
            StringBuilder allText = new StringBuilder();

            foreach (Rectangle rect in textRegions)
            {
                // Выделение области интереса
                sourceImage.ROI = rect;
                Image<Bgr, byte> roiImg = sourceImage.Copy();
                sourceImage.ROI = Rectangle.Empty;

                // Предобработка для лучшего распознавания
                var grayRoi = roiImg.Convert<Gray, byte>();
                grayRoi._ThresholdBinary(new Gray(128), new Gray(255));

                // Распознавание текста
                ocr.SetImage(grayRoi);
                ocr.Recognize();

                string recognizedText = ocr.GetUTF8Text();
                if (!string.IsNullOrWhiteSpace(recognizedText))
                {
                    allText.AppendLine($"Регион ({rect.X}, {rect.Y}): {recognizedText.Trim()}");
                }

                roiImg.Dispose();
                grayRoi.Dispose();
            }

            textBoxResult.Text = allText.ToString();
        }

        private void listBoxRegions_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxRegions.SelectedIndex >= 0 && listBoxRegions.SelectedIndex < textRegions.Count)
            {
                Rectangle selectedRect = textRegions[listBoxRegions.SelectedIndex];

                // Показать выбранную область
                resultImage?.Dispose();
                resultImage = sourceImage.Copy();
                resultImage.Draw(selectedRect, new Bgr(Color.Red), 3);

                // Выделить все остальные области синим
                for (int i = 0; i < textRegions.Count; i++)
                {
                    if (i != listBoxRegions.SelectedIndex)
                    {
                        resultImage.Draw(textRegions[i], new Bgr(Color.Blue), 1);
                    }
                }

                imageBox2.Image = resultImage.Resize(640, 480, Inter.Linear);
            }
        }
        #endregion

        #region Работа с видео
        private void btnStartCamera_Click(object sender, EventArgs e)
        {
            try
            {
                if (capture == null)
                {
                    capture = new VideoCapture();
                    capture.ImageGrabbed += ProcessFrame;
                }
                capture.Start();
                timer.Start();

                btnStartCamera.Enabled = false;
                btnStopCamera.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка запуска камеры: {ex.Message}");
            }
        }

        private void btnStopCamera_Click(object sender, EventArgs e)
        {
            try
            {
                timer.Stop();
                capture?.Stop();

                btnStartCamera.Enabled = true;
                btnStopCamera.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка остановки камеры: {ex.Message}");
            }
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            ProcessCurrentFrame();
        }

        private void ProcessFrame(object sender, EventArgs e)
        {
            // Обработка кадра в отдельном потоке
        }

        private void ProcessCurrentFrame()
        {
            if (capture == null || !capture.IsOpened) return;

            try
            {
                Mat frame = new Mat();
                capture.Retrieve(frame);

                if (!frame.IsEmpty)
                {
                    var image = frame.ToImage<Bgr, byte>();

                    if (chkDetectFaces.Checked)
                    {
                        DetectFaces(image);
                    }
                    else
                    {
                        imageBox1.Image = image.Resize(640, 480, Inter.Linear);
                    }
                }
                frame.Dispose();
            }
            catch (Exception ex)
            {
                // Логирование ошибки без показа пользователю
                Console.WriteLine($"Ошибка обработки кадра: {ex.Message}");
            }
        }
        #endregion

        #region Обнаружение лиц
        private void btnDetectFaces_Click(object sender, EventArgs e)
        {
            if (sourceImage == null || faceCascade == null) return;

            try
            {
                DetectFaces(sourceImage);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обнаружения лиц: {ex.Message}");
            }
        }

        private void DetectFaces(Image<Bgr, byte> image)
        {
            List<Rectangle> faces = new List<Rectangle>();

            using (Mat grayFrame = new Mat())
            {
                CvInvoke.CvtColor(image, grayFrame, ColorConversion.Bgr2Gray);
                CvInvoke.EqualizeHist(grayFrame, grayFrame); // Улучшение контраста

                Rectangle[] facesDetected = faceCascade.DetectMultiScale(
                    grayFrame,
                    1.1, // Коэффициент масштабирования
                    10,  // Минимальное число соседей
                    new Size(20, 20) // Минимальный размер лица
                );

                faces.AddRange(facesDetected);
            }

            // Отображение результатов
            var result = image.Copy();

            if (chkApplyMask.Checked && maskImage != null)
            {
                ApplyMaskToFaces(result, faces);
            }
            else
            {
                // Просто обводим лица прямоугольниками
                foreach (Rectangle rect in faces)
                {
                    result.Draw(rect, new Bgr(Color.Yellow), 3);
                }
            }

            if (capture != null && capture.IsOpened)
            {
                imageBox1.Image = result.Resize(640, 480, Inter.Linear);
            }
            else
            {
                resultImage?.Dispose();
                resultImage = result;
                imageBox2.Image = resultImage.Resize(640, 480, Inter.Linear);
            }

            lblFaceCount.Text = $"Обнаружено лиц: {faces.Count}";
        }

        private void ApplyMaskToFaces(Image<Bgr, byte> image, List<Rectangle> faces)
        {
            foreach (Rectangle rect in faces)
            {
                if (maskImage != null)
                {
                    // Изменение размера маски под размер лица
                    var resizedMask = maskImage.Resize(rect.Width, rect.Height, Inter.Linear);

                    // Применение маски
                    image.ROI = rect;

                    // Смешивание изображений (простой способ)
                    for (int y = 0; y < resizedMask.Height && y < image.Height; y++)
                    {
                        for (int x = 0; x < resizedMask.Width && x < image.Width; x++)
                        {
                            var maskPixel = resizedMask[y, x];
                            if (maskPixel.Alpha > 128) // Если пиксель маски не прозрачный
                            {
                                image[y, x] = new Bgr(maskPixel.Blue, maskPixel.Green, maskPixel.Red);
                            }
                        }
                    }

                    image.ROI = Rectangle.Empty;
                    resizedMask.Dispose();
                }
                else
                {
                    // Если маски нет, просто затемняем область
                    image.ROI = rect;
                    image._Mul(0.3); // Затемнение
                    image.ROI = Rectangle.Empty;
                }
            }
        }
        #endregion

        #region Загрузка видео из файла
        private void btnLoadVideo_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Video Files|*.mp4;*.avi;*.mov;*.mkv";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    capture?.Stop();
                    capture?.Dispose();

                    capture = new VideoCapture(openFileDialog.FileName);

                    // Получение информации о видео
                    var frameCount = capture.GetCaptureProperty(CapProp.FrameCount);
                    var frameRate = capture.GetCaptureProperty(CapProp.Fps);

                    lblVideoInfo.Text = $"Кадров: {frameCount}, FPS: {frameRate:F2}";

                    timer.Interval = (int)(1000.0 / Math.Max(frameRate, 1));
                    timer.Start();

                    btnStopCamera.Enabled = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка загрузки видео: {ex.Message}");
                }
            }
        }
        #endregion

        #region Освобождение ресурсов
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                timer?.Stop();
                timer?.Dispose();

                capture?.Stop();
                capture?.Dispose();

                sourceImage?.Dispose();
                resultImage?.Dispose();
                maskImage?.Dispose();

                ocr?.Dispose();
                faceCascade?.Dispose();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при освобождении ресурсов: {ex.Message}");
            }
        }
        #endregion
    }
}
