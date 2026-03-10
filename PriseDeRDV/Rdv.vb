Public Class Rdv
    Public Property RdvID As Integer
    Public Property Creneaux As DateTime
    Public Property ClientID As Integer
    Public Property Confirmation As Boolean

    Public Overrides Function ToString() As String
        Dim client = listeClients.FirstOrDefault(Function(c) c.ClientID = ClientID)
        Dim nom As String
        If client IsNot Nothing Then
            nom = client.Nom & " " & client.Prenoms
        Else
            nom = "Client inconnu"
        End If
        Return $"{Creneaux:dd/MM/yyyy HH:mm} - {nom} - Confirmé: {Confirmation}"
    End Function

End Class
