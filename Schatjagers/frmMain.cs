namespace Schatjagers
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
            Text = "Schatjagers - welkom, " + AuthHelper.loggedinusername;
        }
    }
}
