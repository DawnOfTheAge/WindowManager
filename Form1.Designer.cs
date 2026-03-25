namespace WindowManager;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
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
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        grpExe = new GroupBox();
        lblExePath = new Label();
        txtExePath = new TextBox();
        btnBrowse = new Button();
        btnLaunch = new Button();
        btnAttach = new Button();
        grpCurrent = new GroupBox();
        lblLeft = new Label();
        txtLeft = new TextBox();
        lblTop = new Label();
        txtTop = new TextBox();
        lblWidth = new Label();
        txtWidth = new TextBox();
        lblHeight = new Label();
        txtHeight = new TextBox();
        grpSaved = new GroupBox();
        lblSavedLeft = new Label();
        txtSavedLeft = new TextBox();
        lblSavedTop = new Label();
        txtSavedTop = new TextBox();
        lblSavedWidth = new Label();
        txtSavedWidth = new TextBox();
        lblSavedHeight = new Label();
        txtSavedHeight = new TextBox();
        btnSet = new Button();
        btnMove = new Button();
        grpScreens = new GroupBox();
        lstScreens = new ListBox();
        lblStatus = new Label();
        grpExe.SuspendLayout();
        grpCurrent.SuspendLayout();
        grpSaved.SuspendLayout();
        grpScreens.SuspendLayout();
        SuspendLayout();
        // 
        // grpExe
        // 
        grpExe.Controls.Add(lblExePath);
        grpExe.Controls.Add(txtExePath);
        grpExe.Controls.Add(btnBrowse);
        grpExe.Controls.Add(btnLaunch);
        grpExe.Controls.Add(btnAttach);
        grpExe.Location = new Point(12, 8);
        grpExe.Name = "grpExe";
        grpExe.Size = new Size(460, 98);
        grpExe.TabIndex = 0;
        grpExe.TabStop = false;
        grpExe.Text = "Executable";
        // 
        // lblExePath
        // 
        lblExePath.AutoSize = true;
        lblExePath.Location = new Point(10, 25);
        lblExePath.Name = "lblExePath";
        lblExePath.Size = new Size(50, 25);
        lblExePath.TabIndex = 0;
        lblExePath.Text = "Path:";
        // 
        // txtExePath
        // 
        txtExePath.Location = new Point(50, 22);
        txtExePath.Name = "txtExePath";
        txtExePath.ReadOnly = true;
        txtExePath.Size = new Size(290, 31);
        txtExePath.TabIndex = 1;
        // 
        // btnBrowse
        // 
        btnBrowse.Location = new Point(350, 21);
        btnBrowse.Name = "btnBrowse";
        btnBrowse.Size = new Size(75, 32);
        btnBrowse.TabIndex = 2;
        btnBrowse.Text = "Browse...";
        btnBrowse.UseVisualStyleBackColor = true;
        btnBrowse.Click += BtnBrowse_Click;
        // 
        // btnLaunch
        // 
        btnLaunch.Location = new Point(50, 60);
        btnLaunch.Name = "btnLaunch";
        btnLaunch.Size = new Size(80, 32);
        btnLaunch.TabIndex = 3;
        btnLaunch.Text = "Launch";
        btnLaunch.UseVisualStyleBackColor = true;
        btnLaunch.Click += BtnLaunch_Click;
        // 
        // btnAttach
        // 
        btnAttach.Location = new Point(140, 60);
        btnAttach.Name = "btnAttach";
        btnAttach.Size = new Size(80, 32);
        btnAttach.TabIndex = 4;
        btnAttach.Text = "Attach";
        btnAttach.UseVisualStyleBackColor = true;
        btnAttach.Click += BtnAttach_Click;
        // 
        // grpCurrent
        // 
        grpCurrent.Controls.Add(lblLeft);
        grpCurrent.Controls.Add(txtLeft);
        grpCurrent.Controls.Add(lblTop);
        grpCurrent.Controls.Add(txtTop);
        grpCurrent.Controls.Add(lblWidth);
        grpCurrent.Controls.Add(txtWidth);
        grpCurrent.Controls.Add(lblHeight);
        grpCurrent.Controls.Add(txtHeight);
        grpCurrent.Location = new Point(12, 125);
        grpCurrent.Name = "grpCurrent";
        grpCurrent.Size = new Size(460, 65);
        grpCurrent.TabIndex = 1;
        grpCurrent.TabStop = false;
        grpCurrent.Text = "Current Window Position";
        // 
        // lblLeft
        // 
        lblLeft.AutoSize = true;
        lblLeft.Location = new Point(10, 25);
        lblLeft.Name = "lblLeft";
        lblLeft.Size = new Size(45, 25);
        lblLeft.TabIndex = 0;
        lblLeft.Text = "Left:";
        // 
        // txtLeft
        // 
        txtLeft.Location = new Point(42, 22);
        txtLeft.Name = "txtLeft";
        txtLeft.ReadOnly = true;
        txtLeft.Size = new Size(60, 31);
        txtLeft.TabIndex = 1;
        // 
        // lblTop
        // 
        lblTop.AutoSize = true;
        lblTop.Location = new Point(115, 25);
        lblTop.Name = "lblTop";
        lblTop.Size = new Size(45, 25);
        lblTop.TabIndex = 2;
        lblTop.Text = "Top:";
        // 
        // txtTop
        // 
        txtTop.Location = new Point(145, 22);
        txtTop.Name = "txtTop";
        txtTop.ReadOnly = true;
        txtTop.Size = new Size(60, 31);
        txtTop.TabIndex = 3;
        // 
        // lblWidth
        // 
        lblWidth.AutoSize = true;
        lblWidth.Location = new Point(218, 25);
        lblWidth.Name = "lblWidth";
        lblWidth.Size = new Size(64, 25);
        lblWidth.TabIndex = 4;
        lblWidth.Text = "Width:";
        // 
        // txtWidth
        // 
        txtWidth.Location = new Point(262, 22);
        txtWidth.Name = "txtWidth";
        txtWidth.ReadOnly = true;
        txtWidth.Size = new Size(60, 31);
        txtWidth.TabIndex = 5;
        // 
        // lblHeight
        // 
        lblHeight.AutoSize = true;
        lblHeight.Location = new Point(335, 25);
        lblHeight.Name = "lblHeight";
        lblHeight.Size = new Size(69, 25);
        lblHeight.TabIndex = 6;
        lblHeight.Text = "Height:";
        // 
        // txtHeight
        // 
        txtHeight.Location = new Point(384, 22);
        txtHeight.Name = "txtHeight";
        txtHeight.ReadOnly = true;
        txtHeight.Size = new Size(60, 31);
        txtHeight.TabIndex = 7;
        // 
        // grpSaved
        // 
        grpSaved.Controls.Add(lblSavedLeft);
        grpSaved.Controls.Add(txtSavedLeft);
        grpSaved.Controls.Add(lblSavedTop);
        grpSaved.Controls.Add(txtSavedTop);
        grpSaved.Controls.Add(lblSavedWidth);
        grpSaved.Controls.Add(txtSavedWidth);
        grpSaved.Controls.Add(lblSavedHeight);
        grpSaved.Controls.Add(txtSavedHeight);
        grpSaved.Controls.Add(btnSet);
        grpSaved.Controls.Add(btnMove);
        grpSaved.Location = new Point(12, 214);
        grpSaved.Name = "grpSaved";
        grpSaved.Size = new Size(460, 119);
        grpSaved.TabIndex = 2;
        grpSaved.TabStop = false;
        grpSaved.Text = "Saved Position";
        // 
        // lblSavedLeft
        // 
        lblSavedLeft.AutoSize = true;
        lblSavedLeft.Location = new Point(10, 28);
        lblSavedLeft.Name = "lblSavedLeft";
        lblSavedLeft.Size = new Size(45, 25);
        lblSavedLeft.TabIndex = 0;
        lblSavedLeft.Text = "Left:";
        // 
        // txtSavedLeft
        // 
        txtSavedLeft.Location = new Point(42, 25);
        txtSavedLeft.Name = "txtSavedLeft";
        txtSavedLeft.Size = new Size(60, 31);
        txtSavedLeft.TabIndex = 1;
        // 
        // lblSavedTop
        // 
        lblSavedTop.AutoSize = true;
        lblSavedTop.Location = new Point(115, 28);
        lblSavedTop.Name = "lblSavedTop";
        lblSavedTop.Size = new Size(45, 25);
        lblSavedTop.TabIndex = 2;
        lblSavedTop.Text = "Top:";
        // 
        // txtSavedTop
        // 
        txtSavedTop.Location = new Point(145, 25);
        txtSavedTop.Name = "txtSavedTop";
        txtSavedTop.Size = new Size(60, 31);
        txtSavedTop.TabIndex = 3;
        // 
        // lblSavedWidth
        // 
        lblSavedWidth.AutoSize = true;
        lblSavedWidth.Location = new Point(218, 28);
        lblSavedWidth.Name = "lblSavedWidth";
        lblSavedWidth.Size = new Size(64, 25);
        lblSavedWidth.TabIndex = 4;
        lblSavedWidth.Text = "Width:";
        // 
        // txtSavedWidth
        // 
        txtSavedWidth.Location = new Point(262, 25);
        txtSavedWidth.Name = "txtSavedWidth";
        txtSavedWidth.Size = new Size(60, 31);
        txtSavedWidth.TabIndex = 5;
        // 
        // lblSavedHeight
        // 
        lblSavedHeight.AutoSize = true;
        lblSavedHeight.Location = new Point(335, 28);
        lblSavedHeight.Name = "lblSavedHeight";
        lblSavedHeight.Size = new Size(69, 25);
        lblSavedHeight.TabIndex = 6;
        lblSavedHeight.Text = "Height:";
        // 
        // txtSavedHeight
        // 
        txtSavedHeight.Location = new Point(384, 25);
        txtSavedHeight.Name = "txtSavedHeight";
        txtSavedHeight.Size = new Size(60, 31);
        txtSavedHeight.TabIndex = 7;
        // 
        // btnSet
        // 
        btnSet.Location = new Point(130, 73);
        btnSet.Name = "btnSet";
        btnSet.Size = new Size(90, 32);
        btnSet.TabIndex = 8;
        btnSet.Text = "Set";
        btnSet.UseVisualStyleBackColor = true;
        btnSet.Click += BtnSet_Click;
        // 
        // btnMove
        // 
        btnMove.Location = new Point(240, 73);
        btnMove.Name = "btnMove";
        btnMove.Size = new Size(90, 32);
        btnMove.TabIndex = 9;
        btnMove.Text = "Move";
        btnMove.UseVisualStyleBackColor = true;
        btnMove.Click += BtnMove_Click;
        // 
        // grpScreens
        // 
        grpScreens.Controls.Add(lstScreens);
        grpScreens.Location = new Point(12, 339);
        grpScreens.Name = "grpScreens";
        grpScreens.Size = new Size(460, 160);
        grpScreens.TabIndex = 3;
        grpScreens.TabStop = false;
        grpScreens.Text = "Screens";
        // 
        // lstScreens
        // 
        lstScreens.FormattingEnabled = true;
        lstScreens.ItemHeight = 25;
        lstScreens.Location = new Point(10, 32);
        lstScreens.Name = "lstScreens";
        lstScreens.Size = new Size(440, 104);
        lstScreens.TabIndex = 0;
        // 
        // lblStatus
        // 
        lblStatus.AutoSize = true;
        lblStatus.Location = new Point(14, 509);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(246, 25);
        lblStatus.TabIndex = 4;
        lblStatus.Text = "Select an executable to begin.";
        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(10F, 25F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(484, 555);
        Controls.Add(grpExe);
        Controls.Add(grpCurrent);
        Controls.Add(grpSaved);
        Controls.Add(grpScreens);
        Controls.Add(lblStatus);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Window Manager";
        grpExe.ResumeLayout(false);
        grpExe.PerformLayout();
        grpCurrent.ResumeLayout(false);
        grpCurrent.PerformLayout();
        grpSaved.ResumeLayout(false);
        grpSaved.PerformLayout();
        grpScreens.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private GroupBox grpExe;
    private Label lblExePath;
    private TextBox txtExePath;
    private Button btnBrowse;
    private Button btnLaunch;
    private Button btnAttach;
    private GroupBox grpCurrent;
    private Label lblLeft;
    private TextBox txtLeft;
    private Label lblTop;
    private TextBox txtTop;
    private Label lblWidth;
    private TextBox txtWidth;
    private Label lblHeight;
    private TextBox txtHeight;
    private GroupBox grpSaved;
    private Label lblSavedLeft;
    private TextBox txtSavedLeft;
    private Label lblSavedTop;
    private TextBox txtSavedTop;
    private Label lblSavedWidth;
    private TextBox txtSavedWidth;
    private Label lblSavedHeight;
    private TextBox txtSavedHeight;
    private Button btnSet;
    private Button btnMove;
    private GroupBox grpScreens;
    private ListBox lstScreens;
    private Label lblStatus;
}
