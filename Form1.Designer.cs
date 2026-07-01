namespace ExcelToSql
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            tabMain = new TabControl();
            tabAccessToSql = new TabPage();
            txtStatus = new TextBox();
            lblStatus = new Label();
            lblConnectionState = new Label();
            btnCheckDuplicates = new Button();
            btnSendAccessTable = new Button();
            btnTestSavedConnection = new Button();
            cboSavedServers = new ComboBox();
            lblSavedServers = new Label();
            cboAccessTable = new ComboBox();
            lblAccessTable = new Label();
            cboIdVettura = new ComboBox();
            lblIdVettura = new Label();
            txtModelloVettura = new TextBox();
            lblModelloVettura = new Label();
            chkSendRelatedPoints = new CheckBox();
            btnLoadAccess = new Button();
            txtAccessPath = new TextBox();
            lblAccessPath = new Label();
            lblAccessTitle = new Label();
            tabExcelSql = new TabPage();
            btnGenerateExcelSql = new Button();
            txtExcelPath = new TextBox();
            lblExcelPath = new Label();
            cboExcelTable = new ComboBox();
            lblExcelTable = new Label();
            lblExcelTitle = new Label();
            tabJsonExport = new TabPage();
            txtJsonStatus = new TextBox();
            lblJsonStatus = new Label();
            btnExportJson = new Button();
            btnExportJsonSpindox = new Button();
            txtJsonModelloVettura = new TextBox();
            lblJsonModelloVettura = new Label();
            txtJsonFilter = new TextBox();
            lblJsonFilter = new Label();
            cboJsonIdVettura = new ComboBox();
            lblJsonIdVettura = new Label();
            lblJsonConnectionState = new Label();
            btnTestJsonConnection = new Button();
            cboJsonSavedServers = new ComboBox();
            lblJsonSavedServers = new Label();
            lblJsonTitle = new Label();
            tabDeleteSql = new TabPage();
            txtDeleteStatus = new TextBox();
            lblDeleteStatus = new Label();
            btnDeleteVettura = new Button();
            txtDeleteModelloVettura = new TextBox();
            lblDeleteModelloVettura = new Label();
            txtDeleteFilter = new TextBox();
            lblDeleteFilter = new Label();
            cboDeleteIdVettura = new ComboBox();
            lblDeleteIdVettura = new Label();
            lblDeleteConnectionState = new Label();
            btnTestDeleteConnection = new Button();
            cboDeleteSavedServers = new ComboBox();
            lblDeleteSavedServers = new Label();
            lblDeleteTitle = new Label();
            tabSqlServer = new TabPage();
            btnReloadProfiles = new Button();
            cboConfigProfiles = new ComboBox();
            lblConfigProfiles = new Label();
            btnLoadDatabases = new Button();
            btnSaveSettings = new Button();
            txtPassword = new TextBox();
            lblPassword = new Label();
            txtUser = new TextBox();
            lblUser = new Label();
            cboDatabases = new ComboBox();
            lblDatabase = new Label();
            txtServer = new TextBox();
            lblServer = new Label();
            txtSqlConfigLog = new TextBox();
            lblSqlConfigLog = new Label();
            tabMain.SuspendLayout();
            tabAccessToSql.SuspendLayout();
            tabExcelSql.SuspendLayout();
            tabJsonExport.SuspendLayout();
            tabDeleteSql.SuspendLayout();
            tabSqlServer.SuspendLayout();
            SuspendLayout();
            // 
            // tabMain
            // 
            tabMain.Controls.Add(tabAccessToSql);
            tabMain.Controls.Add(tabExcelSql);
            tabMain.Controls.Add(tabJsonExport);
            tabMain.Controls.Add(tabDeleteSql);
            tabMain.Controls.Add(tabSqlServer);
            tabMain.Location = new Point(12, 12);
            tabMain.Name = "tabMain";
            tabMain.SelectedIndex = 0;
            tabMain.Size = new Size(900, 560);
            tabMain.TabIndex = 0;
            // 
            // tabAccessToSql
            // 
            tabAccessToSql.Controls.Add(txtStatus);
            tabAccessToSql.Controls.Add(lblStatus);
            tabAccessToSql.Controls.Add(lblConnectionState);
            tabAccessToSql.Controls.Add(btnCheckDuplicates);
            tabAccessToSql.Controls.Add(btnSendAccessTable);
            tabAccessToSql.Controls.Add(btnTestSavedConnection);
            tabAccessToSql.Controls.Add(cboSavedServers);
            tabAccessToSql.Controls.Add(lblSavedServers);
            tabAccessToSql.Controls.Add(cboAccessTable);
            tabAccessToSql.Controls.Add(lblAccessTable);
            tabAccessToSql.Controls.Add(cboIdVettura);
            tabAccessToSql.Controls.Add(lblIdVettura);
            tabAccessToSql.Controls.Add(txtModelloVettura);
            tabAccessToSql.Controls.Add(lblModelloVettura);
            tabAccessToSql.Controls.Add(chkSendRelatedPoints);
            tabAccessToSql.Controls.Add(btnLoadAccess);
            tabAccessToSql.Controls.Add(txtAccessPath);
            tabAccessToSql.Controls.Add(lblAccessPath);
            tabAccessToSql.Controls.Add(lblAccessTitle);
            tabAccessToSql.Location = new Point(4, 24);
            tabAccessToSql.Name = "tabAccessToSql";
            tabAccessToSql.Padding = new Padding(3);
            tabAccessToSql.Size = new Size(892, 532);
            tabAccessToSql.TabIndex = 0;
            tabAccessToSql.Text = "Invio Access a SQL Server";
            tabAccessToSql.UseVisualStyleBackColor = true;
            // 
            // txtStatus
            // 
            txtStatus.Location = new Point(28, 366);
            txtStatus.Multiline = true;
            txtStatus.Name = "txtStatus";
            txtStatus.ReadOnly = true;
            txtStatus.ScrollBars = ScrollBars.Vertical;
            txtStatus.Size = new Size(817, 140);
            txtStatus.TabIndex = 13;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(28, 348);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(109, 15);
            lblStatus.TabIndex = 12;
            lblStatus.Text = "Esito delle operazioni";
            // 
            // lblConnectionState
            // 
            lblConnectionState.BorderStyle = BorderStyle.FixedSingle;
            lblConnectionState.Location = new Point(248, 264);
            lblConnectionState.Name = "lblConnectionState";
            lblConnectionState.Size = new Size(309, 32);
            lblConnectionState.TabIndex = 11;
            lblConnectionState.Text = "Connessione al Server SQL non verificata";
            lblConnectionState.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnCheckDuplicates
            // 
            btnCheckDuplicates.Location = new Point(298, 306);
            btnCheckDuplicates.Name = "btnCheckDuplicates";
            btnCheckDuplicates.Size = new Size(186, 32);
            btnCheckDuplicates.TabIndex = 10;
            btnCheckDuplicates.Text = "Controlla duplicati";
            btnCheckDuplicates.UseVisualStyleBackColor = true;
            btnCheckDuplicates.Click += btnCheckDuplicates_Click;
            // 
            // btnSendAccessTable
            // 
            btnSendAccessTable.Location = new Point(28, 306);
            btnSendAccessTable.Name = "btnSendAccessTable";
            btnSendAccessTable.Size = new Size(250, 32);
            btnSendAccessTable.TabIndex = 9;
            btnSendAccessTable.Text = "Invia tabella Access al server";
            btnSendAccessTable.UseVisualStyleBackColor = true;
            btnSendAccessTable.Click += btnSendAccessTable_Click;
            // 
            // btnTestSavedConnection
            // 
            btnTestSavedConnection.Location = new Point(28, 264);
            btnTestSavedConnection.Name = "btnTestSavedConnection";
            btnTestSavedConnection.Size = new Size(200, 32);
            btnTestSavedConnection.TabIndex = 8;
            btnTestSavedConnection.Text = "Connetti al server SQL";
            btnTestSavedConnection.UseVisualStyleBackColor = true;
            btnTestSavedConnection.Click += btnTestSavedConnection_Click;
            // 
            // cboSavedServers
            // 
            cboSavedServers.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSavedServers.FormattingEnabled = true;
            cboSavedServers.Location = new Point(28, 221);
            cboSavedServers.Name = "cboSavedServers";
            cboSavedServers.Size = new Size(529, 23);
            cboSavedServers.TabIndex = 7;
            cboSavedServers.SelectedIndexChanged += cboSavedServers_SelectedIndexChanged;
            // 
            // lblSavedServers
            // 
            lblSavedServers.AutoSize = true;
            lblSavedServers.Location = new Point(28, 203);
            lblSavedServers.Name = "lblSavedServers";
            lblSavedServers.Size = new Size(122, 15);
            lblSavedServers.TabIndex = 6;
            lblSavedServers.Text = "Server SQL salvato";
            // 
            // cboAccessTable
            // 
            cboAccessTable.DropDownStyle = ComboBoxStyle.DropDownList;
            cboAccessTable.FormattingEnabled = true;
            cboAccessTable.Location = new Point(28, 161);
            cboAccessTable.Name = "cboAccessTable";
            cboAccessTable.Size = new Size(529, 23);
            cboAccessTable.TabIndex = 5;
            cboAccessTable.SelectedIndexChanged += cboAccessTable_SelectedIndexChanged;
            // 
            // lblAccessTable
            // 
            lblAccessTable.AutoSize = true;
            lblAccessTable.Location = new Point(28, 143);
            lblAccessTable.Name = "lblAccessTable";
            lblAccessTable.Size = new Size(130, 15);
            lblAccessTable.TabIndex = 4;
            lblAccessTable.Text = "Tabella Access da inviare";
            // 
            // cboIdVettura
            // 
            cboIdVettura.DropDownStyle = ComboBoxStyle.DropDownList;
            cboIdVettura.FormattingEnabled = true;
            cboIdVettura.Location = new Point(576, 161);
            cboIdVettura.Name = "cboIdVettura";
            cboIdVettura.Size = new Size(120, 23);
            cboIdVettura.TabIndex = 14;
            cboIdVettura.Visible = false;
            cboIdVettura.SelectedIndexChanged += cboIdVettura_SelectedIndexChanged;
            // 
            // lblIdVettura
            // 
            lblIdVettura.AutoSize = true;
            lblIdVettura.Location = new Point(576, 143);
            lblIdVettura.Name = "lblIdVettura";
            lblIdVettura.Size = new Size(55, 15);
            lblIdVettura.TabIndex = 15;
            lblIdVettura.Text = "IDVettura";
            lblIdVettura.Visible = false;
            // 
            // txtModelloVettura
            // 
            txtModelloVettura.Location = new Point(708, 161);
            txtModelloVettura.Name = "txtModelloVettura";
            txtModelloVettura.ReadOnly = true;
            txtModelloVettura.Size = new Size(137, 23);
            txtModelloVettura.TabIndex = 17;
            txtModelloVettura.Visible = false;
            // 
            // lblModelloVettura
            // 
            lblModelloVettura.AutoSize = true;
            lblModelloVettura.Location = new Point(708, 143);
            lblModelloVettura.Name = "lblModelloVettura";
            lblModelloVettura.Size = new Size(50, 15);
            lblModelloVettura.TabIndex = 18;
            lblModelloVettura.Text = "Modello";
            lblModelloVettura.Visible = false;
            // 
            // chkSendRelatedPoints
            // 
            chkSendRelatedPoints.AutoSize = true;
            chkSendRelatedPoints.Location = new Point(576, 193);
            chkSendRelatedPoints.Name = "chkSendRelatedPoints";
            chkSendRelatedPoints.Size = new Size(266, 19);
            chkSendRelatedPoints.TabIndex = 16;
            chkSendRelatedPoints.Text = "Invia anche i punti teorici collegati alla vettura";
            chkSendRelatedPoints.UseVisualStyleBackColor = true;
            chkSendRelatedPoints.Visible = false;
            // 
            // btnLoadAccess
            // 
            btnLoadAccess.Location = new Point(28, 52);
            btnLoadAccess.Name = "btnLoadAccess";
            btnLoadAccess.Size = new Size(220, 32);
            btnLoadAccess.TabIndex = 3;
            btnLoadAccess.Text = "Carica DB Contact / Acess";
            btnLoadAccess.UseVisualStyleBackColor = true;
            btnLoadAccess.Click += btnLoadAccess_Click;
            // 
            // txtAccessPath
            // 
            txtAccessPath.Location = new Point(28, 106);
            txtAccessPath.Name = "txtAccessPath";
            txtAccessPath.ReadOnly = true;
            txtAccessPath.Size = new Size(817, 23);
            txtAccessPath.TabIndex = 2;
            // 
            // lblAccessPath
            // 
            lblAccessPath.AutoSize = true;
            lblAccessPath.Location = new Point(28, 88);
            lblAccessPath.Name = "lblAccessPath";
            lblAccessPath.Size = new Size(115, 15);
            lblAccessPath.TabIndex = 1;
            lblAccessPath.Text = "File Access sorgente";
            // 
            // lblAccessTitle
            // 
            lblAccessTitle.AutoSize = true;
            lblAccessTitle.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point);
            lblAccessTitle.Location = new Point(22, 8);
            lblAccessTitle.Name = "lblAccessTitle";
            lblAccessTitle.Size = new Size(302, 30);
            lblAccessTitle.TabIndex = 0;
            lblAccessTitle.Text = "Invio Tabelle Access a SQL Server";
            // 
            // tabExcelSql
            // 
            tabExcelSql.Controls.Add(btnGenerateExcelSql);
            tabExcelSql.Controls.Add(txtExcelPath);
            tabExcelSql.Controls.Add(lblExcelPath);
            tabExcelSql.Controls.Add(cboExcelTable);
            tabExcelSql.Controls.Add(lblExcelTable);
            tabExcelSql.Controls.Add(lblExcelTitle);
            tabExcelSql.Location = new Point(4, 24);
            tabExcelSql.Name = "tabExcelSql";
            tabExcelSql.Padding = new Padding(3);
            tabExcelSql.Size = new Size(892, 532);
            tabExcelSql.TabIndex = 1;
            tabExcelSql.Text = "Generazione SQL da Excel";
            tabExcelSql.UseVisualStyleBackColor = true;
            // 
            // btnGenerateExcelSql
            // 
            btnGenerateExcelSql.Location = new Point(707, 112);
            btnGenerateExcelSql.Name = "btnGenerateExcelSql";
            btnGenerateExcelSql.Size = new Size(138, 32);
            btnGenerateExcelSql.TabIndex = 5;
            btnGenerateExcelSql.Text = "Genera file SQL";
            btnGenerateExcelSql.UseVisualStyleBackColor = true;
            btnGenerateExcelSql.Click += btnGenerateExcelSql_Click;
            // 
            // txtExcelPath
            // 
            txtExcelPath.Location = new Point(28, 116);
            txtExcelPath.Name = "txtExcelPath";
            txtExcelPath.ReadOnly = true;
            txtExcelPath.Size = new Size(657, 23);
            txtExcelPath.TabIndex = 4;
            // 
            // lblExcelPath
            // 
            lblExcelPath.AutoSize = true;
            lblExcelPath.Location = new Point(28, 98);
            lblExcelPath.Name = "lblExcelPath";
            lblExcelPath.Size = new Size(111, 15);
            lblExcelPath.TabIndex = 3;
            lblExcelPath.Text = "File Excel selezionato";
            // 
            // cboExcelTable
            // 
            cboExcelTable.DropDownStyle = ComboBoxStyle.DropDownList;
            cboExcelTable.FormattingEnabled = true;
            cboExcelTable.Location = new Point(28, 60);
            cboExcelTable.Name = "cboExcelTable";
            cboExcelTable.Size = new Size(276, 23);
            cboExcelTable.TabIndex = 2;
            // 
            // lblExcelTable
            // 
            lblExcelTable.AutoSize = true;
            lblExcelTable.Location = new Point(28, 42);
            lblExcelTable.Name = "lblExcelTable";
            lblExcelTable.Size = new Size(103, 15);
            lblExcelTable.TabIndex = 1;
            lblExcelTable.Text = "Tabella di destino";
            // 
            // lblExcelTitle
            // 
            lblExcelTitle.AutoSize = true;
            lblExcelTitle.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point);
            lblExcelTitle.Location = new Point(22, 8);
            lblExcelTitle.Name = "lblExcelTitle";
            lblExcelTitle.Size = new Size(262, 30);
            lblExcelTitle.TabIndex = 0;
            lblExcelTitle.Text = "Generazione SQL da Excel";
            // 
            // tabJsonExport
            // 
            tabJsonExport.Controls.Add(txtJsonStatus);
            tabJsonExport.Controls.Add(lblJsonStatus);
            tabJsonExport.Controls.Add(btnExportJson);
            tabJsonExport.Controls.Add(btnExportJsonSpindox);
            tabJsonExport.Controls.Add(txtJsonModelloVettura);
            tabJsonExport.Controls.Add(lblJsonModelloVettura);
            tabJsonExport.Controls.Add(txtJsonFilter);
            tabJsonExport.Controls.Add(lblJsonFilter);
            tabJsonExport.Controls.Add(cboJsonIdVettura);
            tabJsonExport.Controls.Add(lblJsonIdVettura);
            tabJsonExport.Controls.Add(lblJsonConnectionState);
            tabJsonExport.Controls.Add(btnTestJsonConnection);
            tabJsonExport.Controls.Add(cboJsonSavedServers);
            tabJsonExport.Controls.Add(lblJsonSavedServers);
            tabJsonExport.Controls.Add(lblJsonTitle);
            tabJsonExport.Location = new Point(4, 24);
            tabJsonExport.Name = "tabJsonExport";
            tabJsonExport.Padding = new Padding(3);
            tabJsonExport.Size = new Size(892, 532);
            tabJsonExport.TabIndex = 2;
            tabJsonExport.Text = "Export JSON da SQL Server";
            tabJsonExport.UseVisualStyleBackColor = true;
            // 
            // txtJsonStatus
            // 
            txtJsonStatus.Location = new Point(28, 309);
            txtJsonStatus.Multiline = true;
            txtJsonStatus.Name = "txtJsonStatus";
            txtJsonStatus.ReadOnly = true;
            txtJsonStatus.ScrollBars = ScrollBars.Vertical;
            txtJsonStatus.Size = new Size(817, 271);
            txtJsonStatus.TabIndex = 11;
            // 
            // lblJsonStatus
            // 
            lblJsonStatus.AutoSize = true;
            lblJsonStatus.Location = new Point(28, 291);
            lblJsonStatus.Name = "lblJsonStatus";
            lblJsonStatus.Size = new Size(109, 15);
            lblJsonStatus.TabIndex = 10;
            lblJsonStatus.Text = "Esito delle operazioni";
            // 
            // btnExportJson
            // 
            btnExportJson.Location = new Point(28, 249);
            btnExportJson.Name = "btnExportJson";
            btnExportJson.Size = new Size(220, 32);
            btnExportJson.TabIndex = 9;
            btnExportJson.Text = "Esporta JSON vettura + punti";
            btnExportJson.UseVisualStyleBackColor = true;
            btnExportJson.Click += btnExportJson_Click;
            // 
            // btnExportJsonSpindox
            // 
            btnExportJsonSpindox.Location = new Point(268, 249);
            btnExportJsonSpindox.Name = "btnExportJsonSpindox";
            btnExportJsonSpindox.Size = new Size(220, 32);
            btnExportJsonSpindox.TabIndex = 12;
            btnExportJsonSpindox.Text = "Export JSON Per Spindox";
            btnExportJsonSpindox.UseVisualStyleBackColor = true;
            btnExportJsonSpindox.Click += btnExportJsonSpindox_Click;
            // 
            // txtJsonModelloVettura
            // 
            txtJsonModelloVettura.Location = new Point(410, 210);
            txtJsonModelloVettura.Name = "txtJsonModelloVettura";
            txtJsonModelloVettura.ReadOnly = true;
            txtJsonModelloVettura.Size = new Size(270, 23);
            txtJsonModelloVettura.TabIndex = 8;
            // 
            // lblJsonModelloVettura
            // 
            lblJsonModelloVettura.AutoSize = true;
            lblJsonModelloVettura.Location = new Point(410, 192);
            lblJsonModelloVettura.Name = "lblJsonModelloVettura";
            lblJsonModelloVettura.Size = new Size(50, 15);
            lblJsonModelloVettura.TabIndex = 7;
            lblJsonModelloVettura.Text = "Modello";
            // 
            // txtJsonFilter
            // 
            txtJsonFilter.Location = new Point(28, 157);
            txtJsonFilter.Name = "txtJsonFilter";
            txtJsonFilter.Size = new Size(652, 23);
            txtJsonFilter.TabIndex = 5;
            txtJsonFilter.TextChanged += txtJsonFilter_TextChanged;
            // 
            // lblJsonFilter
            // 
            lblJsonFilter.AutoSize = true;
            lblJsonFilter.Location = new Point(28, 139);
            lblJsonFilter.Name = "lblJsonFilter";
            lblJsonFilter.Size = new Size(177, 15);
            lblJsonFilter.TabIndex = 4;
            lblJsonFilter.Text = "Filtro per IDVettura o Modello";
            // 
            // cboJsonIdVettura
            // 
            cboJsonIdVettura.DropDownStyle = ComboBoxStyle.DropDownList;
            cboJsonIdVettura.FormattingEnabled = true;
            cboJsonIdVettura.Location = new Point(28, 210);
            cboJsonIdVettura.Name = "cboJsonIdVettura";
            cboJsonIdVettura.Size = new Size(360, 23);
            cboJsonIdVettura.TabIndex = 7;
            cboJsonIdVettura.SelectedIndexChanged += cboJsonIdVettura_SelectedIndexChanged;
            // 
            // lblJsonIdVettura
            // 
            lblJsonIdVettura.AutoSize = true;
            lblJsonIdVettura.Location = new Point(28, 192);
            lblJsonIdVettura.Name = "lblJsonIdVettura";
            lblJsonIdVettura.Size = new Size(136, 15);
            lblJsonIdVettura.TabIndex = 6;
            lblJsonIdVettura.Text = "IDVettura da esportare";
            // 
            // lblJsonConnectionState
            // 
            lblJsonConnectionState.BorderStyle = BorderStyle.FixedSingle;
            lblJsonConnectionState.Location = new Point(248, 101);
            lblJsonConnectionState.Name = "lblJsonConnectionState";
            lblJsonConnectionState.Size = new Size(432, 32);
            lblJsonConnectionState.TabIndex = 4;
            lblJsonConnectionState.Text = "Connessione al Server SQL non verificata";
            lblJsonConnectionState.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnTestJsonConnection
            // 
            btnTestJsonConnection.Location = new Point(28, 101);
            btnTestJsonConnection.Name = "btnTestJsonConnection";
            btnTestJsonConnection.Size = new Size(200, 32);
            btnTestJsonConnection.TabIndex = 3;
            btnTestJsonConnection.Text = "Connetti al server SQL";
            btnTestJsonConnection.UseVisualStyleBackColor = true;
            btnTestJsonConnection.Click += btnTestJsonConnection_Click;
            // 
            // cboJsonSavedServers
            // 
            cboJsonSavedServers.DropDownStyle = ComboBoxStyle.DropDownList;
            cboJsonSavedServers.FormattingEnabled = true;
            cboJsonSavedServers.Location = new Point(28, 72);
            cboJsonSavedServers.Name = "cboJsonSavedServers";
            cboJsonSavedServers.Size = new Size(652, 23);
            cboJsonSavedServers.TabIndex = 2;
            cboJsonSavedServers.SelectedIndexChanged += cboJsonSavedServers_SelectedIndexChanged;
            // 
            // lblJsonSavedServers
            // 
            lblJsonSavedServers.AutoSize = true;
            lblJsonSavedServers.Location = new Point(28, 54);
            lblJsonSavedServers.Name = "lblJsonSavedServers";
            lblJsonSavedServers.Size = new Size(122, 15);
            lblJsonSavedServers.TabIndex = 1;
            lblJsonSavedServers.Text = "Server SQL salvato";
            // 
            // lblJsonTitle
            // 
            lblJsonTitle.AutoSize = true;
            lblJsonTitle.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point);
            lblJsonTitle.Location = new Point(22, 12);
            lblJsonTitle.Name = "lblJsonTitle";
            lblJsonTitle.Size = new Size(272, 30);
            lblJsonTitle.TabIndex = 0;
            lblJsonTitle.Text = "Export JSON da SQL Server";
            // 
            // tabDeleteSql
            // 
            tabDeleteSql.Controls.Add(txtDeleteStatus);
            tabDeleteSql.Controls.Add(lblDeleteStatus);
            tabDeleteSql.Controls.Add(btnDeleteVettura);
            tabDeleteSql.Controls.Add(txtDeleteModelloVettura);
            tabDeleteSql.Controls.Add(lblDeleteModelloVettura);
            tabDeleteSql.Controls.Add(txtDeleteFilter);
            tabDeleteSql.Controls.Add(lblDeleteFilter);
            tabDeleteSql.Controls.Add(cboDeleteIdVettura);
            tabDeleteSql.Controls.Add(lblDeleteIdVettura);
            tabDeleteSql.Controls.Add(lblDeleteConnectionState);
            tabDeleteSql.Controls.Add(btnTestDeleteConnection);
            tabDeleteSql.Controls.Add(cboDeleteSavedServers);
            tabDeleteSql.Controls.Add(lblDeleteSavedServers);
            tabDeleteSql.Controls.Add(lblDeleteTitle);
            tabDeleteSql.Location = new Point(4, 24);
            tabDeleteSql.Name = "tabDeleteSql";
            tabDeleteSql.Padding = new Padding(3);
            tabDeleteSql.Size = new Size(892, 532);
            tabDeleteSql.TabIndex = 3;
            tabDeleteSql.Text = "Elimina da SQL Server";
            tabDeleteSql.UseVisualStyleBackColor = true;
            // 
            // txtDeleteStatus
            // 
            txtDeleteStatus.Location = new Point(28, 309);
            txtDeleteStatus.Multiline = true;
            txtDeleteStatus.Name = "txtDeleteStatus";
            txtDeleteStatus.ReadOnly = true;
            txtDeleteStatus.ScrollBars = ScrollBars.Vertical;
            txtDeleteStatus.Size = new Size(817, 196);
            txtDeleteStatus.TabIndex = 13;
            // 
            // lblDeleteStatus
            // 
            lblDeleteStatus.AutoSize = true;
            lblDeleteStatus.Location = new Point(28, 291);
            lblDeleteStatus.Name = "lblDeleteStatus";
            lblDeleteStatus.Size = new Size(109, 15);
            lblDeleteStatus.TabIndex = 12;
            lblDeleteStatus.Text = "Esito delle operazioni";
            // 
            // btnDeleteVettura
            // 
            btnDeleteVettura.Location = new Point(28, 249);
            btnDeleteVettura.Name = "btnDeleteVettura";
            btnDeleteVettura.Size = new Size(220, 32);
            btnDeleteVettura.TabIndex = 11;
            btnDeleteVettura.Text = "Elimina vettura + punti collegati";
            btnDeleteVettura.UseVisualStyleBackColor = true;
            btnDeleteVettura.Click += btnDeleteVettura_Click;
            // 
            // txtDeleteModelloVettura
            // 
            txtDeleteModelloVettura.Location = new Point(410, 210);
            txtDeleteModelloVettura.Name = "txtDeleteModelloVettura";
            txtDeleteModelloVettura.ReadOnly = true;
            txtDeleteModelloVettura.Size = new Size(270, 23);
            txtDeleteModelloVettura.TabIndex = 10;
            // 
            // lblDeleteModelloVettura
            // 
            lblDeleteModelloVettura.AutoSize = true;
            lblDeleteModelloVettura.Location = new Point(410, 192);
            lblDeleteModelloVettura.Name = "lblDeleteModelloVettura";
            lblDeleteModelloVettura.Size = new Size(51, 15);
            lblDeleteModelloVettura.TabIndex = 9;
            lblDeleteModelloVettura.Text = "Modello";
            // 
            // txtDeleteFilter
            // 
            txtDeleteFilter.Location = new Point(28, 161);
            txtDeleteFilter.Name = "txtDeleteFilter";
            txtDeleteFilter.Size = new Size(652, 23);
            txtDeleteFilter.TabIndex = 8;
            txtDeleteFilter.TextChanged += txtDeleteFilter_TextChanged;
            // 
            // lblDeleteFilter
            // 
            lblDeleteFilter.AutoSize = true;
            lblDeleteFilter.Location = new Point(28, 143);
            lblDeleteFilter.Name = "lblDeleteFilter";
            lblDeleteFilter.Size = new Size(139, 15);
            lblDeleteFilter.TabIndex = 7;
            lblDeleteFilter.Text = "Filtro per IDVettura o Modello";
            // 
            // cboDeleteIdVettura
            // 
            cboDeleteIdVettura.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDeleteIdVettura.FormattingEnabled = true;
            cboDeleteIdVettura.Location = new Point(28, 210);
            cboDeleteIdVettura.Name = "cboDeleteIdVettura";
            cboDeleteIdVettura.Size = new Size(350, 23);
            cboDeleteIdVettura.TabIndex = 6;
            cboDeleteIdVettura.SelectedIndexChanged += cboDeleteIdVettura_SelectedIndexChanged;
            // 
            // lblDeleteIdVettura
            // 
            lblDeleteIdVettura.AutoSize = true;
            lblDeleteIdVettura.Location = new Point(28, 192);
            lblDeleteIdVettura.Name = "lblDeleteIdVettura";
            lblDeleteIdVettura.Size = new Size(112, 15);
            lblDeleteIdVettura.TabIndex = 5;
            lblDeleteIdVettura.Text = "IDVettura da eliminare";
            // 
            // lblDeleteConnectionState
            // 
            lblDeleteConnectionState.BorderStyle = BorderStyle.FixedSingle;
            lblDeleteConnectionState.Location = new Point(280, 100);
            lblDeleteConnectionState.Name = "lblDeleteConnectionState";
            lblDeleteConnectionState.Size = new Size(400, 32);
            lblDeleteConnectionState.TabIndex = 4;
            lblDeleteConnectionState.Text = "Connessione al Server SQL non verificata";
            lblDeleteConnectionState.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnTestDeleteConnection
            // 
            btnTestDeleteConnection.Location = new Point(28, 100);
            btnTestDeleteConnection.Name = "btnTestDeleteConnection";
            btnTestDeleteConnection.Size = new Size(220, 32);
            btnTestDeleteConnection.TabIndex = 3;
            btnTestDeleteConnection.Text = "Connetti al server SQL";
            btnTestDeleteConnection.UseVisualStyleBackColor = true;
            btnTestDeleteConnection.Click += btnTestDeleteConnection_Click;
            // 
            // cboDeleteSavedServers
            // 
            cboDeleteSavedServers.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDeleteSavedServers.FormattingEnabled = true;
            cboDeleteSavedServers.Location = new Point(28, 63);
            cboDeleteSavedServers.Name = "cboDeleteSavedServers";
            cboDeleteSavedServers.Size = new Size(652, 23);
            cboDeleteSavedServers.TabIndex = 2;
            cboDeleteSavedServers.SelectedIndexChanged += cboDeleteSavedServers_SelectedIndexChanged;
            // 
            // lblDeleteSavedServers
            // 
            lblDeleteSavedServers.AutoSize = true;
            lblDeleteSavedServers.Location = new Point(28, 45);
            lblDeleteSavedServers.Name = "lblDeleteSavedServers";
            lblDeleteSavedServers.Size = new Size(122, 15);
            lblDeleteSavedServers.TabIndex = 1;
            lblDeleteSavedServers.Text = "Server SQL salvato";
            // 
            // lblDeleteTitle
            // 
            lblDeleteTitle.AutoSize = true;
            lblDeleteTitle.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point);
            lblDeleteTitle.Location = new Point(22, 12);
            lblDeleteTitle.Name = "lblDeleteTitle";
            lblDeleteTitle.Size = new Size(278, 30);
            lblDeleteTitle.TabIndex = 0;
            lblDeleteTitle.Text = "Elimina da SQL Server";
            // 
            // tabSqlServer
            // 
            tabSqlServer.Controls.Add(btnReloadProfiles);
            tabSqlServer.Controls.Add(cboConfigProfiles);
            tabSqlServer.Controls.Add(lblConfigProfiles);
            tabSqlServer.Controls.Add(btnLoadDatabases);
            tabSqlServer.Controls.Add(btnSaveSettings);
            tabSqlServer.Controls.Add(txtPassword);
            tabSqlServer.Controls.Add(lblPassword);
            tabSqlServer.Controls.Add(txtUser);
            tabSqlServer.Controls.Add(lblUser);
            tabSqlServer.Controls.Add(cboDatabases);
            tabSqlServer.Controls.Add(lblDatabase);
            tabSqlServer.Controls.Add(txtServer);
            tabSqlServer.Controls.Add(lblServer);
            tabSqlServer.Controls.Add(txtSqlConfigLog);
            tabSqlServer.Controls.Add(lblSqlConfigLog);
            tabSqlServer.Location = new Point(4, 24);
            tabSqlServer.Name = "tabSqlServer";
            tabSqlServer.Padding = new Padding(3);
            tabSqlServer.Size = new Size(892, 532);
            tabSqlServer.TabIndex = 3;
            tabSqlServer.Text = "Configurazione SQL Server";
            tabSqlServer.UseVisualStyleBackColor = true;
            // 
            // btnReloadProfiles
            // 
            btnReloadProfiles.Location = new Point(635, 47);
            btnReloadProfiles.Name = "btnReloadProfiles";
            btnReloadProfiles.Size = new Size(172, 30);
            btnReloadProfiles.TabIndex = 11;
            btnReloadProfiles.Text = "Ricarica server salvati";
            btnReloadProfiles.UseVisualStyleBackColor = true;
            btnReloadProfiles.Click += btnReloadProfiles_Click;
            // 
            // cboConfigProfiles
            // 
            cboConfigProfiles.DropDownStyle = ComboBoxStyle.DropDownList;
            cboConfigProfiles.FormattingEnabled = true;
            cboConfigProfiles.Location = new Point(28, 52);
            cboConfigProfiles.Name = "cboConfigProfiles";
            cboConfigProfiles.Size = new Size(579, 23);
            cboConfigProfiles.TabIndex = 10;
            cboConfigProfiles.SelectedIndexChanged += cboConfigProfiles_SelectedIndexChanged;
            // 
            // lblConfigProfiles
            // 
            lblConfigProfiles.AutoSize = true;
            lblConfigProfiles.Location = new Point(28, 34);
            lblConfigProfiles.Name = "lblConfigProfiles";
            lblConfigProfiles.Size = new Size(115, 15);
            lblConfigProfiles.TabIndex = 9;
            lblConfigProfiles.Text = "Server gia' salvati";
            // 
            // btnLoadDatabases
            // 
            btnLoadDatabases.Location = new Point(635, 145);
            btnLoadDatabases.Name = "btnLoadDatabases";
            btnLoadDatabases.Size = new Size(172, 32);
            btnLoadDatabases.TabIndex = 9;
            btnLoadDatabases.Text = "Carica database";
            btnLoadDatabases.UseVisualStyleBackColor = true;
            btnLoadDatabases.Click += btnLoadDatabases_Click;
            // 
            // btnSaveSettings
            // 
            btnSaveSettings.Location = new Point(635, 193);
            btnSaveSettings.Name = "btnSaveSettings";
            btnSaveSettings.Size = new Size(172, 32);
            btnSaveSettings.TabIndex = 8;
            btnSaveSettings.Text = "Salva configurazione";
            btnSaveSettings.UseVisualStyleBackColor = true;
            btnSaveSettings.Click += btnSaveSettings_Click;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(404, 145);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.Size = new Size(350, 23);
            txtPassword.TabIndex = 7;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(404, 127);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(57, 15);
            lblPassword.TabIndex = 6;
            lblPassword.Text = "Password";
            // 
            // txtUser
            // 
            txtUser.Location = new Point(28, 145);
            txtUser.Name = "txtUser";
            txtUser.Size = new Size(344, 23);
            txtUser.TabIndex = 5;
            // 
            // lblUser
            // 
            lblUser.AutoSize = true;
            lblUser.Location = new Point(28, 127);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(30, 15);
            lblUser.TabIndex = 4;
            lblUser.Text = "User";
            // 
            // cboDatabases
            // 
            cboDatabases.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDatabases.FormattingEnabled = true;
            cboDatabases.Location = new Point(404, 96);
            cboDatabases.Name = "cboDatabases";
            cboDatabases.Size = new Size(350, 23);
            cboDatabases.TabIndex = 3;
            // 
            // lblDatabase
            // 
            lblDatabase.AutoSize = true;
            lblDatabase.Location = new Point(404, 78);
            lblDatabase.Name = "lblDatabase";
            lblDatabase.Size = new Size(55, 15);
            lblDatabase.TabIndex = 2;
            lblDatabase.Text = "Database";
            // 
            // txtServer
            // 
            txtServer.Location = new Point(28, 96);
            txtServer.Name = "txtServer";
            txtServer.Size = new Size(344, 23);
            txtServer.TabIndex = 1;
            // 
            // lblServer
            // 
            lblServer.AutoSize = true;
            lblServer.Location = new Point(28, 78);
            lblServer.Name = "lblServer";
            lblServer.Size = new Size(113, 15);
            lblServer.TabIndex = 0;
            lblServer.Text = "Indirizzo SQL Server";
            // 
            // txtSqlConfigLog
            // 
            txtSqlConfigLog.Location = new Point(28, 248);
            txtSqlConfigLog.Multiline = true;
            txtSqlConfigLog.Name = "txtSqlConfigLog";
            txtSqlConfigLog.ReadOnly = true;
            txtSqlConfigLog.ScrollBars = ScrollBars.Vertical;
            txtSqlConfigLog.Size = new Size(779, 247);
            txtSqlConfigLog.TabIndex = 12;
            // 
            // lblSqlConfigLog
            // 
            lblSqlConfigLog.AutoSize = true;
            lblSqlConfigLog.Location = new Point(28, 230);
            lblSqlConfigLog.Name = "lblSqlConfigLog";
            lblSqlConfigLog.Size = new Size(147, 15);
            lblSqlConfigLog.TabIndex = 13;
            lblSqlConfigLog.Text = "Log connessione e database";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(924, 581);
            Controls.Add(tabMain);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Import Schede Contact Export To Progetto Ferrari";
            tabMain.ResumeLayout(false);
            tabAccessToSql.ResumeLayout(false);
            tabAccessToSql.PerformLayout();
            tabExcelSql.ResumeLayout(false);
            tabExcelSql.PerformLayout();
            tabJsonExport.ResumeLayout(false);
            tabJsonExport.PerformLayout();
            tabDeleteSql.ResumeLayout(false);
            tabDeleteSql.PerformLayout();
            tabSqlServer.ResumeLayout(false);
            tabSqlServer.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabMain;
        private TabPage tabAccessToSql;
        private TextBox txtStatus;
        private Label lblStatus;
        private Label lblConnectionState;
        private Button btnCheckDuplicates;
        private Button btnSendAccessTable;
        private Button btnTestSavedConnection;
        private ComboBox cboSavedServers;
        private Label lblSavedServers;
        private ComboBox cboAccessTable;
        private Label lblAccessTable;
        private ComboBox cboIdVettura;
        private Label lblIdVettura;
        private TextBox txtModelloVettura;
        private Label lblModelloVettura;
        private CheckBox chkSendRelatedPoints;
        private Button btnLoadAccess;
        private TextBox txtAccessPath;
        private Label lblAccessPath;
        private Label lblAccessTitle;
        private TabPage tabExcelSql;
        private Button btnGenerateExcelSql;
        private TextBox txtExcelPath;
        private Label lblExcelPath;
        private ComboBox cboExcelTable;
        private Label lblExcelTable;
        private Label lblExcelTitle;
        private TabPage tabJsonExport;
        private TextBox txtJsonStatus;
        private Label lblJsonStatus;
        private Button btnExportJson;
        private Button btnExportJsonSpindox;
        private TextBox txtJsonModelloVettura;
        private Label lblJsonModelloVettura;
        private TextBox txtJsonFilter;
        private Label lblJsonFilter;
        private ComboBox cboJsonIdVettura;
        private Label lblJsonIdVettura;
        private Label lblJsonConnectionState;
        private Button btnTestJsonConnection;
        private ComboBox cboJsonSavedServers;
        private Label lblJsonSavedServers;
        private Label lblJsonTitle;
        private TabPage tabDeleteSql;
        private TextBox txtDeleteStatus;
        private Label lblDeleteStatus;
        private Button btnDeleteVettura;
        private TextBox txtDeleteModelloVettura;
        private Label lblDeleteModelloVettura;
        private TextBox txtDeleteFilter;
        private Label lblDeleteFilter;
        private ComboBox cboDeleteIdVettura;
        private Label lblDeleteIdVettura;
        private Label lblDeleteConnectionState;
        private Button btnTestDeleteConnection;
        private ComboBox cboDeleteSavedServers;
        private Label lblDeleteSavedServers;
        private Label lblDeleteTitle;
        private TabPage tabSqlServer;
        private Button btnReloadProfiles;
        private ComboBox cboConfigProfiles;
        private Label lblConfigProfiles;
        private Button btnLoadDatabases;
        private Button btnSaveSettings;
        private TextBox txtPassword;
        private Label lblPassword;
        private TextBox txtUser;
        private Label lblUser;
        private ComboBox cboDatabases;
        private Label lblDatabase;
        private TextBox txtServer;
        private Label lblServer;
        private TextBox txtSqlConfigLog;
        private Label lblSqlConfigLog;
    }
}
