using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace PhotoshopCrackJoke
{
    class Program
    {
        [DllImport("kernel32.dll", SetLastError = true)]
        static extern bool AllocConsole();

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern bool FreeConsole();

        const string CorrectKey = "91425";

        static void CheckKey(TextBox textBox, Label errorLabel, Form form)
        {
            if (textBox.Text == CorrectKey)
            {
                form.Hide();
                AllocConsole();
                Console.Title = "Photoshop_crack_120";
                Console.WriteLine("Loading Plugins...");
                Thread.Sleep(3000);
                Console.WriteLine("Load Succesful! nstc.dll");
                Thread.Sleep(100);
                Console.WriteLine("Load Succesful! inpaint.dll");
                Thread.Sleep(100);
                Console.WriteLine("Load Succesful! dlc22.dll");
                Thread.Sleep(100);
                Console.WriteLine("Load Succesful! alsc.dll");
                Thread.Sleep(100);
                Console.WriteLine("Load Succesful! trpls.dll");
                Thread.Sleep(100);
                Console.WriteLine("Load Succesful! mdl.dll");
                Thread.Sleep(100);
                Console.WriteLine("Load Succesful! antrea.dll");
                Thread.Sleep(100);
                Console.WriteLine("Load Succesful! nstc2.23.dll");
                Thread.Sleep(100);
                Console.WriteLine("Load Succesful! controlar.dll");
                Thread.Sleep(100);
                Console.WriteLine("Load Succesful! outpaint.dll");
                Thread.Sleep(3000);
                Console.WriteLine("Load Succesful! heliumpaint.dll");
                Thread.Sleep(100);
                Console.WriteLine("Load Succesful! localdlls.dll");
                Thread.Sleep(100);
                Console.WriteLine("Loading UI....");
                Thread.Sleep(3000);
                Console.WriteLine("ERROR: COULDNT FIND: UI.dll");
                Thread.Sleep(100);
                FreeConsole();
                Application.Exit();
            }
            else
            {
                errorLabel.Visible = true;
                textBox.Clear();
                textBox.Focus();
            }
        }

        static void ShowKeyForm()
        {
            Form form = new Form();
            form.Text = "Photoshop_crack_120";
            form.Width = 380;
            form.Height = 200;
            form.FormBorderStyle = FormBorderStyle.FixedDialog;
            form.MaximizeBox = false;
            form.StartPosition = FormStartPosition.CenterScreen;

            Label label = new Label();
            label.Text = "Enter the key:";
            label.Location = new Point(20, 22);
            label.AutoSize = true;
            label.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            TextBox textBox = new TextBox();
            textBox.Location = new Point(20, 50);
            textBox.Width = 220;
            textBox.PasswordChar = '\u25CF';

            Button button = new Button();
            button.Text = "OK";
            button.Location = new Point(250, 47);
            button.Width = 80;
            form.AcceptButton = button;

            Label errorLabel = new Label();
            errorLabel.Text = "Incorrect key, try again";
            errorLabel.ForeColor = Color.Red;
            errorLabel.Location = new Point(20, 90);
            errorLabel.Width = 320;
            errorLabel.AutoSize = false;
            errorLabel.Visible = false;
            errorLabel.Font = new Font("Segoe UI", 9);

            button.Click += delegate { CheckKey(textBox, errorLabel, form); };

            textBox.KeyDown += delegate(object s, KeyEventArgs e)
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    CheckKey(textBox, errorLabel, form);
                }
            };

            form.Controls.Add(label);
            form.Controls.Add(textBox);
            form.Controls.Add(button);
            form.Controls.Add(errorLabel);

            Application.Run(form);
        }

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            ShowKeyForm();
        }
    }
}
