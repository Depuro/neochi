using System;
using System.Drawing;
using System.Diagnostics;
using System.Windows.Forms;
using OpenCvSharp.Extensions;

namespace Neochi
{
    public partial class Form1 : Form
    {
        private readonly ICameraProvider _camera;
        private readonly PictureBox _pictureBox;
        private readonly IFacePipeline _pipeline;
        private readonly IAlertService _alert;// EDIT: by猫月 -- アラートをフィールドに追加
        private readonly System.Windows.Forms.Timer _timer;// EDIT: byあき -- タイマーをフィールドに追加
        private readonly bool _showImage;

        public Form1(ICameraProvider camera, IFacePipeline pipeline, IAlertService alert, bool showImage)
        {
            InitializeComponent();
            this._camera = camera;
            this._pipeline = pipeline;
            this._alert = alert;
            this._showImage = showImage;

            // flowLayoutPanel settings: horizontal flow, controls added from left to right
            var flowLayoutPanel = new FlowLayoutPanel();
            flowLayoutPanel.Dock = DockStyle.Fill;
            flowLayoutPanel.BackColor = Color.LightGray;

            // NOTE: サンプルとして2つのボタンを追加しています。実際に使うボタンで置換してください。
            var sample1Button = new Button();
            sample1Button.Text = "sample1";
            sample1Button.Size = new Size(120, 60);
            sample1Button.Click += AlertStartClick;
            sample1Button.Anchor = AnchorStyles.None;

            var sample2Button = new Button();
            sample2Button.Text = "sample2";
            sample2Button.Size = new Size(120, 60);
            sample2Button.Click += AlertStopClick;
            sample2Button.Anchor = AnchorStyles.None;

            flowLayoutPanel.Controls.Add(sample1Button);
            flowLayoutPanel.Controls.Add(sample2Button);

            if (_showImage)
            {
                // 画像を表示するためのコンポーネント
                this._pictureBox = new PictureBox();
                this._pictureBox.Dock = DockStyle.Fill;
                this._pictureBox.SizeMode = PictureBoxSizeMode.Zoom; // EDIT: byあき -- 画像の表示方法をZoomに変更

                // tableLayoutPanel settings: 1 column, 2 rows, 10% and 90% height
                var tableLayoutPanel = new TableLayoutPanel();
                tableLayoutPanel.Dock = DockStyle.Fill;
                tableLayoutPanel.ColumnCount = 1;
                tableLayoutPanel.RowCount = 2;
                tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
                tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
                tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 90F));

                // display the components: flowLayoutPanel & pictureBox
                tableLayoutPanel.Controls.Add(flowLayoutPanel, 0, 0);
                tableLayoutPanel.Controls.Add(this._pictureBox, 0, 1);
                this.Controls.Add(tableLayoutPanel);
            } else
            {
                this.ClientSize = new Size(300, 70);
                this.Controls.Add(flowLayoutPanel);
            }
            // テスト用にフォームのウィンドウサイズを変更
            //this.ClientSize = new System.Drawing.Size(1280, 720);

            // 定期的に実行するためのタイマーを作成
            this._timer = new System.Windows.Forms.Timer();

            this._timer.Interval = 500;
            this._timer.Tick += (sender, e) =>
            {
                ShowProcessedFaceImage();
            };
            this._timer.Start();
        }

        private void ShowProcessedFaceImage()
        {
            // ストップウォッチ開始
            var sw = Stopwatch.StartNew();
            using (var image = _camera.ProvideCurrentFrame())
            {
                if (image == null || image.Empty()) return;

                _pipeline.Execute(image);

                if (_showImage)
                {
                    // 画像を表示
                    Bitmap bitmap = BitmapConverter.ToBitmap(image);
                    var oldImage = this._pictureBox.Image;
                    this._pictureBox.Image = bitmap;
                    oldImage?.Dispose();
                }
            }

            // ストップウォッチ終了
            sw.Stop();
            Debug.WriteLine($"image processing: {sw.ElapsedMilliseconds}ms");
        }
        private void AlertStartClick(object sender, EventArgs e)
        {
            _alert.AlertStart();
        }
        private void AlertStopClick(object sender, EventArgs e)
        {
            _alert.AlertStop();
        }
    }
}
