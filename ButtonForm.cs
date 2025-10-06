using System;
using System.Windows.Forms;
public class ButtonForm
{
    public static void Main()
    {
        Form fm = new Form();
        fm.Text = "Приклад Button";
        // Створюємо кнопку
        Button btn = new Button();
        btn.Text = "Натисни мене";
        btn.Width = 120;
        btn.Height = 40;
        btn.Top = 50;
        btn.Left = 50;
        // Додаємо обробник події Click
        btn.Click += (sender, e) =>
        {
            MessageBox.Show("Ви натиснули кнопку!");
        };
        fm.Controls.Add(btn);
        Application.Run(fm);
    }
}
