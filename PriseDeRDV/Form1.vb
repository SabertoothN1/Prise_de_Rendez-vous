Imports System.IO
Imports System.Linq

Public Class Form1
    Dim cheminFichierClient As String
    Dim cheminFichierClienTmp As String
    Dim cheminFichierRdv As String
    Dim cheminFichierRdvTmp As String
    Dim FichierOuvert As Boolean = False
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ChargerDonnees()
        AfficherClients()
        ChargerComboClients()
        AfficherRdv()
        MiseAjourAcc()
    End Sub
    Private Sub AfficherClients()
        ListeClient.DataSource = Nothing
        ListeClient.DataSource = listeClients
    End Sub
    Private Sub AfficherRdv()
        ListeRendezVous.DataSource = Nothing
        ListeRendezVous.DataSource = listeRDVs
    End Sub
    Private Sub ChargerComboClients()
        ComboBoxClient.DataSource = Nothing
        ComboBoxClient.DataSource = listeClients
    End Sub
    Private Sub ChargerDonnees()
        Dim basePath As String = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData)
        Dim appPath As String = Path.Combine(basePath, "PriseDeRDV")
        Dim dataPath As String = Path.Combine(appPath, "data")
        Dim tmpPath As String = Path.Combine(dataPath, "tmp")
        Directory.CreateDirectory(tmpPath)
        cheminFichierClient = Path.Combine(dataPath, "Clients.txt")
        cheminFichierClienTmp = Path.Combine(tmpPath, "Clients.txt")
        cheminFichierRdv = Path.Combine(dataPath, "Rdvs.txt")
        cheminFichierRdvTmp = Path.Combine(tmpPath, "Rdvs.txt")

        If Not File.Exists(cheminFichierClient) Then
            File.Create(cheminFichierClient).Close()
        End If
        If Not File.Exists(cheminFichierRdv) Then
            File.Create(cheminFichierRdv).Close()
        End If
        Dim lignes() As String = File.ReadAllLines(cheminFichierClient)
        Dim lignesRdv() As String = File.ReadAllLines(cheminFichierRdv)
        For Each ligne As String In lignes
            If ligne.Trim() <> "" Then
                Dim champs() As String = ligne.Split(";"c)
                Dim cli As New Client With {
                    .ClientID = Integer.Parse(champs(0)),
                    .Nom = champs(1),
                    .Prenoms = champs(2),
                    .Telephone = champs(3)
                }
                listeClients.Add(cli)
            End If
        Next
        listeRDVs.Clear()
        For Each ligne As String In lignesRdv
            If ligne.Trim() <> "" Then
                Dim champs() As String = ligne.Split(";"c)
                Dim rendezV As New Rdv With {
                        .RdvID = Integer.Parse(champs(0)),
                        .Creneaux = DateTime.ParseExact(champs(1), "yyyy-MM-dd HH:mm", System.Globalization.CultureInfo.InvariantCulture),
                        .ClientID = Integer.Parse(champs(2)),
                        .Confirmation = Boolean.Parse(champs(3))
                    }
                listeRDVs.Add(rendezV)
            End If
        Next
    End Sub

    Private Sub MiseAjourAcc()
        Me.nbCli.Text = listeClients.Count

        Me.nbRdv.Text = listeRDVs.Count

        Dim today As Date = Date.Today

        Dim rdvAujourdhui = listeRDVs.Where(Function(r) r.Creneaux.Date = today).Count()
        Me.RdvNow.Text = rdvAujourdhui

        Dim rdvConfirmes = listeRDVs.Where(Function(r) r.Confirmation).Count()
        Me.RdvConf.Text = rdvConfirmes

    End Sub
    Private Sub QuiterToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles QuiterToolStripMenuItem.Click
        Dim result As DialogResult
        result = MsgBox("Les modifications apportées risquent de disparaître. Voulez-vous enregistrer d'abord ?", MsgBoxStyle.YesNo)
        If result = DialogResult.Yes Then
            SaveData()
            End
        ElseIf result = DialogResult.No Then
            End
        End If
    End Sub
    Private Sub AideToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AideToolStripMenuItem.Click
        MsgBox("Ceci est une application de prise de Rendez-vous. Vous pouvez créer, modifier, supprimer des clients dans la fenêtre Client; et Vous pouvez également créer, modifier, supprimer, exporter en format PDF, imprimer des rendez-vous dans la fenêtre rendez-vous.")
    End Sub
    Private Sub ClientToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ClientToolStripMenuItem.Click
        Text = ""
        Me.clientNom.Text = Text
        Me.clientPrenom.Text = Text
        Me.clientTel.Text = Text
    End Sub

    Private Sub ClientNew_Click(sender As Object, e As EventArgs) Handles ClientNew.Click
        Text = ""
        Me.clientNom.Text = Text
        Me.clientPrenom.Text = Text
        Me.clientTel.Text = Text
    End Sub

    Private Sub ClientAjout_Click(sender As Object, e As EventArgs) Handles ClientAjout.Click
        If FichierOuvert Then
            MsgBox("Un fichier est ouvert, Vous ne pouvez rien modifier !!!")
            Exit Sub
        End If
        Dim length As Integer = listeClients.Count()
        Dim Id As Integer
        Dim nom As String = Me.clientNom.Text
        Dim prenom As String = Me.clientPrenom.Text
        Dim telephone As String = Me.clientTel.Text
        If listeClients.Count = 0 Then
            Id = 1
        Else
            Id = listeClients.Max(Function(c) c.ClientID) + 1
        End If
        Dim cli As New Client With {
            .ClientID = Id,
            .Nom = nom,
            .Prenoms = prenom,
            .Telephone = telephone
        }
        listeClients.Add(cli)
        SauvegardeClientTmp()
        ChargerComboClients()
        AfficherClients()
        MiseAjourAcc()
    End Sub

    Private Sub ListeClient_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ListeClient.SelectedIndexChanged
        If Me.ListeClient.SelectedIndex = -1 Then Exit Sub
        Dim Selection As Client = CType(Me.ListeClient.SelectedItem, Client)
        clientNom.Text = Selection.Nom
        clientPrenom.Text = Selection.Prenoms
        clientTel.Text = Selection.Telephone
    End Sub

    Private Sub ClientEdit_Click(sender As Object, e As EventArgs) Handles ClientEdit.Click
        If FichierOuvert Then
            MsgBox("Un fichier est ouvert, Vous ne pouvez rien modifier !!!")
            Exit Sub
        End If
        If Me.ListeClient.SelectedIndex = -1 Then
            MsgBox("Veuillez sélectionner un client")
            Exit Sub
        End If
        Dim client As Client = CType(Me.ListeClient.SelectedItem, Client)
        client.Nom = clientNom.Text
        client.Prenoms = clientPrenom.Text
        client.Telephone = clientTel.Text
        SauvegardeClientTmp()
        ChargerComboClients()
        AfficherClients()
        MiseAjourAcc()
    End Sub

    Private Sub ClientDel_Click(sender As Object, e As EventArgs) Handles ClientDel.Click
        If FichierOuvert Then
            MsgBox("Un fichier est ouvert, Vous ne pouvez rien modifier !!!")
            Exit Sub
        End If
        If Me.ListeClient.SelectedIndex = -1 Then
            MsgBox("Veuillez sélectionner un client")
            Exit Sub
        End If
        Dim result As DialogResult
        result = MsgBox("Voulez-vous vraiment supprimer ce client ?", MsgBoxStyle.YesNo)
        If result = DialogResult.Yes Then
            listeClients.Remove(Me.ListeClient.SelectedItem)
            SauvegardeClientTmp()
            ChargerComboClients()
            AfficherClients()
            MiseAjourAcc()
            MsgBox("Client supprimé avec Succes)")
        ElseIf result = DialogResult.No Then
            MsgBox("Suppression annulée")
        End If
    End Sub
    Private Sub SauvegardeClientTmp()
        If FichierOuvert Then
            MsgBox("Un fichier est ouvert, Vous ne pouvez rien modifier !!!")
            Exit Sub
        End If
        If Not File.Exists(cheminFichierClienTmp) Then
            File.Create(cheminFichierClienTmp).Close()
        End If
        Using tmp As New StreamWriter(cheminFichierClienTmp)
            tmp.Write("")
            For Each clientF As Client In listeClients
                Dim clientfile As String = clientF.ClientID.ToString() & ";" & clientF.Nom & ";" & clientF.Prenoms & ";" & clientF.Telephone
                tmp.WriteLine(clientfile)
            Next
        End Using
    End Sub
    Private Sub SaveData()
        If FichierOuvert Then
            MsgBox("Un fichier est ouvert, Vous ne pouvez rien modifier !!!")
            Exit Sub
        End If
        If Not File.Exists(cheminFichierClienTmp) Then
            File.Create(cheminFichierClienTmp).Close()
        End If
        If File.Exists(cheminFichierClienTmp) Then
            File.WriteAllLines(cheminFichierClient, File.ReadAllLines(cheminFichierClienTmp))
        End If

        If Not File.Exists(cheminFichierRdvTmp) Then
            File.Create(cheminFichierRdvTmp).Close()
        End If
        If File.Exists(cheminFichierRdvTmp) Then
            File.WriteAllLines(cheminFichierRdv, File.ReadAllLines(cheminFichierRdvTmp))
        End If
    End Sub
    Private Sub EnregistrerToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles EnregistrerToolStripMenuItem.Click
        If FichierOuvert Then
            MsgBox("Un fichier est ouvert, Vous ne pouvez rien modifier !!!")
            Exit Sub
        End If
        SaveData()
    End Sub

    Private Sub EnregistrerSousToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles EnregistrerSousToolStripMenuItem.Click
        If FichierOuvert Then
            MsgBox("Un fichier est ouvert, Vous ne pouvez rien modifier !!!")
            Exit Sub
        End If
        SaveData()
        SaveFileDialog1.Filter = "Fichiers TXT (*.txt)|*.txt"
        SaveFileDialog1.Title = "Enregistrer sous"

        If SaveFileDialog1.ShowDialog() <> DialogResult.OK Then Exit Sub

        Dim chemin As String = SaveFileDialog1.FileName

        If TabControl1.SelectedTab Is ClientPage Then
            File.WriteAllLines(chemin, File.ReadAllLines(cheminFichierClienTmp))
        ElseIf TabControl1.SelectedTab Is RendezVousPage Then
            File.WriteAllLines(chemin, File.ReadAllLines(cheminFichierRdvTmp))
        End If
    End Sub

    Private Sub RdvAjout_Click(sender As Object, e As EventArgs) Handles RdvAjout.Click
        If FichierOuvert Then
            MsgBox("Un fichier est ouvert, Vous ne pouvez rien modifier !!!")
            Exit Sub
        End If
        Dim length As Integer = listeRDVs.Count()
        Dim Id As Integer
        If listeRDVs.Count = 0 Then
            Id = 1
        Else
            Id = listeRDVs.Max(Function(c) c.RdvID) + 1
        End If
        If ComboBoxClient.SelectedIndex = -1 Then
            MessageBox.Show("Veuillez choisir un client")
            Exit Sub
        End If
        If listeRDVs.Any(Function(r) r.Creneaux = DatePickerRdv.Value) Then
            MessageBox.Show("Ce créneau est déjà pris")
            Exit Sub
        End If
        Dim SelectedClient As Client = CType(Me.ComboBoxClient.SelectedItem, Client)
        Dim rendezV As New Rdv With {
            .RdvID = Id,
            .Creneaux = DatePickerRdv.Value,
            .ClientID = Integer.Parse(SelectedClient.ClientID),
            .Confirmation = RdvConfirmation.Checked
        }
        listeRDVs.Add(rendezV)
        SauvegardeRdv()
        AfficherRdv()
        MiseAjourAcc()
    End Sub
    Private Sub SauvegardeRdv()
        If FichierOuvert Then
            MsgBox("Un fichier est ouvert, Vous ne pouvez rien modifier !!!")
            Exit Sub
        End If
        If Not File.Exists(cheminFichierRdvTmp) Then
            File.Create(cheminFichierRdvTmp).Close()
        End If
        Using tmp As New StreamWriter(cheminFichierRdvTmp)
            tmp.Write("")
            For Each rdv As Rdv In listeRDVs
                Dim rdvfile As String = $"{rdv.RdvID};{rdv.Creneaux:yyyy-MM-dd HH:mm};{rdv.ClientID};{rdv.Confirmation}"
                tmp.WriteLine(rdvfile)
            Next
        End Using
    End Sub
    Private Sub ListeRendezVous_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ListeRendezVous.SelectedIndexChanged
        If Me.ListeRendezVous.SelectedIndex = -1 Then Exit Sub
        Dim Selection As Rdv = CType(Me.ListeRendezVous.SelectedItem, Rdv)
        Dim client = listeClients.FirstOrDefault(Function(c) c.ClientID = Selection.ClientID)
        Me.DatePickerRdv.Value = Selection.Creneaux
        Me.ComboBoxClient.SelectedItem = client
        Me.RdvConfirmation.Checked = Selection.Confirmation
    End Sub
    Private Sub RdvEdit_Click(sender As Object, e As EventArgs) Handles RdvEdit.Click
        If FichierOuvert Then
            MsgBox("Un fichier est ouvert, Vous ne pouvez rien modifier !!!")
            Exit Sub
        End If
        If Me.ListeRendezVous.SelectedIndex = -1 Then
            MsgBox("Veuillez sélectionner un rendez-vous")
            Exit Sub
        End If
        Dim Selection As Rdv = CType(Me.ListeRendezVous.SelectedItem, Rdv)
        Dim SelectedClient As Client = CType(Me.ComboBoxClient.SelectedItem, Client)
        Selection.Creneaux = DatePickerRdv.Value
        Selection.ClientID = Integer.Parse(SelectedClient.ClientID)
        Selection.Confirmation = RdvConfirmation.Checked
        SauvegardeRdv()
        AfficherRdv()
        MiseAjourAcc()
    End Sub

    Private Sub RdvDel_Click(sender As Object, e As EventArgs) Handles RdvDel.Click
        If FichierOuvert Then
            MsgBox("Un fichier est ouvert, Vous ne pouvez rien modifier !!!")
            Exit Sub
        End If
        If Me.ListeClient.SelectedIndex = -1 Then
            MsgBox("Veuillez sélectionner un client")
            Exit Sub
        End If
        Dim result As DialogResult
        result = MsgBox("Voulez-vous vraiment supprimer ce rendez-vous ?", MsgBoxStyle.YesNo)
        If result = DialogResult.Yes Then
            listeRDVs.Remove(Me.ListeRendezVous.SelectedItem)
            SauvegardeRdv()
            AfficherRdv()
            MiseAjourAcc()
            MsgBox("Rendez-vous supprimé avec Succes)")
        ElseIf result = DialogResult.No Then
            MsgBox("Suppression annulée")
        End If
    End Sub

    Private Sub RdvNew_Click(sender As Object, e As EventArgs) Handles RdvNew.Click
        Me.ListeClient.SelectedIndex = -1
    End Sub

    Private Sub PrintRdv_Click(sender As Object, e As EventArgs) Handles PrintRdv.Click
        If Me.ListeRendezVous.SelectedIndex = -1 Then
            MsgBox("Veuillez sélectionner un rendez-vous")
            Exit Sub
        End If
        PrintDocument1.Print()
    End Sub
    Private Sub PrintDocument1_PrintPage(sender As Object, e As Printing.PrintPageEventArgs) Handles PrintDocument1.PrintPage
        Dim Selection As Rdv = CType(Me.ListeRendezVous.SelectedItem, Rdv)
        Dim client = listeClients.FirstOrDefault(Function(c) c.ClientID = Selection.ClientID)
        Dim clientText As String
        If client IsNot Nothing Then
            clientText = $"Client : {client.Nom} {client.Prenoms}"
        Else
            clientText = "Client : Inconnu"
        End If
        Dim d As String = $"Date : {Selection.Creneaux:yyyy-MM-dd HH:mm}"
        Dim cli As String = $"Client : {client}"
        e.Graphics.DrawString(d, Me.Font, Brushes.Black, 100, 100)
        e.Graphics.DrawString(cli, Me.Font, Brushes.Black, 100, 150)
    End Sub

    Private Sub PrintPreviewRdv_Click(sender As Object, e As EventArgs) Handles PrintPreviewRdv.Click
        PrintPreviewDialog1.Document = PrintDocument1
        PrintPreviewDialog1.WindowState = FormWindowState.Maximized
        PrintPreviewDialog1.ShowDialog()
    End Sub

    Private Sub exporter_Click(sender As Object, e As EventArgs) Handles exporter.Click
        PrintDocument2.Print()
    End Sub
    Private Sub PrintDocument2_PrintPage(sender As Object, e As Printing.PrintPageEventArgs) Handles PrintDocument2.PrintPage
        If TabControl1.SelectedTab Is ClientPage Then
            Dim y As Integer = 100
            e.Graphics.DrawString("Nom", Me.Font, Brushes.Black, 100, y)
            e.Graphics.DrawString("Prénoms", Me.Font, Brushes.Black, 250, y)
            e.Graphics.DrawString("Téléphone", Me.Font, Brushes.Black, 650, y)
            For Each c As Client In listeClients
                y += 50
                e.Graphics.DrawString(c.Nom, Me.Font, Brushes.Black, 100, y)
                e.Graphics.DrawString(c.Prenoms, Me.Font, Brushes.Black, 250, y)
                e.Graphics.DrawString(c.Telephone, Me.Font, Brushes.Black, 650, y)
            Next
        ElseIf TabControl1.SelectedTab Is RendezVousPage Then
            Dim y As Integer = 100
            e.Graphics.DrawString("Créneaux", Me.Font, Brushes.Black, 100, y)
            e.Graphics.DrawString("Client", Me.Font, Brushes.Black, 250, y)
            e.Graphics.DrawString("Confirmé", Me.Font, Brushes.Black, 650, y)
            For Each r As Rdv In listeRDVs
                y += 50
                Dim client = listeClients.FirstOrDefault(Function(c) c.ClientID = r.ClientID)
                Dim d As String = $"{r.Creneaux:yyyy-MM-dd HH:mm}"
                Dim cli As String = $"{client}"
                Dim conf As String
                If r.Confirmation Then
                    conf = "Oui"
                Else
                    conf = "Non"
                End If
                e.Graphics.DrawString(d, Me.Font, Brushes.Black, 100, y)
                e.Graphics.DrawString(cli, Me.Font, Brushes.Black, 250, y)
                e.Graphics.DrawString(conf, Me.Font, Brushes.Black, 650, y)
            Next
        End If
    End Sub

    Private Sub SearchButton_Click(sender As Object, e As EventArgs) Handles SearchButton.Click
        Dim search As Date = Me.datesearch.Value.Date
        Dim searchResults As New List(Of Rdv)
        searchResults.Clear()
        For Each r As Rdv In listeRDVs
            Dim d = r.Creneaux.Date
            If d = search Then
                searchResults.Add(r)
            End If
        Next
        ListeRendezVous.DataSource = Nothing
        ListeRendezVous.DataSource = searchResults
    End Sub

    Private Sub SupSearch_Click(sender As Object, e As EventArgs) Handles SupSearch.Click
        ListeRendezVous.DataSource = Nothing
        ListeRendezVous.DataSource = listeRDVs
    End Sub

    Private Sub RendezvousToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles RendezvousToolStripMenuItem1.Click
        Dim listeRDVsTemp As New List(Of Rdv)
        FichierOuvert = True
        If OpenFileDialog1.ShowDialog = DialogResult.OK Then
            Dim cheminFile As String = OpenFileDialog1.FileName
            Dim lignesRdv() As String = File.ReadAllLines(cheminFile)
            For Each ligne As String In lignesRdv
                If ligne.Trim() <> "" Then
                    Dim champs() As String = ligne.Split(";"c)
                    Dim rendezV As New Rdv With {
                        .RdvID = Integer.Parse(champs(0)),
                        .Creneaux = DateTime.ParseExact(champs(1), "yyyy-MM-dd HH:mm", System.Globalization.CultureInfo.InvariantCulture),
                        .ClientID = Integer.Parse(champs(2)),
                        .Confirmation = Boolean.Parse(champs(3))
                    }
                    listeRDVsTemp.Add(rendezV)
                End If
            Next
            ListeRendezVous.DataSource = Nothing
            ListeRendezVous.DataSource = listeRDVsTemp
        End If
    End Sub

    Private Sub ClientToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles ClientToolStripMenuItem1.Click
        Dim listeClientsTemp As New List(Of Client)
        FichierOuvert = True
        If OpenFileDialog1.ShowDialog = DialogResult.OK Then
            Dim cheminFile As String = OpenFileDialog1.FileName
            Dim lignes() As String = File.ReadAllLines(cheminFile)
            For Each ligne As String In lignes
                If ligne.Trim() <> "" Then
                    Dim champs() As String = ligne.Split(";"c)
                    Dim cli As New Client With {
                    .ClientID = Integer.Parse(champs(0)),
                    .Nom = champs(1),
                    .Prenoms = champs(2),
                    .Telephone = champs(3)
                }
                    listeClientsTemp.Add(cli)
                End If
            Next
            ListeClient.DataSource = Nothing
            ListeClient.DataSource = listeClientsTemp
        End If

    End Sub

    Private Sub Fermer_Click(sender As Object, e As EventArgs) Handles Fermer.Click
        FichierOuvert = False
        ChargerDonnees()
        AfficherClients()
        ChargerComboClients()
        AfficherRdv()
    End Sub

End Class
