// using System;
// using System.Data;
// using System.Drawing;
// using System.Windows.Forms;
// using Business;
// using System.IO;

// namespace DVLD
// {

//     public class frmChangePassword : Form
//     {
//         private int _UserID;
//         private clsUser _User;

//         public frmChangePassword(int UserID)
//         {
//             InitializeComponent();
//             _UserID = UserID;
//         }

//         private void frmChangePassword_Load(object sender, EventArgs e)
//         {
//             _LoadData();
//         }

//         private void _LoadData()
//         {
//             _User = clsUser.FindByUserID(_UserID);

//             if (_User == null)
//             {
//                 MessageBox.Show("No User with ID = " + _UserID, "User Not Found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
//                 this.Close();
//                 return;
//             }

//             // استخدام الـ Control الخاص بك لعرض البيانات
//             // بفضل تعديلنا السابق، سيظهر الجنس كـ Male/Female تلقائياً هنا
//             ctrlUserCard1.LoadInfo(_UserID);
//         }

//         private void btnSave_Click(object sender, EventArgs e)
//         {
//             // 1. التحقق من كلمة السر الحالية
//             if (txtCurrentPassword.Text != _User.Password)
//             {
//                 errorProvider1.SetError(txtCurrentPassword, "Current Password is not correct");
//                 return;
//             }
//             else
//             {
//                 errorProvider1.SetError(txtCurrentPassword, "");
//             }

//             // 2. التحقق من تطابق كلمة السر الجديدة مع التأكيد
//             if (txtNewPassword.Text != txtConfirmPassword.Text)
//             {
//                 errorProvider1.SetError(txtConfirmPassword, "Password Confirmation does not match New Password!");
//                 return;
//             }
//             else
//             {
//                 errorProvider1.SetError(txtConfirmPassword, "");
//             }

//             // 3. تنفيذ التغيير عبر طبقة الأعمال
//             if (_User.ChangePassword(txtNewPassword.Text))
//             {
//                 MessageBox.Show("Password Changed Successfully", "Succeeded", MessageBoxButtons.OK, MessageBoxIcon.Information);
//                 this.Close();
//             }
//             else
//             {
//                 MessageBox.Show("An error occurred while changing the password", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
//             }
//         }

//         private void btnClose_Click(object sender, EventArgs e)
//         {
//             this.Close();
//         }
//     }
// }