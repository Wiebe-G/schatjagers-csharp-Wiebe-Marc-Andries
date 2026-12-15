namespace Schatjagers
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            Text = "Schatjagers - welkom, " + AuthHelper.loggedinusername;
        }
    }
}
