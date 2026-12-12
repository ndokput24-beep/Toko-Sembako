<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormMain
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.PanelSidebar = New System.Windows.Forms.Panel()
        Me.btnKeluar = New System.Windows.Forms.Button()
        Me.btnLaporanPenjualan = New System.Windows.Forms.Button()
        Me.btnTransaksiPenjualan = New System.Windows.Forms.Button()
        Me.btnDataBarang = New System.Windows.Forms.Button()
        Me.PanelLogo = New System.Windows.Forms.Panel()
        Me.lblLogo = New System.Windows.Forms.Label()
        Me.PanelTop = New System.Windows.Forms.Panel()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.PanelContent = New System.Windows.Forms.Panel()
        Me.PanelSidebar.SuspendLayout()
        Me.PanelLogo.SuspendLayout()
        Me.PanelTop.SuspendLayout()
        Me.SuspendLayout()
        '
        'PanelSidebar
        '
        Me.PanelSidebar.BackColor = System.Drawing.Color.CornflowerBlue
        Me.PanelSidebar.Controls.Add(Me.btnKeluar)
        Me.PanelSidebar.Controls.Add(Me.btnLaporanPenjualan)
        Me.PanelSidebar.Controls.Add(Me.btnTransaksiPenjualan)
        Me.PanelSidebar.Controls.Add(Me.btnDataBarang)
        Me.PanelSidebar.Controls.Add(Me.PanelLogo)
        Me.PanelSidebar.Dock = System.Windows.Forms.DockStyle.Left
        Me.PanelSidebar.Location = New System.Drawing.Point(0, 0)
        Me.PanelSidebar.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.PanelSidebar.Name = "PanelSidebar"
        Me.PanelSidebar.Size = New System.Drawing.Size(360, 1050)
        Me.PanelSidebar.TabIndex = 0
        '
        'btnKeluar
        '
        Me.btnKeluar.BackColor = System.Drawing.Color.White
        Me.btnKeluar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnKeluar.FlatAppearance.BorderSize = 0
        Me.btnKeluar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnKeluar.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnKeluar.Location = New System.Drawing.Point(0, 538)
        Me.btnKeluar.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.btnKeluar.Name = "btnKeluar"
        Me.btnKeluar.Size = New System.Drawing.Size(360, 92)
        Me.btnKeluar.TabIndex = 7
        Me.btnKeluar.Text = "Keluar"
        Me.btnKeluar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnKeluar.UseVisualStyleBackColor = False
        '
        'btnLaporanPenjualan
        '
        Me.btnLaporanPenjualan.BackColor = System.Drawing.Color.White
        Me.btnLaporanPenjualan.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnLaporanPenjualan.FlatAppearance.BorderSize = 0
        Me.btnLaporanPenjualan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLaporanPenjualan.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnLaporanPenjualan.Location = New System.Drawing.Point(0, 446)
        Me.btnLaporanPenjualan.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.btnLaporanPenjualan.Name = "btnLaporanPenjualan"
        Me.btnLaporanPenjualan.Size = New System.Drawing.Size(360, 92)
        Me.btnLaporanPenjualan.TabIndex = 8
        Me.btnLaporanPenjualan.Text = "Laporan Penjualan"
        Me.btnLaporanPenjualan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnLaporanPenjualan.UseVisualStyleBackColor = False
        '
        'btnTransaksiPenjualan
        '
        Me.btnTransaksiPenjualan.BackColor = System.Drawing.Color.White
        Me.btnTransaksiPenjualan.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnTransaksiPenjualan.FlatAppearance.BorderSize = 0
        Me.btnTransaksiPenjualan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnTransaksiPenjualan.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnTransaksiPenjualan.Location = New System.Drawing.Point(0, 354)
        Me.btnTransaksiPenjualan.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.btnTransaksiPenjualan.Name = "btnTransaksiPenjualan"
        Me.btnTransaksiPenjualan.Size = New System.Drawing.Size(360, 92)
        Me.btnTransaksiPenjualan.TabIndex = 3
        Me.btnTransaksiPenjualan.Text = "Transaksi Penjualan"
        Me.btnTransaksiPenjualan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnTransaksiPenjualan.UseVisualStyleBackColor = False
        '
        'btnDataBarang
        '
        Me.btnDataBarang.BackColor = System.Drawing.Color.White
        Me.btnDataBarang.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnDataBarang.FlatAppearance.BorderSize = 0
        Me.btnDataBarang.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDataBarang.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDataBarang.Location = New System.Drawing.Point(0, 262)
        Me.btnDataBarang.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.btnDataBarang.Name = "btnDataBarang"
        Me.btnDataBarang.Size = New System.Drawing.Size(360, 92)
        Me.btnDataBarang.TabIndex = 1
        Me.btnDataBarang.Text = "Data Barang"
        Me.btnDataBarang.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnDataBarang.UseVisualStyleBackColor = False
        '
        'PanelLogo
        '
        Me.PanelLogo.BackColor = System.Drawing.Color.White
        Me.PanelLogo.Controls.Add(Me.lblLogo)
        Me.PanelLogo.Dock = System.Windows.Forms.DockStyle.Top
        Me.PanelLogo.Location = New System.Drawing.Point(0, 0)
        Me.PanelLogo.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.PanelLogo.Name = "PanelLogo"
        Me.PanelLogo.Size = New System.Drawing.Size(360, 231)
        Me.PanelLogo.TabIndex = 0
        '
        'lblLogo
        '
        Me.lblLogo.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblLogo.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblLogo.Location = New System.Drawing.Point(0, 0)
        Me.lblLogo.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblLogo.Name = "lblLogo"
        Me.lblLogo.Size = New System.Drawing.Size(360, 231)
        Me.lblLogo.TabIndex = 0
        Me.lblLogo.Text = "[LOGO PLACEHOLDER]"
        Me.lblLogo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'PanelTop
        '
        Me.PanelTop.BackColor = System.Drawing.Color.LightSkyBlue
        Me.PanelTop.Controls.Add(Me.lblTitle)
        Me.PanelTop.Dock = System.Windows.Forms.DockStyle.Top
        Me.PanelTop.Location = New System.Drawing.Point(360, 0)
        Me.PanelTop.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.PanelTop.Name = "PanelTop"
        Me.PanelTop.Size = New System.Drawing.Size(1564, 123)
        Me.PanelTop.TabIndex = 1
        '
        'lblTitle
        '
        Me.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTitle.Location = New System.Drawing.Point(0, 0)
        Me.lblTitle.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(1564, 123)
        Me.lblTitle.TabIndex = 0
        Me.lblTitle.Text = "TOKO Ocik Yamin"
        Me.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'PanelContent
        '
        Me.PanelContent.BackColor = System.Drawing.Color.LightGray
        Me.PanelContent.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PanelContent.Location = New System.Drawing.Point(360, 123)
        Me.PanelContent.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.PanelContent.Name = "PanelContent"
        Me.PanelContent.Size = New System.Drawing.Size(1564, 927)
        Me.PanelContent.TabIndex = 2
        '
        'FormMain
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1924, 1050)
        Me.Controls.Add(Me.PanelContent)
        Me.Controls.Add(Me.PanelTop)
        Me.Controls.Add(Me.PanelSidebar)
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.Name = "FormMain"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Toko Sembako - Main"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.PanelSidebar.ResumeLayout(False)
        Me.PanelLogo.ResumeLayout(False)
        Me.PanelTop.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents PanelSidebar As Panel
    Friend WithEvents PanelLogo As Panel
    Friend WithEvents lblLogo As Label
    Friend WithEvents btnDataBarang As Button
    Friend WithEvents btnTransaksiPenjualan As Button
    Friend WithEvents btnKeluar As Button
    Friend WithEvents btnLaporanPenjualan As Button
    Friend WithEvents PanelTop As Panel
    Friend WithEvents lblTitle As Label
    Friend WithEvents PanelContent As Panel
End Class
