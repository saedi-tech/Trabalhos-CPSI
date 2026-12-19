using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace c__windowsforms_02_
{
    public partial class formFormatos : Form
    {
        public formFormatos()
        {
            InitializeComponent();
        }

        private void txtNumeroint_Validating(object sender, CancelEventArgs e)
        {
            int n = 0;
            if (int.TryParse(txtNumeroint.Text, out n) == false)
            {
                erros.SetError(txtNumeroint, "Defina um número inteiro.");
                txtNumeroint.Focus();
                txtNumeroint.SelectAll();
                //impedir que o formulário seja fechado
                e.Cancel = true;
            }
        }

        private void txtNumeroint_Validated(object sender, EventArgs e)
        {
            erros.SetError(txtNumeroint, "");
        }

        private void txtNumeroreal_Validating(object sender, CancelEventArgs e)
        {
            double n = 0;
            if (double.TryParse(txtNumeroreal.Text, out n) == false)
            {
                erros.SetError(txtNumeroint, "Defina um número real.");
                txtNumeroint.Focus();
                txtNumeroint.SelectAll();
                //impedir que o formulário seja fechado
                e.Cancel = true;
            }
        }

        private void txtNumeroreal_Validated(object sender, EventArgs e)
        {
            erros.SetError(txtNumeroreal, "");
        }

        private void txtIntmaiorquezero_Validating(object sender, CancelEventArgs e)
        {
            int n = 0;
            if (int.TryParse(txtIntmaiorquezero.Text, out n) == false)
            {
                erros.SetError(txtIntmaiorquezero, "Defina um número inteiro.");
                txtIntmaiorquezero.Focus();
                txtIntmaiorquezero.SelectAll();
                //impedir que o formulário seja fechado
                e.Cancel = true;
                return;
            }
            if (n <= 0)
            {
                erros.SetError(txtIntmaiorquezero,
                "Defina um número inteiro maior que zero.");
                txtIntmaiorquezero.Focus();
                txtIntmaiorquezero.SelectAll();
                //impedir que o formulário seja fechado
                e.Cancel = true;
            }
        }

        private void txtData_Validating(object sender, CancelEventArgs e)
        {
            DateTime d;
            if (DateTime.TryParse(txtDataposterior.Text, out d) == false)
            {
                erros.SetError(txtDataposterior, "Defina uma data.");
                txtDataposterior.Focus();
                txtDataposterior.SelectAll();
                //impedir que o formulário seja fechado
                e.Cancel = true;
                return;
            }
            if (d < new DateTime(2020, 1, 1))
            {
                erros.SetError(txtDataposterior,
                "Defina uma data igual ou posterior a 1/Janeiro/2020.");
                txtDataposterior.Focus();
                txtDataposterior.SelectAll();
                //impedir que o formulário seja fechado
                e.Cancel = true;
            }

        }
        private void txtIntmaiorquezero_Validated(object sender, EventArgs e)
        {
            erros.SetError(txtIntmaiorquezero, "");
        }

        private void txtData_Validated(object sender, EventArgs e)
        {
            erros.SetError(txtData, "");
        }

        private void txtDataposterior_Validating(object sender, CancelEventArgs e)
        {
            DateTime d;
            if (DateTime.TryParse(txtDataposterior.Text, out d) == false)
            {
                erros.SetError(txtDataposterior, "Defina uma data.");
                txtDataposterior.Focus();
                txtDataposterior.SelectAll();
                //impedir que o formulário seja fechado
                e.Cancel = true;
                return;
            }
            if (d < new DateTime(2020, 1, 1))
            {
                erros.SetError(txtDataposterior,
                "Defina uma data igual ou posterior a 1/Janeiro/2020.");
                txtDataposterior.Focus();
                txtDataposterior.SelectAll();
                //impedir que o formulário seja fechado
                e.Cancel = true;
            }
        }
    }
}
