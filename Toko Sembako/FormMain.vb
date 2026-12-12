Public Class FormMain
    Private currentChildForm As Form = Nothing

    Private Sub FormMain_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblTitle.Text = "TOKO AURORA"
        lblLogo.Text = "AURORA"
        lblLogo.Font = New Font("Segoe UI Black", 24, FontStyle.Bold)
        lblLogo.ForeColor = Color.CornflowerBlue
        
        Dim lblWelcome As New Label()
        lblWelcome.Text = "Selamat Datang di Sistem Informasi Toko Sembako Aurora"
        lblWelcome.Font = New Font("Segoe UI", 24, FontStyle.Bold)
        lblWelcome.ForeColor = Color.CornflowerBlue
        lblWelcome.AutoSize = False
        lblWelcome.Dock = DockStyle.Fill
        lblWelcome.TextAlign = ContentAlignment.MiddleCenter
        PanelContent.Controls.Add(lblWelcome)
        
        UIHelper.StyleSidebarButton(btnDataBarang)
        UIHelper.StyleSidebarButton(btnTransaksiPenjualan)
        UIHelper.StyleSidebarButton(btnLaporanPenjualan)
        UIHelper.StyleSidebarButton(btnKeluar)
    End Sub

    Private Sub OpenChildForm(childForm As Form)
        If currentChildForm IsNot Nothing Then
            currentChildForm.Close()
        End If

        currentChildForm = childForm
        childForm.TopLevel = False
        childForm.FormBorderStyle = FormBorderStyle.None
        childForm.Dock = DockStyle.Fill
        PanelContent.Controls.Add(childForm)
        PanelContent.Tag = childForm
        childForm.BringToFront()
        childForm.Show()
    End Sub

    Private Sub SetActiveSidebarButton(activeBtn As Button)
        btnDataBarang.Tag = Nothing
        btnDataBarang.BackColor = Color.CornflowerBlue
        
        btnTransaksiPenjualan.Tag = Nothing
        btnTransaksiPenjualan.BackColor = Color.CornflowerBlue
        
        btnLaporanPenjualan.Tag = Nothing
        btnLaporanPenjualan.BackColor = Color.CornflowerBlue

        If activeBtn IsNot Nothing Then
            activeBtn.Tag = "active"
            activeBtn.BackColor = Color.RoyalBlue
        End If
    End Sub

    Private Sub btnDataBarang_Click(sender As Object, e As EventArgs) Handles btnDataBarang.Click
        SetActiveSidebarButton(btnDataBarang)
        OpenChildForm(New FormDataBarang())
    End Sub

    Private Sub btnTransaksiPenjualan_Click(sender As Object, e As EventArgs) Handles btnTransaksiPenjualan.Click
        SetActiveSidebarButton(btnTransaksiPenjualan)
        OpenChildForm(New FormTransaksiPenjualan())
    End Sub

    Private Sub btnLaporanPenjualan_Click(sender As Object, e As EventArgs) Handles btnLaporanPenjualan.Click
        SetActiveSidebarButton(btnLaporanPenjualan)
        OpenChildForm(New FormLaporanPenjualan())
    End Sub

    Private Sub btnKeluar_Click(sender As Object, e As EventArgs) Handles btnKeluar.Click
        Dim result As DialogResult = MessageBox.Show("Apakah Anda yakin ingin keluar?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If result = DialogResult.Yes Then
            Application.Exit()
        End If
    End Sub
End Class
