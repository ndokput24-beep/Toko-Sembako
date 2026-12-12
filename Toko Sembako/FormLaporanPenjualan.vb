Imports System.IO

Public Class FormLaporanPenjualan
    Private Sub FormLaporanPenjualan_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        PanelMain.BackColor = Color.WhiteSmoke
        
        Dim lblTitle As New Label()
        lblTitle.Text = "LAPORAN PENJUALAN"
        lblTitle.Font = New Font("Segoe UI Black", 20, FontStyle.Bold)
        lblTitle.ForeColor = Color.CornflowerBlue
        lblTitle.AutoSize = False
        lblTitle.Width = PanelMain.Width
        lblTitle.Height = 50
        lblTitle.Location = New Point(0, 10)
        lblTitle.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        lblTitle.TextAlign = ContentAlignment.MiddleCenter
        PanelMain.Controls.Add(lblTitle)
        
        UIHelper.StyleButtonPrimary(btnTampilkan)
        UIHelper.StyleButtonPrimary(btnDownload)
        UIHelper.StyleButtonSecondary(btnKeluar)
        UIHelper.StyleInputs(Me)
        
        UIHelper.StyleDataGridView(dgvLaporan)
        dgvLaporan.ReadOnly = True
        dgvLaporan.AllowUserToAddRows = False
        
        ' Default 1st of month to today
        dtpDari.Value = New DateTime(DateTime.Now.Year, DateTime.Now.Month, 1)
        dtpSampai.Value = DateTime.Now
        
        LoadLaporan()
    End Sub

    Private Sub LoadLaporan()
        Dim d1 As String = dtpDari.Value.ToString("yyyy-MM-dd 00:00:00")
        Dim d2 As String = dtpSampai.Value.ToString("yyyy-MM-dd 23:59:59")
        
        ' Query gabungan transaksi dan detailnya
        Dim query As String = $"SELECT t.tanggal AS Tanggal, t.no_transaksi AS No_Transaksi, d.kode_barang AS Kode_Barang, d.nama_barang AS Nama_Barang, d.harga AS Harga, d.jumlah AS Jumlah, d.subtotal AS Subtotal FROM transaksi t JOIN detail_transaksi d ON t.no_transaksi = d.no_transaksi WHERE t.tanggal BETWEEN '{d1}' AND '{d2}' ORDER BY t.tanggal DESC"
        
        Dim dt As DataTable = DatabaseModule.ExecuteQuery(query)
        dgvLaporan.DataSource = dt
    End Sub

    Private Sub btnTampilkan_Click(sender As Object, e As EventArgs) Handles btnTampilkan.Click
        LoadLaporan()
    End Sub

    Private Sub btnDownload_Click(sender As Object, e As EventArgs) Handles btnDownload.Click
        If dgvLaporan.Rows.Count = 0 Then
            MessageBox.Show("Tidak ada data untuk didownload!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        
        Dim sfd As New SaveFileDialog()
        sfd.Filter = "CSV File|*.csv"
        sfd.Title = "Save Laporan Penjualan"
        sfd.FileName = $"Laporan_Penjualan_{DateTime.Now.ToString("yyyyMMdd")}.csv"
        
        If sfd.ShowDialog() = DialogResult.OK Then
            Try
                Dim sb As New Text.StringBuilder()
                
                ' Headers
                Dim headers As String = ""
                For i As Integer = 0 To dgvLaporan.Columns.Count - 1
                    headers &= dgvLaporan.Columns(i).HeaderText & (If(i < dgvLaporan.Columns.Count - 1, ",", ""))
                Next
                sb.AppendLine(headers)
                
                ' Rows
                For Each row As DataGridViewRow In dgvLaporan.Rows
                    Dim line As String = ""
                    For i As Integer = 0 To dgvLaporan.Columns.Count - 1
                        Dim val As String = If(row.Cells(i).Value IsNot Nothing, row.Cells(i).Value.ToString(), "")
                        ' Escape commas
                        If val.Contains(",") Then val = $"""{val}"""
                        line &= val & (If(i < dgvLaporan.Columns.Count - 1, ",", ""))
                    Next
                    sb.AppendLine(line)
                Next
                
                File.WriteAllText(sfd.FileName, sb.ToString())
                MessageBox.Show("Laporan berhasil didownload!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                MessageBox.Show("Gagal menyimpan file: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    Private Sub btnKeluar_Click(sender As Object, e As EventArgs) Handles btnKeluar.Click
        Me.Close()
    End Sub
End Class
