
using System;
using System.Windows.Forms;

namespace Week3_Prototype;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        using (LoginForm login = new LoginForm())
        {
            if (login.ShowDialog() == DialogResult.OK)
            {
                Application.Run(
                    new MainForm(login.LoggedInUsername)
                );
            }
        }
    }
}
