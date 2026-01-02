namespace match
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Button[] buttons;
        Color[] available_colors = new Color[10];
        Color[] assigned_color = new Color[6];
        Random value = new Random();
        int num_turn = 0, chosen_card = 0;
        int[] color_status;
        Dictionary<long, long> combinaison = new Dictionary<long, long>();
        void start()
        {
            label1.BackColor = assigned_color.Distinct().ToArray()[0];
            label3.BackColor = assigned_color.Distinct().ToArray()[1];
            label5.BackColor = assigned_color.Distinct().ToArray()[2];
            label7.BackColor = assigned_color.Distinct().ToArray()[3];
            label9.BackColor = assigned_color.Distinct().ToArray()[4];
            label2.Text = assigned_color.Distinct().ToArray()[0].Name;
            label4.Text = assigned_color.Distinct().ToArray()[1].Name;
            label6.Text = assigned_color.Distinct().ToArray()[2].Name;
            label8.Text = assigned_color.Distinct().ToArray()[3].Name;
            label10.Text = assigned_color.Distinct().ToArray()[4].Name;
        }
        bool check_twice(int c, int d)
        {

            for (int i = 0; i < 6; i++)
            {
                if ((combinaison.ContainsKey(d) && combinaison[d] == c )|| (combinaison.ContainsKey(c) && combinaison[c] == d))
                {
                    return true;
                }
            }
            return false;
        }

        void turnTest(int i)
        {
            checkBox1.Enabled = false;
            num_turn++;
           
            if (color_status[i] == 1)
            {
                updatebutton(i, Color.Wheat);
                color_status[i] = 0;
                buttons[i].FlatStyle = FlatStyle.Standard;
            }
            else
            {
                color_status[i] = 1;
                for (int j = 0; j < assigned_color.Length; j++)
                {
                    if (combinaison.ElementAt(j).Key == i || combinaison.ElementAt(j).Value == i)
                    {
                        updatebutton(i, assigned_color[j]);
                        buttons[i].Text = assigned_color[j].Name;
                        buttons[i].FlatStyle = FlatStyle.Popup;
                        break;
                    }

                }
            }
            if (num_turn == 1)
            {
                chosen_card = i;
            }
            else if (num_turn == 2)
            {
                num_turn = 0;
                if (!check_twice(chosen_card, i))
                {
                    color_status[i] = 0;
                    color_status[chosen_card] = 0;
                    MessageBox.Show("maybe next time!");
                    updatebutton(chosen_card, Color.Wheat);
                    updatebutton(i, Color.Wheat);
                }
                else
                {
                   
                    MessageBox.Show("Good!");
                    color_status[i] = 1;
                    color_status[chosen_card] = 1;
                    buttons[chosen_card].Enabled = false;
                    buttons[i].Enabled = false;
                }

            }
        }
        void updatebutton(int nb, Color color)
        {
            buttons[nb].Text = "Carte " + (nb + 1);
            buttons[nb].BackColor = color;
        }
        void assign()
        {

            value = new Random();
            string str = "";
            long a, b;
            combinaison.Clear();
            assigned_color = new Color[6];
            for (int i = 0; i < 6; i++)
            {
                do
                {
                    a = value.NextInt64(12);
                    b = value.NextInt64(12);

                    if (!combinaison.ContainsKey(a) && !combinaison.ContainsValue(b) && !combinaison.ContainsKey(b) && !combinaison.ContainsValue(a) && a != b)
                    {
                        //  MessageBox.Show(" a " + a + " b " + b);
                        combinaison.Add(a, b);
                        break;
                    }
                } while (true);
                do
                {
                    long j = value.NextInt64(10);
                    if (!assigned_color.Contains(available_colors[j]))
                    {
                        assigned_color[i] = available_colors[j];
                        break;
                    }
                } while (true);
                str += (i + 1) + "| " + a + "-" + b + "-" + assigned_color[i].Name + "'\n";
            }

            MessageBox.Show(str);
            for (int i = 0; i < 6; i++)
            {
                updatebutton((int)combinaison.ElementAt(i).Key, Color.Wheat);
                updatebutton((int)combinaison.ElementAt(i).Value, Color.Wheat);
            }

        }
        private void Form1_Load(object sender, EventArgs e)
        {
            color_status = new int[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
            buttons = new Button[] { button1, button2, button3, button4, button5, button6, button7, button8, button9, button10, button11, button12 };
            available_colors[0] = Color.Blue;
            available_colors[1] = Color.Yellow;
            available_colors[2] = Color.Green;
            available_colors[3] = Color.Red;
            available_colors[4] = Color.Purple;
            available_colors[5] = Color.Orange;
            available_colors[6] = Color.Pink;
            available_colors[7] = Color.Silver;
            available_colors[8] = Color.LightGreen;
            available_colors[9] = Color.Aqua;
            assign();
            start();
            tabControl1.SelectedIndex = 1;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            turnTest(0);
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            turnTest(1);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            turnTest(2);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            turnTest(3);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            turnTest(4);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            turnTest(5);
        }

        private void button9_Click(object sender, EventArgs e)
        {
            turnTest(8);
        }

        private void button8_Click(object sender, EventArgs e)
        {
            turnTest(7);
        }

        private void button7_Click(object sender, EventArgs e)
        {
            turnTest(6);
        }

        private void button12_Click_1(object sender, EventArgs e)
        {
            turnTest(11);
        }

        private void button11_Click(object sender, EventArgs e)
        {
            turnTest(10);
        }

        private void button10_Click(object sender, EventArgs e)
        {
            turnTest(9);
        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            turnTest(3);
        }

        private void button5_Click_1(object sender, EventArgs e)
        {
            turnTest(4);
        }

        private void button6_Click_1(object sender, EventArgs e)
        {
            turnTest(5);
        }

        private void button9_Click_1(object sender, EventArgs e)
        {
            turnTest(8);
        }

        private void button8_Click_1(object sender, EventArgs e)
        {
            turnTest(7);
        }

        private void button7_Click_1(object sender, EventArgs e)
        {
            turnTest(6);
        }

        private void button12_Click(object sender, EventArgs e)
        {
            turnTest(11);
        }

        private void button11_Click_1(object sender, EventArgs e)
        {
            turnTest(10);
        }

        private void button10_Click_1(object sender, EventArgs e)
        {
            turnTest(9);
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {


        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                for (int i = 0; i < 6; i++)
                {
                    updatebutton((int)combinaison.ElementAt(i).Key, assigned_color[i]);
                    updatebutton((int)combinaison.ElementAt(i).Value, assigned_color[i]);
                    buttons[(int)combinaison.ElementAt(i).Key].Text = assigned_color[i].Name;
                    buttons[(int)combinaison.ElementAt(i).Value].Text = assigned_color[i].Name;
                    buttons[(int)combinaison.ElementAt(i).Key].FlatStyle = FlatStyle.Popup;
                    buttons[(int)combinaison.ElementAt(i).Value].FlatStyle = FlatStyle.Popup;
                }
            }
            else
            {
                for (int i = 0; i < 6; i++)
                {
                    updatebutton((int)combinaison.ElementAt(i).Key, Color.Wheat);
                    updatebutton((int)combinaison.ElementAt(i).Value, Color.Wheat);
                    buttons[(int)combinaison.ElementAt(i).Key].FlatStyle = FlatStyle.Standard;
                    buttons[(int)combinaison.ElementAt(i).Value].FlatStyle = FlatStyle.Standard;
                }
            }
        }

        private void button13_Click(object sender, EventArgs e)
        {
            checkBox1.Enabled = true;
            assign();
            checkBox1.Checked = false;
        }
    }
}
