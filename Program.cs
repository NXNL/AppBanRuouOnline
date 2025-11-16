namespace BTL
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            /*
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
            */
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            XacNhan18t frmVerify = new XacNhan18t();
            DialogResult result = frmVerify.ShowDialog();
            if (result == DialogResult.OK)
            {
                Application.Run(new Form1()); 
            }
            else
            {
                Application.Exit();
            }
        }
    }
}