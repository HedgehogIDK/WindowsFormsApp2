using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class Form1: Form
    {
        public Form1()
        {
            InitializeComponent();
            StartGame();
        }

        private void StartGame()
        {
            int low = 1, high = 2000, tries = 0;
            DialogResult ans;

            while (low <= high)
            {
                tries++;
                int mid = (low + high) / 2;

                ans = MessageBox.Show($"Ваше число {mid}?", "Угадай число",
                    MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

                if (ans == DialogResult.Yes)
                {
                    MessageBox.Show($"Угадал за {tries} попыток!", "Результат");
                    break;
                }
                else if (ans == DialogResult.No)
                {
                    var more = MessageBox.Show($"Ваше число больше {mid}?",
                        "Уточнение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (more == DialogResult.Yes) low = mid + 1;
                    else high = mid - 1;
                }
                else return;
            }

            if (MessageBox.Show("Сыграть ещё раз?", "Игра",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                StartGame();
            }
        }
    }
}
