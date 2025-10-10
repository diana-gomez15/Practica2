namespace Practica2
{
    partial class CalcularNomina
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CalcularNomina));
            this.Menu = new System.Windows.Forms.MenuStrip();
            this.archivoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.salirToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.opcionesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.abrirExcelToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.ofdInformacion = new System.Windows.Forms.OpenFileDialog();
            this.dgvInfo = new System.Windows.Forms.DataGridView();
            this.Empleado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Nombre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Apellido = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RegHrs = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.OtHrs = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DHrs = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtReg = new System.Windows.Forms.TextBox();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnReinicio = new System.Windows.Forms.Button();
            this.txtD = new System.Windows.Forms.TextBox();
            this.txtOT = new System.Windows.Forms.TextBox();
            this.dgvCalculos = new System.Windows.Forms.DataGridView();
            this.RegHrsCalculadas = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.OTHrsCalculadas = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DHrsCalculadas = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Menu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInfo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCalculos)).BeginInit();
            this.SuspendLayout();
            // 
            // Menu
            // 
            this.Menu.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.Menu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.archivoToolStripMenuItem,
            this.opcionesToolStripMenuItem});
            this.Menu.Location = new System.Drawing.Point(0, 0);
            this.Menu.Name = "Menu";
            this.Menu.Size = new System.Drawing.Size(1113, 30);
            this.Menu.TabIndex = 0;
            this.Menu.Text = "Menu";
            // 
            // archivoToolStripMenuItem
            // 
            this.archivoToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.salirToolStripMenuItem});
            this.archivoToolStripMenuItem.Name = "archivoToolStripMenuItem";
            this.archivoToolStripMenuItem.Size = new System.Drawing.Size(73, 26);
            this.archivoToolStripMenuItem.Text = "Archivo";
            // 
            // salirToolStripMenuItem
            // 
            this.salirToolStripMenuItem.Name = "salirToolStripMenuItem";
            this.salirToolStripMenuItem.Size = new System.Drawing.Size(121, 26);
            this.salirToolStripMenuItem.Text = "Salir";
            this.salirToolStripMenuItem.Click += new System.EventHandler(this.salirToolStripMenuItem_Click);
            // 
            // opcionesToolStripMenuItem
            // 
            this.opcionesToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.abrirExcelToolStripMenuItem});
            this.opcionesToolStripMenuItem.Name = "opcionesToolStripMenuItem";
            this.opcionesToolStripMenuItem.Size = new System.Drawing.Size(85, 26);
            this.opcionesToolStripMenuItem.Text = "Opciones";
            // 
            // abrirExcelToolStripMenuItem
            // 
            this.abrirExcelToolStripMenuItem.Name = "abrirExcelToolStripMenuItem";
            this.abrirExcelToolStripMenuItem.Size = new System.Drawing.Size(163, 26);
            this.abrirExcelToolStripMenuItem.Text = "Abrir Excel";
            this.abrirExcelToolStripMenuItem.Click += new System.EventHandler(this.abrirExcelToolStripMenuItem_Click);
            // 
            // statusStrip1
            // 
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip1.Location = new System.Drawing.Point(0, 526);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1113, 22);
            this.statusStrip1.TabIndex = 1;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // ofdInformacion
            // 
            this.ofdInformacion.FileName = "ofdInformacion";
            // 
            // dgvInfo
            // 
            this.dgvInfo.BackgroundColor = System.Drawing.Color.GhostWhite;
            this.dgvInfo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvInfo.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Empleado,
            this.Nombre,
            this.Apellido,
            this.RegHrs,
            this.OtHrs,
            this.DHrs});
            this.dgvInfo.GridColor = System.Drawing.SystemColors.ActiveBorder;
            this.dgvInfo.Location = new System.Drawing.Point(0, 31);
            this.dgvInfo.Name = "dgvInfo";
            this.dgvInfo.RowHeadersWidth = 51;
            this.dgvInfo.RowTemplate.Height = 24;
            this.dgvInfo.Size = new System.Drawing.Size(1087, 150);
            this.dgvInfo.TabIndex = 2;
            // 
            // Empleado
            // 
            this.Empleado.HeaderText = "No.Empleado";
            this.Empleado.MinimumWidth = 6;
            this.Empleado.Name = "Empleado";
            this.Empleado.Width = 125;
            // 
            // Nombre
            // 
            this.Nombre.HeaderText = "Nombre";
            this.Nombre.MinimumWidth = 6;
            this.Nombre.Name = "Nombre";
            this.Nombre.Width = 125;
            // 
            // Apellido
            // 
            this.Apellido.HeaderText = "Apellido";
            this.Apellido.MinimumWidth = 6;
            this.Apellido.Name = "Apellido";
            this.Apellido.Width = 125;
            // 
            // RegHrs
            // 
            this.RegHrs.HeaderText = "Reg Hrs";
            this.RegHrs.MinimumWidth = 6;
            this.RegHrs.Name = "RegHrs";
            this.RegHrs.Width = 125;
            // 
            // OtHrs
            // 
            this.OtHrs.HeaderText = "Ot Horas";
            this.OtHrs.MinimumWidth = 6;
            this.OtHrs.Name = "OtHrs";
            this.OtHrs.Width = 125;
            // 
            // DHrs
            // 
            this.DHrs.HeaderText = "D Horas";
            this.DHrs.MinimumWidth = 6;
            this.DHrs.Name = "DHrs";
            this.DHrs.Width = 125;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(46, 270);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(74, 19);
            this.label1.TabIndex = 3;
            this.label1.Text = "Reg Hrs :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(52, 314);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(68, 19);
            this.label2.TabIndex = 4;
            this.label2.Text = "OT Hrs :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(61, 360);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(59, 19);
            this.label3.TabIndex = 5;
            this.label3.Text = "D Hrs :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(81, 232);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(185, 26);
            this.label4.TabIndex = 6;
            this.label4.Text = "Costo de las Horas";
            // 
            // txtReg
            // 
            this.txtReg.BackColor = System.Drawing.Color.LavenderBlush;
            this.txtReg.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtReg.Location = new System.Drawing.Point(147, 270);
            this.txtReg.Name = "txtReg";
            this.txtReg.Size = new System.Drawing.Size(100, 27);
            this.txtReg.TabIndex = 7;
            // 
            // btnGuardar
            // 
            this.btnGuardar.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGuardar.Location = new System.Drawing.Point(57, 393);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(190, 34);
            this.btnGuardar.TabIndex = 10;
            this.btnGuardar.Text = "Guardar Costos";
            this.btnGuardar.UseVisualStyleBackColor = true;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // btnReinicio
            // 
            this.btnReinicio.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReinicio.Location = new System.Drawing.Point(57, 433);
            this.btnReinicio.Name = "btnReinicio";
            this.btnReinicio.Size = new System.Drawing.Size(190, 31);
            this.btnReinicio.TabIndex = 11;
            this.btnReinicio.Text = "Reiniciar Tabla";
            this.btnReinicio.UseVisualStyleBackColor = true;
            this.btnReinicio.Click += new System.EventHandler(this.btnReinicio_Click);
            // 
            // txtD
            // 
            this.txtD.BackColor = System.Drawing.Color.LavenderBlush;
            this.txtD.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtD.Location = new System.Drawing.Point(147, 360);
            this.txtD.Name = "txtD";
            this.txtD.Size = new System.Drawing.Size(100, 27);
            this.txtD.TabIndex = 12;
            // 
            // txtOT
            // 
            this.txtOT.BackColor = System.Drawing.Color.LavenderBlush;
            this.txtOT.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtOT.Location = new System.Drawing.Point(147, 314);
            this.txtOT.Name = "txtOT";
            this.txtOT.Size = new System.Drawing.Size(100, 27);
            this.txtOT.TabIndex = 13;
            // 
            // dgvCalculos
            // 
            this.dgvCalculos.BackgroundColor = System.Drawing.Color.GhostWhite;
            this.dgvCalculos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCalculos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.RegHrsCalculadas,
            this.OTHrsCalculadas,
            this.DHrsCalculadas});
            this.dgvCalculos.Location = new System.Drawing.Point(459, 183);
            this.dgvCalculos.Name = "dgvCalculos";
            this.dgvCalculos.RowHeadersWidth = 51;
            this.dgvCalculos.RowTemplate.Height = 24;
            this.dgvCalculos.Size = new System.Drawing.Size(628, 150);
            this.dgvCalculos.TabIndex = 14;
            // 
            // RegHrsCalculadas
            // 
            this.RegHrsCalculadas.HeaderText = "Ganancia Reg Hrs";
            this.RegHrsCalculadas.MinimumWidth = 6;
            this.RegHrsCalculadas.Name = "RegHrsCalculadas";
            this.RegHrsCalculadas.Width = 125;
            // 
            // OTHrsCalculadas
            // 
            this.OTHrsCalculadas.HeaderText = "Ganancia OT Hrs";
            this.OTHrsCalculadas.MinimumWidth = 6;
            this.OTHrsCalculadas.Name = "OTHrsCalculadas";
            this.OTHrsCalculadas.Width = 125;
            // 
            // DHrsCalculadas
            // 
            this.DHrsCalculadas.HeaderText = "Ganancia D Hrs";
            this.DHrsCalculadas.MinimumWidth = 6;
            this.DHrsCalculadas.Name = "DHrsCalculadas";
            this.DHrsCalculadas.Width = 125;
            // 
            // CalcularNomina
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Thistle;
            this.ClientSize = new System.Drawing.Size(1113, 548);
            this.Controls.Add(this.dgvCalculos);
            this.Controls.Add(this.txtOT);
            this.Controls.Add(this.txtD);
            this.Controls.Add(this.btnReinicio);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.txtReg);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dgvInfo);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.Menu);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.Menu;
            this.Name = "CalcularNomina";
            this.Text = "Nomina";
            this.Load += new System.EventHandler(this.CalcularNomina_Load);
            this.Menu.ResumeLayout(false);
            this.Menu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInfo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCalculos)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip Menu;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.OpenFileDialog ofdInformacion;
        private System.Windows.Forms.ToolStripMenuItem archivoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem opcionesToolStripMenuItem;
        private System.Windows.Forms.DataGridView dgvInfo;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtReg;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnReinicio;
        private System.Windows.Forms.TextBox txtD;
        private System.Windows.Forms.TextBox txtOT;
        private System.Windows.Forms.ToolStripMenuItem salirToolStripMenuItem;
        private System.Windows.Forms.ToolStripStatusLabel ttsHora;
        private System.Windows.Forms.ToolStripMenuItem abrirExcelToolStripMenuItem;
        private System.Windows.Forms.DataGridView dgvCalculos;
        private System.Windows.Forms.DataGridViewTextBoxColumn RegHrsCalculadas;
        private System.Windows.Forms.DataGridViewTextBoxColumn OTHrsCalculadas;
        private System.Windows.Forms.DataGridViewTextBoxColumn DHrsCalculadas;
        private System.Windows.Forms.DataGridViewTextBoxColumn Empleado;
        private System.Windows.Forms.DataGridViewTextBoxColumn Nombre;
        private System.Windows.Forms.DataGridViewTextBoxColumn Apellido;
        private System.Windows.Forms.DataGridViewTextBoxColumn RegHrs;
        private System.Windows.Forms.DataGridViewTextBoxColumn OtHrs;
        private System.Windows.Forms.DataGridViewTextBoxColumn DHrs;
    }
}

