<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.FichierToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.NouveauToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.RendezvousToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ClientToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.OuvrirToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.RendezvousToolStripMenuItem1 = New System.Windows.Forms.ToolStripMenuItem()
        Me.ClientToolStripMenuItem1 = New System.Windows.Forms.ToolStripMenuItem()
        Me.Fermer = New System.Windows.Forms.ToolStripMenuItem()
        Me.EnregistrerToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.EnregistrerSousToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.exporter = New System.Windows.Forms.ToolStripMenuItem()
        Me.QuiterToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.AideToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.OpenFileDialog1 = New System.Windows.Forms.OpenFileDialog()
        Me.SaveFileDialog1 = New System.Windows.Forms.SaveFileDialog()
        Me.RendezVousPage = New System.Windows.Forms.TabPage()
        Me.SupSearch = New System.Windows.Forms.Button()
        Me.datesearch = New System.Windows.Forms.DateTimePicker()
        Me.SearchButton = New System.Windows.Forms.Button()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.RDV = New System.Windows.Forms.GroupBox()
        Me.PrintRdv = New System.Windows.Forms.Button()
        Me.PrintPreviewRdv = New System.Windows.Forms.Button()
        Me.RdvDel = New System.Windows.Forms.Button()
        Me.RdvEdit = New System.Windows.Forms.Button()
        Me.RdvNew = New System.Windows.Forms.Button()
        Me.RdvAjout = New System.Windows.Forms.Button()
        Me.RdvConfirmation = New System.Windows.Forms.CheckBox()
        Me.ComboBoxClient = New System.Windows.Forms.ComboBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.DatePickerRdv = New System.Windows.Forms.DateTimePicker()
        Me.RdvDate = New System.Windows.Forms.Label()
        Me.ListeRendezVous = New System.Windows.Forms.ListBox()
        Me.ClientPage = New System.Windows.Forms.TabPage()
        Me.Client = New System.Windows.Forms.GroupBox()
        Me.ClientDel = New System.Windows.Forms.Button()
        Me.ClientEdit = New System.Windows.Forms.Button()
        Me.ClientAjout = New System.Windows.Forms.Button()
        Me.ClientNew = New System.Windows.Forms.Button()
        Me.ClientTelLabel = New System.Windows.Forms.Label()
        Me.clientTel = New System.Windows.Forms.TextBox()
        Me.clientPrenom = New System.Windows.Forms.TextBox()
        Me.clientNom = New System.Windows.Forms.TextBox()
        Me.ClientPrenomLabel = New System.Windows.Forms.Label()
        Me.ClientNomLabel = New System.Windows.Forms.Label()
        Me.ListeClient = New System.Windows.Forms.ListBox()
        Me.AccueilPage = New System.Windows.Forms.TabPage()
        Me.TabControl1 = New System.Windows.Forms.TabControl()
        Me.PrintDocument1 = New System.Drawing.Printing.PrintDocument()
        Me.PrintPreviewDialog1 = New System.Windows.Forms.PrintPreviewDialog()
        Me.PrintDocument2 = New System.Drawing.Printing.PrintDocument()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.nbCli = New System.Windows.Forms.Label()
        Me.nbRdv = New System.Windows.Forms.Label()
        Me.RdvNow = New System.Windows.Forms.Label()
        Me.RdvConf = New System.Windows.Forms.Label()
        Me.MenuStrip1.SuspendLayout()
        Me.RendezVousPage.SuspendLayout()
        Me.RDV.SuspendLayout()
        Me.ClientPage.SuspendLayout()
        Me.Client.SuspendLayout()
        Me.AccueilPage.SuspendLayout()
        Me.TabControl1.SuspendLayout()
        Me.SuspendLayout()
        '
        'MenuStrip1
        '
        Me.MenuStrip1.BackColor = System.Drawing.SystemColors.ControlLight
        Me.MenuStrip1.Font = New System.Drawing.Font("Open Sans", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.FichierToolStripMenuItem, Me.AideToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Padding = New System.Windows.Forms.Padding(7, 2, 0, 2)
        Me.MenuStrip1.Size = New System.Drawing.Size(1066, 26)
        Me.MenuStrip1.TabIndex = 0
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'FichierToolStripMenuItem
        '
        Me.FichierToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.NouveauToolStripMenuItem, Me.OuvrirToolStripMenuItem, Me.Fermer, Me.EnregistrerToolStripMenuItem, Me.EnregistrerSousToolStripMenuItem, Me.exporter, Me.QuiterToolStripMenuItem})
        Me.FichierToolStripMenuItem.Name = "FichierToolStripMenuItem"
        Me.FichierToolStripMenuItem.Size = New System.Drawing.Size(59, 22)
        Me.FichierToolStripMenuItem.Text = "Fichier"
        '
        'NouveauToolStripMenuItem
        '
        Me.NouveauToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.RendezvousToolStripMenuItem, Me.ClientToolStripMenuItem})
        Me.NouveauToolStripMenuItem.Name = "NouveauToolStripMenuItem"
        Me.NouveauToolStripMenuItem.Size = New System.Drawing.Size(186, 22)
        Me.NouveauToolStripMenuItem.Text = "Nouveau"
        '
        'RendezvousToolStripMenuItem
        '
        Me.RendezvousToolStripMenuItem.Name = "RendezvousToolStripMenuItem"
        Me.RendezvousToolStripMenuItem.Size = New System.Drawing.Size(153, 22)
        Me.RendezvousToolStripMenuItem.Text = "Rendez-vous"
        '
        'ClientToolStripMenuItem
        '
        Me.ClientToolStripMenuItem.Name = "ClientToolStripMenuItem"
        Me.ClientToolStripMenuItem.Size = New System.Drawing.Size(153, 22)
        Me.ClientToolStripMenuItem.Text = "Client"
        '
        'OuvrirToolStripMenuItem
        '
        Me.OuvrirToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.RendezvousToolStripMenuItem1, Me.ClientToolStripMenuItem1})
        Me.OuvrirToolStripMenuItem.Name = "OuvrirToolStripMenuItem"
        Me.OuvrirToolStripMenuItem.Size = New System.Drawing.Size(186, 22)
        Me.OuvrirToolStripMenuItem.Text = "Ouvrir"
        '
        'RendezvousToolStripMenuItem1
        '
        Me.RendezvousToolStripMenuItem1.Name = "RendezvousToolStripMenuItem1"
        Me.RendezvousToolStripMenuItem1.Size = New System.Drawing.Size(153, 22)
        Me.RendezvousToolStripMenuItem1.Text = "Rendez-vous"
        '
        'ClientToolStripMenuItem1
        '
        Me.ClientToolStripMenuItem1.Name = "ClientToolStripMenuItem1"
        Me.ClientToolStripMenuItem1.Size = New System.Drawing.Size(153, 22)
        Me.ClientToolStripMenuItem1.Text = "Client"
        '
        'Fermer
        '
        Me.Fermer.Name = "Fermer"
        Me.Fermer.Size = New System.Drawing.Size(186, 22)
        Me.Fermer.Text = "Fermer les Fichiers"
        '
        'EnregistrerToolStripMenuItem
        '
        Me.EnregistrerToolStripMenuItem.Name = "EnregistrerToolStripMenuItem"
        Me.EnregistrerToolStripMenuItem.Size = New System.Drawing.Size(186, 22)
        Me.EnregistrerToolStripMenuItem.Text = "Enregistrer"
        '
        'EnregistrerSousToolStripMenuItem
        '
        Me.EnregistrerSousToolStripMenuItem.Name = "EnregistrerSousToolStripMenuItem"
        Me.EnregistrerSousToolStripMenuItem.Size = New System.Drawing.Size(186, 22)
        Me.EnregistrerSousToolStripMenuItem.Text = "Enregistrer Sous"
        '
        'exporter
        '
        Me.exporter.Name = "exporter"
        Me.exporter.Size = New System.Drawing.Size(186, 22)
        Me.exporter.Text = "Print/Export"
        '
        'QuiterToolStripMenuItem
        '
        Me.QuiterToolStripMenuItem.Name = "QuiterToolStripMenuItem"
        Me.QuiterToolStripMenuItem.Size = New System.Drawing.Size(186, 22)
        Me.QuiterToolStripMenuItem.Text = "Quiter"
        '
        'AideToolStripMenuItem
        '
        Me.AideToolStripMenuItem.Name = "AideToolStripMenuItem"
        Me.AideToolStripMenuItem.Size = New System.Drawing.Size(46, 22)
        Me.AideToolStripMenuItem.Text = "Aide"
        '
        'OpenFileDialog1
        '
        Me.OpenFileDialog1.FileName = "OpenFileDialog1"
        '
        'RendezVousPage
        '
        Me.RendezVousPage.AutoScroll = True
        Me.RendezVousPage.Controls.Add(Me.SupSearch)
        Me.RendezVousPage.Controls.Add(Me.datesearch)
        Me.RendezVousPage.Controls.Add(Me.SearchButton)
        Me.RendezVousPage.Controls.Add(Me.Label4)
        Me.RendezVousPage.Controls.Add(Me.RDV)
        Me.RendezVousPage.Controls.Add(Me.ListeRendezVous)
        Me.RendezVousPage.Location = New System.Drawing.Point(4, 27)
        Me.RendezVousPage.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.RendezVousPage.Name = "RendezVousPage"
        Me.RendezVousPage.Size = New System.Drawing.Size(1090, 405)
        Me.RendezVousPage.TabIndex = 2
        Me.RendezVousPage.Text = "Rendez-Vous"
        Me.RendezVousPage.UseVisualStyleBackColor = True
        '
        'SupSearch
        '
        Me.SupSearch.Location = New System.Drawing.Point(346, 10)
        Me.SupSearch.Name = "SupSearch"
        Me.SupSearch.Size = New System.Drawing.Size(80, 25)
        Me.SupSearch.TabIndex = 7
        Me.SupSearch.Text = "Effacer"
        Me.SupSearch.UseVisualStyleBackColor = True
        '
        'datesearch
        '
        Me.datesearch.CustomFormat = "yyyy-MM-dd"
        Me.datesearch.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.datesearch.Location = New System.Drawing.Point(77, 10)
        Me.datesearch.Name = "datesearch"
        Me.datesearch.Size = New System.Drawing.Size(177, 25)
        Me.datesearch.TabIndex = 6
        '
        'SearchButton
        '
        Me.SearchButton.Location = New System.Drawing.Point(260, 10)
        Me.SearchButton.Name = "SearchButton"
        Me.SearchButton.Size = New System.Drawing.Size(80, 25)
        Me.SearchButton.TabIndex = 5
        Me.SearchButton.Text = "Entrer"
        Me.SearchButton.UseVisualStyleBackColor = True
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(1, 10)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(43, 18)
        Me.Label4.TabIndex = 4
        Me.Label4.Text = "Filtrer"
        '
        'RDV
        '
        Me.RDV.Controls.Add(Me.PrintRdv)
        Me.RDV.Controls.Add(Me.PrintPreviewRdv)
        Me.RDV.Controls.Add(Me.RdvDel)
        Me.RDV.Controls.Add(Me.RdvEdit)
        Me.RDV.Controls.Add(Me.RdvNew)
        Me.RDV.Controls.Add(Me.RdvAjout)
        Me.RDV.Controls.Add(Me.RdvConfirmation)
        Me.RDV.Controls.Add(Me.ComboBoxClient)
        Me.RDV.Controls.Add(Me.Label1)
        Me.RDV.Controls.Add(Me.DatePickerRdv)
        Me.RDV.Controls.Add(Me.RdvDate)
        Me.RDV.Location = New System.Drawing.Point(543, 31)
        Me.RDV.Name = "RDV"
        Me.RDV.Size = New System.Drawing.Size(519, 355)
        Me.RDV.TabIndex = 1
        Me.RDV.TabStop = False
        Me.RDV.Text = "Rendez-Vous"
        '
        'PrintRdv
        '
        Me.PrintRdv.Location = New System.Drawing.Point(6, 128)
        Me.PrintRdv.Name = "PrintRdv"
        Me.PrintRdv.Size = New System.Drawing.Size(80, 25)
        Me.PrintRdv.TabIndex = 11
        Me.PrintRdv.Text = "Imprimer"
        Me.PrintRdv.UseVisualStyleBackColor = True
        '
        'PrintPreviewRdv
        '
        Me.PrintPreviewRdv.Location = New System.Drawing.Point(6, 168)
        Me.PrintPreviewRdv.Name = "PrintPreviewRdv"
        Me.PrintPreviewRdv.Size = New System.Drawing.Size(105, 25)
        Me.PrintPreviewRdv.TabIndex = 10
        Me.PrintPreviewRdv.Text = "Print Preview"
        Me.PrintPreviewRdv.UseVisualStyleBackColor = True
        '
        'RdvDel
        '
        Me.RdvDel.Location = New System.Drawing.Point(432, 168)
        Me.RdvDel.Name = "RdvDel"
        Me.RdvDel.Size = New System.Drawing.Size(80, 25)
        Me.RdvDel.TabIndex = 9
        Me.RdvDel.Text = "Supprimer"
        Me.RdvDel.UseVisualStyleBackColor = True
        '
        'RdvEdit
        '
        Me.RdvEdit.Location = New System.Drawing.Point(346, 168)
        Me.RdvEdit.Name = "RdvEdit"
        Me.RdvEdit.Size = New System.Drawing.Size(80, 25)
        Me.RdvEdit.TabIndex = 8
        Me.RdvEdit.Text = "Modifier"
        Me.RdvEdit.UseVisualStyleBackColor = True
        '
        'RdvNew
        '
        Me.RdvNew.Location = New System.Drawing.Point(346, 128)
        Me.RdvNew.Name = "RdvNew"
        Me.RdvNew.Size = New System.Drawing.Size(80, 25)
        Me.RdvNew.TabIndex = 7
        Me.RdvNew.Text = "Nouveau"
        Me.RdvNew.UseVisualStyleBackColor = True
        '
        'RdvAjout
        '
        Me.RdvAjout.Location = New System.Drawing.Point(432, 128)
        Me.RdvAjout.Name = "RdvAjout"
        Me.RdvAjout.Size = New System.Drawing.Size(80, 25)
        Me.RdvAjout.TabIndex = 6
        Me.RdvAjout.Text = "Ajouter"
        Me.RdvAjout.UseVisualStyleBackColor = True
        '
        'RdvConfirmation
        '
        Me.RdvConfirmation.AutoSize = True
        Me.RdvConfirmation.Location = New System.Drawing.Point(104, 94)
        Me.RdvConfirmation.Name = "RdvConfirmation"
        Me.RdvConfirmation.Size = New System.Drawing.Size(107, 22)
        Me.RdvConfirmation.TabIndex = 5
        Me.RdvConfirmation.Text = "Confirmation"
        Me.RdvConfirmation.UseVisualStyleBackColor = True
        '
        'ComboBoxClient
        '
        Me.ComboBoxClient.FormattingEnabled = True
        Me.ComboBoxClient.Location = New System.Drawing.Point(104, 58)
        Me.ComboBoxClient.Name = "ComboBoxClient"
        Me.ComboBoxClient.Size = New System.Drawing.Size(403, 26)
        Me.ComboBoxClient.TabIndex = 3
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(6, 61)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(42, 18)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "Client"
        '
        'DatePickerRdv
        '
        Me.DatePickerRdv.CustomFormat = "yyyy-MM-dd HH:mm"
        Me.DatePickerRdv.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.DatePickerRdv.Location = New System.Drawing.Point(104, 22)
        Me.DatePickerRdv.Name = "DatePickerRdv"
        Me.DatePickerRdv.ShowUpDown = True
        Me.DatePickerRdv.Size = New System.Drawing.Size(302, 25)
        Me.DatePickerRdv.TabIndex = 1
        '
        'RdvDate
        '
        Me.RdvDate.AutoSize = True
        Me.RdvDate.Location = New System.Drawing.Point(6, 27)
        Me.RdvDate.Name = "RdvDate"
        Me.RdvDate.Size = New System.Drawing.Size(65, 18)
        Me.RdvDate.TabIndex = 0
        Me.RdvDate.Text = "Créneaux"
        '
        'ListeRendezVous
        '
        Me.ListeRendezVous.FormattingEnabled = True
        Me.ListeRendezVous.ItemHeight = 18
        Me.ListeRendezVous.Location = New System.Drawing.Point(0, 40)
        Me.ListeRendezVous.Name = "ListeRendezVous"
        Me.ListeRendezVous.Size = New System.Drawing.Size(536, 346)
        Me.ListeRendezVous.TabIndex = 0
        '
        'ClientPage
        '
        Me.ClientPage.AutoScroll = True
        Me.ClientPage.Controls.Add(Me.Client)
        Me.ClientPage.Controls.Add(Me.ListeClient)
        Me.ClientPage.Location = New System.Drawing.Point(4, 27)
        Me.ClientPage.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.ClientPage.Name = "ClientPage"
        Me.ClientPage.Size = New System.Drawing.Size(1090, 405)
        Me.ClientPage.TabIndex = 1
        Me.ClientPage.Text = "Client"
        Me.ClientPage.UseVisualStyleBackColor = True
        '
        'Client
        '
        Me.Client.Controls.Add(Me.ClientDel)
        Me.Client.Controls.Add(Me.ClientEdit)
        Me.Client.Controls.Add(Me.ClientAjout)
        Me.Client.Controls.Add(Me.ClientNew)
        Me.Client.Controls.Add(Me.ClientTelLabel)
        Me.Client.Controls.Add(Me.clientTel)
        Me.Client.Controls.Add(Me.clientPrenom)
        Me.Client.Controls.Add(Me.clientNom)
        Me.Client.Controls.Add(Me.ClientPrenomLabel)
        Me.Client.Controls.Add(Me.ClientNomLabel)
        Me.Client.Location = New System.Drawing.Point(560, 4)
        Me.Client.Name = "Client"
        Me.Client.Size = New System.Drawing.Size(502, 382)
        Me.Client.TabIndex = 1
        Me.Client.TabStop = False
        Me.Client.Text = "Client"
        '
        'ClientDel
        '
        Me.ClientDel.Location = New System.Drawing.Point(374, 148)
        Me.ClientDel.Name = "ClientDel"
        Me.ClientDel.Size = New System.Drawing.Size(80, 25)
        Me.ClientDel.TabIndex = 9
        Me.ClientDel.Text = "Supprimer"
        Me.ClientDel.UseVisualStyleBackColor = True
        '
        'ClientEdit
        '
        Me.ClientEdit.Location = New System.Drawing.Point(288, 148)
        Me.ClientEdit.Name = "ClientEdit"
        Me.ClientEdit.Size = New System.Drawing.Size(80, 25)
        Me.ClientEdit.TabIndex = 8
        Me.ClientEdit.Text = "Modifier"
        Me.ClientEdit.UseVisualStyleBackColor = True
        '
        'ClientAjout
        '
        Me.ClientAjout.Location = New System.Drawing.Point(374, 117)
        Me.ClientAjout.Name = "ClientAjout"
        Me.ClientAjout.Size = New System.Drawing.Size(80, 25)
        Me.ClientAjout.TabIndex = 7
        Me.ClientAjout.Text = "Ajouter"
        Me.ClientAjout.UseVisualStyleBackColor = True
        '
        'ClientNew
        '
        Me.ClientNew.Location = New System.Drawing.Point(288, 117)
        Me.ClientNew.Name = "ClientNew"
        Me.ClientNew.Size = New System.Drawing.Size(80, 25)
        Me.ClientNew.TabIndex = 6
        Me.ClientNew.Text = "Nouveau"
        Me.ClientNew.UseVisualStyleBackColor = True
        '
        'ClientTelLabel
        '
        Me.ClientTelLabel.AutoSize = True
        Me.ClientTelLabel.Location = New System.Drawing.Point(8, 89)
        Me.ClientTelLabel.Name = "ClientTelLabel"
        Me.ClientTelLabel.Size = New System.Drawing.Size(71, 18)
        Me.ClientTelLabel.TabIndex = 5
        Me.ClientTelLabel.Text = "Télephone"
        '
        'clientTel
        '
        Me.clientTel.Location = New System.Drawing.Point(85, 86)
        Me.clientTel.Name = "clientTel"
        Me.clientTel.Size = New System.Drawing.Size(369, 25)
        Me.clientTel.TabIndex = 4
        '
        'clientPrenom
        '
        Me.clientPrenom.Location = New System.Drawing.Point(85, 54)
        Me.clientPrenom.Name = "clientPrenom"
        Me.clientPrenom.Size = New System.Drawing.Size(369, 25)
        Me.clientPrenom.TabIndex = 3
        '
        'clientNom
        '
        Me.clientNom.Location = New System.Drawing.Point(85, 22)
        Me.clientNom.Name = "clientNom"
        Me.clientNom.Size = New System.Drawing.Size(369, 25)
        Me.clientNom.TabIndex = 2
        '
        'ClientPrenomLabel
        '
        Me.ClientPrenomLabel.AutoSize = True
        Me.ClientPrenomLabel.Location = New System.Drawing.Point(7, 57)
        Me.ClientPrenomLabel.Name = "ClientPrenomLabel"
        Me.ClientPrenomLabel.Size = New System.Drawing.Size(62, 18)
        Me.ClientPrenomLabel.TabIndex = 1
        Me.ClientPrenomLabel.Text = "Prénoms"
        '
        'ClientNomLabel
        '
        Me.ClientNomLabel.AutoSize = True
        Me.ClientNomLabel.Location = New System.Drawing.Point(7, 25)
        Me.ClientNomLabel.Name = "ClientNomLabel"
        Me.ClientNomLabel.Size = New System.Drawing.Size(38, 18)
        Me.ClientNomLabel.TabIndex = 0
        Me.ClientNomLabel.Text = "Nom"
        '
        'ListeClient
        '
        Me.ListeClient.FormattingEnabled = True
        Me.ListeClient.ItemHeight = 18
        Me.ListeClient.Location = New System.Drawing.Point(9, 4)
        Me.ListeClient.Name = "ListeClient"
        Me.ListeClient.Size = New System.Drawing.Size(545, 382)
        Me.ListeClient.TabIndex = 0
        '
        'AccueilPage
        '
        Me.AccueilPage.AutoScroll = True
        Me.AccueilPage.Controls.Add(Me.RdvConf)
        Me.AccueilPage.Controls.Add(Me.RdvNow)
        Me.AccueilPage.Controls.Add(Me.nbRdv)
        Me.AccueilPage.Controls.Add(Me.nbCli)
        Me.AccueilPage.Controls.Add(Me.Label8)
        Me.AccueilPage.Controls.Add(Me.Label7)
        Me.AccueilPage.Controls.Add(Me.Label6)
        Me.AccueilPage.Controls.Add(Me.Label5)
        Me.AccueilPage.Controls.Add(Me.Label3)
        Me.AccueilPage.Controls.Add(Me.Label2)
        Me.AccueilPage.Location = New System.Drawing.Point(4, 27)
        Me.AccueilPage.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.AccueilPage.Name = "AccueilPage"
        Me.AccueilPage.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.AccueilPage.Size = New System.Drawing.Size(1090, 405)
        Me.AccueilPage.TabIndex = 0
        Me.AccueilPage.Text = "Accueil"
        Me.AccueilPage.UseVisualStyleBackColor = True
        '
        'TabControl1
        '
        Me.TabControl1.Controls.Add(Me.AccueilPage)
        Me.TabControl1.Controls.Add(Me.ClientPage)
        Me.TabControl1.Controls.Add(Me.RendezVousPage)
        Me.TabControl1.Location = New System.Drawing.Point(0, 27)
        Me.TabControl1.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(1098, 436)
        Me.TabControl1.TabIndex = 1
        '
        'PrintDocument1
        '
        '
        'PrintPreviewDialog1
        '
        Me.PrintPreviewDialog1.AutoScrollMargin = New System.Drawing.Size(0, 0)
        Me.PrintPreviewDialog1.AutoScrollMinSize = New System.Drawing.Size(0, 0)
        Me.PrintPreviewDialog1.ClientSize = New System.Drawing.Size(400, 300)
        Me.PrintPreviewDialog1.Enabled = True
        Me.PrintPreviewDialog1.Icon = CType(resources.GetObject("PrintPreviewDialog1.Icon"), System.Drawing.Icon)
        Me.PrintPreviewDialog1.Name = "PrintPreviewDialog1"
        Me.PrintPreviewDialog1.Visible = False
        '
        'PrintDocument2
        '
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Open Sans", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(8, 47)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(651, 43)
        Me.Label2.TabIndex = 0
        Me.Label2.Text = "Application de Gestion des Rendez-vous"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Open Sans Semibold", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(11, 115)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(757, 28)
        Me.Label3.TabIndex = 1
        Me.Label3.Text = "Gérez facilement vos clients et vos rendez-vous depuis une seule interface."
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Open Sans Semibold", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.Maroon
        Me.Label5.Location = New System.Drawing.Point(11, 178)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(73, 26)
        Me.Label5.TabIndex = 2
        Me.Label5.Text = "Clients"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Open Sans Semibold", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.Color.Maroon
        Me.Label6.Location = New System.Drawing.Point(242, 178)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(128, 26)
        Me.Label6.TabIndex = 3
        Me.Label6.Text = "Rendez-vous"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Open Sans Semibold", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.ForeColor = System.Drawing.Color.OliveDrab
        Me.Label7.Location = New System.Drawing.Point(527, 178)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(120, 26)
        Me.Label7.TabIndex = 4
        Me.Label7.Text = "Aujourd'hui"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Open Sans Semibold", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.ForeColor = System.Drawing.Color.OliveDrab
        Me.Label8.Location = New System.Drawing.Point(813, 178)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(106, 26)
        Me.Label8.TabIndex = 5
        Me.Label8.Text = "Confirmés"
        '
        'nbCli
        '
        Me.nbCli.AutoSize = True
        Me.nbCli.Font = New System.Drawing.Font("Open Sans Semibold", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.nbCli.Location = New System.Drawing.Point(90, 178)
        Me.nbCli.Name = "nbCli"
        Me.nbCli.Size = New System.Drawing.Size(72, 26)
        Me.nbCli.TabIndex = 6
        Me.nbCli.Text = "Label9"
        '
        'nbRdv
        '
        Me.nbRdv.AutoSize = True
        Me.nbRdv.Font = New System.Drawing.Font("Open Sans Semibold", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.nbRdv.Location = New System.Drawing.Point(376, 178)
        Me.nbRdv.Name = "nbRdv"
        Me.nbRdv.Size = New System.Drawing.Size(83, 26)
        Me.nbRdv.TabIndex = 7
        Me.nbRdv.Text = "Label10"
        '
        'RdvNow
        '
        Me.RdvNow.AutoSize = True
        Me.RdvNow.Font = New System.Drawing.Font("Open Sans Semibold", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RdvNow.Location = New System.Drawing.Point(653, 178)
        Me.RdvNow.Name = "RdvNow"
        Me.RdvNow.Size = New System.Drawing.Size(83, 26)
        Me.RdvNow.TabIndex = 8
        Me.RdvNow.Text = "Label11"
        '
        'RdvConf
        '
        Me.RdvConf.AutoSize = True
        Me.RdvConf.Font = New System.Drawing.Font("Open Sans Semibold", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RdvConf.Location = New System.Drawing.Point(925, 178)
        Me.RdvConf.Name = "RdvConf"
        Me.RdvConf.Size = New System.Drawing.Size(83, 26)
        Me.RdvConf.TabIndex = 9
        Me.RdvConf.Text = "Label12"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 18.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1066, 476)
        Me.Controls.Add(Me.TabControl1)
        Me.Controls.Add(Me.MenuStrip1)
        Me.Font = New System.Drawing.Font("Open Sans", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.MainMenuStrip = Me.MenuStrip1
        Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Name = "Form1"
        Me.Text = "Prise de Rendez-vous"
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.RendezVousPage.ResumeLayout(False)
        Me.RendezVousPage.PerformLayout()
        Me.RDV.ResumeLayout(False)
        Me.RDV.PerformLayout()
        Me.ClientPage.ResumeLayout(False)
        Me.Client.ResumeLayout(False)
        Me.Client.PerformLayout()
        Me.AccueilPage.ResumeLayout(False)
        Me.AccueilPage.PerformLayout()
        Me.TabControl1.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents FichierToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents NouveauToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents RendezvousToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ClientToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents OuvrirToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents EnregistrerToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents EnregistrerSousToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents QuiterToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents AideToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents OpenFileDialog1 As OpenFileDialog
    Friend WithEvents SaveFileDialog1 As SaveFileDialog
    Friend WithEvents RendezVousPage As TabPage
    Friend WithEvents SearchButton As Button
    Friend WithEvents Label4 As Label
    Friend WithEvents RDV As GroupBox
    Friend WithEvents PrintRdv As Button
    Friend WithEvents PrintPreviewRdv As Button
    Friend WithEvents RdvDel As Button
    Friend WithEvents RdvEdit As Button
    Friend WithEvents RdvNew As Button
    Friend WithEvents RdvAjout As Button
    Friend WithEvents RdvConfirmation As CheckBox
    Friend WithEvents ComboBoxClient As ComboBox
    Friend WithEvents Label1 As Label
    Friend WithEvents DatePickerRdv As DateTimePicker
    Friend WithEvents RdvDate As Label
    Friend WithEvents ListeRendezVous As ListBox
    Friend WithEvents ClientPage As TabPage
    Friend WithEvents Client As GroupBox
    Friend WithEvents ClientDel As Button
    Friend WithEvents ClientEdit As Button
    Friend WithEvents ClientAjout As Button
    Friend WithEvents ClientNew As Button
    Friend WithEvents ClientTelLabel As Label
    Friend WithEvents clientTel As TextBox
    Friend WithEvents clientPrenom As TextBox
    Friend WithEvents clientNom As TextBox
    Friend WithEvents ClientPrenomLabel As Label
    Friend WithEvents ClientNomLabel As Label
    Friend WithEvents ListeClient As ListBox
    Friend WithEvents AccueilPage As TabPage
    Friend WithEvents TabControl1 As TabControl
    Friend WithEvents RendezvousToolStripMenuItem1 As ToolStripMenuItem
    Friend WithEvents ClientToolStripMenuItem1 As ToolStripMenuItem
    Friend WithEvents PrintDocument1 As Printing.PrintDocument
    Friend WithEvents PrintPreviewDialog1 As PrintPreviewDialog
    Friend WithEvents exporter As ToolStripMenuItem
    Friend WithEvents PrintDocument2 As Printing.PrintDocument
    Friend WithEvents datesearch As DateTimePicker
    Friend WithEvents SupSearch As Button
    Friend WithEvents Fermer As ToolStripMenuItem
    Friend WithEvents Label8 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents RdvConf As Label
    Friend WithEvents RdvNow As Label
    Friend WithEvents nbRdv As Label
    Friend WithEvents nbCli As Label
End Class
