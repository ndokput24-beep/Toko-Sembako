Public Class FormDataBarang
    Private isEditMode As Boolean = False
    Private Sub FormDataBarang_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        PanelMain.BackColor = Color.WhiteSmoke
        
        Dim lblTitle As New Label()
        lblTitle.Text = "MANAJEMEN DATA BARANG"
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
        UIHelper.StyleButtonPrimary(btnCari)
        UIHelper.StyleButtonSecondary(btnReset)
        UIHelper.StyleButtonSecondary(btnKeluar)
        UIHelper.StyleButtonDanger(btnHapus)
        UIHelper.StyleInputs(Me)
        LoadData()
        SetupDataGridView()
    End Sub

    Private Sub SetupDataGridView()
        UIHelper.StyleDataGridView(dgvBarang)
        dgvBarang.ReadOnly = True
        dgvBarang.AllowUserToAddRows = False
    End Sub

    Private Sub LoadData()
        Dim query As String = "SELECT kode_barang AS Kode_Barang, nama_barang AS Nama_Barang, harga_beli AS Harga_Beli, harga_jual AS Harga_Jual, stok AS Stok FROM barang ORDER BY kode_barang"
        dgvBarang.DataSource = DatabaseModule.ExecuteQuery(query)
    End Sub

    Private Sub ClearForm()
        txtKodeBarang.Clear()
        txtNamaBarang.Clear()
        txtHargaBeli.Clear()
        txtHargaJual.Clear()
        txtStok.Clear()
        txtKodeBarang.ReadOnly = False
        txtKodeBarang.BackColor = Color.White
        isEditMode = False
        txtKodeBarang.Focus()
    End Sub

    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        If String.IsNullOrWhiteSpace(txtKodeBarang.Text) Then
            MessageBox.Show("Kode Barang harus diisi!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If isEditMode Then
            Dim konfirmasi As DialogResult = MessageBox.Show("Apakah Anda yakin ingin mengupdate data barang ini?", "Konfirmasi Update", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If konfirmasi = DialogResult.No Then
                Return
            End If
            Dim query As String = $"UPDATE barang SET nama_barang='{txtNamaBarang.Text}', harga_beli={Val(txtHargaBeli.Text)}, harga_jual={Val(txtHargaJual.Text)}, stok={Val(txtStok.Text)} WHERE kode_barang='{txtKodeBarang.Text}'"
            If DatabaseModule.ExecuteNonQuery(query) Then
                MessageBox.Show("Data berhasil diupdate!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                LoadData()
                ClearForm()
            End If
        Else
            Dim query As String = $"SELECT * FROM barang WHERE kode_barang='{txtKodeBarang.Text}'"
            Dim dt As DataTable = DatabaseModule.ExecuteQuery(query)

            If dt.Rows.Count > 0 Then
                MessageBox.Show("Kode Barang sudah ada! Pilih dari tabel untuk mengedit.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            query = $"INSERT INTO barang (kode_barang, nama_barang, harga_beli, harga_jual, stok) VALUES ('{txtKodeBarang.Text}', '{txtNamaBarang.Text}', {Val(txtHargaBeli.Text)}, {Val(txtHargaJual.Text)}, {Val(txtStok.Text)})"
            If DatabaseModule.ExecuteNonQuery(query) Then
                MessageBox.Show("Data berhasil disimpan!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                LoadData()
                ClearForm()
            End If
        End If
    End Sub

    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        ClearForm()
    End Sub

    Private Sub btnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
        If String.IsNullOrWhiteSpace(txtKodeBarang.Text) Then
            MessageBox.Show("Pilih data yang akan dihapus!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim result As DialogResult = MessageBox.Show("Yakin ingin menghapus data ini?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If result = DialogResult.Yes Then
            Dim query As String = $"DELETE FROM barang WHERE kode_barang='{txtKodeBarang.Text}'"
            If DatabaseModule.ExecuteNonQuery(query) Then
                MessageBox.Show("Data berhasil dihapus!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                LoadData()
                ClearForm()
            End If
        End If
    End Sub

    Private Sub btnKeluar_Click(sender As Object, e As EventArgs) Handles btnKeluar.Click
        Me.Close()
    End Sub

    Private Sub btnCari_Click(sender As Object, e As EventArgs) Handles btnCari.Click
        If String.IsNullOrWhiteSpace(txtKodeBarang.Text) Then
            MessageBox.Show("Masukkan Kode Barang untuk mencari!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim query As String = $"SELECT * FROM barang WHERE kode_barang LIKE '%{txtKodeBarang.Text}%' OR nama_barang LIKE '%{txtKodeBarang.Text}%'"
        Dim dt As DataTable = DatabaseModule.ExecuteQuery(query)

        If dt.Rows.Count > 0 Then
            dgvBarang.DataSource = dt
        Else
            MessageBox.Show("Data tidak ditemukan!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub dgvBarang_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvBarang.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvBarang.Rows(e.RowIndex)
            txtKodeBarang.Text = row.Cells("Kode_Barang").Value.ToString()
            txtNamaBarang.Text = row.Cells("Nama_Barang").Value.ToString()
            txtHargaBeli.Text = row.Cells("Harga_Beli").Value.ToString()
            txtHargaJual.Text = row.Cells("Harga_Jual").Value.ToString()
            txtStok.Text = row.Cells("Stok").Value.ToString()
            txtKodeBarang.ReadOnly = True
            txtKodeBarang.BackColor = Color.LightGray
            isEditMode = True
        End If
    End Sub
End Class
