Imports System.IO

Public Class FormTransaksiPenjualan
    Private Sub FormTransaksiPenjualan_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        PanelMain.BackColor = Color.WhiteSmoke
        
        Dim lblTitle As New Label()
        lblTitle.Text = "KASIR - TRANSAKSI PENJUALAN"
        lblTitle.Font = New Font("Segoe UI Black", 20, FontStyle.Bold)
        lblTitle.ForeColor = Color.CornflowerBlue
        lblTitle.AutoSize = False
        lblTitle.Width = PanelMain.Width
        lblTitle.Height = 50
        lblTitle.Location = New Point(0, 10)
        lblTitle.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        lblTitle.TextAlign = ContentAlignment.MiddleCenter
        PanelMain.Controls.Add(lblTitle)
        
        For Each ctrl As Control In PanelMain.Controls
            If ctrl IsNot lblTitle Then
                ctrl.Top += 50
                If TypeOf ctrl Is DataGridView Then
                    ctrl.Height -= 50
                End If
            End If
        Next
        UIHelper.StyleButtonPrimary(btnSimpan)
        UIHelper.StyleButtonSecondary(btnTambah)
        UIHelper.StyleButtonSecondary(btnHapus)
        UIHelper.StyleButtonSecondary(btnBatal)
        UIHelper.StyleButtonSecondary(btnKeluar)
        UIHelper.StyleInputs(Me)
        txtKodeBarang.ReadOnly = True
        txtHarga.ReadOnly = True
        SetupDataGridView()
        GenerateNoTransaksi()
        LoadBarangToCombo()
        dtpTanggal.Value = DateTime.Now
        ClearItemForm()
    End Sub

    Private Sub LoadBarangToCombo()
        Dim query As String = "SELECT kode_barang, nama_barang, harga_jual FROM barang WHERE stok > 0"
        Dim dt As DataTable = DatabaseModule.ExecuteQuery(query)
        
        ' Detach event handler during binding to avoid firing it prematurely
        RemoveHandler cbNamaBarang.SelectedIndexChanged, AddressOf cbNamaBarang_SelectedIndexChanged
        
        cbNamaBarang.DataSource = dt
        cbNamaBarang.DisplayMember = "nama_barang"
        cbNamaBarang.ValueMember = "kode_barang"
        cbNamaBarang.SelectedIndex = -1
        
        AddHandler cbNamaBarang.SelectedIndexChanged, AddressOf cbNamaBarang_SelectedIndexChanged
    End Sub

    Private Sub cbNamaBarang_SelectedIndexChanged(sender As Object, e As EventArgs)
        If cbNamaBarang.SelectedIndex <> -1 AndAlso cbNamaBarang.SelectedValue IsNot Nothing Then
            Dim dt As DataTable = CType(cbNamaBarang.DataSource, DataTable)
            Dim row As DataRowView = CType(cbNamaBarang.SelectedItem, DataRowView)
            
            txtKodeBarang.Text = row("kode_barang").ToString()
            txtHarga.Text = row("harga_jual").ToString()
            txtJumlah.Focus()
        End If
    End Sub

    Private Sub SetupDataGridView()
        dgvTransaksi.Columns.Clear()
        dgvTransaksi.Columns.Add("Kode_Barang", "Kode_Barang")
        dgvTransaksi.Columns.Add("Nama_Barang", "Nama_Barang")
        dgvTransaksi.Columns.Add("Harga", "Harga")
        dgvTransaksi.Columns.Add("Jumlah", "Jumlah")
        dgvTransaksi.Columns.Add("Subtotal", "Subtotal")
        UIHelper.StyleDataGridView(dgvTransaksi)
        dgvTransaksi.AllowUserToAddRows = False
    End Sub

    Private Sub GenerateNoTransaksi()
        Dim query As String = "SELECT no_transaksi FROM transaksi ORDER BY no_transaksi DESC LIMIT 1"
        Dim result As Object = DatabaseModule.ExecuteScalar(query)

        If result IsNot Nothing Then
            Dim lastNo As String = result.ToString()
            Dim num As Integer = Integer.Parse(lastNo.Substring(3)) + 1
            txtNoTransaksi.Text = "TRX" & num.ToString("000")
        Else
            txtNoTransaksi.Text = "TRX001"
        End If
    End Sub

    Private Sub ClearItemForm()
        cbNamaBarang.SelectedIndex = -1
        txtKodeBarang.Clear()
        txtHarga.Clear()
        txtJumlah.Clear()
        CalculateTotal()
    End Sub

    Private Sub ClearAll()
        dgvTransaksi.Rows.Clear()
        GenerateNoTransaksi()
        dtpTanggal.Value = DateTime.Now
        ClearItemForm()
    End Sub

    Private Sub CalculateTotal()
        Dim total As Decimal = 0
        For Each row As DataGridViewRow In dgvTransaksi.Rows
            If row.Cells("Subtotal").Value IsNot Nothing Then
                total += Convert.ToDecimal(row.Cells("Subtotal").Value)
            End If
        Next
        txtSubtotal.Text = total.ToString()
    End Sub

    Private Sub btnTambah_Click(sender As Object, e As EventArgs) Handles btnTambah.Click
        If txtKodeBarang.Text = "" Or txtJumlah.Text = "" Then
            MessageBox.Show("Silakan lengkapi data barang dan jumlah!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim harga As Decimal = Val(txtHarga.Text)
        Dim jumlah As Integer = Val(txtJumlah.Text)
        Dim subtotal As Decimal = harga * jumlah
        Dim namaBarang As String = cbNamaBarang.Text

        dgvTransaksi.Rows.Add(txtKodeBarang.Text, namaBarang, harga, jumlah, subtotal)
        ClearItemForm()
    End Sub

    Private Sub txtJumlah_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtJumlah.KeyPress
        If e.KeyChar = Chr(13) Then
            btnTambah.PerformClick()
        End If
    End Sub

    Private Sub btnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
        If dgvTransaksi.CurrentRow IsNot Nothing Then
            dgvTransaksi.Rows.Remove(dgvTransaksi.CurrentRow)
            CalculateTotal()
        Else
            MessageBox.Show("Pilih barang yang ingin dihapus dari daftar!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub btnBatal_Click(sender As Object, e As EventArgs) Handles btnBatal.Click
        Dim result As DialogResult = MessageBox.Show("Batalkan transaksi ini?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If result = DialogResult.Yes Then
            ClearAll()
        End If
    End Sub

    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        If dgvTransaksi.Rows.Count = 0 Then
            MessageBox.Show("Tidak ada item untuk disimpan!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim total As Decimal = Val(txtSubtotal.Text)
        Dim tanggal As String = dtpTanggal.Value.ToString("yyyy-MM-dd HH:mm:ss")

        Dim query As String = $"INSERT INTO transaksi (no_transaksi, tanggal, total) VALUES ('{txtNoTransaksi.Text}', '{tanggal}', {total})"

        If DatabaseModule.ExecuteNonQuery(query) Then
            For Each row As DataGridViewRow In dgvTransaksi.Rows
                Dim detailQuery As String = $"INSERT INTO detail_transaksi (no_transaksi, kode_barang, nama_barang, harga, jumlah, subtotal) VALUES ('{txtNoTransaksi.Text}', '{row.Cells("Kode_Barang").Value}', '{row.Cells("Nama_Barang").Value}', {row.Cells("Harga").Value}, {row.Cells("Jumlah").Value}, {row.Cells("Subtotal").Value})"
                DatabaseModule.ExecuteNonQuery(detailQuery)

                Dim updateStok As String = $"UPDATE barang SET stok = stok - {row.Cells("Jumlah").Value} WHERE kode_barang='{row.Cells("Kode_Barang").Value}'"
                DatabaseModule.ExecuteNonQuery(updateStok)
            Next

            MessageBox.Show("Transaksi berhasil disimpan!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
            
            Dim cetak As DialogResult = MessageBox.Show("Apakah Anda ingin mencetak struk?", "Cetak Struk", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If cetak = DialogResult.Yes Then
                CetakStruk(txtNoTransaksi.Text, tanggal, total)
            End If
            
            ClearAll()
        End If
    End Sub

    Private Sub CetakStruk(noTransaksi As String, tanggal As String, total As Decimal)
        Dim struk As String = "=== TOKO SEMBAKO AURORA ===" & vbCrLf
        struk &= "No Transaksi : " & noTransaksi & vbCrLf
        struk &= "Tanggal      : " & dtpTanggal.Value.ToString("dd/MM/yyyy HH:mm:ss") & vbCrLf
        struk &= "----------------------------------------" & vbCrLf
        For Each row As DataGridViewRow In dgvTransaksi.Rows
            struk &= $"{row.Cells("Nama_Barang").Value} x{row.Cells("Jumlah").Value}" & vbCrLf
            struk &= $"   @ Rp {row.Cells("Harga").Value} = Rp {row.Cells("Subtotal").Value}" & vbCrLf
        Next
        struk &= "----------------------------------------" & vbCrLf
        struk &= "TOTAL        : Rp " & total.ToString() & vbCrLf
        struk &= "=== TERIMA KASIH ===" & vbCrLf
        
        Dim filePath As String = Path.Combine(Application.StartupPath, $"Struk_{noTransaksi}.txt")
        File.WriteAllText(filePath, struk)
        
        Try
            Process.Start("notepad.exe", filePath)
        Catch ex As Exception
            MessageBox.Show("Gagal membuka struk: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnKeluar_Click(sender As Object, e As EventArgs) Handles btnKeluar.Click
        Me.Close()
    End Sub
End Class
