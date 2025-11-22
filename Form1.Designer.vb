<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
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
        Me.lbl1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.num1 = New System.Windows.Forms.TextBox()
        Me.res = New System.Windows.Forms.Button()
        Me.div = New System.Windows.Forms.Button()
        Me.moins = New System.Windows.Forms.Button()
        Me.plus = New System.Windows.Forms.Button()
        Me.multiple = New System.Windows.Forms.Button()
        Me.reset = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.resultat = New System.Windows.Forms.TextBox()
        Me.num2 = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'lbl1
        '
        Me.lbl1.AutoSize = True
        Me.lbl1.BackColor = System.Drawing.SystemColors.ActiveBorder
        Me.lbl1.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl1.Location = New System.Drawing.Point(97, 96)
        Me.lbl1.Name = "lbl1"
        Me.lbl1.Size = New System.Drawing.Size(108, 29)
        Me.lbl1.TabIndex = 0
        Me.lbl1.Text = "numéro1"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.SystemColors.ControlDark
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(97, 179)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(108, 29)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "numéro2"
        '
        'num1
        '
        Me.num1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.num1.Location = New System.Drawing.Point(211, 95)
        Me.num1.Name = "num1"
        Me.num1.Size = New System.Drawing.Size(238, 30)
        Me.num1.TabIndex = 2
        '
        'res
        '
        Me.res.BackColor = System.Drawing.Color.Blue
        Me.res.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.res.Location = New System.Drawing.Point(211, 349)
        Me.res.Name = "res"
        Me.res.Size = New System.Drawing.Size(75, 30)
        Me.res.TabIndex = 3
        Me.res.Text = "="
        Me.res.UseVisualStyleBackColor = False
        '
        'div
        '
        Me.div.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.div.Location = New System.Drawing.Point(592, 214)
        Me.div.Name = "div"
        Me.div.Size = New System.Drawing.Size(52, 42)
        Me.div.TabIndex = 4
        Me.div.Text = "/"
        Me.div.UseVisualStyleBackColor = True
        '
        'moins
        '
        Me.moins.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.moins.ForeColor = System.Drawing.Color.Black
        Me.moins.Location = New System.Drawing.Point(592, 143)
        Me.moins.Name = "moins"
        Me.moins.Size = New System.Drawing.Size(52, 42)
        Me.moins.TabIndex = 5
        Me.moins.Text = "-"
        Me.moins.UseVisualStyleBackColor = True
        '
        'plus
        '
        Me.plus.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.plus.Location = New System.Drawing.Point(489, 143)
        Me.plus.Name = "plus"
        Me.plus.Size = New System.Drawing.Size(54, 42)
        Me.plus.TabIndex = 6
        Me.plus.Text = "+"
        Me.plus.UseVisualStyleBackColor = True
        '
        'multiple
        '
        Me.multiple.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.multiple.Location = New System.Drawing.Point(489, 214)
        Me.multiple.Name = "multiple"
        Me.multiple.Size = New System.Drawing.Size(54, 42)
        Me.multiple.TabIndex = 7
        Me.multiple.Text = "*"
        Me.multiple.UseVisualStyleBackColor = True
        '
        'reset
        '
        Me.reset.BackColor = System.Drawing.Color.Red
        Me.reset.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.reset.Location = New System.Drawing.Point(359, 346)
        Me.reset.Name = "reset"
        Me.reset.Size = New System.Drawing.Size(90, 33)
        Me.reset.TabIndex = 8
        Me.reset.Text = "reset"
        Me.reset.UseVisualStyleBackColor = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.SystemColors.ControlDark
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.2!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Coral
        Me.Label1.Location = New System.Drawing.Point(326, 9)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(170, 32)
        Me.Label1.TabIndex = 9
        Me.Label1.Text = "calculatrice"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.SystemColors.ControlDark
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(99, 258)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(91, 29)
        Me.Label3.TabIndex = 10
        Me.Label3.Text = "résultat"
        '
        'resultat
        '
        Me.resultat.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.resultat.Location = New System.Drawing.Point(211, 258)
        Me.resultat.Name = "resultat"
        Me.resultat.Size = New System.Drawing.Size(238, 30)
        Me.resultat.TabIndex = 11
        '
        'num2
        '
        Me.num2.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.num2.Location = New System.Drawing.Point(211, 178)
        Me.num2.Name = "num2"
        Me.num2.Size = New System.Drawing.Size(238, 30)
        Me.num2.TabIndex = 12
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(681, 45)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(0, 16)
        Me.Label4.TabIndex = 13
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(881, 485)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.num2)
        Me.Controls.Add(Me.resultat)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.reset)
        Me.Controls.Add(Me.multiple)
        Me.Controls.Add(Me.plus)
        Me.Controls.Add(Me.moins)
        Me.Controls.Add(Me.div)
        Me.Controls.Add(Me.res)
        Me.Controls.Add(Me.num1)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.lbl1)
        Me.Name = "Form1"
        Me.Text = "S"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lbl1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents num1 As TextBox
    Friend WithEvents res As Button
    Friend WithEvents div As Button
    Friend WithEvents moins As Button
    Friend WithEvents plus As Button
    Friend WithEvents multiple As Button
    Friend WithEvents reset As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents resultat As TextBox
    Friend WithEvents num2 As TextBox
    Friend WithEvents Label4 As Label
End Class
