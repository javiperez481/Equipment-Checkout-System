<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmCheckout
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
        Me.lstAvailableEquipment = New System.Windows.Forms.ListBox()
        Me.lstCart = New System.Windows.Forms.ListBox()
        Me.btnAddToCart = New System.Windows.Forms.Button()
        Me.btnGoToLogin = New System.Windows.Forms.Button()
        Me.btnCheckoutCart = New System.Windows.Forms.Button()
        Me.btnAdmin = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'lstAvailableEquipment
        '
        Me.lstAvailableEquipment.FormattingEnabled = True
        Me.lstAvailableEquipment.Location = New System.Drawing.Point(101, 74)
        Me.lstAvailableEquipment.Name = "lstAvailableEquipment"
        Me.lstAvailableEquipment.ScrollAlwaysVisible = True
        Me.lstAvailableEquipment.Size = New System.Drawing.Size(266, 212)
        Me.lstAvailableEquipment.Sorted = True
        Me.lstAvailableEquipment.TabIndex = 0
        '
        'lstCart
        '
        Me.lstCart.FormattingEnabled = True
        Me.lstCart.Location = New System.Drawing.Point(436, 74)
        Me.lstCart.Name = "lstCart"
        Me.lstCart.ScrollAlwaysVisible = True
        Me.lstCart.Size = New System.Drawing.Size(266, 212)
        Me.lstCart.Sorted = True
        Me.lstCart.TabIndex = 1
        '
        'btnAddToCart
        '
        Me.btnAddToCart.Location = New System.Drawing.Point(195, 307)
        Me.btnAddToCart.Name = "btnAddToCart"
        Me.btnAddToCart.Size = New System.Drawing.Size(75, 23)
        Me.btnAddToCart.TabIndex = 2
        Me.btnAddToCart.Text = "Add to Cart"
        Me.btnAddToCart.UseVisualStyleBackColor = True
        '
        'btnGoToLogin
        '
        Me.btnGoToLogin.Location = New System.Drawing.Point(185, 350)
        Me.btnGoToLogin.Name = "btnGoToLogin"
        Me.btnGoToLogin.Size = New System.Drawing.Size(96, 23)
        Me.btnGoToLogin.TabIndex = 3
        Me.btnGoToLogin.Text = "Return to Login"
        Me.btnGoToLogin.UseVisualStyleBackColor = True
        '
        'btnCheckoutCart
        '
        Me.btnCheckoutCart.Location = New System.Drawing.Point(532, 307)
        Me.btnCheckoutCart.Name = "btnCheckoutCart"
        Me.btnCheckoutCart.Size = New System.Drawing.Size(96, 23)
        Me.btnCheckoutCart.TabIndex = 4
        Me.btnCheckoutCart.Text = "Checkout Cart"
        Me.btnCheckoutCart.UseVisualStyleBackColor = True
        '
        'btnAdmin
        '
        Me.btnAdmin.Location = New System.Drawing.Point(541, 350)
        Me.btnAdmin.Name = "btnAdmin"
        Me.btnAdmin.Size = New System.Drawing.Size(75, 23)
        Me.btnAdmin.TabIndex = 5
        Me.btnAdmin.Text = "Admin"
        Me.btnAdmin.UseVisualStyleBackColor = True
        '
        'frmCheckout
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.btnAdmin)
        Me.Controls.Add(Me.btnCheckoutCart)
        Me.Controls.Add(Me.btnGoToLogin)
        Me.Controls.Add(Me.btnAddToCart)
        Me.Controls.Add(Me.lstCart)
        Me.Controls.Add(Me.lstAvailableEquipment)
        Me.Name = "frmCheckout"
        Me.Text = "Checkout Equipment"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents lstAvailableEquipment As ListBox
    Friend WithEvents lstCart As ListBox
    Friend WithEvents btnAddToCart As Button
    Friend WithEvents btnGoToLogin As Button
    Friend WithEvents btnCheckoutCart As Button
    Friend WithEvents btnAdmin As Button
End Class
