namespace LeHousing2
{
    public partial class Form1 : Form
    {

        bool sidebarExpand;
        public Form1()
        {
            InitializeComponent();
        }

        private void sidebarTimer_Tick(object sender, EventArgs e)
        {

            if(sidebarExpand)
            {
                //if sidebar is expand, minimize
                sidebar.Width -= 10;
                menuButton.Width -= 10;
                if(sidebar.Width == sidebar.MinimumSize.Width)
                {
                    sidebarExpand = false;
                    sidebarTimer.Stop();
                }
            }
            else
            {
                sidebar.Width += 10;
                menuButton.Width += 10;
                if(sidebar.Width == sidebar.MaximumSize.Width)
                {
                    sidebarExpand = true;
                    sidebarTimer.Stop();
                }
            }
        }

        private void menuButton_Click_1(object sender, EventArgs e)
        {
            sidebarTimer.Start();
        }

        private void openChildForm(Form childForm)
        {
            childForm.TopLevel = false;
            childForm.FormBorderStyle= FormBorderStyle.None;
            childForm.Dock= DockStyle.Fill;
            panelChildForm.Controls.Add(childForm);
            panelChildForm.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }

        private void btnHome_Click_1(object sender, EventArgs e)
        {
            openChildForm(new HomeForm());
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            openChildForm(new RulesForm());
        }

        private void button3_Click(object sender, EventArgs e)
        {
            openChildForm(new AgreementsForm());
        }
    }
}