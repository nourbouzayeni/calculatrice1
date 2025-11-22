Public Class Form1
    Dim a As Double
    Dim b As Double
    Dim s As Double
    Dim op As String = ""
    Dim ch As String = ""

    Private Sub plus_Click(sender As Object, e As EventArgs) Handles plus.Click
        If Double.TryParse(num1.Text, a) Then
            op = "+"
        Else
            MsgBox("Introduire une valeur valide")
        End If
    End Sub

    Private Sub moins_Click(sender As Object, e As EventArgs) Handles moins.Click
        If Double.TryParse(num1.Text, a) Then
            op = "-"

        Else
            MsgBox("Introduire une valeur valide")
        End If
    End Sub

    Private Sub multiple_Click(sender As Object, e As EventArgs) Handles multiple.Click
        If Double.TryParse(num1.Text, a) Then
            op = "*"

        Else
            MsgBox("Introduire une valeur valide")
        End If
    End Sub

    Private Sub div_Click(sender As Object, e As EventArgs) Handles div.Click
        If Double.TryParse(num1.Text, a) Then
            op = "/"

        Else
            MsgBox("Introduire une valeur valide")
        End If
    End Sub

    Private Sub res_Click(sender As Object, e As EventArgs) Handles res.Click
        If Double.TryParse(num2.Text, b) Then
            Select Case op
                Case "+"
                    s = a + b
                    ch = num1.Text & "+" & num2.Text & "=" & s

                Case "-"
                    s = a - b
                    ch = num1.Text & "-" & num2.Text & "=" & s
                Case "*"
                    s = a * b
                    ch = num1.Text & "*" & num2.Text & "=" & s
                Case "/"
                    If b = 0 Then
                        MsgBox("Erreur : division par zéro")
                        Exit Sub
                    End If
                    s = a / b
                    ch = num1.Text & "/" & num2.Text & "=" & s
                Case Else
                    MsgBox("Aucun opérateur choisi")
                    Exit Sub
            End Select


            op = ""
        Else
            MsgBox("Introduire une valeur valide")
        End If
        resultat.Text = ch
    End Sub

    Private Sub reset_Click(sender As Object, e As EventArgs) Handles reset.Click
        num1.Text = ""
        num2.Text = ""
        resultat.Text = ""


    End Sub

    Private Sub resultat_TextChanged(sender As Object, e As EventArgs) Handles resultat.TextChanged

    End Sub

    Private Sub res_MouseEnter(sender As Object, e As EventArgs) Handles res.MouseEnter
        res.BackColor = Color.RoyalBlue
        Cursor = Cursors.Hand

    End Sub
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Label4.Text = Date.Today.ToLongDateString()
        Me.Text = "Calculatrice - " & Date.Today.ToString("dd/MM/yyyy")
        Me.BackColor = Color.LightGray
        Dim boutonsOps() As Button = {plus, moins, multiple, div}
        For Each btn As Button In boutonsOps
            btn.BackColor = Color.Orange
            btn.ForeColor = Color.White
            btn.Font = New Font("Arial", 10, FontStyle.Bold)
        Next
        res.BackColor = Color.Blue
        res.ForeColor = Color.White
        res.Font = New Font("Arial", 10, FontStyle.Bold)

        reset.BackColor = Color.Red
        reset.ForeColor = Color.White
        reset.Font = New Font("Arial", 10, FontStyle.Bold)
    End Sub


    Private Sub res_MouseLeave(sender As Object, e As EventArgs) Handles res.MouseLeave
        res.BackColor = Color.Blue
    End Sub




    Private Sub reset_MouseLeave(sender As Object, e As EventArgs) Handles reset.MouseLeave
        reset.BackColor = Color.Red

    End Sub

    Private Sub reset_MouseEnter(sender As Object, e As EventArgs) Handles reset.MouseEnter
        reset.BackColor = Color.RosyBrown
        Cursor = Cursors.Hand
    End Sub
End Class
