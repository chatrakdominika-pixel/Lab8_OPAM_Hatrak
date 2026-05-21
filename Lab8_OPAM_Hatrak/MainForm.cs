using System.Security.Cryptography.Xml;

namespace Lab8_OPAM_Hatrak
{
    public partial class MainForm : Form
    {
        public static string title = "Main Form";

        public static int dx = 2;
        public static int dy = 2;
        public static bool isButtonMove = false;


        public MainForm()
        {
            InitializeComponent();
        }

        private void buttonOK_MouseHover(object sender, EventArgs e)
        {
            (sender as Button).BackColor = Color.Coral;
        }


        private void changeBKColor(object sender, EventArgs e)
        {
            (sender as Button).BackColor = Color.Coral;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            (sender as Form).Text = title;
        }





        private void buttonOK_Click(object sender, EventArgs e)
        {
            this.Close();
        }



        private void MainForm_Click(object sender, EventArgs e)
        {
            isButtonMove = false;
        }

        private async void buttonMove_Click(object sender, EventArgs e)
        {
            (sender as Button).Text = "uiiiiiiiii";
            (sender as Button).BackColor = Color.Coral;

            isButtonMove = true;

            while (isButtonMove)
            {
                if (((sender as Button).Top <= 0) || ((sender as Button).Top > this.ClientSize.Height - (sender as Button).Height)) dy = -1 * dy;
                if (((sender as Button).Left <= 0) || ((sender as Button).Left > this.ClientSize.Width - (sender as Button).Width)) dx = -1 * dx;

                (sender as Button).Top = (sender as Button).Top + dy;
                (sender as Button).Left = (sender as Button).Left + dx;
                this.Text = (sender as Button).Top + "; " + (sender as Button).Left;
                await Task.Delay(20);
            }

        }
    }
}
