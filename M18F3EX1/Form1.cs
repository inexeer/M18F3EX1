using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;

namespace M18F3EX1
{
    public partial class FormContactos : Form
    {
        Regex format = new Regex("([0-9]{3}) ([0-9]{3}) ([0-9]{3})");
        public FormContactos()
        {
            InitializeComponent();
        }

        private void FormContactos_Load(object sender, EventArgs e)
        {
            cbbContactos.SelectedIndex = -1;
        }

        private void cbbContactos_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbbContactos.SelectedIndex == -1)
            {
                btnPreencher.Enabled = false;
            }
            else
            {
                btnPreencher.Enabled = true;
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!format.IsMatch(txtNumero.Text) || txtNumero.Text.Length < 10)
            {
                epTextBox.SetError(txtNumero, "Formato inválido");
            }
            else if (cbbContactos.Items.Contains(txtNumero.Text))
            {
                epTextBox.SetError(txtNumero, "O contacto já existe");
            }
            else
            {
                epTextBox.SetError(txtNumero, null);
                cbbContactos.Items.Add(txtNumero.Text);
                cbbContactos.SelectedIndex = cbbContactos.Items.Count - 1;
            }  
        }

        private void btnPreencher_Click(object sender, EventArgs e)
        {
            var res = Regex.Replace(cbbContactos.SelectedItem.ToString(), " ", "");
            if (lsbNumeros.Items.Contains(res))
            {
                MessageBox.Show("O contacto já existe");
            }
            else
            {
                lsbNumeros.Items.Add(res);
                cbbContactos.SelectedIndex = -1;
                txtNumero.Text = string.Empty;
            }
        }
    }
}
