<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Admin
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.pnlEmployee = New System.Windows.Forms.Panel()
        Me.lblAddEmployee = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.lblEmpName = New System.Windows.Forms.Label()
        Me.txtEmpEmail = New System.Windows.Forms.TextBox()
        Me.txtEmpID = New System.Windows.Forms.TextBox()
        Me.txtEmpName = New System.Windows.Forms.TextBox()
        Me.btnAddEmployee = New System.Windows.Forms.Button()
        Me.btnRemoveEmployee = New System.Windows.Forms.Button()
        Me.lblEmployeeID = New System.Windows.Forms.Label()
        Me.btnReturnToCheckout = New System.Windows.Forms.Button()
        Me.lblEquipmentID = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtEquipmentID = New System.Windows.Forms.TextBox()
        Me.txtEquipmentName = New System.Windows.Forms.TextBox()
        Me.btnAddEquipment = New System.Windows.Forms.Button()
        Me.btnRemoveEquipment = New System.Windows.Forms.Button()
        Me.lblEquipmentName = New System.Windows.Forms.Label()
        Me.pnlEquipment = New System.Windows.Forms.Panel()
        Me.pnlEmployee.SuspendLayout()
        Me.pnlEquipment.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlEmployee
        '
        Me.pnlEmployee.BackColor = System.Drawing.SystemColors.ControlLight
        Me.pnlEmployee.Controls.Add(Me.lblEmployeeID)
        Me.pnlEmployee.Controls.Add(Me.btnRemoveEmployee)
        Me.pnlEmployee.Controls.Add(Me.btnAddEmployee)
        Me.pnlEmployee.Controls.Add(Me.txtEmpName)
        Me.pnlEmployee.Controls.Add(Me.txtEmpID)
        Me.pnlEmployee.Controls.Add(Me.txtEmpEmail)
        Me.pnlEmployee.Controls.Add(Me.lblEmpName)
        Me.pnlEmployee.Controls.Add(Me.Label2)
        Me.pnlEmployee.Controls.Add(Me.lblAddEmployee)
        Me.pnlEmployee.Location = New System.Drawing.Point(101, 77)
        Me.pnlEmployee.Name = "pnlEmployee"
        Me.pnlEmployee.Size = New System.Drawing.Size(241, 267)
        Me.pnlEmployee.TabIndex = 0
        '
        'lblAddEmployee
        '
        Me.lblAddEmployee.AutoSize = True
        Me.lblAddEmployee.Location = New System.Drawing.Point(37, 41)
        Me.lblAddEmployee.Name = "lblAddEmployee"
        Me.lblAddEmployee.Size = New System.Drawing.Size(35, 13)
        Me.lblAddEmployee.TabIndex = 1
        Me.lblAddEmployee.Text = "Email:"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(37, 91)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(0, 13)
        Me.Label2.TabIndex = 2
        '
        'lblEmpName
        '
        Me.lblEmpName.AutoSize = True
        Me.lblEmpName.Location = New System.Drawing.Point(37, 145)
        Me.lblEmpName.Name = "lblEmpName"
        Me.lblEmpName.Size = New System.Drawing.Size(38, 13)
        Me.lblEmpName.TabIndex = 3
        Me.lblEmpName.Text = "Name:"
        '
        'txtEmpEmail
        '
        Me.txtEmpEmail.Location = New System.Drawing.Point(131, 33)
        Me.txtEmpEmail.Name = "txtEmpEmail"
        Me.txtEmpEmail.Size = New System.Drawing.Size(100, 20)
        Me.txtEmpEmail.TabIndex = 4
        '
        'txtEmpID
        '
        Me.txtEmpID.Location = New System.Drawing.Point(131, 88)
        Me.txtEmpID.Name = "txtEmpID"
        Me.txtEmpID.Size = New System.Drawing.Size(100, 20)
        Me.txtEmpID.TabIndex = 5
        '
        'txtEmpName
        '
        Me.txtEmpName.Location = New System.Drawing.Point(131, 145)
        Me.txtEmpName.Name = "txtEmpName"
        Me.txtEmpName.Size = New System.Drawing.Size(100, 20)
        Me.txtEmpName.TabIndex = 6
        '
        'btnAddEmployee
        '
        Me.btnAddEmployee.Location = New System.Drawing.Point(50, 193)
        Me.btnAddEmployee.Name = "btnAddEmployee"
        Me.btnAddEmployee.Size = New System.Drawing.Size(75, 39)
        Me.btnAddEmployee.TabIndex = 7
        Me.btnAddEmployee.Text = "Add Employee"
        Me.btnAddEmployee.UseVisualStyleBackColor = True
        '
        'btnRemoveEmployee
        '
        Me.btnRemoveEmployee.Location = New System.Drawing.Point(131, 193)
        Me.btnRemoveEmployee.Name = "btnRemoveEmployee"
        Me.btnRemoveEmployee.Size = New System.Drawing.Size(75, 39)
        Me.btnRemoveEmployee.TabIndex = 8
        Me.btnRemoveEmployee.Text = "Remove Employee"
        Me.btnRemoveEmployee.UseVisualStyleBackColor = True
        '
        'lblEmployeeID
        '
        Me.lblEmployeeID.AutoSize = True
        Me.lblEmployeeID.Location = New System.Drawing.Point(37, 91)
        Me.lblEmployeeID.Name = "lblEmployeeID"
        Me.lblEmployeeID.Size = New System.Drawing.Size(70, 13)
        Me.lblEmployeeID.TabIndex = 9
        Me.lblEmployeeID.Text = "Employee ID:"
        '
        'btnReturnToCheckout
        '
        Me.btnReturnToCheckout.Location = New System.Drawing.Point(329, 395)
        Me.btnReturnToCheckout.Name = "btnReturnToCheckout"
        Me.btnReturnToCheckout.Size = New System.Drawing.Size(115, 23)
        Me.btnReturnToCheckout.TabIndex = 2
        Me.btnReturnToCheckout.Text = "Return to Checkout"
        Me.btnReturnToCheckout.UseVisualStyleBackColor = True
        '
        'lblEquipmentID
        '
        Me.lblEquipmentID.AutoSize = True
        Me.lblEquipmentID.Location = New System.Drawing.Point(28, 63)
        Me.lblEquipmentID.Name = "lblEquipmentID"
        Me.lblEquipmentID.Size = New System.Drawing.Size(74, 13)
        Me.lblEquipmentID.TabIndex = 1
        Me.lblEquipmentID.Text = "Equipment ID:"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(37, 91)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(0, 13)
        Me.Label4.TabIndex = 2
        '
        'txtEquipmentID
        '
        Me.txtEquipmentID.Location = New System.Drawing.Point(122, 60)
        Me.txtEquipmentID.Name = "txtEquipmentID"
        Me.txtEquipmentID.Size = New System.Drawing.Size(100, 20)
        Me.txtEquipmentID.TabIndex = 4
        '
        'txtEquipmentName
        '
        Me.txtEquipmentName.Location = New System.Drawing.Point(122, 107)
        Me.txtEquipmentName.Name = "txtEquipmentName"
        Me.txtEquipmentName.Size = New System.Drawing.Size(100, 20)
        Me.txtEquipmentName.TabIndex = 5
        '
        'btnAddEquipment
        '
        Me.btnAddEquipment.Location = New System.Drawing.Point(44, 173)
        Me.btnAddEquipment.Name = "btnAddEquipment"
        Me.btnAddEquipment.Size = New System.Drawing.Size(75, 39)
        Me.btnAddEquipment.TabIndex = 7
        Me.btnAddEquipment.Text = "Add Equipment"
        Me.btnAddEquipment.UseVisualStyleBackColor = True
        '
        'btnRemoveEquipment
        '
        Me.btnRemoveEquipment.Location = New System.Drawing.Point(131, 173)
        Me.btnRemoveEquipment.Name = "btnRemoveEquipment"
        Me.btnRemoveEquipment.Size = New System.Drawing.Size(75, 39)
        Me.btnRemoveEquipment.TabIndex = 8
        Me.btnRemoveEquipment.Text = "Remove Equipment"
        Me.btnRemoveEquipment.UseVisualStyleBackColor = True
        '
        'lblEquipmentName
        '
        Me.lblEquipmentName.AutoSize = True
        Me.lblEquipmentName.Location = New System.Drawing.Point(28, 110)
        Me.lblEquipmentName.Name = "lblEquipmentName"
        Me.lblEquipmentName.Size = New System.Drawing.Size(91, 13)
        Me.lblEquipmentName.TabIndex = 9
        Me.lblEquipmentName.Text = "Equipment Name:"
        '
        'pnlEquipment
        '
        Me.pnlEquipment.BackColor = System.Drawing.SystemColors.ControlLight
        Me.pnlEquipment.Controls.Add(Me.lblEquipmentName)
        Me.pnlEquipment.Controls.Add(Me.btnRemoveEquipment)
        Me.pnlEquipment.Controls.Add(Me.btnAddEquipment)
        Me.pnlEquipment.Controls.Add(Me.txtEquipmentName)
        Me.pnlEquipment.Controls.Add(Me.txtEquipmentID)
        Me.pnlEquipment.Controls.Add(Me.Label4)
        Me.pnlEquipment.Controls.Add(Me.lblEquipmentID)
        Me.pnlEquipment.Location = New System.Drawing.Point(427, 77)
        Me.pnlEquipment.Name = "pnlEquipment"
        Me.pnlEquipment.Size = New System.Drawing.Size(241, 267)
        Me.pnlEquipment.TabIndex = 1
        '
        'Admin
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.btnReturnToCheckout)
        Me.Controls.Add(Me.pnlEquipment)
        Me.Controls.Add(Me.pnlEmployee)
        Me.Name = "Admin"
        Me.Text = "Admin"
        Me.pnlEmployee.ResumeLayout(False)
        Me.pnlEmployee.PerformLayout()
        Me.pnlEquipment.ResumeLayout(False)
        Me.pnlEquipment.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pnlEmployee As Panel
    Friend WithEvents txtEmpName As TextBox
    Friend WithEvents txtEmpID As TextBox
    Friend WithEvents txtEmpEmail As TextBox
    Friend WithEvents lblEmpName As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents lblAddEmployee As Label
    Friend WithEvents btnRemoveEmployee As Button
    Friend WithEvents btnAddEmployee As Button
    Friend WithEvents lblEmployeeID As Label
    Friend WithEvents btnReturnToCheckout As Button
    Friend WithEvents lblEquipmentID As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents txtEquipmentID As TextBox
    Friend WithEvents txtEquipmentName As TextBox
    Friend WithEvents btnAddEquipment As Button
    Friend WithEvents btnRemoveEquipment As Button
    Friend WithEvents lblEquipmentName As Label
    Friend WithEvents pnlEquipment As Panel
End Class
