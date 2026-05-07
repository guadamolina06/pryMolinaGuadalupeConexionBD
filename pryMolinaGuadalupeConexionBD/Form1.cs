using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.OleDb;
using System.IO;

namespace pryMolinaGuadalupeConexionBD
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.Text = "Conexión a Base de Datos";
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            openFileDialog1.InitialDirectory = Application.StartupPath; // ← ajusta esto
            openFileDialog1.Filter = "SQL Server Database|*.mdf|All Files|*.*";
            openFileDialog1.Title = "Seleccionar Base de Datos";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                txtDBPath.Text = openFileDialog1.FileName;
                try
                {
                    LoadTableList(openFileDialog1.FileName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al listar tablas: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void LoadTableList(string dbPath)
        {
            cmbTables.Items.Clear();

            string ext = Path.GetExtension(dbPath).ToLowerInvariant();
            string connStr = string.Empty;

            if (ext == ".accdb")
            {
                connStr = $"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={dbPath};Persist Security Info=False;";
            }
            else if (ext == ".mdb")
            {
                connStr = $"Provider=Microsoft.Jet.OLEDB.4.0;Data Source={dbPath};";
            }
            else
            {
                throw new InvalidOperationException("Formato de archivo no soportado. Seleccione .accdb o .mdb.");
            }

            using (var conn = new OleDbConnection(connStr))
            {
                conn.Open();
                // Obtener esquema de tablas
                DataTable schema = conn.GetSchema("Tables");

                foreach (DataRow row in schema.Rows)
                {
                    string tableType = row["TABLE_TYPE"].ToString();
                    if (tableType.Equals("TABLE", StringComparison.OrdinalIgnoreCase))
                    {
                        string tableName = row["TABLE_NAME"].ToString();
                        // Omitir tablas del sistema
                        if (!tableName.StartsWith("MSys", StringComparison.OrdinalIgnoreCase))
                        {
                            cmbTables.Items.Add(tableName);
                        }
                    }
                }

                if (cmbTables.Items.Count > 0)
                {
                    cmbTables.SelectedIndex = 0;
                }
            }
        }

        private void btnLoadData_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDBPath.Text))
            {
                MessageBox.Show("Seleccione primero un fichero de base de datos.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (cmbTables.SelectedItem == null)
            {
                MessageBox.Show("Seleccione primero una tabla de la lista.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string tableName = cmbTables.SelectedItem.ToString();
            string dbPath = txtDBPath.Text;

            try
            {
                DataTable dt = LoadTableData(dbPath, tableName);
                dgvData.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private DataTable LoadTableData(string dbPath, string tableName)
        {
            string ext = Path.GetExtension(dbPath).ToLowerInvariant();
            string connStr = string.Empty;

            if (ext == ".accdb")
            {
                connStr = $"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={dbPath};Persist Security Info=False;";
            }
            else if (ext == ".mdb")
            {
                connStr = $"Provider=Microsoft.Jet.OLEDB.4.0;Data Source={dbPath};";
            }
            else
            {
                throw new InvalidOperationException("Formato de archivo no soportado. Seleccione .accdb o .mdb.");
            }

            // Asegurarse de encerrar el nombre de la tabla entre corchetes por si tiene espacios
            string safeTableName = tableName;
            if (!safeTableName.StartsWith("[") && !safeTableName.EndsWith("]"))
            {
                safeTableName = "[" + safeTableName + "]";
            }

            string sql = $"SELECT * FROM {safeTableName}";

            using (var conn = new OleDbConnection(connStr))
            using (var adapter = new OleDbDataAdapter(sql, conn))
            {
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }
    }
}
