// Temporary helper: renders each form of the 2018 WinForms app to a PNG, without
// showing it or touching the database, so the README can show the old screens.
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

static class LegacySnap
{
    [STAThread]
    static int Main(string[] args)
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        var app = Assembly.LoadFrom(args[0]);
        Directory.CreateDirectory(args[1]);
        var result = 0;
        foreach (var name in new[] { "login", "welcome", "hostel_btn", "student_btn", "mess_btn" })
        {
            try
            {
                var form = (Form)Activator.CreateInstance(app.GetType("HostelManagement." + name));

                // Drop the form's Load handler, which would query SQL Server, then show
                // the form off-screen so every control gets drawn.
                var loadKey = typeof(Form).GetField("EVENT_LOAD", BindingFlags.NonPublic | BindingFlags.Static).GetValue(null);
                var events = (System.ComponentModel.EventHandlerList)typeof(System.ComponentModel.Component)
                    .GetProperty("Events", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(form, null);
                events[loadKey] = null;
                form.StartPosition = FormStartPosition.Manual;
                form.Location = new Point(-3000, -3000);
                form.ShowInTaskbar = false;
                form.Show();
                Application.DoEvents();
                using (var bitmap = new Bitmap(form.Width, form.Height))
                {
                    form.DrawToBitmap(bitmap, new Rectangle(0, 0, form.Width, form.Height));
                    bitmap.Save(Path.Combine(args[1], name + ".png"), ImageFormat.Png);
                }
                form.Hide();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine(name + ": " + ex);
                result = 1;
            }
        }
        return result;
    }
}
