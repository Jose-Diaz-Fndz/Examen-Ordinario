Public Class Form1
    Dim TetoFirst As Double
    Dim TetoCount As Double
    Dim TetoTotal As Double
    Dim TetoIva As Double
    Dim KasaneTeto As Double
    Private Sub Nekomiya_Click(sender As Object, e As EventArgs) Handles Nekomiya.Click
        AnbyDemara.Text += 1
    End Sub

    Private Sub BillyKid_Click(sender As Object, e As EventArgs) Handles BillyKid.Click
        AnbyDemara.Text -= 1
    End Sub

    Private Sub Trigger_Click(sender As Object, e As EventArgs) Handles Trigger.Click
        TetoFirst = Val(NicoleDemara.Text)
        TetoCount = Val(AnbyDemara.Text)
        TetoTotal = TetoFirst * TetoCount
        Shiroko.Text = TetoTotal.ToString()
    End Sub

    Private Sub OrphieAndMagus_Click(sender As Object, e As EventArgs) Handles OrphieAndMagus.Click
        TetoIva = TetoTotal * 0.16
        Tachibana.Text = TetoIva.ToString()
    End Sub

    Private Sub SrSeed_Click(sender As Object, e As EventArgs) Handles SrSeed.Click
        KasaneTeto = TetoTotal + TetoIva
        ManhattanCafe.Text = KasaneTeto.ToString()
    End Sub
End Class

