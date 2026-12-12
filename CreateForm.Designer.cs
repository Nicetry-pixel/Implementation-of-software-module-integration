namespace Electrical_Store
{
    partial class CreateForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CreateForm));
            this.panelUser = new System.Windows.Forms.Panel();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.lblHireDate = new System.Windows.Forms.Label();
            this.cmbUserRole = new System.Windows.Forms.ComboBox();
            this.lblUserRole = new System.Windows.Forms.Label();
            this.maskedTextBox1 = new System.Windows.Forms.MaskedTextBox();
            this.lblUserPhone = new System.Windows.Forms.Label();
            this.txtUserEmail = new System.Windows.Forms.TextBox();
            this.lblUserEmail = new System.Windows.Forms.Label();
            this.txtUserPass = new System.Windows.Forms.TextBox();
            this.lblUserPass = new System.Windows.Forms.Label();
            this.txtUserLogin = new System.Windows.Forms.TextBox();
            this.lblUserLogin = new System.Windows.Forms.Label();
            this.txtUserFIO = new System.Windows.Forms.TextBox();
            this.lblUserFIO = new System.Windows.Forms.Label();
            this.panelProduct = new System.Windows.Forms.Panel();
            this.btnUploadPhoto = new System.Windows.Forms.Button();
            this.picProductPreview = new System.Windows.Forms.PictureBox();
            this.txtProdRetail = new System.Windows.Forms.TextBox();
            this.lblProdRetail = new System.Windows.Forms.Label();
            this.txtProdPrice = new System.Windows.Forms.TextBox();
            this.lblProdPrice = new System.Windows.Forms.Label();
            this.txtProdBrand = new System.Windows.Forms.TextBox();
            this.lblProdBrand = new System.Windows.Forms.Label();
            this.cmbProdCategory = new System.Windows.Forms.ComboBox();
            this.lblProdCategory = new System.Windows.Forms.Label();
            this.txtProdName = new System.Windows.Forms.TextBox();
            this.lblProdName = new System.Windows.Forms.Label();
            this.txtProdSKU = new System.Windows.Forms.TextBox();
            this.lblProdSKU = new System.Windows.Forms.Label();
            this.panelStock = new System.Windows.Forms.Panel();
            this.txtStockLoc = new System.Windows.Forms.TextBox();
            this.lblStockLoc = new System.Windows.Forms.Label();
            this.txtStockMin = new System.Windows.Forms.TextBox();
            this.lblStockMin = new System.Windows.Forms.Label();
            this.txtStockQty = new System.Windows.Forms.TextBox();
            this.lblStockQty = new System.Windows.Forms.Label();
            this.cmbStockProduct = new System.Windows.Forms.ComboBox();
            this.lblStockProduct = new System.Windows.Forms.Label();
            this.panelOrder = new System.Windows.Forms.Panel();
            this.btnEditComposition = new System.Windows.Forms.Button();
            this.maskedTextBox3 = new System.Windows.Forms.MaskedTextBox();
            this.mskOrderPhone = new System.Windows.Forms.MaskedTextBox();
            this.txtOrdTotal = new System.Windows.Forms.TextBox();
            this.lblOrdTotal = new System.Windows.Forms.Label();
            this.cmbOrdStatus = new System.Windows.Forms.ComboBox();
            this.lblOrdStatus = new System.Windows.Forms.Label();
            this.lblOrdPhone = new System.Windows.Forms.Label();
            this.txtOrdCust = new System.Windows.Forms.TextBox();
            this.lblOrdCust = new System.Windows.Forms.Label();
            this.lblOrdNumber = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.panelUser.SuspendLayout();
            this.panelProduct.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picProductPreview)).BeginInit();
            this.panelStock.SuspendLayout();
            this.panelOrder.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelUser
            // 
            this.panelUser.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(230)))), ((int)(((byte)(250)))));
            this.panelUser.Controls.Add(this.checkBox1);
            this.panelUser.Controls.Add(this.dateTimePicker1);
            this.panelUser.Controls.Add(this.lblHireDate);
            this.panelUser.Controls.Add(this.cmbUserRole);
            this.panelUser.Controls.Add(this.lblUserRole);
            this.panelUser.Controls.Add(this.maskedTextBox1);
            this.panelUser.Controls.Add(this.lblUserPhone);
            this.panelUser.Controls.Add(this.txtUserEmail);
            this.panelUser.Controls.Add(this.lblUserEmail);
            this.panelUser.Controls.Add(this.txtUserPass);
            this.panelUser.Controls.Add(this.lblUserPass);
            this.panelUser.Controls.Add(this.txtUserLogin);
            this.panelUser.Controls.Add(this.lblUserLogin);
            this.panelUser.Controls.Add(this.txtUserFIO);
            this.panelUser.Controls.Add(this.lblUserFIO);
            this.panelUser.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelUser.Location = new System.Drawing.Point(0, 0);
            this.panelUser.Margin = new System.Windows.Forms.Padding(2);
            this.panelUser.Name = "panelUser";
            this.panelUser.Size = new System.Drawing.Size(412, 309);
            this.panelUser.TabIndex = 5;
            this.panelUser.Visible = false;
            this.panelUser.Paint += new System.Windows.Forms.PaintEventHandler(this.panelUser_Paint);
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Location = new System.Drawing.Point(135, 244);
            this.checkBox1.Margin = new System.Windows.Forms.Padding(2);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(68, 17);
            this.checkBox1.TabIndex = 0;
            this.checkBox1.Text = "Активен";
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Location = new System.Drawing.Point(135, 211);
            this.dateTimePicker1.Margin = new System.Windows.Forms.Padding(2);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(151, 20);
            this.dateTimePicker1.TabIndex = 1;
            // 
            // lblHireDate
            // 
            this.lblHireDate.AutoSize = true;
            this.lblHireDate.Location = new System.Drawing.Point(15, 211);
            this.lblHireDate.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblHireDate.Name = "lblHireDate";
            this.lblHireDate.Size = new System.Drawing.Size(77, 13);
            this.lblHireDate.TabIndex = 2;
            this.lblHireDate.Text = "Дата приема:";
            // 
            // cmbUserRole
            // 
            this.cmbUserRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUserRole.Location = new System.Drawing.Point(135, 179);
            this.cmbUserRole.Margin = new System.Windows.Forms.Padding(2);
            this.cmbUserRole.Name = "cmbUserRole";
            this.cmbUserRole.Size = new System.Drawing.Size(151, 21);
            this.cmbUserRole.TabIndex = 3;
            // 
            // lblUserRole
            // 
            this.lblUserRole.AutoSize = true;
            this.lblUserRole.Location = new System.Drawing.Point(15, 179);
            this.lblUserRole.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblUserRole.Name = "lblUserRole";
            this.lblUserRole.Size = new System.Drawing.Size(35, 13);
            this.lblUserRole.TabIndex = 4;
            this.lblUserRole.Text = "Роль:";
            // 
            // maskedTextBox1
            // 
            this.maskedTextBox1.Location = new System.Drawing.Point(135, 146);
            this.maskedTextBox1.Margin = new System.Windows.Forms.Padding(2);
            this.maskedTextBox1.Mask = "+7 (999) 000-00-00";
            this.maskedTextBox1.Name = "maskedTextBox1";
            this.maskedTextBox1.Size = new System.Drawing.Size(151, 20);
            this.maskedTextBox1.TabIndex = 5;
            // 
            // lblUserPhone
            // 
            this.lblUserPhone.AutoSize = true;
            this.lblUserPhone.Location = new System.Drawing.Point(15, 146);
            this.lblUserPhone.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblUserPhone.Name = "lblUserPhone";
            this.lblUserPhone.Size = new System.Drawing.Size(55, 13);
            this.lblUserPhone.TabIndex = 6;
            this.lblUserPhone.Text = "Телефон:";
            // 
            // txtUserEmail
            // 
            this.txtUserEmail.Location = new System.Drawing.Point(135, 114);
            this.txtUserEmail.Margin = new System.Windows.Forms.Padding(2);
            this.txtUserEmail.Name = "txtUserEmail";
            this.txtUserEmail.Size = new System.Drawing.Size(151, 20);
            this.txtUserEmail.TabIndex = 7;
            // 
            // lblUserEmail
            // 
            this.lblUserEmail.AutoSize = true;
            this.lblUserEmail.Location = new System.Drawing.Point(15, 114);
            this.lblUserEmail.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblUserEmail.Name = "lblUserEmail";
            this.lblUserEmail.Size = new System.Drawing.Size(35, 13);
            this.lblUserEmail.TabIndex = 8;
            this.lblUserEmail.Text = "Email:";
            // 
            // txtUserPass
            // 
            this.txtUserPass.Location = new System.Drawing.Point(135, 81);
            this.txtUserPass.Margin = new System.Windows.Forms.Padding(2);
            this.txtUserPass.Name = "txtUserPass";
            this.txtUserPass.Size = new System.Drawing.Size(151, 20);
            this.txtUserPass.TabIndex = 9;
            // 
            // lblUserPass
            // 
            this.lblUserPass.AutoSize = true;
            this.lblUserPass.Location = new System.Drawing.Point(15, 81);
            this.lblUserPass.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblUserPass.Name = "lblUserPass";
            this.lblUserPass.Size = new System.Drawing.Size(48, 13);
            this.lblUserPass.TabIndex = 10;
            this.lblUserPass.Text = "Пароль:";
            // 
            // txtUserLogin
            // 
            this.txtUserLogin.Location = new System.Drawing.Point(135, 49);
            this.txtUserLogin.Margin = new System.Windows.Forms.Padding(2);
            this.txtUserLogin.Name = "txtUserLogin";
            this.txtUserLogin.Size = new System.Drawing.Size(151, 20);
            this.txtUserLogin.TabIndex = 11;
            // 
            // lblUserLogin
            // 
            this.lblUserLogin.AutoSize = true;
            this.lblUserLogin.Location = new System.Drawing.Point(15, 49);
            this.lblUserLogin.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblUserLogin.Name = "lblUserLogin";
            this.lblUserLogin.Size = new System.Drawing.Size(41, 13);
            this.lblUserLogin.TabIndex = 12;
            this.lblUserLogin.Text = "Логин:";
            // 
            // txtUserFIO
            // 
            this.txtUserFIO.Location = new System.Drawing.Point(135, 16);
            this.txtUserFIO.Margin = new System.Windows.Forms.Padding(2);
            this.txtUserFIO.Name = "txtUserFIO";
            this.txtUserFIO.Size = new System.Drawing.Size(151, 20);
            this.txtUserFIO.TabIndex = 13;
            // 
            // lblUserFIO
            // 
            this.lblUserFIO.AutoSize = true;
            this.lblUserFIO.Location = new System.Drawing.Point(15, 16);
            this.lblUserFIO.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblUserFIO.Name = "lblUserFIO";
            this.lblUserFIO.Size = new System.Drawing.Size(37, 13);
            this.lblUserFIO.TabIndex = 14;
            this.lblUserFIO.Text = "ФИО:";
            // 
            // panelProduct
            // 
            this.panelProduct.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(230)))), ((int)(((byte)(250)))));
            this.panelProduct.Controls.Add(this.btnUploadPhoto);
            this.panelProduct.Controls.Add(this.picProductPreview);
            this.panelProduct.Controls.Add(this.txtProdRetail);
            this.panelProduct.Controls.Add(this.lblProdRetail);
            this.panelProduct.Controls.Add(this.txtProdPrice);
            this.panelProduct.Controls.Add(this.lblProdPrice);
            this.panelProduct.Controls.Add(this.txtProdBrand);
            this.panelProduct.Controls.Add(this.lblProdBrand);
            this.panelProduct.Controls.Add(this.cmbProdCategory);
            this.panelProduct.Controls.Add(this.lblProdCategory);
            this.panelProduct.Controls.Add(this.txtProdName);
            this.panelProduct.Controls.Add(this.lblProdName);
            this.panelProduct.Controls.Add(this.txtProdSKU);
            this.panelProduct.Controls.Add(this.lblProdSKU);
            this.panelProduct.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelProduct.Location = new System.Drawing.Point(0, 309);
            this.panelProduct.Margin = new System.Windows.Forms.Padding(2);
            this.panelProduct.Name = "panelProduct";
            this.panelProduct.Size = new System.Drawing.Size(412, 309);
            this.panelProduct.TabIndex = 4;
            this.panelProduct.Visible = false;
            // 
            // btnUploadPhoto
            // 
            this.btnUploadPhoto.BackColor = System.Drawing.Color.Black;
            this.btnUploadPhoto.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUploadPhoto.ForeColor = System.Drawing.Color.White;
            this.btnUploadPhoto.Location = new System.Drawing.Point(270, 146);
            this.btnUploadPhoto.Margin = new System.Windows.Forms.Padding(2);
            this.btnUploadPhoto.Name = "btnUploadPhoto";
            this.btnUploadPhoto.Size = new System.Drawing.Size(112, 24);
            this.btnUploadPhoto.TabIndex = 0;
            this.btnUploadPhoto.Text = "Фото";
            this.btnUploadPhoto.UseVisualStyleBackColor = false;
            // 
            // picProductPreview
            // 
            this.picProductPreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picProductPreview.Location = new System.Drawing.Point(270, 16);
            this.picProductPreview.Margin = new System.Windows.Forms.Padding(2);
            this.picProductPreview.Name = "picProductPreview";
            this.picProductPreview.Size = new System.Drawing.Size(113, 122);
            this.picProductPreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picProductPreview.TabIndex = 1;
            this.picProductPreview.TabStop = false;
            // 
            // txtProdRetail
            // 
            this.txtProdRetail.Location = new System.Drawing.Point(105, 179);
            this.txtProdRetail.Margin = new System.Windows.Forms.Padding(2);
            this.txtProdRetail.Name = "txtProdRetail";
            this.txtProdRetail.Size = new System.Drawing.Size(151, 20);
            this.txtProdRetail.TabIndex = 2;
            // 
            // lblProdRetail
            // 
            this.lblProdRetail.AutoSize = true;
            this.lblProdRetail.Location = new System.Drawing.Point(15, 179);
            this.lblProdRetail.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblProdRetail.Name = "lblProdRetail";
            this.lblProdRetail.Size = new System.Drawing.Size(53, 13);
            this.lblProdRetail.TabIndex = 3;
            this.lblProdRetail.Text = "Розница:";
            // 
            // txtProdPrice
            // 
            this.txtProdPrice.Location = new System.Drawing.Point(105, 146);
            this.txtProdPrice.Margin = new System.Windows.Forms.Padding(2);
            this.txtProdPrice.Name = "txtProdPrice";
            this.txtProdPrice.Size = new System.Drawing.Size(151, 20);
            this.txtProdPrice.TabIndex = 4;
            // 
            // lblProdPrice
            // 
            this.lblProdPrice.AutoSize = true;
            this.lblProdPrice.Location = new System.Drawing.Point(15, 146);
            this.lblProdPrice.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblProdPrice.Name = "lblProdPrice";
            this.lblProdPrice.Size = new System.Drawing.Size(52, 13);
            this.lblProdPrice.TabIndex = 5;
            this.lblProdPrice.Text = "Закупка:";
            // 
            // txtProdBrand
            // 
            this.txtProdBrand.Location = new System.Drawing.Point(105, 114);
            this.txtProdBrand.Margin = new System.Windows.Forms.Padding(2);
            this.txtProdBrand.Name = "txtProdBrand";
            this.txtProdBrand.Size = new System.Drawing.Size(151, 20);
            this.txtProdBrand.TabIndex = 6;
            // 
            // lblProdBrand
            // 
            this.lblProdBrand.AutoSize = true;
            this.lblProdBrand.Location = new System.Drawing.Point(15, 114);
            this.lblProdBrand.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblProdBrand.Name = "lblProdBrand";
            this.lblProdBrand.Size = new System.Drawing.Size(41, 13);
            this.lblProdBrand.TabIndex = 7;
            this.lblProdBrand.Text = "Бренд:";
            // 
            // cmbProdCategory
            // 
            this.cmbProdCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProdCategory.Location = new System.Drawing.Point(105, 81);
            this.cmbProdCategory.Margin = new System.Windows.Forms.Padding(2);
            this.cmbProdCategory.Name = "cmbProdCategory";
            this.cmbProdCategory.Size = new System.Drawing.Size(151, 21);
            this.cmbProdCategory.TabIndex = 8;
            // 
            // lblProdCategory
            // 
            this.lblProdCategory.AutoSize = true;
            this.lblProdCategory.Location = new System.Drawing.Point(15, 81);
            this.lblProdCategory.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblProdCategory.Name = "lblProdCategory";
            this.lblProdCategory.Size = new System.Drawing.Size(63, 13);
            this.lblProdCategory.TabIndex = 9;
            this.lblProdCategory.Text = "Категория:";
            // 
            // txtProdName
            // 
            this.txtProdName.Location = new System.Drawing.Point(105, 49);
            this.txtProdName.Margin = new System.Windows.Forms.Padding(2);
            this.txtProdName.Name = "txtProdName";
            this.txtProdName.Size = new System.Drawing.Size(151, 20);
            this.txtProdName.TabIndex = 10;
            // 
            // lblProdName
            // 
            this.lblProdName.AutoSize = true;
            this.lblProdName.Location = new System.Drawing.Point(15, 49);
            this.lblProdName.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblProdName.Name = "lblProdName";
            this.lblProdName.Size = new System.Drawing.Size(60, 13);
            this.lblProdName.TabIndex = 11;
            this.lblProdName.Text = "Название:";
            // 
            // txtProdSKU
            // 
            this.txtProdSKU.Location = new System.Drawing.Point(105, 16);
            this.txtProdSKU.Margin = new System.Windows.Forms.Padding(2);
            this.txtProdSKU.Name = "txtProdSKU";
            this.txtProdSKU.Size = new System.Drawing.Size(151, 20);
            this.txtProdSKU.TabIndex = 12;
            // 
            // lblProdSKU
            // 
            this.lblProdSKU.AutoSize = true;
            this.lblProdSKU.Location = new System.Drawing.Point(15, 16);
            this.lblProdSKU.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblProdSKU.Name = "lblProdSKU";
            this.lblProdSKU.Size = new System.Drawing.Size(51, 13);
            this.lblProdSKU.TabIndex = 13;
            this.lblProdSKU.Text = "Артикул:";
            // 
            // panelStock
            // 
            this.panelStock.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(230)))), ((int)(((byte)(250)))));
            this.panelStock.Controls.Add(this.txtStockLoc);
            this.panelStock.Controls.Add(this.lblStockLoc);
            this.panelStock.Controls.Add(this.txtStockMin);
            this.panelStock.Controls.Add(this.lblStockMin);
            this.panelStock.Controls.Add(this.txtStockQty);
            this.panelStock.Controls.Add(this.lblStockQty);
            this.panelStock.Controls.Add(this.cmbStockProduct);
            this.panelStock.Controls.Add(this.lblStockProduct);
            this.panelStock.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelStock.Location = new System.Drawing.Point(0, 618);
            this.panelStock.Margin = new System.Windows.Forms.Padding(2);
            this.panelStock.Name = "panelStock";
            this.panelStock.Size = new System.Drawing.Size(412, 193);
            this.panelStock.TabIndex = 3;
            this.panelStock.Visible = false;
            // 
            // txtStockLoc
            // 
            this.txtStockLoc.Location = new System.Drawing.Point(135, 114);
            this.txtStockLoc.Margin = new System.Windows.Forms.Padding(2);
            this.txtStockLoc.Name = "txtStockLoc";
            this.txtStockLoc.Size = new System.Drawing.Size(151, 20);
            this.txtStockLoc.TabIndex = 0;
            // 
            // lblStockLoc
            // 
            this.lblStockLoc.AutoSize = true;
            this.lblStockLoc.Location = new System.Drawing.Point(15, 114);
            this.lblStockLoc.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblStockLoc.Name = "lblStockLoc";
            this.lblStockLoc.Size = new System.Drawing.Size(47, 13);
            this.lblStockLoc.TabIndex = 1;
            this.lblStockLoc.Text = "Ячейка:";
            // 
            // txtStockMin
            // 
            this.txtStockMin.Location = new System.Drawing.Point(135, 81);
            this.txtStockMin.Margin = new System.Windows.Forms.Padding(2);
            this.txtStockMin.Name = "txtStockMin";
            this.txtStockMin.Size = new System.Drawing.Size(151, 20);
            this.txtStockMin.TabIndex = 2;
            // 
            // lblStockMin
            // 
            this.lblStockMin.AutoSize = true;
            this.lblStockMin.Location = new System.Drawing.Point(15, 81);
            this.lblStockMin.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblStockMin.Name = "lblStockMin";
            this.lblStockMin.Size = new System.Drawing.Size(77, 13);
            this.lblStockMin.TabIndex = 3;
            this.lblStockMin.Text = "Мин. остаток:";
            // 
            // txtStockQty
            // 
            this.txtStockQty.Location = new System.Drawing.Point(135, 49);
            this.txtStockQty.Margin = new System.Windows.Forms.Padding(2);
            this.txtStockQty.Name = "txtStockQty";
            this.txtStockQty.Size = new System.Drawing.Size(151, 20);
            this.txtStockQty.TabIndex = 4;
            // 
            // lblStockQty
            // 
            this.lblStockQty.AutoSize = true;
            this.lblStockQty.Location = new System.Drawing.Point(15, 49);
            this.lblStockQty.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblStockQty.Name = "lblStockQty";
            this.lblStockQty.Size = new System.Drawing.Size(44, 13);
            this.lblStockQty.TabIndex = 5;
            this.lblStockQty.Text = "Кол-во:";
            // 
            // cmbStockProduct
            // 
            this.cmbStockProduct.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStockProduct.Location = new System.Drawing.Point(135, 16);
            this.cmbStockProduct.Margin = new System.Windows.Forms.Padding(2);
            this.cmbStockProduct.Name = "cmbStockProduct";
            this.cmbStockProduct.Size = new System.Drawing.Size(151, 21);
            this.cmbStockProduct.TabIndex = 6;
            // 
            // lblStockProduct
            // 
            this.lblStockProduct.AutoSize = true;
            this.lblStockProduct.Location = new System.Drawing.Point(15, 16);
            this.lblStockProduct.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblStockProduct.Name = "lblStockProduct";
            this.lblStockProduct.Size = new System.Drawing.Size(41, 13);
            this.lblStockProduct.TabIndex = 7;
            this.lblStockProduct.Text = "Товар:";
            // 
            // panelOrder
            // 
            this.panelOrder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(230)))), ((int)(((byte)(250)))));
            this.panelOrder.Controls.Add(this.btnEditComposition);
            this.panelOrder.Controls.Add(this.maskedTextBox3);
            this.panelOrder.Controls.Add(this.mskOrderPhone);
            this.panelOrder.Controls.Add(this.txtOrdTotal);
            this.panelOrder.Controls.Add(this.lblOrdTotal);
            this.panelOrder.Controls.Add(this.cmbOrdStatus);
            this.panelOrder.Controls.Add(this.lblOrdStatus);
            this.panelOrder.Controls.Add(this.lblOrdPhone);
            this.panelOrder.Controls.Add(this.txtOrdCust);
            this.panelOrder.Controls.Add(this.lblOrdCust);
            this.panelOrder.Controls.Add(this.lblOrdNumber);
            this.panelOrder.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelOrder.Location = new System.Drawing.Point(0, 811);
            this.panelOrder.Margin = new System.Windows.Forms.Padding(2);
            this.panelOrder.Name = "panelOrder";
            this.panelOrder.Size = new System.Drawing.Size(412, 309);
            this.panelOrder.TabIndex = 2;
            this.panelOrder.Visible = false;
            // 
            // btnEditComposition
            // 
            this.btnEditComposition.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnEditComposition.BackColor = System.Drawing.Color.Black;
            this.btnEditComposition.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditComposition.ForeColor = System.Drawing.Color.White;
            this.btnEditComposition.Location = new System.Drawing.Point(311, 146);
            this.btnEditComposition.Margin = new System.Windows.Forms.Padding(2);
            this.btnEditComposition.Name = "btnEditComposition";
            this.btnEditComposition.Size = new System.Drawing.Size(90, 41);
            this.btnEditComposition.TabIndex = 13;
            this.btnEditComposition.Text = "Изменить состав";
            this.btnEditComposition.UseVisualStyleBackColor = false;
            this.btnEditComposition.Click += new System.EventHandler(this.btnEditComposition_Click);
            // 
            // maskedTextBox3
            // 
            this.maskedTextBox3.Location = new System.Drawing.Point(120, 16);
            this.maskedTextBox3.Margin = new System.Windows.Forms.Padding(2);
            this.maskedTextBox3.Mask = "ORD-2029-99999";
            this.maskedTextBox3.Name = "maskedTextBox3";
            this.maskedTextBox3.Size = new System.Drawing.Size(151, 20);
            this.maskedTextBox3.TabIndex = 12;
            // 
            // mskOrderPhone
            // 
            this.mskOrderPhone.Location = new System.Drawing.Point(120, 81);
            this.mskOrderPhone.Margin = new System.Windows.Forms.Padding(2);
            this.mskOrderPhone.Mask = "+7 (999) 000-00-00";
            this.mskOrderPhone.Name = "mskOrderPhone";
            this.mskOrderPhone.Size = new System.Drawing.Size(151, 20);
            this.mskOrderPhone.TabIndex = 10;
            // 
            // txtOrdTotal
            // 
            this.txtOrdTotal.Location = new System.Drawing.Point(120, 146);
            this.txtOrdTotal.Margin = new System.Windows.Forms.Padding(2);
            this.txtOrdTotal.Name = "txtOrdTotal";
            this.txtOrdTotal.Size = new System.Drawing.Size(151, 20);
            this.txtOrdTotal.TabIndex = 0;
            // 
            // lblOrdTotal
            // 
            this.lblOrdTotal.AutoSize = true;
            this.lblOrdTotal.Location = new System.Drawing.Point(15, 146);
            this.lblOrdTotal.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblOrdTotal.Name = "lblOrdTotal";
            this.lblOrdTotal.Size = new System.Drawing.Size(44, 13);
            this.lblOrdTotal.TabIndex = 1;
            this.lblOrdTotal.Text = "Сумма:";
            // 
            // cmbOrdStatus
            // 
            this.cmbOrdStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOrdStatus.Location = new System.Drawing.Point(120, 114);
            this.cmbOrdStatus.Margin = new System.Windows.Forms.Padding(2);
            this.cmbOrdStatus.Name = "cmbOrdStatus";
            this.cmbOrdStatus.Size = new System.Drawing.Size(151, 21);
            this.cmbOrdStatus.TabIndex = 2;
            // 
            // lblOrdStatus
            // 
            this.lblOrdStatus.AutoSize = true;
            this.lblOrdStatus.Location = new System.Drawing.Point(15, 114);
            this.lblOrdStatus.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblOrdStatus.Name = "lblOrdStatus";
            this.lblOrdStatus.Size = new System.Drawing.Size(44, 13);
            this.lblOrdStatus.TabIndex = 3;
            this.lblOrdStatus.Text = "Статус:";
            // 
            // lblOrdPhone
            // 
            this.lblOrdPhone.AutoSize = true;
            this.lblOrdPhone.Location = new System.Drawing.Point(15, 81);
            this.lblOrdPhone.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblOrdPhone.Name = "lblOrdPhone";
            this.lblOrdPhone.Size = new System.Drawing.Size(55, 13);
            this.lblOrdPhone.TabIndex = 5;
            this.lblOrdPhone.Text = "Телефон:";
            // 
            // txtOrdCust
            // 
            this.txtOrdCust.Location = new System.Drawing.Point(120, 49);
            this.txtOrdCust.Margin = new System.Windows.Forms.Padding(2);
            this.txtOrdCust.Name = "txtOrdCust";
            this.txtOrdCust.Size = new System.Drawing.Size(151, 20);
            this.txtOrdCust.TabIndex = 6;
            // 
            // lblOrdCust
            // 
            this.lblOrdCust.AutoSize = true;
            this.lblOrdCust.Location = new System.Drawing.Point(15, 49);
            this.lblOrdCust.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblOrdCust.Name = "lblOrdCust";
            this.lblOrdCust.Size = new System.Drawing.Size(82, 13);
            this.lblOrdCust.TabIndex = 7;
            this.lblOrdCust.Text = "ФИО Клиента:";
            // 
            // lblOrdNumber
            // 
            this.lblOrdNumber.AutoSize = true;
            this.lblOrdNumber.Location = new System.Drawing.Point(15, 16);
            this.lblOrdNumber.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblOrdNumber.Name = "lblOrdNumber";
            this.lblOrdNumber.Size = new System.Drawing.Size(83, 13);
            this.lblOrdNumber.TabIndex = 9;
            this.lblOrdNumber.Text = "Номер заказа:";
            // 
            // btnSave
            // 
            this.btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnSave.BackColor = System.Drawing.Color.Black;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(90, 312);
            this.btnSave.Margin = new System.Windows.Forms.Padding(2);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(90, 32);
            this.btnSave.TabIndex = 1;
            this.btnSave.Text = "Добавить";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnExit
            // 
            this.btnExit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExit.BackColor = System.Drawing.Color.Black;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.ForeColor = System.Drawing.Color.White;
            this.btnExit.Location = new System.Drawing.Point(225, 312);
            this.btnExit.Margin = new System.Windows.Forms.Padding(2);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(90, 32);
            this.btnExit.TabIndex = 0;
            this.btnExit.Text = "Выход";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // CreateForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(230)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(412, 361);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.panelOrder);
            this.Controls.Add(this.panelStock);
            this.Controls.Add(this.panelProduct);
            this.Controls.Add(this.panelUser);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MaximumSize = new System.Drawing.Size(500, 400);
            this.MinimumSize = new System.Drawing.Size(379, 373);
            this.Name = "CreateForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Добавление";
            this.panelUser.ResumeLayout(false);
            this.panelUser.PerformLayout();
            this.panelProduct.ResumeLayout(false);
            this.panelProduct.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picProductPreview)).EndInit();
            this.panelStock.ResumeLayout(false);
            this.panelStock.PerformLayout();
            this.panelOrder.ResumeLayout(false);
            this.panelOrder.PerformLayout();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel panelUser, panelProduct, panelStock, panelOrder;
        private System.Windows.Forms.Label lblUserFIO, lblUserLogin, lblUserPass, lblUserEmail, lblUserPhone, lblUserRole, lblHireDate;
        private System.Windows.Forms.TextBox txtUserFIO, txtUserLogin, txtUserPass, txtUserEmail;
        private System.Windows.Forms.MaskedTextBox maskedTextBox1;
        private System.Windows.Forms.ComboBox cmbUserRole;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.CheckBox checkBox1;

        private System.Windows.Forms.Label lblProdSKU, lblProdName, lblProdCategory, lblProdBrand, lblProdPrice, lblProdRetail;
        private System.Windows.Forms.TextBox txtProdSKU, txtProdName, txtProdBrand, txtProdPrice, txtProdRetail;
        private System.Windows.Forms.ComboBox cmbProdCategory;
        private System.Windows.Forms.PictureBox picProductPreview;
        private System.Windows.Forms.Button btnUploadPhoto;

        private System.Windows.Forms.Label lblStockProduct, lblStockQty, lblStockMin, lblStockLoc;
        private System.Windows.Forms.ComboBox cmbStockProduct;
        private System.Windows.Forms.TextBox txtStockQty, txtStockMin, txtStockLoc;

        private System.Windows.Forms.Label lblOrdNumber, lblOrdCust, lblOrdPhone, lblOrdStatus, lblOrdTotal;
        private System.Windows.Forms.TextBox txtOrdCust, txtOrdTotal;
        private System.Windows.Forms.ComboBox cmbOrdStatus;

        private System.Windows.Forms.Button btnSave, btnExit;
        private System.Windows.Forms.MaskedTextBox mskOrderPhone;
        private System.Windows.Forms.MaskedTextBox maskedTextBox3;
        private System.Windows.Forms.Button btnEditComposition;
    }
}