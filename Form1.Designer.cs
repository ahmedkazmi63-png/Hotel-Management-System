namespace HotelManagementStudio
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.txtGuestName = new System.Windows.Forms.TextBox();
            this.txtCNIC = new System.Windows.Forms.TextBox();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.txtRoomNo = new System.Windows.Forms.ComboBox();
            this.lblCheckInHeader = new System.Windows.Forms.Label();
            this.lblGuestName = new System.Windows.Forms.Label();
            this.lblCNIC = new System.Windows.Forms.Label();
            this.lblPhone = new System.Windows.Forms.Label();
            this.lblRoomNotoBook = new System.Windows.Forms.Label();
            this.dtpCheckIn = new System.Windows.Forms.DateTimePicker();
            this.lblCheckInDate = new System.Windows.Forms.Label();
            this.btnCheckIn = new System.Windows.Forms.Button();
            this.lblCheckOutHeader = new System.Windows.Forms.Label();
            this.lblBookingID = new System.Windows.Forms.Label();
            this.lblCheckOut = new System.Windows.Forms.Label();
            this.txtBookingID = new System.Windows.Forms.ComboBox();
            this.dtpCheckOut = new System.Windows.Forms.DateTimePicker();
            this.btnCheckOut = new System.Windows.Forms.Button();
            this.dgvAvailableRooms = new System.Windows.Forms.DataGridView();
            this.dgvActiveBookings = new System.Windows.Forms.DataGridView();
            this.dgvHistory = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAvailableRooms)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvActiveBookings)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistory)).BeginInit();
            this.SuspendLayout();
            // 
            // txtGuestName
            // 
            this.txtGuestName.Location = new System.Drawing.Point(139, 34);
            this.txtGuestName.Name = "txtGuestName";
            this.txtGuestName.Size = new System.Drawing.Size(100, 22);
            this.txtGuestName.TabIndex = 0;
            // 
            // txtCNIC
            // 
            this.txtCNIC.Location = new System.Drawing.Point(139, 62);
            this.txtCNIC.Name = "txtCNIC";
            this.txtCNIC.Size = new System.Drawing.Size(100, 22);
            this.txtCNIC.TabIndex = 1;
            // 
            // txtPhone
            // 
            this.txtPhone.Location = new System.Drawing.Point(139, 90);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(100, 22);
            this.txtPhone.TabIndex = 2;
            // 
            // txtRoomNo
            // 
            this.txtRoomNo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.txtRoomNo.Location = new System.Drawing.Point(139, 118);
            this.txtRoomNo.Name = "txtRoomNo";
            this.txtRoomNo.Size = new System.Drawing.Size(200, 24);
            this.txtRoomNo.TabIndex = 3;
            // 
            // lblCheckInHeader
            // 
            this.lblCheckInHeader.AutoSize = true;
            this.lblCheckInHeader.Location = new System.Drawing.Point(41, 9);
            this.lblCheckInHeader.Name = "lblCheckInHeader";
            this.lblCheckInHeader.Size = new System.Drawing.Size(91, 16);
            this.lblCheckInHeader.TabIndex = 4;
            this.lblCheckInHeader.Text = "Check-In Area";
            // 
            // lblGuestName
            // 
            this.lblGuestName.AutoSize = true;
            this.lblGuestName.Location = new System.Drawing.Point(12, 37);
            this.lblGuestName.Name = "lblGuestName";
            this.lblGuestName.Size = new System.Drawing.Size(82, 16);
            this.lblGuestName.TabIndex = 5;
            this.lblGuestName.Text = "Guest Name";
            // 
            // lblCNIC
            // 
            this.lblCNIC.AutoSize = true;
            this.lblCNIC.Location = new System.Drawing.Point(12, 65);
            this.lblCNIC.Name = "lblCNIC";
            this.lblCNIC.Size = new System.Drawing.Size(38, 16);
            this.lblCNIC.TabIndex = 6;
            this.lblCNIC.Text = "CNIC";
            // 
            // lblPhone
            // 
            this.lblPhone.AutoSize = true;
            this.lblPhone.Location = new System.Drawing.Point(13, 93);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(46, 16);
            this.lblPhone.TabIndex = 7;
            this.lblPhone.Text = "Phone";
            // 
            // lblRoomNotoBook
            // 
            this.lblRoomNotoBook.AutoSize = true;
            this.lblRoomNotoBook.Location = new System.Drawing.Point(12, 121);
            this.lblRoomNotoBook.Name = "lblRoomNotoBook";
            this.lblRoomNotoBook.Size = new System.Drawing.Size(114, 16);
            this.lblRoomNotoBook.TabIndex = 8;
            this.lblRoomNotoBook.Text = "Room No to Book";
            // 
            // dtpCheckIn
            // 
            this.dtpCheckIn.Location = new System.Drawing.Point(139, 146);
            this.dtpCheckIn.Name = "dtpCheckIn";
            this.dtpCheckIn.Size = new System.Drawing.Size(200, 22);
            this.dtpCheckIn.TabIndex = 9;
            // 
            // lblCheckInDate
            // 
            this.lblCheckInDate.AutoSize = true;
            this.lblCheckInDate.Location = new System.Drawing.Point(13, 151);
            this.lblCheckInDate.Name = "lblCheckInDate";
            this.lblCheckInDate.Size = new System.Drawing.Size(90, 16);
            this.lblCheckInDate.TabIndex = 10;
            this.lblCheckInDate.Text = "Check In Date";
            // 
            // btnCheckIn
            // 
            this.btnCheckIn.Location = new System.Drawing.Point(139, 174);
            this.btnCheckIn.Name = "btnCheckIn";
            this.btnCheckIn.Size = new System.Drawing.Size(130, 23);
            this.btnCheckIn.TabIndex = 11;
            this.btnCheckIn.Text = "Check-In Guest";
            this.btnCheckIn.UseVisualStyleBackColor = true;
            this.btnCheckIn.Click += new System.EventHandler(this.btnCheckIn_Click);
            // 
            // lblCheckOutHeader
            // 
            this.lblCheckOutHeader.AutoSize = true;
            this.lblCheckOutHeader.Location = new System.Drawing.Point(44, 223);
            this.lblCheckOutHeader.Name = "lblCheckOutHeader";
            this.lblCheckOutHeader.Size = new System.Drawing.Size(166, 16);
            this.lblCheckOutHeader.TabIndex = 12;
            this.lblCheckOutHeader.Text = "Check-Out and Billing Area";
            // 
            // lblBookingID
            // 
            this.lblBookingID.AutoSize = true;
            this.lblBookingID.Location = new System.Drawing.Point(15, 253);
            this.lblBookingID.Name = "lblBookingID";
            this.lblBookingID.Size = new System.Drawing.Size(186, 16);
            this.lblBookingID.TabIndex = 13;
            this.lblBookingID.Text = "Select Booking to Check-Out";
            // 
            // lblCheckOut
            // 
            this.lblCheckOut.AutoSize = true;
            this.lblCheckOut.Location = new System.Drawing.Point(15, 281);
            this.lblCheckOut.Name = "lblCheckOut";
            this.lblCheckOut.Size = new System.Drawing.Size(100, 16);
            this.lblCheckOut.TabIndex = 14;
            this.lblCheckOut.Text = "Check Out Date";
            // 
            // txtBookingID
            // 
            this.txtBookingID.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.txtBookingID.Location = new System.Drawing.Point(239, 247);
            this.txtBookingID.Name = "txtBookingID";
            this.txtBookingID.Size = new System.Drawing.Size(300, 24);
            this.txtBookingID.TabIndex = 15;
            // 
            // dtpCheckOut
            // 
            this.dtpCheckOut.Location = new System.Drawing.Point(139, 275);
            this.dtpCheckOut.Name = "dtpCheckOut";
            this.dtpCheckOut.Size = new System.Drawing.Size(200, 22);
            this.dtpCheckOut.TabIndex = 16;
            // 
            // btnCheckOut
            // 
            this.btnCheckOut.Location = new System.Drawing.Point(139, 304);
            this.btnCheckOut.Name = "btnCheckOut";
            this.btnCheckOut.Size = new System.Drawing.Size(200, 23);
            this.btnCheckOut.TabIndex = 17;
            this.btnCheckOut.Text = "Process Check Out and Bill";
            this.btnCheckOut.UseVisualStyleBackColor = true;
            this.btnCheckOut.Click += new System.EventHandler(this.btnCheckOut_Click);
            // 
            // dgvAvailableRooms
            // 
            this.dgvAvailableRooms.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dgvAvailableRooms.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAvailableRooms.Location = new System.Drawing.Point(844, 9);
            this.dgvAvailableRooms.Name = "dgvAvailableRooms";
            this.dgvAvailableRooms.RowHeadersWidth = 49;
            this.dgvAvailableRooms.RowTemplate.Height = 24;
            this.dgvAvailableRooms.Size = new System.Drawing.Size(443, 150);
            this.dgvAvailableRooms.TabIndex = 18;
            // 
            // dgvActiveBookings
            // 
            this.dgvActiveBookings.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dgvActiveBookings.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvActiveBookings.Location = new System.Drawing.Point(844, 151);
            this.dgvActiveBookings.Name = "dgvActiveBookings";
            this.dgvActiveBookings.RowHeadersWidth = 49;
            this.dgvActiveBookings.RowTemplate.Height = 24;
            this.dgvActiveBookings.Size = new System.Drawing.Size(443, 150);
            this.dgvActiveBookings.TabIndex = 19;
            // 
            // dgvHistory
            // 
            this.dgvHistory.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dgvHistory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvHistory.Location = new System.Drawing.Point(844, 290);
            this.dgvHistory.Name = "dgvHistory";
            this.dgvHistory.RowHeadersWidth = 49;
            this.dgvHistory.RowTemplate.Height = 24;
            this.dgvHistory.Size = new System.Drawing.Size(443, 150);
            this.dgvHistory.TabIndex = 20;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1299, 560);
            this.Controls.Add(this.dgvHistory);
            this.Controls.Add(this.dgvActiveBookings);
            this.Controls.Add(this.dgvAvailableRooms);
            this.Controls.Add(this.btnCheckOut);
            this.Controls.Add(this.dtpCheckOut);
            this.Controls.Add(this.txtBookingID);
            this.Controls.Add(this.lblCheckOut);
            this.Controls.Add(this.lblBookingID);
            this.Controls.Add(this.lblCheckOutHeader);
            this.Controls.Add(this.btnCheckIn);
            this.Controls.Add(this.lblCheckInDate);
            this.Controls.Add(this.dtpCheckIn);
            this.Controls.Add(this.lblRoomNotoBook);
            this.Controls.Add(this.lblPhone);
            this.Controls.Add(this.lblCNIC);
            this.Controls.Add(this.lblGuestName);
            this.Controls.Add(this.lblCheckInHeader);
            this.Controls.Add(this.txtRoomNo);
            this.Controls.Add(this.txtPhone);
            this.Controls.Add(this.txtCNIC);
            this.Controls.Add(this.txtGuestName);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAvailableRooms)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvActiveBookings)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistory)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtGuestName;
        private System.Windows.Forms.TextBox txtCNIC;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.ComboBox txtRoomNo;
        private System.Windows.Forms.Label lblCheckInHeader;
        private System.Windows.Forms.Label lblGuestName;
        private System.Windows.Forms.Label lblCNIC;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.Label lblRoomNotoBook;
        private System.Windows.Forms.DateTimePicker dtpCheckIn;
        private System.Windows.Forms.Label lblCheckInDate;
        private System.Windows.Forms.Button btnCheckIn;
        private System.Windows.Forms.Label lblCheckOutHeader;
        private System.Windows.Forms.Label lblBookingID;
        private System.Windows.Forms.Label lblCheckOut;
        private System.Windows.Forms.ComboBox txtBookingID;
        private System.Windows.Forms.DateTimePicker dtpCheckOut;
        private System.Windows.Forms.Button btnCheckOut;
        private System.Windows.Forms.DataGridView dgvAvailableRooms;
        private System.Windows.Forms.DataGridView dgvActiveBookings;
        private System.Windows.Forms.DataGridView dgvHistory;
    }
}

