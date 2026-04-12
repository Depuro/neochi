using OpenCvSharp.Extensions;

namespace Neochi
{
    public partial class Form1 : Form
    {
        private readonly ICameraProvider camera;
        private readonly PictureBox pictureBox;
        private readonly SoundManager player = new SoundManager();

        public Form1(ICameraProvider camera)
        {
            InitializeComponent();
            this.camera = camera;

            // 画像を表示するためのコンポーネント
            this.pictureBox = new PictureBox();
            this.pictureBox.Dock = DockStyle.Fill;
            this.pictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            this.Controls.Add(pictureBox);

            // テスト用にフォームのウィンドウサイズを変更
            this.ClientSize = new Size(1280, 720);

            //ボタンにハンドラを追加
            button1.Click += StartClick;
            button2.Click += StopClick;
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Space)
            {
                using (var image = camera.ProvideCurrentFrame())
                {
                    Bitmap bitmap = BitmapConverter.ToBitmap(image);
                    this.pictureBox.Image = bitmap;
                }
            }
        }

        private void StartClick(object sender, EventArgs e)
        {
            player.AlertStart();
        }
        private void StopClick(object sender, EventArgs e)
        {
            player.AlertStop();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}
