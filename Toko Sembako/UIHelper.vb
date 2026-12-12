Imports System.Windows.Forms
Imports System.Drawing
Imports System.Drawing.Drawing2D

Public Module UIHelper
    Public Sub StyleButtonPrimary(btn As Button)
        btn.FlatStyle = FlatStyle.Flat
        btn.FlatAppearance.BorderSize = 0
        btn.BackColor = Color.CornflowerBlue
        btn.ForeColor = Color.White
        btn.Cursor = Cursors.Hand
        btn.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        MakeRounded(btn, 10)
    End Sub

    Public Sub StyleButtonDanger(btn As Button)
        btn.FlatStyle = FlatStyle.Flat
        btn.FlatAppearance.BorderSize = 0
        btn.BackColor = Color.Crimson
        btn.ForeColor = Color.White
        btn.Cursor = Cursors.Hand
        btn.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        MakeRounded(btn, 10)
    End Sub

    Public Sub StyleButtonSecondary(btn As Button)
        btn.FlatStyle = FlatStyle.Flat
        btn.FlatAppearance.BorderSize = 0
        btn.BackColor = Color.Gray
        btn.ForeColor = Color.White
        btn.Cursor = Cursors.Hand
        btn.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        MakeRounded(btn, 10)
    End Sub

    Public Sub StyleSidebarButton(btn As Button)
        btn.FlatStyle = FlatStyle.Flat
        btn.FlatAppearance.BorderSize = 0
        btn.BackColor = Color.CornflowerBlue
        btn.ForeColor = Color.White
        btn.Cursor = Cursors.Hand
        btn.Font = New Font("Segoe UI", 13, FontStyle.Bold)
        btn.TextAlign = ContentAlignment.MiddleLeft
        btn.Padding = New Padding(20, 0, 0, 0)
        AddHandler btn.MouseEnter, AddressOf SidebarButton_MouseEnter
        AddHandler btn.MouseLeave, AddressOf SidebarButton_MouseLeave
        MakeRounded(btn, 15)
    End Sub

    Private Sub SidebarButton_MouseEnter(sender As Object, e As EventArgs)
        Dim btn As Button = CType(sender, Button)
        btn.BackColor = Color.RoyalBlue
    End Sub

    Private Sub SidebarButton_MouseLeave(sender As Object, e As EventArgs)
        Dim btn As Button = CType(sender, Button)
        If btn.Tag IsNot Nothing AndAlso btn.Tag.ToString() = "active" Then
            btn.BackColor = Color.RoyalBlue
        Else
            btn.BackColor = Color.CornflowerBlue
        End If
    End Sub

    Public Sub StyleDataGridView(dgv As DataGridView)
        dgv.BackgroundColor = Color.White
        dgv.BorderStyle = BorderStyle.None
        dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
        dgv.DefaultCellStyle.SelectionBackColor = Color.LightSkyBlue
        dgv.DefaultCellStyle.SelectionForeColor = Color.Black
        dgv.DefaultCellStyle.BackColor = Color.White
        dgv.DefaultCellStyle.Font = New Font("Segoe UI", 10)
        
        dgv.EnableHeadersVisualStyles = False
        dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
        dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.CornflowerBlue
        dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        dgv.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        dgv.ColumnHeadersHeight = 35
        dgv.RowTemplate.Height = 30
        dgv.AllowUserToResizeRows = False
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    End Sub

    Public Sub StyleInputs(parent As Control)
        For Each ctrl As Control In parent.Controls
            If TypeOf ctrl Is TextBox Then
                Dim txt As TextBox = CType(ctrl, TextBox)
                txt.BorderStyle = BorderStyle.FixedSingle
                txt.Font = New Font("Segoe UI", 11)
            ElseIf TypeOf ctrl Is DateTimePicker Then
                Dim dtp As DateTimePicker = CType(ctrl, DateTimePicker)
                dtp.Font = New Font("Segoe UI", 11)
            ElseIf TypeOf ctrl Is Label Then
                Dim lbl As Label = CType(ctrl, Label)
                lbl.Font = New Font("Segoe UI", 10, FontStyle.Bold)
                lbl.ForeColor = Color.DarkSlateGray
            End If
            
            If ctrl.Controls.Count > 0 Then
                StyleInputs(ctrl)
            End If
        Next
    End Sub

    Public Sub MakeRounded(ctrl As Control, radius As Integer)
        AddHandler ctrl.Resize, Sub(sender, e) UpdateRegion(ctrl, radius)
        UpdateRegion(ctrl, radius)
    End Sub

    Private Sub UpdateRegion(ctrl As Control, radius As Integer)
        Dim path As New GraphicsPath()
        path.StartFigure()
        path.AddArc(0, 0, radius, radius, 180, 90)
        path.AddArc(ctrl.Width - radius, 0, radius, radius, 270, 90)
        path.AddArc(ctrl.Width - radius, ctrl.Height - radius, radius, radius, 0, 90)
        path.AddArc(0, ctrl.Height - radius, radius, radius, 90, 90)
        path.CloseFigure()
        ctrl.Region = New Region(path)
    End Sub
End Module
