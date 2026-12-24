using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tyuiu.BedenkoAN.Sprint6.Task7.V25
{
    public partial class FormAbout : Form
    {
        public FormAbout()
        {
            Text = "О программе";
            ClientSize = new Size(420, 220);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;

            Label info = new Label();
            info.AutoSize = false;
            info.Location = new Point(15, 15);
            info.Size = new Size(390, 150);
            info.Text =
                "Разработчик: Беденко А. Н." + Environment.NewLine +
                "Группа: Пинб26-1" + Environment.NewLine + Environment.NewLine +
                "Программа разработана в рамках изучения языка C#" + Environment.NewLine + Environment.NewLine +
                "Тюменский индустриальный университет" + Environment.NewLine +
                "Внутреннее имя: Tyuiu.BedenkoAN.Sprint6.Task7.V25";
            Controls.Add(info);

            Button ok = new Button();
            ok.Text = "Ок";
            ok.DialogResult = DialogResult.OK;
            ok.Location = new Point(320, 180);
            ok.Size = new Size(80, 28);
            Controls.Add(ok);
            AcceptButton = ok;
        }
    }
}
