using System.Windows.Forms;

namespace vision
{
    public partial class Form_note : Form
    {
        public Form_note()
        {
            InitializeComponent();

            label_note.Text = GlobalVariables.display_note;
        }
    }
}
