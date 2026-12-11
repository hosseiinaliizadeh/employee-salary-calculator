using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _1404_07_10
{
    public partial class frmMain : Form
    {
        double bime_by_type_of_karmand_PlusIncome;
        double vaziat_taahol_PlusIncome;
        double darsad_maliat;
        double hoghoghe_paye;
        double haghe_maskan;
        double ayab_zahab;
        double military_status_PlusIncome;
        double payan_khedmat_income = 1300000;

        double res_jame_hoghogh;
        double res_jame_kosorat;
        double res_khalese_daryafti;

        private void calc()
        {
            lblJameHoghogh.Text = "0";
            lblJameKosorat.Text = "0";
            lblKhaleseDaryafti.Text = "0";

            if (cmbTypeOfEmploye.SelectedIndex == 0)
            {
                bime_by_type_of_karmand_PlusIncome = 3000000;
            }
            else if (cmbTypeOfEmploye.SelectedIndex == 1)
            {
                bime_by_type_of_karmand_PlusIncome = 2000000;
            }
            else
            {
                bime_by_type_of_karmand_PlusIncome = 1200000;
            }

            if (cmbStatusOfMariege.SelectedIndex == 1)
            {
                vaziat_taahol_PlusIncome = 2000000;
            }
            else
            {
                vaziat_taahol_PlusIncome = 0;
            }

            if (cmbMilitaryStatus.SelectedIndex == 0) // اگر پایان خدمت داشت
            {
                military_status_PlusIncome = payan_khedmat_income;
            }
            else if (cmbMilitaryStatus.SelectedIndex == 1) // اگر از خدمت معاف بود
            {
                military_status_PlusIncome = payan_khedmat_income - 500000;
            }
            else if (cmbMilitaryStatus.SelectedIndex == 2) // اگر مشمول خدمت بود
            {
                military_status_PlusIncome = payan_khedmat_income + 200000;
            }

            try
            {
                darsad_maliat = Convert.ToDouble(updownTax.Value);
                hoghoghe_paye = Convert.ToDouble(txtHoghoghePaye.Text);
                haghe_maskan = Convert.ToDouble(txtHagheMaskan.Text);
                ayab_zahab = Convert.ToDouble(txtAyabZahab.Text);
            }
            catch (Exception)
            {
                //..
            }
            

            /////////////////////////////////////////////////////

            res_jame_hoghogh = hoghoghe_paye + haghe_maskan + ayab_zahab + vaziat_taahol_PlusIncome + military_status_PlusIncome;

            double res_darsad = (res_jame_hoghogh * darsad_maliat) / 100;
            res_jame_kosorat = bime_by_type_of_karmand_PlusIncome + res_darsad;

            res_khalese_daryafti = res_jame_hoghogh - res_jame_kosorat;

            /////////////////////////////////////////////////////

            lblJameHoghogh.Text = res_jame_hoghogh.ToString();
            lblJameKosorat.Text = res_jame_kosorat.ToString();
            lblKhaleseDaryafti.Text = res_khalese_daryafti.ToString();
        }

        public frmMain()
        {
            InitializeComponent();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            menuitem_EmployeeSalaryCalculator.BackColor = Color.DeepSkyBlue;
            cmbMilitaryStatus.Enabled = false;
        }

        private void cmbJensiat_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbJensiat.SelectedIndex == 0)
            {
                cmbMilitaryStatus.Text = "";
                cmbMilitaryStatus.Enabled = false;
            }
            else
            {
                cmbMilitaryStatus.Enabled = true;
            }
        }

        private void menuitem_login_Click(object sender, EventArgs e)
        {
            Form frmLogin = new frmLogin();
            this.Hide();
            frmLogin.ShowDialog();
        }

        private void cmbMilitaryStatus_SelectedValueChanged(object sender, EventArgs e)
        {
            calc();
        }

        private void cmbTypeOfEmploye_SelectedValueChanged(object sender, EventArgs e)
        {
            calc();
        }

        private void txtHoghoghePaye_Leave(object sender, EventArgs e)
        {
            if (txtHoghoghePaye.Text == "")
            {
                MessageBox.Show("لطفا مبلغ حقوق پایه را مشخص کنید");
                txtHoghoghePaye.Focus();
            }
            else
            {
                cmbStatusOfMariege.Focus();
            }

            calc();
        }

        private void cmbStatusOfMariege_SelectedValueChanged(object sender, EventArgs e)
        {
            calc();
        }

        private void txtHagheMaskan_Leave(object sender, EventArgs e)
        {
            if (txtHagheMaskan.Text == "")
            {
                MessageBox.Show("لطفا مبلغ حق مسکن را مشخص کنید");
                txtHagheMaskan.Focus();
            }
            else
            {
                txtAyabZahab.Focus();
            }

            calc();
        }

        private void txtAyabZahab_Leave(object sender, EventArgs e)
        {
            if (txtAyabZahab.Text == "")
            {
                MessageBox.Show("لطفا مبلغ ایاب ذهاب را مشخص کنید");
                txtAyabZahab.Focus();
            }
            else
            {
                updownTax.Focus();
            }

            calc();
        }

        private void updownTax_ValueChanged(object sender, EventArgs e)
        {
            if (updownTax.Value == 0)
            {
                MessageBox.Show("لطفا درصد مالیات را مشخص کنید، نمی‌تواند مساوی با 0 باشد");
                updownTax.Focus();
            }

            calc();
        }

        private void cmbJensiat_Leave(object sender, EventArgs e)
        {
            if (cmbJensiat.SelectedIndex == -1)
            {
                MessageBox.Show("لطفا ابتدا جنسیت را مشخص کنید");
                cmbJensiat.Focus();
            }
            else
            {
                cmbMilitaryStatus.Focus();
            }
        }

        private void cmbMilitaryStatus_Leave(object sender, EventArgs e)
        {
            if (cmbMilitaryStatus.SelectedIndex == -1)
            {
                MessageBox.Show("لطفا وضعیت نظام وظیفه خود را مشخص کنید");
                cmbMilitaryStatus.Focus();
            }
            else
            {
                cmbTypeOfEmploye.Focus();
            }
        }

        private void cmbTypeOfEmploye_Leave(object sender, EventArgs e)
        {
            if (cmbTypeOfEmploye.SelectedIndex == -1)
            {
                MessageBox.Show("لطفا نوع قرارداد کارمندی خود را انتخاب کنید");
                cmbTypeOfEmploye.Focus();
            }
            else
            {
                txtHoghoghePaye.Focus();
            }
        }

        private void txtboxes_KeyPress(object sender, KeyPressEventArgs e)
        {
            char numsOnly = e.KeyChar;
            if (!Char.IsDigit(numsOnly) && numsOnly != 8)
            {
                e.Handled = true;
                MessageBox.Show("شما مجاز به وارد کردن حروف در اینجا نیستید، لطفا مبلغ عددی را مشخص کنید");
            }
        }

        private void cmbStatusOfMariege_Leave(object sender, EventArgs e)
        {
            if (cmbStatusOfMariege.SelectedIndex == -1)
            {
                MessageBox.Show("لطفا وضعیت تاهل خود را مشخص کنید");
                cmbStatusOfMariege.Focus();
            }
            else
            {
                txtHagheMaskan.Focus();
            }
        }

        private void textboxes_Leave(object sender, EventArgs e)
        {
            if (txtHoghoghePaye.Text.StartsWith("0"))
            {
                MessageBox.Show("مقدار نمی‌تواند با 0 شروع شود یا 0 باشد");
            }

            if (txtAyabZahab.Text.StartsWith("0"))
            {
                MessageBox.Show("مقدار نمی‌تواند با 0 شروع شود یا 0 باشد");
            }

            if (txtHagheMaskan.Text.StartsWith("0"))
            {
                MessageBox.Show("مقدار نمی‌تواند با 0 شروع شود یا 0 باشد");
            }
        }

        private void textboxes_TextChanged(object sender, EventArgs e)
        {
            if (txtHoghoghePaye.Text.StartsWith("0"))
            {
                MessageBox.Show("مقدار نمی‌تواند با 0 شروع شود یا 0 باشد");
            }

            if (txtAyabZahab.Text.StartsWith("0"))
            {
                MessageBox.Show("مقدار نمی‌تواند با 0 شروع شود یا 0 باشد");
            }

            if (txtHagheMaskan.Text.StartsWith("0"))
            {
                MessageBox.Show("مقدار نمی‌تواند با 0 شروع شود یا 0 باشد");
            }
        }

    }
}
