Imports System.Net.NetworkInformation

Public Class Form1

    ' Variable pour mémoriser l'état précédent de la connexion
    Dim wasConnected As Boolean = True

    ' Dernière fois où le bip a été joué
    Dim lastNotificationTime As DateTime = DateTime.MinValue

    ' Au chargement du formulaire
    Private Sub Form1_Load(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Load
        Timer1.Interval = 1000 ' Vérifie toutes les secondes
        Timer1.Start()
        UpdatePanel(IsInternetAvailable()) ' Met à jour le panel au démarrage
    End Sub

    ' À chaque tick du timer (toutes les secondes)
    Private Sub Timer1_Tick(ByVal sender As Object, ByVal e As EventArgs) Handles Timer1.Tick
        Dim isConnected As Boolean = IsInternetAvailable()

        ' Si la connexion revient après une coupure
        If Not wasConnected AndAlso isConnected Then
            ' On évite les bips trop rapprochés
            If DateTime.Now.Subtract(lastNotificationTime).TotalSeconds > 1 Then
                Console.Beep(2000, 500) ' Bip aigu
                lastNotificationTime = DateTime.Now
            End If
        End If

        ' Mise à jour visuelle du panel
        UpdatePanel(isConnected)

        ' On mémorise l'état actuel pour la prochaine vérification
        wasConnected = isConnected
    End Sub

    ' Quand l'utilisateur clique sur le bouton "Vérifier maintenant"
    Private Sub Button1_Click(ByVal sender As Object, ByVal e As EventArgs) Handles Button1.Click
        Dim isConnected As Boolean = IsInternetAvailable()
        UpdatePanel(isConnected)

        ' Bip différent selon l'état
        If isConnected Then
            Console.Beep(1500, 300) ' Bip doux si connecté
        Else
            Console.Beep(500, 300) ' Bip grave si déconnecté
        End If
    End Sub

    ' Fonction qui teste la connexion Internet via un ping
    Private Function IsInternetAvailable() As Boolean
        Try
            Dim ping As New Ping()
            Dim reply As PingReply = ping.Send("8.8.8.8", 1000) ' Serveur DNS de Google
            Return reply.Status = IPStatus.Success
        Catch
            Return False
        End Try
    End Function

    ' Met à jour la couleur du panel selon l'état de la connexion
    Private Sub UpdatePanel(ByVal isConnected As Boolean)
        If isConnected Then
            Panel1.BackColor = Color.Green ' Connecté
        Else
            Panel1.BackColor = Color.Red ' Déconnecté
        End If
    End Sub

    Private Sub Panel1_Paint(ByVal sender As System.Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles Panel1.Paint

    End Sub
End Class
' code a été co-écrit avec Microsoft Copilot