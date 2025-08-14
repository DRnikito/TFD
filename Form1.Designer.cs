using System;
using System.Drawing;
using System.Windows.Forms;

namespace TFD
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private Emgu.CV.UI.ImageBox imageBox1;
        private Emgu.CV.UI.ImageBox imageBox2;
        private Button btnLoadImage;
        private Button btnFindText;
        private Button btnRecognizeText;
        private Button btnDetectFaces;
        private Button btnStartCamera;
        private Button btnStopCamera;
        private Button btnLoadVideo;
        private TextBox textBoxResult;
        private ListBox listBoxRegions;
        private CheckBox chkDetectFaces;
        private CheckBox chkApplyMask;
        private Label lblFaceCount;
        private Label lblVideoInfo;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.imageBox1 = new Emgu.CV.UI.ImageBox();
            this.imageBox2 = new Emgu.CV.UI.ImageBox();
            this.btnLoadImage = new System.Windows.Forms.Button();
            this.btnFindText = new System.Windows.Forms.Button();
            this.btnRecognizeText = new System.Windows.Forms.Button();
            this.btnDetectFaces = new System.Windows.Forms.Button();
            this.btnStartCamera = new System.Windows.Forms.Button();
            this.btnStopCamera = new System.Windows.Forms.Button();
            this.btnLoadVideo = new System.Windows.Forms.Button();
            this.textBoxResult = new System.Windows.Forms.TextBox();
            this.listBoxRegions = new System.Windows.Forms.ListBox();
            this.chkDetectFaces = new System.Windows.Forms.CheckBox();
            this.chkApplyMask = new System.Windows.Forms.CheckBox();
            this.lblFaceCount = new System.Windows.Forms.Label();
            this.lblVideoInfo = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.imageBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.imageBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // imageBox1
            // 
            this.imageBox1.Location = new System.Drawing.Point(12, 12);
            this.imageBox1.Name = "imageBox1";
            this.imageBox1.Size = new System.Drawing.Size(400, 300);
            this.imageBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.imageBox1.TabIndex = 0;
            this.imageBox1.TabStop = false;
            // 
            // imageBox2
            // 
            this.imageBox2.Location = new System.Drawing.Point(430, 12);
            this.imageBox2.Name = "imageBox2";
            this.imageBox2.Size = new System.Drawing.Size(400, 300);
            this.imageBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.imageBox2.TabIndex = 1;
            this.imageBox2.TabStop = false;
            // 
            // btnLoadImage
            // 
            this.btnLoadImage.Location = new System.Drawing.Point(12, 330);
            this.btnLoadImage.Name = "btnLoadImage";
            this.btnLoadImage.Size = new System.Drawing.Size(100, 30);
            this.btnLoadImage.TabIndex = 2;
            this.btnLoadImage.Text = "Загрузить";
            this.btnLoadImage.UseVisualStyleBackColor = true;
            this.btnLoadImage.Click += new System.EventHandler(this.btnLoadImage_Click);
            // 
            // btnFindText
            // 
            this.btnFindText.Location = new System.Drawing.Point(130, 330);
            this.btnFindText.Name = "btnFindText";
            this.btnFindText.Size = new System.Drawing.Size(100, 30);
            this.btnFindText.TabIndex = 3;
            this.btnFindText.Text = "Найти текст";
            this.btnFindText.UseVisualStyleBackColor = true;
            this.btnFindText.Click += new System.EventHandler(this.btnFindText_Click);
            // 
            // btnRecognizeText
            // 
            this.btnRecognizeText.Location = new System.Drawing.Point(250, 330);
            this.btnRecognizeText.Name = "btnRecognizeText";
            this.btnRecognizeText.Size = new System.Drawing.Size(120, 30);
            this.btnRecognizeText.TabIndex = 4;
            this.btnRecognizeText.Text = "Распознать";
            this.btnRecognizeText.UseVisualStyleBackColor = true;
            this.btnRecognizeText.Click += new System.EventHandler(this.btnRecognizeText_Click);
            // 
            // btnDetectFaces
            // 
            this.btnDetectFaces.Location = new System.Drawing.Point(430, 330);
            this.btnDetectFaces.Name = "btnDetectFaces";
            this.btnDetectFaces.Size = new System.Drawing.Size(100, 30);
            this.btnDetectFaces.TabIndex = 5;
            this.btnDetectFaces.Text = "Найти лица";
            this.btnDetectFaces.UseVisualStyleBackColor = true;
            this.btnDetectFaces.Click += new System.EventHandler(this.btnDetectFaces_Click);
            // 
            // btnStartCamera
            // 
            this.btnStartCamera.Location = new System.Drawing.Point(550, 330);
            this.btnStartCamera.Name = "btnStartCamera";
            this.btnStartCamera.Size = new System.Drawing.Size(100, 30);
            this.btnStartCamera.TabIndex = 6;
            this.btnStartCamera.Text = "Камера";
            this.btnStartCamera.UseVisualStyleBackColor = true;
            this.btnStartCamera.Click += new System.EventHandler(this.btnStartCamera_Click);
            // 
            // btnStopCamera
            // 
            this.btnStopCamera.Enabled = false;
            this.btnStopCamera.Location = new System.Drawing.Point(670, 330);
            this.btnStopCamera.Name = "btnStopCamera";
            this.btnStopCamera.Size = new System.Drawing.Size(100, 30);
            this.btnStopCamera.TabIndex = 7;
            this.btnStopCamera.Text = "Стоп";
            this.btnStopCamera.UseVisualStyleBackColor = true;
            this.btnStopCamera.Click += new System.EventHandler(this.btnStopCamera_Click);
            // 
            // btnLoadVideo
            // 
            this.btnLoadVideo.Location = new System.Drawing.Point(790, 330);
            this.btnLoadVideo.Name = "btnLoadVideo";
            this.btnLoadVideo.Size = new System.Drawing.Size(100, 30);
            this.btnLoadVideo.TabIndex = 8;
            this.btnLoadVideo.Text = "Видео";
            this.btnLoadVideo.UseVisualStyleBackColor = true;
            this.btnLoadVideo.Click += new System.EventHandler(this.btnLoadVideo_Click);
            // 
            // textBoxResult
            // 
            this.textBoxResult.Location = new System.Drawing.Point(12, 380);
            this.textBoxResult.Multiline = true;
            this.textBoxResult.Name = "textBoxResult";
            this.textBoxResult.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBoxResult.Size = new System.Drawing.Size(400, 150);
            this.textBoxResult.TabIndex = 9;
            // 
            // listBoxRegions
            // 
            this.listBoxRegions.FormattingEnabled = true;
            this.listBoxRegions.Location = new System.Drawing.Point(430, 380);
            this.listBoxRegions.Name = "listBoxRegions";
            this.listBoxRegions.Size = new System.Drawing.Size(300, 95);
            this.listBoxRegions.TabIndex = 10;
            this.listBoxRegions.SelectedIndexChanged += new System.EventHandler(this.listBoxRegions_SelectedIndexChanged);
            // 
            // chkDetectFaces
            // 
            this.chkDetectFaces.AutoSize = true;
            this.chkDetectFaces.Location = new System.Drawing.Point(750, 380);
            this.chkDetectFaces.Name = "chkDetectFaces";
            this.chkDetectFaces.Size = new System.Drawing.Size(188, 17);
            this.chkDetectFaces.TabIndex = 11;
            this.chkDetectFaces.Text = "Поиск лиц в реальном времени";
            this.chkDetectFaces.UseVisualStyleBackColor = true;
            // 
            // chkApplyMask
            // 
            this.chkApplyMask.AutoSize = true;
            this.chkApplyMask.Location = new System.Drawing.Point(750, 410);
            this.chkApplyMask.Name = "chkApplyMask";
            this.chkApplyMask.Size = new System.Drawing.Size(118, 17);
            this.chkApplyMask.TabIndex = 12;
            this.chkApplyMask.Text = "Применять маски";
            this.chkApplyMask.UseVisualStyleBackColor = true;
            // 
            // lblFaceCount
            // 
            this.lblFaceCount.AutoSize = true;
            this.lblFaceCount.Location = new System.Drawing.Point(750, 440);
            this.lblFaceCount.Name = "lblFaceCount";
            this.lblFaceCount.Size = new System.Drawing.Size(103, 13);
            this.lblFaceCount.TabIndex = 13;
            this.lblFaceCount.Text = "Обнаружено лиц: 0";
            // 
            // lblVideoInfo
            // 
            this.lblVideoInfo.AutoSize = true;
            this.lblVideoInfo.Location = new System.Drawing.Point(750, 460);
            this.lblVideoInfo.Name = "lblVideoInfo";
            this.lblVideoInfo.Size = new System.Drawing.Size(77, 13);
            this.lblVideoInfo.TabIndex = 14;
            this.lblVideoInfo.Text = "Инфо о видео";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(945, 550);
            this.Controls.Add(this.lblVideoInfo);
            this.Controls.Add(this.lblFaceCount);
            this.Controls.Add(this.chkApplyMask);
            this.Controls.Add(this.chkDetectFaces);
            this.Controls.Add(this.listBoxRegions);
            this.Controls.Add(this.textBoxResult);
            this.Controls.Add(this.btnLoadVideo);
            this.Controls.Add(this.btnStopCamera);
            this.Controls.Add(this.btnStartCamera);
            this.Controls.Add(this.btnDetectFaces);
            this.Controls.Add(this.btnRecognizeText);
            this.Controls.Add(this.btnFindText);
            this.Controls.Add(this.btnLoadImage);
            this.Controls.Add(this.imageBox2);
            this.Controls.Add(this.imageBox1);
            this.Name = "Form1";
            this.Text = "Поиск текста и лиц";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            ((System.ComponentModel.ISupportInitialize)(this.imageBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.imageBox2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }

}

