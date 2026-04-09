using OpenCvSharp.Extensions;

namespace Neochi
{
    public partial class Form1 : Form
    {
        private readonly ICameraProvider camera;
        private readonly PictureBox pictureBox;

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

        private void alert_Click(object sender, EventArgs e)
        {
            Console.Beep(500, 1000);
        }
    }
}
