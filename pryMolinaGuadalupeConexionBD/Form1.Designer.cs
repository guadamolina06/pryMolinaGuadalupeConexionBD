namespace pryMolinaGuadalupeConexionBD
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Text = "Form1";

            // Controles añadidos
            this.txtDBPath = new System.Windows.Forms.TextBox();
            this.btnBrowse = new System.Windows.Forms.Button();
            this.cmbTables = new System.Windows.Forms.ComboBox();
            this.btnLoadData = new System.Windows.Forms.Button();
            this.dgvData = new System.Windows.Forms.DataGridView();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();

            // txtDBPath
            this.txtDBPath.Location = new System.Drawing.Point(12, 12);
            this.txtDBPath.Name = "txtDBPath";
            this.txtDBPath.Size = new System.Drawing.Size(560, 20);
            this.txtDBPath.ReadOnly = true;

            // btnBrowse
            this.btnBrowse.Location = new System.Drawing.Point(580, 10);
            this.btnBrowse.Name = "btnBrowse";
            this.btnBrowse.Size = new System.Drawing.Size(75, 23);
            this.btnBrowse.Text = "Examinar";
            this.btnBrowse.UseVisualStyleBackColor = true;
            this.btnBrowse.Click += new System.EventHandler(this.btnBrowse_Click);

            // cmbTables
            this.cmbTables.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTables.Location = new System.Drawing.Point(12, 45);
            this.cmbTables.Name = "cmbTables";
            this.cmbTables.Size = new System.Drawing.Size(400, 21);

            // btnLoadData
            this.btnLoadData.Location = new System.Drawing.Point(430, 43);
            this.btnLoadData.Name = "btnLoadData";
            this.btnLoadData.Size = new System.Drawing.Size(100, 23);
            this.btnLoadData.Text = "Cargar tabla";
            this.btnLoadData.UseVisualStyleBackColor = true;
            this.btnLoadData.Click += new System.EventHandler(this.btnLoadData_Click);

            // dgvData
            this.dgvData.Location = new System.Drawing.Point(12, 80);
            this.dgvData.Name = "dgvData";
            this.dgvData.Size = new System.Drawing.Size(760, 360);
            this.dgvData.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvData.AllowUserToAddRows = false;
            this.dgvData.AllowUserToDeleteRows = false;
            this.dgvData.ReadOnly = true;
            this.dgvData.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;

            // openFileDialog
            this.openFileDialog1.Filter = "Bases de datos Access|*.accdb;*.mdb|Todos los archivos|*.*";
            this.openFileDialog1.Title = "Seleccione fichero de base de datos";

            // Añadir controles al formulario
            this.Controls.Add(this.txtDBPath);
            this.Controls.Add(this.btnBrowse);
            this.Controls.Add(this.cmbTables);
            this.Controls.Add(this.btnLoadData);
            this.Controls.Add(this.dgvData);
        }

        #endregion

        private System.Windows.Forms.TextBox txtDBPath;
        private System.Windows.Forms.Button btnBrowse;
        private System.Windows.Forms.ComboBox cmbTables;
        private System.Windows.Forms.Button btnLoadData;
        private System.Windows.Forms.DataGridView dgvData;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
    }
}

