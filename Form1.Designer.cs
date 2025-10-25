using System.ComponentModel;
using System.Windows.Forms;

namespace pisniff;

partial class Form1
{
    private IContainer? components = null;
    private ComboBox cmbInterfaces = null!;
    private Button btnStart = null!;
    private Button btnStop = null!;
    private ListBox lstPackets = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new Container();
        cmbInterfaces = new ComboBox();
        btnStart = new Button();
        btnStop = new Button();
        lstPackets = new ListBox();
        SuspendLayout();
        // 
        // cmbInterfaces
        // 
        cmbInterfaces.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbInterfaces.FormattingEnabled = true;
        cmbInterfaces.Location = new System.Drawing.Point(12, 12);
        cmbInterfaces.Name = "cmbInterfaces";
        cmbInterfaces.Size = new System.Drawing.Size(480, 28);
        cmbInterfaces.TabIndex = 0;
        // 
        // btnStart
        // 
        btnStart.Location = new System.Drawing.Point(498, 12);
        btnStart.Name = "btnStart";
        btnStart.Size = new System.Drawing.Size(94, 29);
        btnStart.TabIndex = 1;
        btnStart.Text = "Başlat";
        btnStart.UseVisualStyleBackColor = true;
        btnStart.Click += btnStart_Click;
        // 
        // btnStop
        // 
        btnStop.Enabled = false;
        btnStop.Location = new System.Drawing.Point(598, 12);
        btnStop.Name = "btnStop";
        btnStop.Size = new System.Drawing.Size(94, 29);
        btnStop.TabIndex = 2;
        btnStop.Text = "Durdur";
        btnStop.UseVisualStyleBackColor = true;
        btnStop.Click += btnStop_Click;
        // 
        // lstPackets
        // 
        lstPackets.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lstPackets.FormattingEnabled = true;
        lstPackets.HorizontalScrollbar = true;
        lstPackets.ItemHeight = 20;
        lstPackets.Location = new System.Drawing.Point(12, 47);
        lstPackets.Name = "lstPackets";
        lstPackets.Size = new System.Drawing.Size(680, 384);
        lstPackets.TabIndex = 3;
        // 
        // Form1
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(704, 450);
        Controls.Add(lstPackets);
        Controls.Add(btnStop);
        Controls.Add(btnStart);
        Controls.Add(cmbInterfaces);
        MinimumSize = new System.Drawing.Size(500, 300);
        Name = "Form1";
        Text = "pisniff";
        Load += Form1_Load;
        FormClosing += Form1_FormClosing;
        ResumeLayout(false);
    }
}
