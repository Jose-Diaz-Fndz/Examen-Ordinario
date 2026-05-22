<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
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

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.AnbyDemara = New System.Windows.Forms.TextBox()
        Me.NicoleDemara = New System.Windows.Forms.TextBox()
        Me.Nekomiya = New System.Windows.Forms.Button()
        Me.BillyKid = New System.Windows.Forms.Button()
        Me.SrSeed = New System.Windows.Forms.Button()
        Me.OrphieAndMagus = New System.Windows.Forms.Button()
        Me.Trigger = New System.Windows.Forms.Button()
        Me.ManhattanCafe = New System.Windows.Forms.Label()
        Me.SBilly = New System.Windows.Forms.Label()
        Me.Tachibana = New System.Windows.Forms.Label()
        Me.Shiroko = New System.Windows.Forms.Label()
        Me.Promeia = New System.Windows.Forms.Label()
        Me.Belle = New System.Windows.Forms.Label()
        Me.Kokona = New System.Windows.Forms.Label()
        Me.Serika = New System.Windows.Forms.Label()
        Me.Hoshino = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'AnbyDemara
        '
        Me.AnbyDemara.Location = New System.Drawing.Point(247, 150)
        Me.AnbyDemara.Name = "AnbyDemara"
        Me.AnbyDemara.ReadOnly = True
        Me.AnbyDemara.Size = New System.Drawing.Size(100, 20)
        Me.AnbyDemara.TabIndex = 31
        Me.AnbyDemara.Text = "0"
        Me.AnbyDemara.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'NicoleDemara
        '
        Me.NicoleDemara.Location = New System.Drawing.Point(147, 68)
        Me.NicoleDemara.Name = "NicoleDemara"
        Me.NicoleDemara.Size = New System.Drawing.Size(100, 20)
        Me.NicoleDemara.TabIndex = 30
        Me.NicoleDemara.Text = "0"
        '
        'Nekomiya
        '
        Me.Nekomiya.Location = New System.Drawing.Point(362, 150)
        Me.Nekomiya.Name = "Nekomiya"
        Me.Nekomiya.Size = New System.Drawing.Size(75, 23)
        Me.Nekomiya.TabIndex = 29
        Me.Nekomiya.Text = "+1"
        Me.Nekomiya.UseVisualStyleBackColor = True
        '
        'BillyKid
        '
        Me.BillyKid.Location = New System.Drawing.Point(149, 150)
        Me.BillyKid.Name = "BillyKid"
        Me.BillyKid.Size = New System.Drawing.Size(75, 23)
        Me.BillyKid.TabIndex = 28
        Me.BillyKid.Text = "-1"
        Me.BillyKid.UseVisualStyleBackColor = True
        '
        'SrSeed
        '
        Me.SrSeed.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SrSeed.Location = New System.Drawing.Point(47, 360)
        Me.SrSeed.Name = "SrSeed"
        Me.SrSeed.Size = New System.Drawing.Size(112, 71)
        Me.SrSeed.TabIndex = 27
        Me.SrSeed.Text = "Calcular Total"
        Me.SrSeed.UseVisualStyleBackColor = True
        '
        'OrphieAndMagus
        '
        Me.OrphieAndMagus.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.OrphieAndMagus.Location = New System.Drawing.Point(47, 286)
        Me.OrphieAndMagus.Name = "OrphieAndMagus"
        Me.OrphieAndMagus.Size = New System.Drawing.Size(121, 32)
        Me.OrphieAndMagus.TabIndex = 26
        Me.OrphieAndMagus.Text = "Calcular IVA"
        Me.OrphieAndMagus.UseVisualStyleBackColor = True
        '
        'Trigger
        '
        Me.Trigger.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Trigger.Location = New System.Drawing.Point(47, 240)
        Me.Trigger.Name = "Trigger"
        Me.Trigger.Size = New System.Drawing.Size(143, 31)
        Me.Trigger.TabIndex = 25
        Me.Trigger.Text = "Calcular subtotal"
        Me.Trigger.UseVisualStyleBackColor = True
        '
        'ManhattanCafe
        '
        Me.ManhattanCafe.AutoSize = True
        Me.ManhattanCafe.Font = New System.Drawing.Font("Microsoft Sans Serif", 26.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ManhattanCafe.Location = New System.Drawing.Point(310, 385)
        Me.ManhattanCafe.Name = "ManhattanCafe"
        Me.ManhattanCafe.Size = New System.Drawing.Size(37, 39)
        Me.ManhattanCafe.TabIndex = 24
        Me.ManhattanCafe.Text = "0"
        '
        'SBilly
        '
        Me.SBilly.AutoSize = True
        Me.SBilly.Font = New System.Drawing.Font("Microsoft Sans Serif", 26.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SBilly.Location = New System.Drawing.Point(165, 385)
        Me.SBilly.Name = "SBilly"
        Me.SBilly.Size = New System.Drawing.Size(150, 39)
        Me.SBilly.TabIndex = 23
        Me.SBilly.Text = "Total : $"
        '
        'Tachibana
        '
        Me.Tachibana.AutoSize = True
        Me.Tachibana.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.25!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Tachibana.Location = New System.Drawing.Point(353, 282)
        Me.Tachibana.Name = "Tachibana"
        Me.Tachibana.Size = New System.Drawing.Size(29, 31)
        Me.Tachibana.TabIndex = 22
        Me.Tachibana.Text = "0"
        '
        'Shiroko
        '
        Me.Shiroko.AutoSize = True
        Me.Shiroko.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.25!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Shiroko.Location = New System.Drawing.Point(360, 235)
        Me.Shiroko.Name = "Shiroko"
        Me.Shiroko.Size = New System.Drawing.Size(29, 31)
        Me.Shiroko.TabIndex = 21
        Me.Shiroko.Text = "0"
        '
        'Promeia
        '
        Me.Promeia.AutoSize = True
        Me.Promeia.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.25!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Promeia.Location = New System.Drawing.Point(174, 282)
        Me.Promeia.Name = "Promeia"
        Me.Promeia.Size = New System.Drawing.Size(174, 31)
        Me.Promeia.TabIndex = 20
        Me.Promeia.Text = "IVA (16%) : $"
        '
        'Belle
        '
        Me.Belle.AutoSize = True
        Me.Belle.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.25!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Belle.Location = New System.Drawing.Point(196, 235)
        Me.Belle.Name = "Belle"
        Me.Belle.Size = New System.Drawing.Size(158, 31)
        Me.Belle.TabIndex = 19
        Me.Belle.Text = "Subtotal :  $"
        '
        'Kokona
        '
        Me.Kokona.AutoSize = True
        Me.Kokona.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Kokona.Location = New System.Drawing.Point(56, 150)
        Me.Kokona.Name = "Kokona"
        Me.Kokona.Size = New System.Drawing.Size(77, 20)
        Me.Kokona.TabIndex = 18
        Me.Kokona.Text = "Cantidad:"
        '
        'Serika
        '
        Me.Serika.AutoSize = True
        Me.Serika.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Serika.Location = New System.Drawing.Point(55, 66)
        Me.Serika.Name = "Serika"
        Me.Serika.Size = New System.Drawing.Size(86, 20)
        Me.Serika.TabIndex = 17
        Me.Serika.Text = "Precio:     $"
        '
        'Hoshino
        '
        Me.Hoshino.AutoSize = True
        Me.Hoshino.Font = New System.Drawing.Font("Arial Narrow", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Hoshino.Location = New System.Drawing.Point(102, 2)
        Me.Hoshino.Name = "Hoshino"
        Me.Hoshino.Size = New System.Drawing.Size(280, 37)
        Me.Hoshino.TabIndex = 16
        Me.Hoshino.Text = "Aplicación de Tienda"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(476, 450)
        Me.Controls.Add(Me.AnbyDemara)
        Me.Controls.Add(Me.NicoleDemara)
        Me.Controls.Add(Me.Nekomiya)
        Me.Controls.Add(Me.BillyKid)
        Me.Controls.Add(Me.SrSeed)
        Me.Controls.Add(Me.OrphieAndMagus)
        Me.Controls.Add(Me.Trigger)
        Me.Controls.Add(Me.ManhattanCafe)
        Me.Controls.Add(Me.SBilly)
        Me.Controls.Add(Me.Tachibana)
        Me.Controls.Add(Me.Shiroko)
        Me.Controls.Add(Me.Promeia)
        Me.Controls.Add(Me.Belle)
        Me.Controls.Add(Me.Kokona)
        Me.Controls.Add(Me.Serika)
        Me.Controls.Add(Me.Hoshino)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents AnbyDemara As TextBox
    Friend WithEvents NicoleDemara As TextBox
    Friend WithEvents Nekomiya As Button
    Friend WithEvents BillyKid As Button
    Friend WithEvents SrSeed As Button
    Friend WithEvents OrphieAndMagus As Button
    Friend WithEvents Trigger As Button
    Friend WithEvents ManhattanCafe As Label
    Friend WithEvents SBilly As Label
    Friend WithEvents Tachibana As Label
    Friend WithEvents Shiroko As Label
    Friend WithEvents Promeia As Label
    Friend WithEvents Belle As Label
    Friend WithEvents Kokona As Label
    Friend WithEvents Serika As Label
    Friend WithEvents Hoshino As Label
End Class
