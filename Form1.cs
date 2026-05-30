namespace WinFormsApp5
{
    public partial class frmTV : Form
    {
        public frmTV()
        {
            InitializeComponent();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void rbtUT1_CheckedChanged(object sender, EventArgs e)
        {
            pctUT1.Visible = true;
            pctInter.Visible = false;
            pct1p1.Visible = false;
            pctSTB.Visible = false;

            lblCanal.Text = "Зараз в ефірі 'Доброго ранку, Україно!'";
        }

        private void rbtInter_CheckedChanged(object sender, EventArgs e)
        {
            pctUT1.Visible = true;
            pctInter.Visible = false;
            pct1p1.Visible = false;
            pctSTB.Visible = false;

            lblCanal.Text = "Зараз в ефірі 'Доброго ранку, Україно!'";
        }

        private void rbt1p1_CheckedChanged(object sender, EventArgs e)
        {
            pctUT1.Visible = false;
            pctInter.Visible = false;
            pct1p1.Visible = true;
            pctSTB.Visible = false;

            lblCanal.Text = "Зараз в ефірі 'Сніданок з 1+1'";
        }

        private void rbtSTB_CheckedChanged(object sender, EventArgs e)
        {
            pctUT1.Visible = false;
            pctInter.Visible = false;
            pct1p1.Visible = false;
            pctSTB.Visible = true;

            lblCanal.Text = "Зараз в ефірі 'Ранок у великому місті'";
        }
    }
}
