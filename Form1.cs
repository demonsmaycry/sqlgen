using Microsoft.Data.SqlClient;
using OfficeOpenXml;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ExcelToSql
{
    public partial class Form1 : Form
    {
        private readonly string[] defaultTables = ["Puntidimisurazioneteorici", "Vettura"];
        private readonly string sqlSettingsPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ExcelToSql", "sqlserver-settings.json");
        private readonly string ucanAccessFolder = Path.Combine(AppContext.BaseDirectory, "tools", "ucanaccess");
        private readonly List<SqlServerSettings> savedSqlServers = new();
        private List<string> loadedAccessTables = new();
        private readonly Dictionary<string, string> canonicalAccessTables = new(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, string> vetturaModelsById = new(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, string> jsonVetturaModelsById = new(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, string> deleteVetturaModelsById = new(StringComparer.OrdinalIgnoreCase);
        private string lastAccessReadMode = "Non determinata";
        private bool sqlConnectionValidated;
        private bool sqlJsonConnectionValidated;
        private bool sqlDeleteConnectionValidated;

        public Form1()
        {
            InitializeComponent();
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            cboExcelTable.Items.AddRange(defaultTables.Cast<object>().ToArray());
            cboExcelTable.SelectedIndex = 0;
            SetConnectionStatus(false, false);
            SetJsonConnectionStatus(false, false);
            SetDeleteConnectionStatus(false, false);
            LoadSqlServerSettings();
        }

        private void btnLoadAccess_Click(object? sender, EventArgs e)
        {
            using OpenFileDialog ofd = new() { Filter = "Access Files (*.accdb;*.mdb)|*.accdb;*.mdb", Title = "Seleziona file Access" };
            if (ofd.ShowDialog() != DialogResult.OK) return;
            try
            {
                txtAccessPath.Text = ofd.FileName;
                List<string> tables = ReadAccessTables(ofd.FileName);
                loadedAccessTables = canonicalAccessTables.Values.Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(x => x, StringComparer.OrdinalIgnoreCase).ToList();
                cboAccessTable.Items.Clear();
                cboAccessTable.Items.AddRange(tables.Cast<object>().ToArray());
                if (cboAccessTable.Items.Count > 0) cboAccessTable.SelectedIndex = 0;
                AppendStatus($"Modalita' Access: {lastAccessReadMode}");
                AppendStatus($"Tabelle caricate da Access: {string.Join(", ", canonicalAccessTables.Select(x => $"{x.Key} -> {x.Value}"))}");
                MessageBox.Show("Tabelle caricate da Access.", "Operazione completata");
            }
            catch (Exception ex) { AppendStatus($"Errore Access: {ex.Message}"); MessageBox.Show($"Impossibile leggere il file Access.{Environment.NewLine}{ex.Message}", "Errore"); }
        }

        private void btnGenerateExcelSql_Click(object? sender, EventArgs e)
        {
            using OpenFileDialog ofd = new() { Filter = "Excel Files (*.xlsx)|*.xlsx", Title = "Seleziona file Excel" };
            if (ofd.ShowDialog() != DialogResult.OK) return;
            txtExcelPath.Text = ofd.FileName;
            try
            {
                string sql = BuildInsertSql(cboExcelTable.SelectedItem?.ToString() ?? defaultTables[0], ReadExcelAsTable(ofd.FileName));
                string outputPath = Path.Combine(Path.GetDirectoryName(ofd.FileName) ?? "", Path.GetFileNameWithoutExtension(ofd.FileName) + ".sql");
                File.WriteAllText(outputPath, sql, Encoding.UTF8);
                OpenPreviewInNotepad(outputPath);
                MessageBox.Show("SQL generato:\n" + outputPath, "Operazione completata");
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Errore"); }
        }

        private void btnTestSavedConnection_Click(object? sender, EventArgs e)
        {
            try
            {
                SqlServerSettings selectedServer = GetSelectedSavedServer();
                using SqlConnection c = new(BuildSqlServerConnectionString(selectedServer));
                c.Open();
                sqlConnectionValidated = true;
                SetConnectionStatus(true, true);
                AppendStatus($"Connessione SQL Server riuscita: server={selectedServer.Server}, database={selectedServer.Database}, user={selectedServer.User}");
                AppendSqlConfigLog($"Connessione SQL Server riuscita: server={selectedServer.Server}, database={selectedServer.Database}, user={selectedServer.User}");
                MessageBox.Show("Connessione riuscita.", "SQL Server");
            }
            catch (Exception ex)
            {
                sqlConnectionValidated = false;
                SetConnectionStatus(true, false);
                AppendStatus($"Errore connessione SQL Server: {ex.Message}");
                AppendSqlConfigLog($"Errore connessione SQL Server: {ex.Message}");
                MessageBox.Show(ex.Message, "Errore SQL Server");
            }
        }

        private void btnTestJsonConnection_Click(object? sender, EventArgs e)
        {
            try
            {
                SqlServerSettings selectedServer = GetSelectedJsonSavedServer();
                using SqlConnection c = new(BuildSqlServerConnectionString(selectedServer));
                c.Open();
                sqlJsonConnectionValidated = true;
                SetJsonConnectionStatus(true, true);
                PopulateJsonIdVetturaCombo(c);
                AppendJsonStatus($"Connessione SQL Server riuscita: server={selectedServer.Server}, database={selectedServer.Database}, user={selectedServer.User}");
                MessageBox.Show("Connessione riuscita.", "SQL Server");
            }
            catch (Exception ex)
            {
                sqlJsonConnectionValidated = false;
                SetJsonConnectionStatus(true, false);
                txtJsonFilter.Text = string.Empty;
                cboJsonIdVettura.Items.Clear();
                txtJsonModelloVettura.Text = string.Empty;
                jsonVetturaModelsById.Clear();
                AppendJsonStatus($"Errore connessione SQL Server: {ex.Message}");
                MessageBox.Show(ex.Message, "Errore SQL Server");
            }
        }

        private void btnTestDeleteConnection_Click(object? sender, EventArgs e)
        {
            try
            {
                SqlServerSettings selectedServer = GetSelectedDeleteSavedServer();
                using SqlConnection c = new(BuildSqlServerConnectionString(selectedServer));
                c.Open();
                sqlDeleteConnectionValidated = true;
                SetDeleteConnectionStatus(true, true);
                PopulateDeleteIdVetturaCombo(c);
                AppendDeleteStatus($"Connessione SQL Server riuscita: server={selectedServer.Server}, database={selectedServer.Database}, user={selectedServer.User}");
                MessageBox.Show("Connessione riuscita.", "SQL Server");
            }
            catch (Exception ex)
            {
                sqlDeleteConnectionValidated = false;
                SetDeleteConnectionStatus(true, false);
                txtDeleteFilter.Text = string.Empty;
                cboDeleteIdVettura.Items.Clear();
                txtDeleteModelloVettura.Text = string.Empty;
                deleteVetturaModelsById.Clear();
                AppendDeleteStatus($"Errore connessione SQL Server: {ex.Message}");
                MessageBox.Show(ex.Message, "Errore SQL Server");
            }
        }

        private void btnSendAccessTable_Click(object? sender, EventArgs e)
        {
            if (!sqlConnectionValidated) { MessageBox.Show("Controlla prima la connessione al server SQL.", "Attenzione"); return; }
            if (string.IsNullOrWhiteSpace(txtAccessPath.Text) || !File.Exists(txtAccessPath.Text)) { MessageBox.Show("Seleziona prima un file Access valido.", "Attenzione"); return; }
            string accessTable = GetSelectedAccessTableName();
            SqlServerSettings selectedServer = GetSelectedSavedServer();
            string targetTable = GetSqlTargetTableName(accessTable);
            try
            {
                AppendStatus($"Invio richiesto: server={selectedServer.Server}, database={selectedServer.Database}, tabella Access={accessTable}, tabella SQL={targetTable}");
                if (IsVettureTable(accessTable) && chkSendRelatedPoints.Checked)
                {
                    SendSelectedVetturaCascade();
                    return;
                }

                if (IsVettureTable(accessTable) && cboIdVettura.SelectedItem != null)
                {
                    DataTable filteredVetturaData = FilterDataTableByColumn(
                        ReadAccessTableData(txtAccessPath.Text, accessTable),
                        "idvettura",
                        cboIdVettura.SelectedItem.ToString() ?? string.Empty,
                        accessTable);
                    SendAccessTableData(selectedServer, accessTable, targetTable, filteredVetturaData);
                    return;
                }

                DataTable data = ReadAccessTableData(txtAccessPath.Text, accessTable);
                SendAccessTableData(selectedServer, accessTable, targetTable, data);
            }
            catch (Exception ex) { AppendStatus($"Errore durante l'invio della tabella Access: {ex.Message}"); MessageBox.Show(ex.Message, "Errore SQL Server"); }
        }

        private void btnCheckDuplicates_Click(object? sender, EventArgs e)
        {
            try
            {
                using SqlConnection c = new(BuildSqlServerConnectionString(GetSelectedSavedServer()));
                c.Open();
                CheckDuplicates(c, GetSelectedAccessTableName());
                MessageBox.Show("Controllo duplicati completato.", "SQL Server");
            }
            catch (Exception ex) { AppendStatus($"Errore nel controllo duplicati: {ex.Message}"); MessageBox.Show(ex.Message, "Errore SQL Server"); }
        }

        private void btnExportJson_Click(object? sender, EventArgs e)
        {
            ExportJsonToFolder(forSpindox: false);
        }

        private void btnExportJsonSpindox_Click(object? sender, EventArgs e)
        {
            ExportJsonToFolder(forSpindox: true);
        }

        private void ExportJsonToFolder(bool forSpindox)
        {
            if (!sqlJsonConnectionValidated)
            {
                MessageBox.Show("Controlla prima la connessione al server SQL.", "Attenzione");
                return;
            }

            string selectedIdVettura = cboJsonIdVettura.SelectedItem?.ToString() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(selectedIdVettura))
            {
                MessageBox.Show("Seleziona prima un IDVettura.", "Attenzione");
                return;
            }

            using FolderBrowserDialog folderDialog = new()
            {
                Description = "Seleziona la cartella in cui salvare i file JSON"
            };

            if (folderDialog.ShowDialog() != DialogResult.OK || string.IsNullOrWhiteSpace(folderDialog.SelectedPath))
            {
                return;
            }

            try
            {
                SqlServerSettings selectedServer = GetSelectedJsonSavedServer();
                using SqlConnection connection = new(BuildSqlServerConnectionString(selectedServer));
                connection.Open();

                Dictionary<string, object?> vettura = LoadSingleSqlRow(connection, "[dbo].[vettura]", "idvettura", selectedIdVettura)
                    ?? throw new InvalidOperationException($"La tabella dbo.Vettura non contiene una riga con idvettura = {selectedIdVettura}.");

                List<Dictionary<string, object?>> punti = LoadSqlRows(connection, "[dbo].[puntidimisurazioneteorici]", "idvettura", selectedIdVettura);
                List<Dictionary<string, object?>> orderedPunti = OrderPuntiTeorici(punti).ToList();
                if (forSpindox)
                {
                    orderedPunti = PreparePuntiForSpindox(orderedPunti).ToList();
                }

                string safeId = MakeSafeFileName(selectedIdVettura);
                string safeModel = MakeSafeFileName(txtJsonModelloVettura.Text);
                string fileSuffix = string.IsNullOrWhiteSpace(safeModel) ? safeId : $"{safeId}_{safeModel}";
                string exportSuffix = forSpindox ? $"{fileSuffix}_spindox" : fileSuffix;
                string vetturaPath = Path.Combine(folderDialog.SelectedPath, $"vettura_{exportSuffix}.json");
                string puntiPath = Path.Combine(folderDialog.SelectedPath, $"puntidimisurazioneteorici_{exportSuffix}.json");

                JsonSerializerOptions options = CreateJsonSerializerOptions();
                File.WriteAllText(vetturaPath, JsonSerializer.Serialize(vettura, options), Encoding.UTF8);
                File.WriteAllText(puntiPath, JsonSerializer.Serialize(orderedPunti, options), Encoding.UTF8);

                AppendJsonStatus($"{(forSpindox ? "Export JSON Per Spindox" : "Export JSON")} completato per IDVettura={selectedIdVettura}.");
                AppendJsonStatus($"File creati: {vetturaPath} | {puntiPath}");
                MessageBox.Show($"Export completato.{Environment.NewLine}{vetturaPath}{Environment.NewLine}{puntiPath}", "Operazione completata");
            }
            catch (Exception ex)
            {
                AppendJsonStatus($"Errore export JSON{(forSpindox ? " Per Spindox" : string.Empty)}: {ex.Message}");
                MessageBox.Show(ex.Message, "Errore export JSON");
            }
        }

        private void btnSaveSettings_Click(object? sender, EventArgs e)
        {
            try
            {
                SqlServerSettings s = BuildSettingsFromInputs();
                int idx = savedSqlServers.FindIndex(x => x.DisplayName.Equals(s.DisplayName, StringComparison.OrdinalIgnoreCase));
                if (idx >= 0) savedSqlServers[idx] = s; else savedSqlServers.Add(s);
                Directory.CreateDirectory(Path.GetDirectoryName(sqlSettingsPath)!);
                File.WriteAllText(sqlSettingsPath, JsonSerializer.Serialize(savedSqlServers.OrderBy(x => x.DisplayName).ToList(), new JsonSerializerOptions { WriteIndented = true }), Encoding.UTF8);
                LoadSqlServerSettings();
                SelectSavedServer(s.DisplayName);
                AppendStatus($"Configurazione SQL Server salvata: {s.DisplayName}");
                AppendSqlConfigLog($"Configurazione SQL Server salvata: {s.DisplayName}");
                MessageBox.Show("Configurazione salvata.", "Configurazione");
            }
            catch (Exception ex) { AppendStatus($"Errore nel salvataggio impostazioni: {ex.Message}"); AppendSqlConfigLog($"Errore nel salvataggio impostazioni: {ex.Message}"); MessageBox.Show(ex.Message, "Errore configurazione"); }
        }

        private void btnDeleteVettura_Click(object? sender, EventArgs e)
        {
            if (!sqlDeleteConnectionValidated)
            {
                MessageBox.Show("Controlla prima la connessione al server SQL.", "Attenzione");
                return;
            }

            string selectedIdVettura = cboDeleteIdVettura.SelectedItem?.ToString() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(selectedIdVettura))
            {
                MessageBox.Show("Seleziona prima un IDVettura.", "Attenzione");
                return;
            }

            DialogResult confirmation = MessageBox.Show(
                $"Confermi l'eliminazione della vettura con IDVettura={selectedIdVettura} e di tutti i punti collegati?",
                "Conferma eliminazione",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (confirmation != DialogResult.Yes)
            {
                return;
            }

            try
            {
                SqlServerSettings selectedServer = GetSelectedDeleteSavedServer();
                using SqlConnection connection = new(BuildSqlServerConnectionString(selectedServer));
                connection.Open();

                using SqlTransaction transaction = connection.BeginTransaction();
                try
                {
                    int puntiCount = ExecuteScalarInt(connection, transaction, "SELECT COUNT(*) FROM [dbo].[puntidimisurazioneteorici] WHERE CAST([idvettura] AS nvarchar(255)) = @idvettura", selectedIdVettura);
                    int vetturaCount = ExecuteScalarInt(connection, transaction, "SELECT COUNT(*) FROM [dbo].[vettura] WHERE CAST([idvettura] AS nvarchar(255)) = @idvettura", selectedIdVettura);

                    if (vetturaCount == 0)
                    {
                        throw new InvalidOperationException($"La tabella dbo.vettura non contiene una riga con IDVettura={selectedIdVettura}.");
                    }

                    int puntiDeleted = ExecuteNonQuery(connection, transaction, "DELETE FROM [dbo].[puntidimisurazioneteorici] WHERE CAST([idvettura] AS nvarchar(255)) = @idvettura", selectedIdVettura);
                    int vettureDeleted = ExecuteNonQuery(connection, transaction, "DELETE FROM [dbo].[vettura] WHERE CAST([idvettura] AS nvarchar(255)) = @idvettura", selectedIdVettura);

                    transaction.Commit();

                    deleteVetturaModelsById.Remove(selectedIdVettura);
                    ApplyDeleteIdFilter();
                    AppendDeleteStatus($"Eliminazione completata per IDVettura={selectedIdVettura}. Vetture eliminate: {vettureDeleted}/{vetturaCount}. Punti eliminati: {puntiDeleted}/{puntiCount}.");
                    MessageBox.Show("Eliminazione completata.", "SQL Server");
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
            catch (Exception ex)
            {
                AppendDeleteStatus($"Errore eliminazione vettura: {ex.Message}");
                MessageBox.Show(ex.Message, "Errore SQL Server");
            }
        }

        private void btnLoadDatabases_Click(object? sender, EventArgs e)
        {
            try
            {
                List<string> databases = LoadAvailableDatabases();
                cboDatabases.Items.Clear();
                cboDatabases.Items.AddRange(databases.Cast<object>().ToArray());

                if (cboDatabases.Items.Count > 0)
                {
                    cboDatabases.SelectedIndex = 0;
                }

                AppendStatus($"Database trovati sul server: {string.Join(", ", databases)}");
                AppendSqlConfigLog($"Database trovati sul server: {string.Join(", ", databases)}");
                MessageBox.Show("Elenco database caricato.", "SQL Server");
            }
            catch (Exception ex)
            {
                AppendStatus($"Errore nel caricamento database: {ex.Message}");
                AppendSqlConfigLog($"Errore nel caricamento database: {ex.Message}");
                MessageBox.Show(ex.Message, "Errore SQL Server");
            }
        }

        private void btnReloadProfiles_Click(object? sender, EventArgs e) => LoadSqlServerSettings();
        private void cboConfigProfiles_SelectedIndexChanged(object? sender, EventArgs e) { if (cboConfigProfiles.SelectedItem is SqlServerSettings s) LoadSettingsIntoInputs(s); }
        private void cboSavedServers_SelectedIndexChanged(object? sender, EventArgs e)
        {
            sqlConnectionValidated = false;
            SetConnectionStatus(false, false);
            if (cboSavedServers.SelectedItem is SqlServerSettings selectedServer)
            {
                AppendStatus($"Server SQL selezionato: server={selectedServer.Server}, database={selectedServer.Database}, user={selectedServer.User}");
            }
        }

        private void cboJsonSavedServers_SelectedIndexChanged(object? sender, EventArgs e)
        {
            sqlJsonConnectionValidated = false;
            SetJsonConnectionStatus(false, false);
            txtJsonFilter.Text = string.Empty;
            cboJsonIdVettura.Items.Clear();
            txtJsonModelloVettura.Text = string.Empty;
            jsonVetturaModelsById.Clear();
            if (cboJsonSavedServers.SelectedItem is SqlServerSettings selectedServer)
            {
                AppendJsonStatus($"Server SQL selezionato: server={selectedServer.Server}, database={selectedServer.Database}, user={selectedServer.User}");
            }
        }

        private void cboDeleteSavedServers_SelectedIndexChanged(object? sender, EventArgs e)
        {
            sqlDeleteConnectionValidated = false;
            SetDeleteConnectionStatus(false, false);
            txtDeleteFilter.Text = string.Empty;
            cboDeleteIdVettura.Items.Clear();
            txtDeleteModelloVettura.Text = string.Empty;
            deleteVetturaModelsById.Clear();
            if (cboDeleteSavedServers.SelectedItem is SqlServerSettings selectedServer)
            {
                AppendDeleteStatus($"Server SQL selezionato: server={selectedServer.Server}, database={selectedServer.Database}, user={selectedServer.User}");
            }
        }
        private void cboAccessTable_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cboAccessTable.SelectedItem == null) return;
            string selected = cboAccessTable.SelectedItem.ToString() ?? string.Empty;
            AppendStatus($"Tabella Access selezionata: {selected}");
            ToggleIdVetturaSelection(IsVettureTable(selected));
            if (IsVettureTable(selected)) PopulateIdVetturaCombo(selected);
        }

        private void cboIdVettura_SelectedIndexChanged(object? sender, EventArgs e)
        {
            string selectedId = cboIdVettura.SelectedItem?.ToString() ?? string.Empty;
            txtModelloVettura.Text = !string.IsNullOrWhiteSpace(selectedId) && vetturaModelsById.TryGetValue(selectedId, out string? model)
                ? model
                : string.Empty;
        }

        private void cboJsonIdVettura_SelectedIndexChanged(object? sender, EventArgs e)
        {
            string selectedId = cboJsonIdVettura.SelectedItem?.ToString() ?? string.Empty;
            txtJsonModelloVettura.Text = !string.IsNullOrWhiteSpace(selectedId) && jsonVetturaModelsById.TryGetValue(selectedId, out string? model)
                ? model
                : string.Empty;
        }

        private void cboDeleteIdVettura_SelectedIndexChanged(object? sender, EventArgs e)
        {
            string selectedId = cboDeleteIdVettura.SelectedItem?.ToString() ?? string.Empty;
            txtDeleteModelloVettura.Text = !string.IsNullOrWhiteSpace(selectedId) && deleteVetturaModelsById.TryGetValue(selectedId, out string? model)
                ? model
                : string.Empty;
        }

        private void txtJsonFilter_TextChanged(object? sender, EventArgs e)
        {
            ApplyJsonIdFilter();
        }

        private void txtDeleteFilter_TextChanged(object? sender, EventArgs e)
        {
            ApplyDeleteIdFilter();
        }

        private DataTable ReadExcelAsTable(string filePath)
        {
            using ExcelPackage package = new(new FileInfo(filePath));
            ExcelWorksheet? ws = package.Workbook.Worksheets.FirstOrDefault();
            if (ws == null || ws.Dimension == null || ws.Dimension.Rows < 2) throw new InvalidOperationException("Il file Excel deve contenere almeno una riga di intestazione e una riga di dati.");
            DataTable dt = new("ExcelData");
            for (int c = 1; c <= ws.Dimension.Columns; c++) dt.Columns.Add(string.IsNullOrWhiteSpace(ws.Cells[1, c].Text.Trim()) ? $"Column{c}" : ws.Cells[1, c].Text.Trim());
            for (int r = 2; r <= ws.Dimension.Rows; r++)
            {
                DataRow row = dt.NewRow();
                for (int c = 1; c <= ws.Dimension.Columns; c++) row[c - 1] = ws.Cells[r, c].Text.Trim();
                dt.Rows.Add(row);
            }
            return dt;
        }

        private void SendSelectedVetturaCascade()
        {
            string accessTable = GetSelectedAccessTableName();
            string selectedIdVettura = cboIdVettura.SelectedItem?.ToString() ?? throw new InvalidOperationException("Seleziona un IDVettura da inviare.");
            SqlServerSettings selectedServer = GetSelectedSavedServer();
            DataTable vettureData = FilterDataTableByColumn(ReadAccessTableData(txtAccessPath.Text, accessTable), "idvettura", selectedIdVettura, accessTable);
            string relatedPointsTable = FindRelatedPointsAccessTable();
            DataTable puntiData = FilterDataTableByColumn(ReadAccessTableData(txtAccessPath.Text, relatedPointsTable), "idvettura", selectedIdVettura, relatedPointsTable, false);

            AppendStatus($"Invio cascata IDVettura={selectedIdVettura}: server={selectedServer.Server}, database={selectedServer.Database}, tabella SQL vettura={GetSqlTargetTableName(accessTable)}, tabella SQL punti={GetSqlTargetTableName(relatedPointsTable)}");

            using SqlConnection c = new(BuildSqlServerConnectionString(selectedServer));
            c.Open();

            PreventDuplicateLoad(c, accessTable, vettureData);
            if (puntiData.Rows.Count > 0) PreventDuplicateLoad(c, relatedPointsTable, puntiData);
            ValidateTargetColumnSizes(c, GetSqlTargetTableName(accessTable), vettureData);
            if (puntiData.Rows.Count > 0) ValidateTargetColumnSizes(c, GetSqlTargetTableName(relatedPointsTable), puntiData);

            using SqlTransaction tx = c.BeginTransaction();

            string sqlVettura = BuildInsertSql(GetSqlTargetTableName(accessTable), vettureData);
            using (SqlCommand cmd = new(sqlVettura, c, tx) { CommandTimeout = 120 })
            {
                cmd.ExecuteNonQuery();
            }

            if (puntiData.Rows.Count > 0)
            {
                string sqlPunti = BuildInsertSql(GetSqlTargetTableName(relatedPointsTable), puntiData);
                using SqlCommand cmdPunti = new(sqlPunti, c, tx) { CommandTimeout = 120 };
                cmdPunti.ExecuteNonQuery();
            }

            tx.Commit();

            AppendStatus($"IDVettura {selectedIdVettura} inviato correttamente in {GetSqlTargetTableName(accessTable)} su database {selectedServer.Database}.");
            AppendStatus($"Righe collegate inviate in {GetSqlTargetTableName(relatedPointsTable)} su database {selectedServer.Database}: {puntiData.Rows.Count}.");
            CheckDuplicates(c, accessTable);
            if (puntiData.Rows.Count > 0) CheckDuplicates(c, relatedPointsTable);
            MessageBox.Show("Invio vettura e punti teorici completato correttamente.", "Operazione completata");
        }

        private void SendAccessTableData(SqlServerSettings selectedServer, string accessTable, string targetTable, DataTable data)
        {
            if (data.Rows.Count == 0)
            {
                MessageBox.Show("La tabella Access selezionata non contiene righe da inviare.", "Attenzione");
                return;
            }

            using SqlConnection c = new(BuildSqlServerConnectionString(selectedServer));
            c.Open();
            PreventDuplicateLoad(c, accessTable, data);
            ValidateTargetColumnSizes(c, targetTable, data);
            string sql = BuildInsertSql(targetTable, data);
            using SqlTransaction tx = c.BeginTransaction();
            using SqlCommand cmd = new(sql, c, tx) { CommandTimeout = 120 };
            int affected = cmd.ExecuteNonQuery();
            tx.Commit();
            AppendStatus($"Tabella Access {accessTable} inviata correttamente verso {targetTable} su database {selectedServer.Database}. Righe coinvolte: {affected}.");
            CheckDuplicates(c, accessTable);
            MessageBox.Show("Invio completato correttamente.", "Operazione completata");
        }

        private static Dictionary<string, object?>? LoadSingleSqlRow(SqlConnection connection, string tableName, string keyColumn, string keyValue)
        {
            using SqlCommand command = connection.CreateCommand();
            command.CommandText = $"SELECT * FROM {tableName} WHERE CAST([{keyColumn}] AS nvarchar(255)) = @keyValue";
            command.Parameters.AddWithValue("@keyValue", keyValue);

            using SqlDataReader reader = command.ExecuteReader();
            if (!reader.Read()) return null;

            return ReadCurrentRow(reader);
        }

        private static List<Dictionary<string, object?>> LoadSqlRows(SqlConnection connection, string tableName, string keyColumn, string keyValue)
        {
            List<Dictionary<string, object?>> rows = new();

            using SqlCommand command = connection.CreateCommand();
            command.CommandText = $"SELECT * FROM {tableName} WHERE CAST([{keyColumn}] AS nvarchar(255)) = @keyValue";
            command.Parameters.AddWithValue("@keyValue", keyValue);

            using SqlDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                rows.Add(ReadCurrentRow(reader));
            }

            return rows;
        }

        private static Dictionary<string, object?> ReadCurrentRow(SqlDataReader reader)
        {
            Dictionary<string, object?> row = new(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < reader.FieldCount; i++)
            {
                object? value = reader.IsDBNull(i) ? null : reader.GetValue(i);
                row[reader.GetName(i)] = ConvertSqlValueForJson(value);
            }

            return row;
        }

        private void PopulateJsonIdVetturaCombo(SqlConnection connection)
        {
            jsonVetturaModelsById.Clear();

            using SqlCommand command = connection.CreateCommand();
            command.CommandText = "SELECT [idvettura], [Modello] FROM [dbo].[vettura] ORDER BY TRY_CONVERT(bigint, [idvettura]), [idvettura]";

            using SqlDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                string id = reader.IsDBNull(0) ? string.Empty : Convert.ToString(reader.GetValue(0), CultureInfo.InvariantCulture) ?? string.Empty;
                if (string.IsNullOrWhiteSpace(id) || jsonVetturaModelsById.ContainsKey(id)) continue;

                string model = reader.IsDBNull(1) ? string.Empty : Convert.ToString(reader.GetValue(1), CultureInfo.InvariantCulture) ?? string.Empty;
                jsonVetturaModelsById[id] = model;
            }

            ApplyJsonIdFilter();
        }

        private void PopulateDeleteIdVetturaCombo(SqlConnection connection)
        {
            deleteVetturaModelsById.Clear();

            using SqlCommand command = connection.CreateCommand();
            command.CommandText = "SELECT [idvettura], [Modello] FROM [dbo].[vettura] ORDER BY TRY_CONVERT(bigint, [idvettura]), [idvettura]";

            using SqlDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                string id = reader.IsDBNull(0) ? string.Empty : Convert.ToString(reader.GetValue(0), CultureInfo.InvariantCulture) ?? string.Empty;
                if (string.IsNullOrWhiteSpace(id) || deleteVetturaModelsById.ContainsKey(id)) continue;

                string model = reader.IsDBNull(1) ? string.Empty : Convert.ToString(reader.GetValue(1), CultureInfo.InvariantCulture) ?? string.Empty;
                deleteVetturaModelsById[id] = model;
            }

            ApplyDeleteIdFilter();
        }

        private void ApplyJsonIdFilter()
        {
            string filter = txtJsonFilter.Text.Trim();
            string previousSelection = cboJsonIdVettura.SelectedItem?.ToString() ?? string.Empty;

            List<string> filteredIds = jsonVetturaModelsById
                .Where(entry => string.IsNullOrWhiteSpace(filter)
                    || entry.Key.Contains(filter, StringComparison.OrdinalIgnoreCase)
                    || entry.Value.Contains(filter, StringComparison.OrdinalIgnoreCase))
                .Select(entry => entry.Key)
                .ToList();

            cboJsonIdVettura.Items.Clear();
            txtJsonModelloVettura.Text = string.Empty;
            cboJsonIdVettura.Items.AddRange(filteredIds.Cast<object>().ToArray());

            if (cboJsonIdVettura.Items.Count == 0)
            {
                return;
            }

            int selectedIndex = filteredIds.FindIndex(id => id.Equals(previousSelection, StringComparison.OrdinalIgnoreCase));
            cboJsonIdVettura.SelectedIndex = selectedIndex >= 0 ? selectedIndex : 0;
        }

        private void ApplyDeleteIdFilter()
        {
            string filter = txtDeleteFilter.Text.Trim();
            string previousSelection = cboDeleteIdVettura.SelectedItem?.ToString() ?? string.Empty;

            List<string> filteredIds = deleteVetturaModelsById
                .Where(entry => string.IsNullOrWhiteSpace(filter)
                    || entry.Key.Contains(filter, StringComparison.OrdinalIgnoreCase)
                    || entry.Value.Contains(filter, StringComparison.OrdinalIgnoreCase))
                .Select(entry => entry.Key)
                .ToList();

            cboDeleteIdVettura.Items.Clear();
            txtDeleteModelloVettura.Text = string.Empty;
            cboDeleteIdVettura.Items.AddRange(filteredIds.Cast<object>().ToArray());

            if (cboDeleteIdVettura.Items.Count == 0)
            {
                return;
            }

            int selectedIndex = filteredIds.FindIndex(id => id.Equals(previousSelection, StringComparison.OrdinalIgnoreCase));
            cboDeleteIdVettura.SelectedIndex = selectedIndex >= 0 ? selectedIndex : 0;
        }

        private static int ExecuteScalarInt(SqlConnection connection, SqlTransaction transaction, string commandText, string idVettura)
        {
            using SqlCommand command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = commandText;
            command.Parameters.AddWithValue("@idvettura", idVettura);
            object? result = command.ExecuteScalar();
            return result is null or DBNull ? 0 : Convert.ToInt32(result, CultureInfo.InvariantCulture);
        }

        private static int ExecuteNonQuery(SqlConnection connection, SqlTransaction transaction, string commandText, string idVettura)
        {
            using SqlCommand command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = commandText;
            command.Parameters.AddWithValue("@idvettura", idVettura);
            return command.ExecuteNonQuery();
        }

        private static object? ConvertSqlValueForJson(object? value)
        {
            if (value is null) return null;
            if (value is DBNull) return null;
            if (value is byte[] bytes) return Convert.ToBase64String(bytes);
            if (value is DateTime dateTime) return dateTime.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
            if (value is DateTimeOffset dateTimeOffset) return dateTimeOffset.ToString("yyyy-MM-dd HH:mm:ss zzz", CultureInfo.InvariantCulture);
            return value;
        }

        private static IEnumerable<Dictionary<string, object?>> OrderPuntiTeorici(IEnumerable<Dictionary<string, object?>> points)
        {
            return points
                .OrderBy(point => GetPointAlignmentPriority(point))
                .ThenBy(point => GetPointCodeSortKey(point), StringComparer.OrdinalIgnoreCase)
                .ThenBy(point => GetPointYSignPriority(point))
                .ThenBy(point => GetPointSidePriority(point));
        }

        private static IEnumerable<Dictionary<string, object?>> PreparePuntiForSpindox(IEnumerable<Dictionary<string, object?>> points)
        {
            foreach (Dictionary<string, object?> point in points)
            {
                Dictionary<string, object?> clonedPoint = new(point, StringComparer.OrdinalIgnoreCase)
                {
                    ["CoordinataX"] = null,
                    ["CoordinataY"] = null,
                    ["CoordinataZ"] = null
                };

                yield return clonedPoint;
            }
        }

        private static int GetPointAlignmentPriority(IReadOnlyDictionary<string, object?> point)
        {
            return GetComparableIntValue(point, "Puntoallineamento") == 1 ? 0 : 1;
        }

        private static string GetPointCodeSortKey(IReadOnlyDictionary<string, object?> point)
        {
            string code = GetComparableStringValue(point, "Codice");
            return long.TryParse(code, NumberStyles.Any, CultureInfo.InvariantCulture, out long numericCode)
                ? numericCode.ToString("D20", CultureInfo.InvariantCulture)
                : code;
        }

        private static int GetPointSidePriority(IReadOnlyDictionary<string, object?> point)
        {
            int side = GetComparableIntValue(point, "lato");
            return side switch
            {
                2 => 0,
                1 => 1,
                _ => 2
            };
        }

        private static int GetPointYSignPriority(IReadOnlyDictionary<string, object?> point)
        {
            decimal y = GetComparableDecimalValue(point, "CoordinataY");
            if (y == decimal.MinValue)
            {
                y = GetComparableDecimalValue(point, "Y");
            }

            if (y == decimal.MinValue) return 3;
            if (y > 0) return 0;
            if (y == 0) return 1;
            return 2;
        }

        private static int GetComparableIntValue(IReadOnlyDictionary<string, object?> point, string key)
        {
            if (!TryGetDictionaryValue(point, key, out object? value) || value is null) return int.MaxValue;
            string rawValue = Convert.ToString(value, CultureInfo.InvariantCulture) ?? string.Empty;
            return int.TryParse(rawValue, NumberStyles.Any, CultureInfo.InvariantCulture, out int numericValue)
                ? numericValue
                : int.MaxValue;
        }

        private static decimal GetComparableDecimalValue(IReadOnlyDictionary<string, object?> point, string key)
        {
            if (!TryGetDictionaryValue(point, key, out object? value) || value is null) return decimal.MinValue;
            string rawValue = (Convert.ToString(value, CultureInfo.InvariantCulture) ?? string.Empty).Replace(",", ".");
            return decimal.TryParse(rawValue, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal numericValue)
                ? numericValue
                : decimal.MinValue;
        }

        private static string GetComparableStringValue(IReadOnlyDictionary<string, object?> point, string key)
        {
            if (!TryGetDictionaryValue(point, key, out object? value) || value is null) return string.Empty;
            return Convert.ToString(value, CultureInfo.InvariantCulture) ?? string.Empty;
        }

        private static bool TryGetDictionaryValue(IReadOnlyDictionary<string, object?> point, string key, out object? value)
        {
            foreach ((string currentKey, object? currentValue) in point)
            {
                if (currentKey.Equals(key, StringComparison.OrdinalIgnoreCase))
                {
                    value = currentValue;
                    return true;
                }
            }

            value = null;
            return false;
        }

        private static string MakeSafeFileName(string value)
        {
            string safeValue = value;
            foreach (char invalidChar in Path.GetInvalidFileNameChars())
            {
                safeValue = safeValue.Replace(invalidChar, '_');
            }

            return safeValue;
        }

        private static JsonSerializerOptions CreateJsonSerializerOptions()
        {
            return new JsonSerializerOptions
            {
                WriteIndented = true,
                DefaultIgnoreCondition = JsonIgnoreCondition.Never
            };
        }

        private List<string> ReadAccessTables(string accessFilePath)
        {
            canonicalAccessTables.Clear();
            List<string> javaTables = TryReadAccessTablesWithJava(accessFilePath);
            if (javaTables.Count > 0)
            {
                lastAccessReadMode = "UCanAccess";
                return BuildCanonicalAccessTableList(javaTables);
            }
            lastAccessReadMode = "OLE DB";
            DataTable schema = ReadAccessSchema(accessFilePath);
            List<string> tables = schema.Rows.Cast<DataRow>()
                .Select(r => r["TABLE_NAME"]?.ToString() ?? "")
                .Where(n => !string.IsNullOrWhiteSpace(n)
                    && !n.StartsWith("MSys", StringComparison.OrdinalIgnoreCase)
                    && string.Equals(rType(schema, n), "TABLE", StringComparison.OrdinalIgnoreCase))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(n => n)
                .ToList();
            return BuildCanonicalAccessTableList(tables);
            static string rType(DataTable s, string n) => s.Rows.Cast<DataRow>().First(r => (r["TABLE_NAME"]?.ToString() ?? "") == n)["TABLE_TYPE"]?.ToString() ?? "";
        }

        private List<string> BuildCanonicalAccessTableList(IEnumerable<string> tables)
        {
            List<string> availableTables = tables
                .Where(name => !string.IsNullOrWhiteSpace(name))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            string? vetturaTable = availableTables.FirstOrDefault(IsVettureTable);
            if (!string.IsNullOrWhiteSpace(vetturaTable))
            {
                canonicalAccessTables["Vettura"] = vetturaTable;
            }

            string? puntiTable = FindCanonicalPuntiTable(availableTables);
            if (!string.IsNullOrWhiteSpace(puntiTable))
            {
                canonicalAccessTables["Puntidimisurazioneteorici"] = puntiTable;
            }

            return canonicalAccessTables.Keys
                .OrderBy(GetAccessTableSortOrder)
                .ThenBy(name => name, StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        private string? FindCanonicalPuntiTable(IEnumerable<string> tables)
        {
            string[] candidates =
            [
                "Puntidimisurazioneteorici",
                "Puntidimisurazioniteorici",
                "Idpuntidimisurazioneteorici",
                "Idpuntidimisurazioniteorici"
            ];

            foreach (string candidate in candidates)
            {
                string? exactMatch = tables.FirstOrDefault(table => table.Equals(candidate, StringComparison.OrdinalIgnoreCase));
                if (!string.IsNullOrWhiteSpace(exactMatch))
                {
                    return exactMatch;
                }
            }

            return null;
        }

        private int GetAccessTableSortOrder(string tableName)
        {
            if (IsVettureTable(tableName)) return 0;
            if (tableName.Equals("Puntidimisurazioneteorici", StringComparison.OrdinalIgnoreCase)) return 1;
            return 99;
        }

        private DataTable ReadAccessTableData(string filePath, string tableName)
        {
            DataTable javaData = TryReadAccessTableDataWithJava(filePath, tableName);
            if (javaData.Columns.Count > 0) { lastAccessReadMode = "UCanAccess"; NormalizeAccessData(javaData); return javaData; }
            lastAccessReadMode = "OLE DB";
            foreach (string provider in GetAccessProviders(filePath))
            {
                try
                {
                    using OleDbConnection c = new(BuildAccessConnectionString(provider, filePath));
                    c.Open();
                    using OleDbDataAdapter da = new($"SELECT * FROM [{tableName}]", c);
                    DataTable dt = new(tableName);
                    da.Fill(dt);
                    NormalizeAccessData(dt);
                    return dt;
                }
                catch { }
            }
            throw new InvalidOperationException("Impossibile leggere i dati della tabella Access.");
        }

        private List<string> TryReadAccessTablesWithJava(string filePath)
        {
            string output = ExecuteJavaHelper($"tables \"{filePath}\"");
            return output.Split([Environment.NewLine], StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).Where(x => x.Length > 0).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(x => x).ToList();
        }

        private DataTable TryReadAccessTableDataWithJava(string filePath, string tableName)
        {
            string output = ExecuteJavaHelper($"dump \"{filePath}\" \"{tableName}\"");
            if (string.IsNullOrWhiteSpace(output)) return new();
            string[] lines = output.Split([Environment.NewLine], StringSplitOptions.None);
            if (lines.Length == 0 || string.IsNullOrWhiteSpace(lines[0])) return new();
            DataTable dt = new(tableName);
            string[] headers = lines[0].Split('\t').Select(UnescapeTsvValue).Select(x => x ?? "").ToArray();
            foreach (string h in headers) dt.Columns.Add(h);
            for (int i = 1; i < lines.Length; i++)
            {
                if (string.IsNullOrEmpty(lines[i])) continue;
                string?[] vals = lines[i].Split('\t').Select(UnescapeTsvValue).ToArray();
                DataRow row = dt.NewRow();
                for (int c = 0; c < headers.Length; c++) row[c] = c < vals.Length && vals[c] != null ? vals[c]! : DBNull.Value;
                dt.Rows.Add(row);
            }
            return dt;
        }

        private string ExecuteJavaHelper(string args)
        {
            string? java = FindJavaExecutable();
            string cls = Path.Combine(ucanAccessFolder, "AccessTableReader.class");
            List<string> jars = GetUCanAccessJarFiles();
            if (string.IsNullOrWhiteSpace(java) || !File.Exists(cls) || jars.Count == 0) return string.Empty;
            string cp = string.Join(Path.PathSeparator, jars);
            ProcessStartInfo psi = new() { FileName = java, Arguments = $"-cp \"{cp}{Path.PathSeparator}{ucanAccessFolder}\" AccessTableReader {args}", UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true, RedirectStandardError = true };
            using Process p = Process.Start(psi) ?? throw new InvalidOperationException("Impossibile avviare il runtime Java per UCanAccess.");
            string output = p.StandardOutput.ReadToEnd(); string error = p.StandardError.ReadToEnd(); p.WaitForExit();
            if (p.ExitCode != 0) throw new InvalidOperationException($"Errore UCanAccess:{Environment.NewLine}{error}");
            return output;
        }

        private static DataTable ReadAccessSchema(string filePath)
        {
            List<string> errors = new();
            foreach (string provider in GetAccessProviders(filePath))
            {
                try { using OleDbConnection c = new(BuildAccessConnectionString(provider, filePath)); c.Open(); return c.GetSchema("Tables"); }
                catch (Exception ex) { errors.Add($"{provider}: {ex.Message}"); }
            }
            throw new InvalidOperationException("Nessun provider OLE DB compatibile e' disponibile per il file Access." + Environment.NewLine + string.Join(Environment.NewLine, errors));
        }

        private void PreventDuplicateLoad(SqlConnection c, string accessTable, DataTable dt)
        {
            (string tableName, string columnName) = GetDuplicateCheckDefinition(accessTable);
            if (!dt.Columns.Contains(columnName)) throw new InvalidOperationException($"La tabella caricata non contiene la colonna chiave {columnName}.");
            List<string> keys = dt.Rows.Cast<DataRow>().Select(r => r[columnName] == DBNull.Value ? "" : r[columnName]?.ToString() ?? "").Where(v => !string.IsNullOrWhiteSpace(v)).ToList();
            if (keys.Count == 0) throw new InvalidOperationException($"Nella tabella Access non e' stata trovata alcuna colonna {columnName} valorizzata.");
            List<string> dupSource = keys.GroupBy(v => v, StringComparer.OrdinalIgnoreCase).Where(g => g.Count() > 1).Select(g => $"{g.Key} -> {g.Count()} righe nella tabella Access").ToList();
            if (dupSource.Count > 0) throw new InvalidOperationException($"Duplicati trovati nella tabella Access per la colonna {columnName}:{Environment.NewLine}{string.Join(Environment.NewLine, dupSource)}");
            List<string> dupDb = FindExistingKeys(c, tableName, columnName, keys);
            if (dupDb.Count > 0) throw new InvalidOperationException($"Caricamento bloccato. I seguenti valori di {columnName} esistono gia' in {tableName}:{Environment.NewLine}{string.Join(Environment.NewLine, dupDb)}");
            AppendStatus($"Controllo preventivo completato: nessun duplicato trovato per {columnName}.");
        }

        private void CheckDuplicates(SqlConnection c, string accessTable)
        {
            (string tableName, string columnName) = GetDuplicateCheckDefinition(accessTable);
            string query = $"SELECT [{columnName}], COUNT(*) AS DuplicateCount FROM {tableName} GROUP BY [{columnName}] HAVING COUNT(*) > 1 ORDER BY DuplicateCount DESC, [{columnName}]";
            using SqlCommand cmd = new(query, c); using SqlDataReader r = cmd.ExecuteReader();
            List<string> found = new();
            while (r.Read()) found.Add($"{columnName}={(r.IsDBNull(0) ? "NULL" : r.GetValue(0).ToString() ?? "NULL")} -> {r.GetInt32(1)} righe");
            AppendStatus(found.Count == 0 ? $"Nessun duplicato trovato in {tableName} sulla colonna {columnName}." : $"Duplicati trovati in {tableName} sulla colonna {columnName}:{Environment.NewLine}{string.Join(Environment.NewLine, found)}");
        }

        private void ValidateTargetColumnSizes(SqlConnection connection, string targetTable, DataTable data)
        {
            Dictionary<string, int> stringLimits = LoadStringColumnLimits(connection, targetTable);
            if (stringLimits.Count == 0) return;

            List<string> violations = new();

            for (int rowIndex = 0; rowIndex < data.Rows.Count; rowIndex++)
            {
                DataRow row = data.Rows[rowIndex];

                foreach (DataColumn column in data.Columns)
                {
                    if (!stringLimits.TryGetValue(column.ColumnName, out int maxLength)) continue;
                    if (row[column] == DBNull.Value) continue;

                    string value = NormalizeAccessValue(row[column]?.ToString()) ?? string.Empty;
                    if (value.Length <= maxLength) continue;

                    string preview = value.Length > 80 ? value[..80] + "..." : value;
                    violations.Add($"Riga {rowIndex + 1}, colonna {column.ColumnName}: lunghezza {value.Length}, massimo {maxLength}, valore '{preview}'");

                    if (violations.Count >= 10)
                    {
                        break;
                    }
                }

                if (violations.Count >= 10)
                {
                    break;
                }
            }

            if (violations.Count > 0)
            {
                throw new InvalidOperationException(
                    $"Caricamento bloccato: alcuni valori non entrano nelle colonne di {targetTable}.{Environment.NewLine}{string.Join(Environment.NewLine, violations)}");
            }
        }

        private static Dictionary<string, int> LoadStringColumnLimits(SqlConnection connection, string targetTable)
        {
            Dictionary<string, int> limits = new(StringComparer.OrdinalIgnoreCase);

            using SqlCommand command = connection.CreateCommand();
            command.CommandText =
                """
                SELECT c.name,
                       t.name AS system_type_name,
                       c.max_length
                FROM sys.columns c
                INNER JOIN sys.types t ON c.user_type_id = t.user_type_id
                WHERE c.object_id = OBJECT_ID(@tableName)
                  AND t.name IN ('varchar', 'nvarchar', 'char', 'nchar')
                ORDER BY c.column_id
                """;
            command.Parameters.AddWithValue("@tableName", targetTable);

            using SqlDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                string columnName = reader.GetString(0);
                string systemTypeName = reader.GetString(1);
                short maxLength = reader.GetInt16(2);

                if (maxLength < 0) continue;

                int normalizedLength = systemTypeName is "nvarchar" or "nchar"
                    ? maxLength / 2
                    : maxLength;

                limits[columnName] = normalizedLength;
            }

            return limits;
        }

        private static void NormalizeAccessData(DataTable data)
        {
            foreach (DataRow row in data.Rows)
            {
                foreach (DataColumn column in data.Columns)
                {
                    if (row[column] == DBNull.Value) continue;

                    string? normalizedValue = NormalizeAccessValue(row[column]?.ToString());
                    row[column] = normalizedValue is null ? DBNull.Value : normalizedValue;
                }
            }
        }

        private string BuildInsertSql(string targetTable, DataTable dt)
        {
            StringBuilder sql = new();
            string[] headers = dt.Columns.Cast<DataColumn>().Select(c => c.ColumnName).ToArray();
            sql.AppendLine($"INSERT INTO {targetTable} ("); sql.AppendLine("    " + string.Join(", ", headers)); sql.AppendLine(")"); sql.AppendLine("VALUES");
            for (int r = 0; r < dt.Rows.Count; r++)
            {
                sql.Append("    (");
                for (int c = 0; c < dt.Columns.Count; c++)
                {
                    string text = dt.Rows[r][c] == DBNull.Value ? "" : Convert.ToString(dt.Rows[r][c], CultureInfo.InvariantCulture) ?? "";
                    sql.Append(FormatSqlValue(text));
                    if (c < dt.Columns.Count - 1) sql.Append(", ");
                }
                sql.Append(r < dt.Rows.Count - 1 ? "),\n" : ");\n");
            }
            return sql.ToString();
        }

        private void PopulateIdVetturaCombo(string accessTable)
        {
            cboIdVettura.Items.Clear();
            vetturaModelsById.Clear();
            txtModelloVettura.Text = string.Empty;

            try
            {
                DataTable vetture = ReadAccessTableData(txtAccessPath.Text, accessTable);

                if (!vetture.Columns.Contains("idvettura"))
                {
                    AppendStatus("La tabella Vetture non contiene la colonna idvettura.");
                    return;
                }

                string? modelloColumnName = vetture.Columns
                    .Cast<DataColumn>()
                    .Select(column => column.ColumnName)
                    .FirstOrDefault(name => name.Equals("Modello", StringComparison.OrdinalIgnoreCase));

                List<string> ids = vetture.Rows
                    .Cast<DataRow>()
                    .Select(row => row["idvettura"] == DBNull.Value ? string.Empty : row["idvettura"]?.ToString() ?? string.Empty)
                    .Where(value => !string.IsNullOrWhiteSpace(value))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .OrderBy(value => value, StringComparer.OrdinalIgnoreCase)
                    .ToList();

                foreach (DataRow row in vetture.Rows)
                {
                    string idValue = row["idvettura"] == DBNull.Value ? string.Empty : row["idvettura"]?.ToString() ?? string.Empty;
                    if (string.IsNullOrWhiteSpace(idValue) || vetturaModelsById.ContainsKey(idValue)) continue;

                    string modelValue = string.Empty;
                    if (!string.IsNullOrWhiteSpace(modelloColumnName) && vetture.Columns.Contains(modelloColumnName))
                    {
                        modelValue = row[modelloColumnName] == DBNull.Value ? string.Empty : row[modelloColumnName]?.ToString() ?? string.Empty;
                    }

                    vetturaModelsById[idValue] = modelValue;
                }

                cboIdVettura.Items.AddRange(ids.Cast<object>().ToArray());
                if (cboIdVettura.Items.Count > 0) cboIdVettura.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                AppendStatus($"Errore caricamento IDVettura: {ex.Message}");
            }
        }

        private void ToggleIdVetturaSelection(bool visible)
        {
            lblIdVettura.Visible = visible;
            cboIdVettura.Visible = visible;
            lblModelloVettura.Visible = visible;
            txtModelloVettura.Visible = visible;
            chkSendRelatedPoints.Visible = visible;
            chkSendRelatedPoints.Checked = visible;
            if (!visible)
            {
                cboIdVettura.Items.Clear();
                txtModelloVettura.Text = string.Empty;
                vetturaModelsById.Clear();
            }
        }

        private static bool IsVettureTable(string tableName)
        {
            return tableName.Equals("Vettura", StringComparison.OrdinalIgnoreCase) ||
                   tableName.Equals("Vetture", StringComparison.OrdinalIgnoreCase);
        }

        private string FindRelatedPointsAccessTable()
        {
            if (canonicalAccessTables.TryGetValue("Puntidimisurazioneteorici", out string? mappedTable) && !string.IsNullOrWhiteSpace(mappedTable))
            {
                return mappedTable;
            }

            string[] candidates =
            [
                "Idpuntidimisurazioniteorici",
                "Idpuntidimisurazioneteorici",
                "Puntidimisurazioniteorici",
                "Puntidimisurazioneteorici"
            ];

            foreach (string candidate in candidates)
            {
                string? match = loadedAccessTables.FirstOrDefault(table => table.Equals(candidate, StringComparison.OrdinalIgnoreCase));
                if (!string.IsNullOrWhiteSpace(match)) return match;
            }

            string? fuzzy = loadedAccessTables.FirstOrDefault(table => table.Contains("puntidimisurazione", StringComparison.OrdinalIgnoreCase));
            if (!string.IsNullOrWhiteSpace(fuzzy)) return fuzzy;

            throw new InvalidOperationException("Non e' stata trovata la tabella Access dei punti di misurazione teorici.");
        }

        private static DataTable FilterDataTableByColumn(DataTable source, string columnName, string value, string tableName, bool requireAtLeastOne = true)
        {
            if (!source.Columns.Contains(columnName))
            {
                throw new InvalidOperationException($"La tabella {tableName} non contiene la colonna {columnName}.");
            }

            DataTable filtered = source.Clone();

            foreach (DataRow row in source.Rows)
            {
                string current = row[columnName] == DBNull.Value ? string.Empty : row[columnName]?.ToString() ?? string.Empty;
                if (current.Equals(value, StringComparison.OrdinalIgnoreCase))
                {
                    filtered.ImportRow(row);
                }
            }

            if (requireAtLeastOne && filtered.Rows.Count == 0)
            {
                throw new InvalidOperationException($"Nella tabella {tableName} non e' stata trovata alcuna riga con {columnName} = {value}.");
            }

            return filtered;
        }

        private string GetSelectedAccessTableName()
        {
            string selectedTable = cboAccessTable.SelectedItem?.ToString() ?? throw new InvalidOperationException("Seleziona la tabella Access da inviare.");
            return canonicalAccessTables.TryGetValue(selectedTable, out string? mappedTable) && !string.IsNullOrWhiteSpace(mappedTable)
                ? mappedTable
                : selectedTable;
        }
        private (string tableName, string columnName) GetDuplicateCheckDefinition(string table)
            => IsVettureTable(table)
                ? ("[dbo].[vettura]", "idvettura")
                : ("[dbo].[puntidimisurazioneteorici]", "idPuntoDiMisurazioneTeorico");

        private string GetSqlTargetTableName(string table)
            => IsVettureTable(table)
                ? "[dbo].[vettura]"
                : "[dbo].[puntidimisurazioneteorici]";
        private SqlServerSettings GetSelectedSavedServer() => cboSavedServers.SelectedItem as SqlServerSettings ?? throw new InvalidOperationException("Seleziona un server SQL salvato.");
        private SqlServerSettings GetSelectedJsonSavedServer() => cboJsonSavedServers.SelectedItem as SqlServerSettings ?? throw new InvalidOperationException("Seleziona un server SQL salvato.");
        private SqlServerSettings GetSelectedDeleteSavedServer() => cboDeleteSavedServers.SelectedItem as SqlServerSettings ?? throw new InvalidOperationException("Seleziona un server SQL salvato.");

        private SqlServerSettings BuildSettingsFromInputs()
        {
            if (string.IsNullOrWhiteSpace(txtServer.Text) || cboDatabases.SelectedItem == null || string.IsNullOrWhiteSpace(txtUser.Text)) throw new InvalidOperationException("Compila server, carica/seleziona database e inserisci lo user SQL Server.");
            return new SqlServerSettings { Server = txtServer.Text.Trim(), Database = cboDatabases.SelectedItem.ToString() ?? string.Empty, User = txtUser.Text.Trim(), Password = txtPassword.Text };
        }

        private static string BuildSqlServerConnectionString(SqlServerSettings s) => new SqlConnectionStringBuilder { DataSource = s.Server, InitialCatalog = s.Database, UserID = s.User, Password = s.Password, TrustServerCertificate = true, Encrypt = true, ConnectTimeout = 15 }.ConnectionString;

        private void LoadSqlServerSettings()
        {
            savedSqlServers.Clear();
            if (File.Exists(sqlSettingsPath))
            {
                List<SqlServerSettings>? items = JsonSerializer.Deserialize<List<SqlServerSettings>>(File.ReadAllText(sqlSettingsPath, Encoding.UTF8));
                if (items != null) savedSqlServers.AddRange(items.Where(IsValidProfile));
            }
            cboSavedServers.Items.Clear(); cboJsonSavedServers.Items.Clear(); cboDeleteSavedServers.Items.Clear(); cboConfigProfiles.Items.Clear();
            foreach (SqlServerSettings s in savedSqlServers.OrderBy(x => x.DisplayName))
            {
                cboSavedServers.Items.Add(s);
                cboJsonSavedServers.Items.Add(s);
                cboDeleteSavedServers.Items.Add(s);
                cboConfigProfiles.Items.Add(s);
            }
            if (cboSavedServers.Items.Count > 0)
            {
                cboSavedServers.SelectedIndex = 0;
                cboJsonSavedServers.SelectedIndex = 0;
                cboDeleteSavedServers.SelectedIndex = 0;
                cboConfigProfiles.SelectedIndex = 0;
            }
            else
            {
                SetConnectionStatus(false, false);
                SetJsonConnectionStatus(false, false);
                SetDeleteConnectionStatus(false, false);
            }
            AppendStatus("Elenco server SQL ricaricato.");
            AppendSqlConfigLog("Elenco server SQL ricaricato.");
            AppendJsonStatus("Elenco server SQL ricaricato.");
            AppendDeleteStatus("Elenco server SQL ricaricato.");
        }

        private void SelectSavedServer(string displayName)
        {
            for (int i = 0; i < cboSavedServers.Items.Count; i++) if (cboSavedServers.Items[i] is SqlServerSettings saved && saved.DisplayName.Equals(displayName, StringComparison.OrdinalIgnoreCase)) cboSavedServers.SelectedIndex = i;
            for (int i = 0; i < cboJsonSavedServers.Items.Count; i++) if (cboJsonSavedServers.Items[i] is SqlServerSettings json && json.DisplayName.Equals(displayName, StringComparison.OrdinalIgnoreCase)) cboJsonSavedServers.SelectedIndex = i;
            for (int i = 0; i < cboDeleteSavedServers.Items.Count; i++) if (cboDeleteSavedServers.Items[i] is SqlServerSettings delete && delete.DisplayName.Equals(displayName, StringComparison.OrdinalIgnoreCase)) cboDeleteSavedServers.SelectedIndex = i;
            for (int i = 0; i < cboConfigProfiles.Items.Count; i++) if (cboConfigProfiles.Items[i] is SqlServerSettings config && config.DisplayName.Equals(displayName, StringComparison.OrdinalIgnoreCase)) cboConfigProfiles.SelectedIndex = i;
        }

        private void LoadSettingsIntoInputs(SqlServerSettings s)
        {
            txtServer.Text = s.Server ?? "";
            txtUser.Text = s.User ?? "";
            txtPassword.Text = s.Password ?? "";

            cboDatabases.Items.Clear();
            if (!string.IsNullOrWhiteSpace(s.Database))
            {
                cboDatabases.Items.Add(s.Database);
                cboDatabases.SelectedIndex = 0;
            }
        }
        private void SetConnectionStatus(bool attempted, bool success) { lblConnectionState.Text = !attempted ? "Connessione al Server SQL non verificata" : success ? "Connessione al Server SQL avvenuta con Successo" : "Connessione Al server SQL non riuscita"; lblConnectionState.BackColor = !attempted ? SystemColors.ControlLight : success ? Color.Honeydew : Color.MistyRose; lblConnectionState.ForeColor = !attempted ? Color.Black : success ? Color.DarkGreen : Color.DarkRed; }
        private void SetJsonConnectionStatus(bool attempted, bool success) { lblJsonConnectionState.Text = !attempted ? "Connessione al Server SQL non verificata" : success ? "Connessione al Server SQL avvenuta con Successo" : "Connessione Al server SQL non riuscita"; lblJsonConnectionState.BackColor = !attempted ? SystemColors.ControlLight : success ? Color.Honeydew : Color.MistyRose; lblJsonConnectionState.ForeColor = !attempted ? Color.Black : success ? Color.DarkGreen : Color.DarkRed; }
        private void SetDeleteConnectionStatus(bool attempted, bool success) { lblDeleteConnectionState.Text = !attempted ? "Connessione al Server SQL non verificata" : success ? "Connessione al Server SQL avvenuta con Successo" : "Connessione Al server SQL non riuscita"; lblDeleteConnectionState.BackColor = !attempted ? SystemColors.ControlLight : success ? Color.Honeydew : Color.MistyRose; lblDeleteConnectionState.ForeColor = !attempted ? Color.Black : success ? Color.DarkGreen : Color.DarkRed; }
        private static bool IsValidProfile(SqlServerSettings s) => !string.IsNullOrWhiteSpace(s.Server) && !string.IsNullOrWhiteSpace(s.Database) && !string.IsNullOrWhiteSpace(s.User);
        private void AppendStatus(string message) => txtStatus.Text = txtStatus.TextLength == 0 ? $"[{DateTime.Now:dd/MM/yyyy HH:mm:ss}] {message}" : txtStatus.Text + Environment.NewLine + $"[{DateTime.Now:dd/MM/yyyy HH:mm:ss}] {message}";
        private void AppendSqlConfigLog(string message) => txtSqlConfigLog.Text = txtSqlConfigLog.TextLength == 0 ? $"[{DateTime.Now:dd/MM/yyyy HH:mm:ss}] {message}" : txtSqlConfigLog.Text + Environment.NewLine + $"[{DateTime.Now:dd/MM/yyyy HH:mm:ss}] {message}";
        private void AppendJsonStatus(string message) => txtJsonStatus.Text = txtJsonStatus.TextLength == 0 ? $"[{DateTime.Now:dd/MM/yyyy HH:mm:ss}] {message}" : txtJsonStatus.Text + Environment.NewLine + $"[{DateTime.Now:dd/MM/yyyy HH:mm:ss}] {message}";
        private void AppendDeleteStatus(string message) => txtDeleteStatus.Text = txtDeleteStatus.TextLength == 0 ? $"[{DateTime.Now:dd/MM/yyyy HH:mm:ss}] {message}" : txtDeleteStatus.Text + Environment.NewLine + $"[{DateTime.Now:dd/MM/yyyy HH:mm:ss}] {message}";

        private List<string> LoadAvailableDatabases()
        {
            if (string.IsNullOrWhiteSpace(txtServer.Text) || string.IsNullOrWhiteSpace(txtUser.Text))
            {
                throw new InvalidOperationException("Inserisci server, user e password prima di caricare i database.");
            }

            SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder
            {
                DataSource = txtServer.Text.Trim(),
                InitialCatalog = "master",
                UserID = txtUser.Text.Trim(),
                Password = txtPassword.Text,
                TrustServerCertificate = true,
                Encrypt = true,
                ConnectTimeout = 15
            };

            using SqlConnection connection = new(builder.ConnectionString);
            connection.Open();

            using SqlCommand command = new("SELECT name FROM sys.databases WHERE state = 0 ORDER BY name", connection);
            using SqlDataReader reader = command.ExecuteReader();

            List<string> databases = new();
            while (reader.Read())
            {
                databases.Add(reader.GetString(0));
            }

            if (databases.Count == 0)
            {
                throw new InvalidOperationException("Nessun database disponibile trovato sul server.");
            }

            return databases;
        }

        private static List<string> FindExistingKeys(SqlConnection c, string tableName, string columnName, List<string> keys)
        {
            List<string> duplicates = new();
            foreach (IEnumerable<string> chunk in keys.Distinct(StringComparer.OrdinalIgnoreCase).Chunk(500))
            {
                List<string> values = chunk.ToList(); List<string> names = new(); using SqlCommand cmd = c.CreateCommand();
                for (int i = 0; i < values.Count; i++) { string n = $"@p{i}"; names.Add(n); cmd.Parameters.AddWithValue(n, values[i]); }
                cmd.CommandText = $"SELECT [{columnName}] FROM {tableName} WHERE CAST([{columnName}] AS nvarchar(255)) IN ({string.Join(", ", names)})";
                using SqlDataReader r = cmd.ExecuteReader(); while (r.Read()) duplicates.Add(r.GetValue(0).ToString() ?? "");
            }
            return duplicates.Where(v => !string.IsNullOrWhiteSpace(v)).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(v => v, StringComparer.OrdinalIgnoreCase).ToList();
        }

        private static List<string> GetAccessProviders(string filePath) => Path.GetExtension(filePath).ToLowerInvariant() switch { ".mdb" => ["Microsoft.Jet.OLEDB.4.0"], ".accdb" => ["Microsoft.ACE.OLEDB.16.0", "Microsoft.ACE.OLEDB.12.0"], _ => throw new NotSupportedException("Formato Access non supportato.") };
        private static string BuildAccessConnectionString(string provider, string filePath) => provider == "Microsoft.Jet.OLEDB.4.0" ? $"Provider={provider};Data Source={filePath};" : $"Provider={provider};Data Source={filePath};Persist Security Info=False;";

        private string? FindJavaExecutable()
        {
            string? javaHome = Environment.GetEnvironmentVariable("JAVA_HOME");
            if (!string.IsNullOrWhiteSpace(javaHome) && File.Exists(Path.Combine(javaHome, "bin", "java.exe"))) return Path.Combine(javaHome, "bin", "java.exe");
            string? path = Environment.GetEnvironmentVariable("PATH");
            if (!string.IsNullOrWhiteSpace(path)) foreach (string part in path.Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries)) if (File.Exists(Path.Combine(part.Trim(), "java.exe"))) return Path.Combine(part.Trim(), "java.exe");
            string[] known = [@"C:\Program Files\Java\jre1.8.0_481\bin\java.exe", @"C:\Program Files\Android\jdk\jdk-8.0.302.8-hotspot\jdk8u302-b08\bin\java.exe", @"C:\Program Files\JetBrains\PyCharm 2024.3.5\jbr\bin\java.exe", @"C:\Program Files\Adobe\Adobe Animate 2024\jre\bin\java.exe"];
            return known.FirstOrDefault(File.Exists);
        }

        private List<string> GetUCanAccessJarFiles() => !Directory.Exists(ucanAccessFolder) ? new() : Directory.GetFiles(ucanAccessFolder, "*.jar", SearchOption.AllDirectories).OrderBy(x => x, StringComparer.OrdinalIgnoreCase).ToList();
        private static string? UnescapeTsvValue(string value)
        {
            if (value == "\\N") return null;
            StringBuilder builder = new(value.Length);

            for (int i = 0; i < value.Length; i++)
            {
                char current = value[i];
                if (current == '\\' && i + 1 < value.Length)
                {
                    char next = value[i + 1];
                    switch (next)
                    {
                        case 't':
                            builder.Append('\t');
                            i++;
                            continue;
                        case 'n':
                            builder.Append('\n');
                            i++;
                            continue;
                        case 'r':
                            builder.Append('\r');
                            i++;
                            continue;
                        case '\\':
                            builder.Append('\\');
                            i++;
                            continue;
                    }
                }

                builder.Append(current);
            }

            return NormalizeAccessValue(builder.ToString());
        }
        private static void OpenPreviewInNotepad(string path) => Process.Start(new ProcessStartInfo { FileName = "notepad.exe", Arguments = $"\"{path}\"", UseShellExecute = true });
        private static string FormatSqlValue(string value)
        {
            string? normalizedValue = NormalizeAccessValue(value);
            if (string.IsNullOrWhiteSpace(normalizedValue)) return "NULL";
            return double.TryParse(normalizedValue.Replace(",", "."), NumberStyles.Any, CultureInfo.InvariantCulture, out _)
                ? normalizedValue.Replace(",", ".")
                : $"'{normalizedValue.Replace("'", "''")}'";
        }

        private static string? NormalizeAccessValue(string? value)
        {
            if (value == null) return null;

            string trimmed = value.Trim();
            if (trimmed.Length == 0) return null;
            if (trimmed.Equals("\\N", StringComparison.OrdinalIgnoreCase)) return null;
            if (trimmed.Equals("NULL", StringComparison.OrdinalIgnoreCase)) return null;

            return trimmed;
        }

        private sealed class SqlServerSettings
        {
            public string? Server { get; set; }
            public string? Database { get; set; }
            public string? User { get; set; }
            public string? Password { get; set; }
            public string DisplayName => $"{Server} | {Database} | {User}";
            public override string ToString() => DisplayName;
        }
    }
}
