namespace GestionTabla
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
            System.Windows.Forms.Label id_productoLabel;
            System.Windows.Forms.Label nombreLabel;
            System.Windows.Forms.Label descripcionLabel;
            System.Windows.Forms.Label marcaLabel;
            System.Windows.Forms.Label categoriaLabel;
            System.Windows.Forms.Label precioLabel;
            System.Windows.Forms.Label stockLabel;
            System.Windows.Forms.Label fecha_altaLabel;
            System.Windows.Forms.Label imagenLabel;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.BotonInicio = new FontAwesome.Sharp.IconButton();
            this.BotonAtras = new FontAwesome.Sharp.IconButton();
            this.NumPagina = new System.Windows.Forms.Label();
            this.BotonAdelante = new FontAwesome.Sharp.IconButton();
            this.BotonFinal = new FontAwesome.Sharp.IconButton();
            this.BotonAñadir = new FontAwesome.Sharp.IconButton();
            this.BotonEliminar = new FontAwesome.Sharp.IconButton();
            this.BotonEditar = new FontAwesome.Sharp.IconButton();
            this.BotonGuardar = new FontAwesome.Sharp.IconButton();
            this.ComboBox = new System.Windows.Forms.ComboBox();
            this.TextBuscar = new System.Windows.Forms.TextBox();
            this.BotonBuscar = new FontAwesome.Sharp.IconButton();
            this.productosDataSet = new GestionTabla.ProductosDataSet();
            this.productosBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.productosTableAdapter = new GestionTabla.ProductosDataSetTableAdapters.ProductosTableAdapter();
            this.tableAdapterManager = new GestionTabla.ProductosDataSetTableAdapters.TableAdapterManager();
            this.productosBindingNavigator = new System.Windows.Forms.BindingNavigator(this.components);
            this.bindingNavigatorAddNewItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorCountItem = new System.Windows.Forms.ToolStripLabel();
            this.bindingNavigatorDeleteItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMoveFirstItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMovePreviousItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorPositionItem = new System.Windows.Forms.ToolStripTextBox();
            this.bindingNavigatorSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorMoveNextItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMoveLastItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.productosBindingNavigatorSaveItem = new System.Windows.Forms.ToolStripButton();
            this.id_productoLabel1 = new System.Windows.Forms.Label();
            this.nombreTextBox = new System.Windows.Forms.TextBox();
            this.descripcionTextBox = new System.Windows.Forms.TextBox();
            this.marcaComboBox = new System.Windows.Forms.ComboBox();
            this.categoriaTextBox = new System.Windows.Forms.TextBox();
            this.precioTextBox = new System.Windows.Forms.TextBox();
            this.stockNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.fecha_altaDateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.imagenPictureBox = new System.Windows.Forms.PictureBox();
            this.BotonAceptar = new FontAwesome.Sharp.IconButton();
            this.BotonCancelar = new FontAwesome.Sharp.IconButton();
            this.BotonImprimir = new FontAwesome.Sharp.IconButton();
            id_productoLabel = new System.Windows.Forms.Label();
            nombreLabel = new System.Windows.Forms.Label();
            descripcionLabel = new System.Windows.Forms.Label();
            marcaLabel = new System.Windows.Forms.Label();
            categoriaLabel = new System.Windows.Forms.Label();
            precioLabel = new System.Windows.Forms.Label();
            stockLabel = new System.Windows.Forms.Label();
            fecha_altaLabel = new System.Windows.Forms.Label();
            imagenLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.productosDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.productosBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.productosBindingNavigator)).BeginInit();
            this.productosBindingNavigator.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.stockNumericUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.imagenPictureBox)).BeginInit();
            this.SuspendLayout();
            // 
            // id_productoLabel
            // 
            id_productoLabel.AutoSize = true;
            id_productoLabel.BackColor = System.Drawing.Color.Transparent;
            id_productoLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            id_productoLabel.ForeColor = System.Drawing.Color.White;
            id_productoLabel.Location = new System.Drawing.Point(139, 117);
            id_productoLabel.Name = "id_productoLabel";
            id_productoLabel.Size = new System.Drawing.Size(83, 17);
            id_productoLabel.TabIndex = 13;
            id_productoLabel.Text = "Id producto:";
            // 
            // nombreLabel
            // 
            nombreLabel.AutoSize = true;
            nombreLabel.BackColor = System.Drawing.Color.Transparent;
            nombreLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            nombreLabel.ForeColor = System.Drawing.Color.White;
            nombreLabel.Location = new System.Drawing.Point(139, 146);
            nombreLabel.Name = "nombreLabel";
            nombreLabel.Size = new System.Drawing.Size(61, 17);
            nombreLabel.TabIndex = 15;
            nombreLabel.Text = "Nombre:";
            // 
            // descripcionLabel
            // 
            descripcionLabel.AutoSize = true;
            descripcionLabel.BackColor = System.Drawing.Color.Transparent;
            descripcionLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            descripcionLabel.ForeColor = System.Drawing.Color.White;
            descripcionLabel.Location = new System.Drawing.Point(139, 172);
            descripcionLabel.Name = "descripcionLabel";
            descripcionLabel.Size = new System.Drawing.Size(80, 17);
            descripcionLabel.TabIndex = 17;
            descripcionLabel.Text = "Descripcion:";
            // 
            // marcaLabel
            // 
            marcaLabel.AutoSize = true;
            marcaLabel.BackColor = System.Drawing.Color.Transparent;
            marcaLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            marcaLabel.ForeColor = System.Drawing.Color.White;
            marcaLabel.Location = new System.Drawing.Point(139, 236);
            marcaLabel.Name = "marcaLabel";
            marcaLabel.Size = new System.Drawing.Size(48, 17);
            marcaLabel.TabIndex = 19;
            marcaLabel.Text = "Marca:";
            // 
            // categoriaLabel
            // 
            categoriaLabel.AutoSize = true;
            categoriaLabel.BackColor = System.Drawing.Color.Transparent;
            categoriaLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            categoriaLabel.ForeColor = System.Drawing.Color.White;
            categoriaLabel.Location = new System.Drawing.Point(477, 146);
            categoriaLabel.Name = "categoriaLabel";
            categoriaLabel.Size = new System.Drawing.Size(69, 17);
            categoriaLabel.TabIndex = 21;
            categoriaLabel.Text = "Categoria:";
            // 
            // precioLabel
            // 
            precioLabel.AutoSize = true;
            precioLabel.BackColor = System.Drawing.Color.Transparent;
            precioLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            precioLabel.ForeColor = System.Drawing.Color.White;
            precioLabel.Location = new System.Drawing.Point(477, 172);
            precioLabel.Name = "precioLabel";
            precioLabel.Size = new System.Drawing.Size(48, 17);
            precioLabel.TabIndex = 23;
            precioLabel.Text = "Precio:";
            // 
            // stockLabel
            // 
            stockLabel.AutoSize = true;
            stockLabel.BackColor = System.Drawing.Color.Transparent;
            stockLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            stockLabel.ForeColor = System.Drawing.Color.White;
            stockLabel.Location = new System.Drawing.Point(477, 201);
            stockLabel.Name = "stockLabel";
            stockLabel.Size = new System.Drawing.Size(45, 17);
            stockLabel.TabIndex = 25;
            stockLabel.Text = "Stock:";
            // 
            // fecha_altaLabel
            // 
            fecha_altaLabel.AutoSize = true;
            fecha_altaLabel.BackColor = System.Drawing.Color.Transparent;
            fecha_altaLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            fecha_altaLabel.ForeColor = System.Drawing.Color.White;
            fecha_altaLabel.Location = new System.Drawing.Point(477, 236);
            fecha_altaLabel.Name = "fecha_altaLabel";
            fecha_altaLabel.Size = new System.Drawing.Size(72, 17);
            fecha_altaLabel.TabIndex = 27;
            fecha_altaLabel.Text = "Fecha alta:";
            // 
            // imagenLabel
            // 
            imagenLabel.AutoSize = true;
            imagenLabel.BackColor = System.Drawing.Color.Transparent;
            imagenLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            imagenLabel.ForeColor = System.Drawing.Color.White;
            imagenLabel.Location = new System.Drawing.Point(293, 292);
            imagenLabel.Name = "imagenLabel";
            imagenLabel.Size = new System.Drawing.Size(57, 17);
            imagenLabel.TabIndex = 29;
            imagenLabel.Text = "Imagen:";
            // 
            // BotonInicio
            // 
            this.BotonInicio.IconChar = FontAwesome.Sharp.IconChar.Backward;
            this.BotonInicio.IconColor = System.Drawing.Color.DodgerBlue;
            this.BotonInicio.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.BotonInicio.IconSize = 35;
            this.BotonInicio.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.BotonInicio.Location = new System.Drawing.Point(67, 28);
            this.BotonInicio.Name = "BotonInicio";
            this.BotonInicio.Size = new System.Drawing.Size(40, 40);
            this.BotonInicio.TabIndex = 0;
            this.BotonInicio.UseVisualStyleBackColor = true;
            this.BotonInicio.Click += new System.EventHandler(this.BotonInicio_Click);
            // 
            // BotonAtras
            // 
            this.BotonAtras.IconChar = FontAwesome.Sharp.IconChar.BackwardStep;
            this.BotonAtras.IconColor = System.Drawing.Color.DodgerBlue;
            this.BotonAtras.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.BotonAtras.IconSize = 35;
            this.BotonAtras.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.BotonAtras.Location = new System.Drawing.Point(113, 28);
            this.BotonAtras.Name = "BotonAtras";
            this.BotonAtras.Size = new System.Drawing.Size(40, 40);
            this.BotonAtras.TabIndex = 1;
            this.BotonAtras.UseVisualStyleBackColor = true;
            this.BotonAtras.Click += new System.EventHandler(this.BotonAtras_Click);
            // 
            // NumPagina
            // 
            this.NumPagina.AutoSize = true;
            this.NumPagina.BackColor = System.Drawing.Color.Transparent;
            this.NumPagina.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NumPagina.ForeColor = System.Drawing.Color.White;
            this.NumPagina.Location = new System.Drawing.Point(159, 37);
            this.NumPagina.Name = "NumPagina";
            this.NumPagina.Size = new System.Drawing.Size(86, 21);
            this.NumPagina.TabIndex = 2;
            this.NumPagina.Text = "N.º página";
            // 
            // BotonAdelante
            // 
            this.BotonAdelante.IconChar = FontAwesome.Sharp.IconChar.ForwardStep;
            this.BotonAdelante.IconColor = System.Drawing.Color.DodgerBlue;
            this.BotonAdelante.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.BotonAdelante.IconSize = 35;
            this.BotonAdelante.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.BotonAdelante.Location = new System.Drawing.Point(247, 28);
            this.BotonAdelante.Name = "BotonAdelante";
            this.BotonAdelante.Size = new System.Drawing.Size(40, 40);
            this.BotonAdelante.TabIndex = 3;
            this.BotonAdelante.UseVisualStyleBackColor = true;
            this.BotonAdelante.Click += new System.EventHandler(this.BotonAdelante_Click);
            // 
            // BotonFinal
            // 
            this.BotonFinal.IconChar = FontAwesome.Sharp.IconChar.Forward;
            this.BotonFinal.IconColor = System.Drawing.Color.DodgerBlue;
            this.BotonFinal.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.BotonFinal.IconSize = 35;
            this.BotonFinal.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.BotonFinal.Location = new System.Drawing.Point(293, 28);
            this.BotonFinal.Name = "BotonFinal";
            this.BotonFinal.Size = new System.Drawing.Size(40, 40);
            this.BotonFinal.TabIndex = 4;
            this.BotonFinal.UseVisualStyleBackColor = true;
            this.BotonFinal.Click += new System.EventHandler(this.BotonFinal_Click);
            // 
            // BotonAñadir
            // 
            this.BotonAñadir.IconChar = FontAwesome.Sharp.IconChar.Plus;
            this.BotonAñadir.IconColor = System.Drawing.Color.Lime;
            this.BotonAñadir.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.BotonAñadir.IconSize = 35;
            this.BotonAñadir.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.BotonAñadir.Location = new System.Drawing.Point(365, 28);
            this.BotonAñadir.Name = "BotonAñadir";
            this.BotonAñadir.Size = new System.Drawing.Size(40, 40);
            this.BotonAñadir.TabIndex = 5;
            this.BotonAñadir.UseVisualStyleBackColor = true;
            this.BotonAñadir.Click += new System.EventHandler(this.BotonAñadir_Click);
            // 
            // BotonEliminar
            // 
            this.BotonEliminar.IconChar = FontAwesome.Sharp.IconChar.Minus;
            this.BotonEliminar.IconColor = System.Drawing.Color.Red;
            this.BotonEliminar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.BotonEliminar.IconSize = 35;
            this.BotonEliminar.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.BotonEliminar.Location = new System.Drawing.Point(411, 28);
            this.BotonEliminar.Name = "BotonEliminar";
            this.BotonEliminar.Size = new System.Drawing.Size(40, 40);
            this.BotonEliminar.TabIndex = 6;
            this.BotonEliminar.UseVisualStyleBackColor = true;
            // 
            // BotonEditar
            // 
            this.BotonEditar.IconChar = FontAwesome.Sharp.IconChar.Edit;
            this.BotonEditar.IconColor = System.Drawing.Color.Tomato;
            this.BotonEditar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.BotonEditar.IconSize = 35;
            this.BotonEditar.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.BotonEditar.Location = new System.Drawing.Point(457, 28);
            this.BotonEditar.Name = "BotonEditar";
            this.BotonEditar.Size = new System.Drawing.Size(40, 40);
            this.BotonEditar.TabIndex = 7;
            this.BotonEditar.UseVisualStyleBackColor = true;
            // 
            // BotonGuardar
            // 
            this.BotonGuardar.BackColor = System.Drawing.Color.Transparent;
            this.BotonGuardar.IconChar = FontAwesome.Sharp.IconChar.FloppyDisk;
            this.BotonGuardar.IconColor = System.Drawing.Color.LightSkyBlue;
            this.BotonGuardar.IconFont = FontAwesome.Sharp.IconFont.Solid;
            this.BotonGuardar.IconSize = 35;
            this.BotonGuardar.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.BotonGuardar.Location = new System.Drawing.Point(503, 28);
            this.BotonGuardar.Name = "BotonGuardar";
            this.BotonGuardar.Size = new System.Drawing.Size(40, 40);
            this.BotonGuardar.TabIndex = 8;
            this.BotonGuardar.UseVisualStyleBackColor = false;
            // 
            // ComboBox
            // 
            this.ComboBox.FormattingEnabled = true;
            this.ComboBox.Location = new System.Drawing.Point(549, 39);
            this.ComboBox.Name = "ComboBox";
            this.ComboBox.Size = new System.Drawing.Size(110, 21);
            this.ComboBox.TabIndex = 9;
            // 
            // TextBuscar
            // 
            this.TextBuscar.Location = new System.Drawing.Point(665, 40);
            this.TextBuscar.Name = "TextBuscar";
            this.TextBuscar.Size = new System.Drawing.Size(132, 20);
            this.TextBuscar.TabIndex = 10;
            // 
            // BotonBuscar
            // 
            this.BotonBuscar.IconChar = FontAwesome.Sharp.IconChar.MagnifyingGlass;
            this.BotonBuscar.IconColor = System.Drawing.Color.Black;
            this.BotonBuscar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.BotonBuscar.IconSize = 35;
            this.BotonBuscar.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.BotonBuscar.Location = new System.Drawing.Point(803, 28);
            this.BotonBuscar.Name = "BotonBuscar";
            this.BotonBuscar.Size = new System.Drawing.Size(40, 40);
            this.BotonBuscar.TabIndex = 11;
            this.BotonBuscar.UseVisualStyleBackColor = true;
            // 
            // productosDataSet
            // 
            this.productosDataSet.DataSetName = "ProductosDataSet";
            this.productosDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // productosBindingSource
            // 
            this.productosBindingSource.DataMember = "Productos";
            this.productosBindingSource.DataSource = this.productosDataSet;
            // 
            // productosTableAdapter
            // 
            this.productosTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.ProductosTableAdapter = this.productosTableAdapter;
            this.tableAdapterManager.UpdateOrder = GestionTabla.ProductosDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            // 
            // productosBindingNavigator
            // 
            this.productosBindingNavigator.AddNewItem = this.bindingNavigatorAddNewItem;
            this.productosBindingNavigator.BindingSource = this.productosBindingSource;
            this.productosBindingNavigator.CountItem = this.bindingNavigatorCountItem;
            this.productosBindingNavigator.DeleteItem = this.bindingNavigatorDeleteItem;
            this.productosBindingNavigator.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.bindingNavigatorMoveFirstItem,
            this.bindingNavigatorMovePreviousItem,
            this.bindingNavigatorSeparator,
            this.bindingNavigatorPositionItem,
            this.bindingNavigatorCountItem,
            this.bindingNavigatorSeparator1,
            this.bindingNavigatorMoveNextItem,
            this.bindingNavigatorMoveLastItem,
            this.bindingNavigatorSeparator2,
            this.bindingNavigatorAddNewItem,
            this.bindingNavigatorDeleteItem,
            this.productosBindingNavigatorSaveItem});
            this.productosBindingNavigator.Location = new System.Drawing.Point(0, 0);
            this.productosBindingNavigator.MoveFirstItem = this.bindingNavigatorMoveFirstItem;
            this.productosBindingNavigator.MoveLastItem = this.bindingNavigatorMoveLastItem;
            this.productosBindingNavigator.MoveNextItem = this.bindingNavigatorMoveNextItem;
            this.productosBindingNavigator.MovePreviousItem = this.bindingNavigatorMovePreviousItem;
            this.productosBindingNavigator.Name = "productosBindingNavigator";
            this.productosBindingNavigator.PositionItem = this.bindingNavigatorPositionItem;
            this.productosBindingNavigator.Size = new System.Drawing.Size(933, 25);
            this.productosBindingNavigator.TabIndex = 12;
            this.productosBindingNavigator.Text = "bindingNavigator1";
            // 
            // bindingNavigatorAddNewItem
            // 
            this.bindingNavigatorAddNewItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorAddNewItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorAddNewItem.Image")));
            this.bindingNavigatorAddNewItem.Name = "bindingNavigatorAddNewItem";
            this.bindingNavigatorAddNewItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorAddNewItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorAddNewItem.Text = "Agregar nuevo";
            // 
            // bindingNavigatorCountItem
            // 
            this.bindingNavigatorCountItem.Name = "bindingNavigatorCountItem";
            this.bindingNavigatorCountItem.Size = new System.Drawing.Size(37, 22);
            this.bindingNavigatorCountItem.Text = "de {0}";
            this.bindingNavigatorCountItem.ToolTipText = "Número total de elementos";
            // 
            // bindingNavigatorDeleteItem
            // 
            this.bindingNavigatorDeleteItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorDeleteItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorDeleteItem.Image")));
            this.bindingNavigatorDeleteItem.Name = "bindingNavigatorDeleteItem";
            this.bindingNavigatorDeleteItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorDeleteItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorDeleteItem.Text = "Eliminar";
            // 
            // bindingNavigatorMoveFirstItem
            // 
            this.bindingNavigatorMoveFirstItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveFirstItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveFirstItem.Image")));
            this.bindingNavigatorMoveFirstItem.Name = "bindingNavigatorMoveFirstItem";
            this.bindingNavigatorMoveFirstItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveFirstItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMoveFirstItem.Text = "Mover primero";
            // 
            // bindingNavigatorMovePreviousItem
            // 
            this.bindingNavigatorMovePreviousItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMovePreviousItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMovePreviousItem.Image")));
            this.bindingNavigatorMovePreviousItem.Name = "bindingNavigatorMovePreviousItem";
            this.bindingNavigatorMovePreviousItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMovePreviousItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMovePreviousItem.Text = "Mover anterior";
            // 
            // bindingNavigatorSeparator
            // 
            this.bindingNavigatorSeparator.Name = "bindingNavigatorSeparator";
            this.bindingNavigatorSeparator.Size = new System.Drawing.Size(6, 25);
            // 
            // bindingNavigatorPositionItem
            // 
            this.bindingNavigatorPositionItem.AccessibleName = "Posición";
            this.bindingNavigatorPositionItem.AutoSize = false;
            this.bindingNavigatorPositionItem.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.bindingNavigatorPositionItem.Name = "bindingNavigatorPositionItem";
            this.bindingNavigatorPositionItem.Size = new System.Drawing.Size(50, 23);
            this.bindingNavigatorPositionItem.Text = "0";
            this.bindingNavigatorPositionItem.ToolTipText = "Posición actual";
            // 
            // bindingNavigatorSeparator1
            // 
            this.bindingNavigatorSeparator1.Name = "bindingNavigatorSeparator1";
            this.bindingNavigatorSeparator1.Size = new System.Drawing.Size(6, 25);
            // 
            // bindingNavigatorMoveNextItem
            // 
            this.bindingNavigatorMoveNextItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveNextItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveNextItem.Image")));
            this.bindingNavigatorMoveNextItem.Name = "bindingNavigatorMoveNextItem";
            this.bindingNavigatorMoveNextItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveNextItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMoveNextItem.Text = "Mover siguiente";
            // 
            // bindingNavigatorMoveLastItem
            // 
            this.bindingNavigatorMoveLastItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveLastItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveLastItem.Image")));
            this.bindingNavigatorMoveLastItem.Name = "bindingNavigatorMoveLastItem";
            this.bindingNavigatorMoveLastItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveLastItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMoveLastItem.Text = "Mover último";
            // 
            // bindingNavigatorSeparator2
            // 
            this.bindingNavigatorSeparator2.Name = "bindingNavigatorSeparator2";
            this.bindingNavigatorSeparator2.Size = new System.Drawing.Size(6, 25);
            // 
            // productosBindingNavigatorSaveItem
            // 
            this.productosBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.productosBindingNavigatorSaveItem.Image = ((System.Drawing.Image)(resources.GetObject("productosBindingNavigatorSaveItem.Image")));
            this.productosBindingNavigatorSaveItem.Name = "productosBindingNavigatorSaveItem";
            this.productosBindingNavigatorSaveItem.Size = new System.Drawing.Size(23, 22);
            this.productosBindingNavigatorSaveItem.Text = "Guardar datos";
            this.productosBindingNavigatorSaveItem.Click += new System.EventHandler(this.productosBindingNavigatorSaveItem_Click);
            // 
            // id_productoLabel1
            // 
            this.id_productoLabel1.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.productosBindingSource, "Id_producto", true));
            this.id_productoLabel1.Location = new System.Drawing.Point(225, 117);
            this.id_productoLabel1.Name = "id_productoLabel1";
            this.id_productoLabel1.Size = new System.Drawing.Size(200, 23);
            this.id_productoLabel1.TabIndex = 14;
            this.id_productoLabel1.Text = "label1";
            // 
            // nombreTextBox
            // 
            this.nombreTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.productosBindingSource, "Nombre", true));
            this.nombreTextBox.Location = new System.Drawing.Point(225, 143);
            this.nombreTextBox.Name = "nombreTextBox";
            this.nombreTextBox.Size = new System.Drawing.Size(200, 20);
            this.nombreTextBox.TabIndex = 16;
            // 
            // descripcionTextBox
            // 
            this.descripcionTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.productosBindingSource, "Descripcion", true));
            this.descripcionTextBox.Location = new System.Drawing.Point(225, 169);
            this.descripcionTextBox.Multiline = true;
            this.descripcionTextBox.Name = "descripcionTextBox";
            this.descripcionTextBox.Size = new System.Drawing.Size(200, 60);
            this.descripcionTextBox.TabIndex = 18;
            // 
            // marcaComboBox
            // 
            this.marcaComboBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.productosBindingSource, "Marca", true));
            this.marcaComboBox.FormattingEnabled = true;
            this.marcaComboBox.Location = new System.Drawing.Point(225, 235);
            this.marcaComboBox.Name = "marcaComboBox";
            this.marcaComboBox.Size = new System.Drawing.Size(200, 21);
            this.marcaComboBox.TabIndex = 20;
            // 
            // categoriaTextBox
            // 
            this.categoriaTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.productosBindingSource, "Categoria", true));
            this.categoriaTextBox.Location = new System.Drawing.Point(549, 143);
            this.categoriaTextBox.Name = "categoriaTextBox";
            this.categoriaTextBox.Size = new System.Drawing.Size(200, 20);
            this.categoriaTextBox.TabIndex = 22;
            // 
            // precioTextBox
            // 
            this.precioTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.productosBindingSource, "Precio", true));
            this.precioTextBox.Location = new System.Drawing.Point(549, 169);
            this.precioTextBox.Name = "precioTextBox";
            this.precioTextBox.Size = new System.Drawing.Size(200, 20);
            this.precioTextBox.TabIndex = 24;
            // 
            // stockNumericUpDown
            // 
            this.stockNumericUpDown.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.productosBindingSource, "Stock", true));
            this.stockNumericUpDown.Location = new System.Drawing.Point(549, 199);
            this.stockNumericUpDown.Name = "stockNumericUpDown";
            this.stockNumericUpDown.Size = new System.Drawing.Size(200, 20);
            this.stockNumericUpDown.TabIndex = 26;
            // 
            // fecha_altaDateTimePicker
            // 
            this.fecha_altaDateTimePicker.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.productosBindingSource, "Fecha_alta", true));
            this.fecha_altaDateTimePicker.Location = new System.Drawing.Point(549, 232);
            this.fecha_altaDateTimePicker.Name = "fecha_altaDateTimePicker";
            this.fecha_altaDateTimePicker.Size = new System.Drawing.Size(200, 20);
            this.fecha_altaDateTimePicker.TabIndex = 28;
            // 
            // imagenPictureBox
            // 
            this.imagenPictureBox.DataBindings.Add(new System.Windows.Forms.Binding("Image", this.productosBindingSource, "Imagen", true));
            this.imagenPictureBox.Location = new System.Drawing.Point(365, 292);
            this.imagenPictureBox.Name = "imagenPictureBox";
            this.imagenPictureBox.Size = new System.Drawing.Size(258, 146);
            this.imagenPictureBox.TabIndex = 30;
            this.imagenPictureBox.TabStop = false;
            // 
            // BotonAceptar
            // 
            this.BotonAceptar.IconChar = FontAwesome.Sharp.IconChar.Check;
            this.BotonAceptar.IconColor = System.Drawing.Color.Lime;
            this.BotonAceptar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.BotonAceptar.IconSize = 35;
            this.BotonAceptar.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.BotonAceptar.Location = new System.Drawing.Point(665, 398);
            this.BotonAceptar.Name = "BotonAceptar";
            this.BotonAceptar.Size = new System.Drawing.Size(40, 40);
            this.BotonAceptar.TabIndex = 31;
            this.BotonAceptar.UseVisualStyleBackColor = true;
            // 
            // BotonCancelar
            // 
            this.BotonCancelar.IconChar = FontAwesome.Sharp.IconChar.X;
            this.BotonCancelar.IconColor = System.Drawing.Color.Red;
            this.BotonCancelar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.BotonCancelar.IconSize = 35;
            this.BotonCancelar.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.BotonCancelar.Location = new System.Drawing.Point(711, 398);
            this.BotonCancelar.Name = "BotonCancelar";
            this.BotonCancelar.Size = new System.Drawing.Size(40, 40);
            this.BotonCancelar.TabIndex = 32;
            this.BotonCancelar.UseVisualStyleBackColor = true;
            // 
            // BotonImprimir
            // 
            this.BotonImprimir.IconChar = FontAwesome.Sharp.IconChar.Print;
            this.BotonImprimir.IconColor = System.Drawing.Color.MidnightBlue;
            this.BotonImprimir.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.BotonImprimir.IconSize = 35;
            this.BotonImprimir.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.BotonImprimir.Location = new System.Drawing.Point(849, 28);
            this.BotonImprimir.Name = "BotonImprimir";
            this.BotonImprimir.Size = new System.Drawing.Size(40, 40);
            this.BotonImprimir.TabIndex = 33;
            this.BotonImprimir.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(933, 523);
            this.Controls.Add(this.BotonImprimir);
            this.Controls.Add(this.BotonCancelar);
            this.Controls.Add(this.BotonAceptar);
            this.Controls.Add(id_productoLabel);
            this.Controls.Add(this.id_productoLabel1);
            this.Controls.Add(nombreLabel);
            this.Controls.Add(this.nombreTextBox);
            this.Controls.Add(descripcionLabel);
            this.Controls.Add(this.descripcionTextBox);
            this.Controls.Add(marcaLabel);
            this.Controls.Add(this.marcaComboBox);
            this.Controls.Add(categoriaLabel);
            this.Controls.Add(this.categoriaTextBox);
            this.Controls.Add(precioLabel);
            this.Controls.Add(this.precioTextBox);
            this.Controls.Add(stockLabel);
            this.Controls.Add(this.stockNumericUpDown);
            this.Controls.Add(fecha_altaLabel);
            this.Controls.Add(this.fecha_altaDateTimePicker);
            this.Controls.Add(imagenLabel);
            this.Controls.Add(this.imagenPictureBox);
            this.Controls.Add(this.productosBindingNavigator);
            this.Controls.Add(this.BotonBuscar);
            this.Controls.Add(this.TextBuscar);
            this.Controls.Add(this.ComboBox);
            this.Controls.Add(this.BotonGuardar);
            this.Controls.Add(this.BotonEditar);
            this.Controls.Add(this.BotonEliminar);
            this.Controls.Add(this.BotonAñadir);
            this.Controls.Add(this.BotonFinal);
            this.Controls.Add(this.BotonAdelante);
            this.Controls.Add(this.NumPagina);
            this.Controls.Add(this.BotonAtras);
            this.Controls.Add(this.BotonInicio);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.productosDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.productosBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.productosBindingNavigator)).EndInit();
            this.productosBindingNavigator.ResumeLayout(false);
            this.productosBindingNavigator.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.stockNumericUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.imagenPictureBox)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private FontAwesome.Sharp.IconButton BotonInicio;
        private FontAwesome.Sharp.IconButton BotonAtras;
        private System.Windows.Forms.Label NumPagina;
        private FontAwesome.Sharp.IconButton BotonAdelante;
        private FontAwesome.Sharp.IconButton BotonFinal;
        private FontAwesome.Sharp.IconButton BotonAñadir;
        private FontAwesome.Sharp.IconButton BotonEliminar;
        private FontAwesome.Sharp.IconButton BotonEditar;
        private FontAwesome.Sharp.IconButton BotonGuardar;
        private System.Windows.Forms.ComboBox ComboBox;
        private System.Windows.Forms.TextBox TextBuscar;
        private FontAwesome.Sharp.IconButton BotonBuscar;
        private ProductosDataSet productosDataSet;
        private System.Windows.Forms.BindingSource productosBindingSource;
        private ProductosDataSetTableAdapters.ProductosTableAdapter productosTableAdapter;
        private ProductosDataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.BindingNavigator productosBindingNavigator;
        private System.Windows.Forms.ToolStripButton bindingNavigatorAddNewItem;
        private System.Windows.Forms.ToolStripLabel bindingNavigatorCountItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorDeleteItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveFirstItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMovePreviousItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator;
        private System.Windows.Forms.ToolStripTextBox bindingNavigatorPositionItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator1;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveNextItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveLastItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator2;
        private System.Windows.Forms.ToolStripButton productosBindingNavigatorSaveItem;
        private System.Windows.Forms.Label id_productoLabel1;
        private System.Windows.Forms.TextBox nombreTextBox;
        private System.Windows.Forms.TextBox descripcionTextBox;
        private System.Windows.Forms.ComboBox marcaComboBox;
        private System.Windows.Forms.TextBox categoriaTextBox;
        private System.Windows.Forms.TextBox precioTextBox;
        private System.Windows.Forms.NumericUpDown stockNumericUpDown;
        private System.Windows.Forms.DateTimePicker fecha_altaDateTimePicker;
        private System.Windows.Forms.PictureBox imagenPictureBox;
        private FontAwesome.Sharp.IconButton BotonAceptar;
        private FontAwesome.Sharp.IconButton BotonCancelar;
        private FontAwesome.Sharp.IconButton BotonImprimir;
    }
}

