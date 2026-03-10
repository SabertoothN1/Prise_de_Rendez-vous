Public Class Client
    Public Property ClientID As Integer
    Public Property Nom As String
    Public Property Prenoms As String
    Public Property Telephone As String
    Public Overrides Function ToString() As String
        Return Nom & " " & Prenoms & " - " & Telephone
    End Function
End Class
