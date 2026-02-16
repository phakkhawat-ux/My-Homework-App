using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace โปรแกรมบันทึกการบ้าน_
{

    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // เหตุการณ์เมื่อโหลดฟอร์ม (Optional: ตั้งค่าเริ่มต้นให้ ComboBox)
        private void Form1_Load(object sender, EventArgs e)
        {
            if (cboSubject.Items.Count > 0) cboSubject.SelectedIndex = 0;
            if (cboStatus.Items.Count > 0) cboStatus.SelectedIndex = 0;
        }

        // ปุ่ม Add: เพิ่มข้อมูลและตรวจสอบความถูกต้อง
        private void btnAdd_Click(object sender, EventArgs e)
        {
            // 1. Data Validation: ตรวจสอบค่าว่าง
            if (string.IsNullOrWhiteSpace(txtHomeworkID.Text) ||
                string.IsNullOrWhiteSpace(txtHomeworkTitle.Text))
            {
                MessageBox.Show("กรุณากรอกรหัสการบ้าน (Homework ID) และชื่อเรื่อง (Title) ให้ครบถ้วน",
                                "แจ้งเตือน (Warning)",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return; // หยุดการทำงาน ไม่ไปต่อ
            }

            // 2. รับค่าจาก Form
            string id = txtHomeworkID.Text;
            string title = txtHomeworkTitle.Text;
            string subject = cboSubject.SelectedItem?.ToString() ?? "N/A";
            string status = cboStatus.SelectedItem?.ToString() ?? "N/A";

            // 3. แสดงผลสรุป MessageBox
            string message = $"รายละเอียดการบ้านที่บันทึก:\n\n" +
                             $"รหัส: {id}\n" +
                             $"ชื่อเรื่อง: {title}\n" +
                             $"วิชา: {subject}\n" +
                             $"สถานะ: {status}";

            MessageBox.Show(message, "บันทึกข้อมูลสำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ปุ่ม Clear: ล้างข้อมูล
        private void btnClear_Click(object sender, EventArgs e)
        {
            txtHomeworkID.Clear();
            txtHomeworkTitle.Clear();
            cboSubject.SelectedIndex = 0;
            cboStatus.SelectedIndex = 0;
            txtHomeworkID.Focus(); // นำเคอร์เซอร์กลับไปช่องแรก
        }

        // ปุ่ม Exit: ปิดโปรแกรม
        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("คุณต้องการปิดโปรแกรมใช่หรือไม่?", "ยืนยันการปิด", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}