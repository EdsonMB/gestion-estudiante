#nullable enable
namespace GestionEstudiante;
partial class FrmInicio
{
    private System.ComponentModel.IContainer? components = null;
    private Panel panelMenu = null!;
    private Label lblMarca = null!;
    private Label lblCentro = null!;
    private Label lblAnio = null!;
    private Button btnInicio = null!;
    private Button btnEstudiantes = null!;
    private Button btnAulas = null!;
    private Button btnMatriculas = null!;
    private Button btnAsistencia = null!;
    private Button btnReportes = null!;
    private Button btnArchivos = null!;
    private Button btnSalir = null!;
    private Panel panelCabecera = null!;
    private Label lblCabecera = null!;
    private Label lblOperador = null!;
    private Panel panelContenido = null!;
    private Panel panelInicio = null!;
    private Label lblResumen = null!;
    private Label lblDescripcion = null!;
    private Button btnNuevaMatricula = null!;
    private GroupBox grupoIndicador0 = null!;
    private Label lblEstudiantesActivos = null!;
    private Label lblDetalleEstudiantes = null!;
    private GroupBox grupoIndicador1 = null!;
    private Label lblMatriculasActivas = null!;
    private Label lblAnioMatriculas = null!;
    private GroupBox grupoIndicador2 = null!;
    private Label lblCuposDisponibles = null!;
    private Label lblDetalleCupos = null!;
    private GroupBox grupoIndicador3 = null!;
    private Label lblAsistenciasRegistradas = null!;
    private Label lblEstadosAsistencia = null!;
    private GroupBox grupoOcupacion = null!;
    private Label lblAula0 = null!;
    private ProgressBar barraAula0 = null!;
    private Label lblCupo0 = null!;
    private Label lblAula1 = null!;
    private ProgressBar barraAula1 = null!;
    private Label lblCupo1 = null!;
    private Label lblAula2 = null!;
    private ProgressBar barraAula2 = null!;
    private Label lblCupo2 = null!;
    private GroupBox grupoAcciones = null!;
    private Label lblAcciones = null!;
    private Button btnRegistrar = null!;
    private Button btnTomarAsistencia = null!;
    private Button btnConsultarReportes = null!;
    private GroupBox grupoArchivo = null!;
    private Label lblCarpetaDatos = null!;
    private Label lblPie = null!;
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        panelMenu = new Panel();
        lblMarca = new Label();
        lblCentro = new Label();
        lblAnio = new Label();
        btnInicio = new Button();
        btnEstudiantes = new Button();
        btnAulas = new Button();
        btnMatriculas = new Button();
        btnAsistencia = new Button();
        btnReportes = new Button();
        btnArchivos = new Button();
        btnSalir = new Button();
        panelCabecera = new Panel();
        lblCabecera = new Label();
        lblOperador = new Label();
        panelContenido = new Panel();
        panelInicio = new Panel();
        lblResumen = new Label();
        lblDescripcion = new Label();
        btnNuevaMatricula = new Button();
        grupoIndicador0 = new GroupBox();
        lblEstudiantesActivos = new Label();
        lblDetalleEstudiantes = new Label();
        grupoIndicador1 = new GroupBox();
        lblMatriculasActivas = new Label();
        lblAnioMatriculas = new Label();
        grupoIndicador2 = new GroupBox();
        lblCuposDisponibles = new Label();
        lblDetalleCupos = new Label();
        grupoIndicador3 = new GroupBox();
        lblAsistenciasRegistradas = new Label();
        lblEstadosAsistencia = new Label();
        grupoOcupacion = new GroupBox();
        lblAula0 = new Label();
        barraAula0 = new ProgressBar();
        lblCupo0 = new Label();
        lblAula1 = new Label();
        barraAula1 = new ProgressBar();
        lblCupo1 = new Label();
        lblAula2 = new Label();
        barraAula2 = new ProgressBar();
        lblCupo2 = new Label();
        grupoAcciones = new GroupBox();
        lblAcciones = new Label();
        btnRegistrar = new Button();
        btnTomarAsistencia = new Button();
        btnConsultarReportes = new Button();
        grupoArchivo = new GroupBox();
        lblCarpetaDatos = new Label();
        lblPie = new Label();
        SuspendLayout();
        // panelMenu
        panelMenu.Name = "panelMenu";
        panelMenu.Location = new Point(0, 0);
        panelMenu.Size = new Size(220, 800);
        panelMenu.BackColor = Color.White;
        panelMenu.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
        panelMenu.BorderStyle = BorderStyle.FixedSingle;
        Controls.Add(panelMenu);
        // lblMarca
        lblMarca.Name = "lblMarca";
        lblMarca.Location = new Point(18, 24);
        lblMarca.Size = new Size(184, 30);
        lblMarca.Text = "Gestión Escolar";
        lblMarca.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        panelMenu.Controls.Add(lblMarca);
        // lblCentro
        lblCentro.Name = "lblCentro";
        lblCentro.Location = new Point(18, 62);
        lblCentro.Size = new Size(184, 25);
        lblCentro.Text = "Centro educativo";
        lblCentro.ForeColor = Color.DimGray;
        panelMenu.Controls.Add(lblCentro);
        // lblAnio
        lblAnio.Name = "lblAnio";
        lblAnio.Location = new Point(18, 98);
        lblAnio.Size = new Size(184, 25);
        lblAnio.Text = "AÑO ESCOLAR";
        lblAnio.ForeColor = Color.DimGray;
        panelMenu.Controls.Add(lblAnio);
        // btnInicio
        btnInicio.Name = "btnInicio";
        btnInicio.Location = new Point(18, 150);
        btnInicio.Size = new Size(182, 40);
        btnInicio.Text = "Inicio";
        btnInicio.TabIndex = 0;
        panelMenu.Controls.Add(btnInicio);
        // btnEstudiantes
        btnEstudiantes.Name = "btnEstudiantes";
        btnEstudiantes.Location = new Point(18, 201);
        btnEstudiantes.Size = new Size(182, 40);
        btnEstudiantes.Text = "Estudiantes";
        btnEstudiantes.TabIndex = 1;
        panelMenu.Controls.Add(btnEstudiantes);
        // btnAulas
        btnAulas.Name = "btnAulas";
        btnAulas.Location = new Point(18, 252);
        btnAulas.Size = new Size(182, 40);
        btnAulas.Text = "Aulas";
        btnAulas.TabIndex = 2;
        panelMenu.Controls.Add(btnAulas);
        // btnMatriculas
        btnMatriculas.Name = "btnMatriculas";
        btnMatriculas.Location = new Point(18, 303);
        btnMatriculas.Size = new Size(182, 40);
        btnMatriculas.Text = "Matrículas";
        btnMatriculas.TabIndex = 3;
        panelMenu.Controls.Add(btnMatriculas);
        // btnAsistencia
        btnAsistencia.Name = "btnAsistencia";
        btnAsistencia.Location = new Point(18, 354);
        btnAsistencia.Size = new Size(182, 40);
        btnAsistencia.Text = "Asistencia";
        btnAsistencia.TabIndex = 4;
        panelMenu.Controls.Add(btnAsistencia);
        // btnReportes
        btnReportes.Name = "btnReportes";
        btnReportes.Location = new Point(18, 405);
        btnReportes.Size = new Size(182, 40);
        btnReportes.Text = "Reportes";
        btnReportes.TabIndex = 5;
        panelMenu.Controls.Add(btnReportes);
        // btnArchivos
        btnArchivos.Name = "btnArchivos";
        btnArchivos.Location = new Point(18, 456);
        btnArchivos.Size = new Size(182, 40);
        btnArchivos.Text = "Archivos";
        btnArchivos.TabIndex = 6;
        panelMenu.Controls.Add(btnArchivos);
        // btnSalir
        btnSalir.Name = "btnSalir";
        btnSalir.Location = new Point(18, 727);
        btnSalir.Size = new Size(182, 38);
        btnSalir.Text = "Cerrar sesión";
        btnSalir.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnSalir.TabIndex = 7;
        panelMenu.Controls.Add(btnSalir);
        // panelCabecera
        panelCabecera.Name = "panelCabecera";
        panelCabecera.Location = new Point(220, 0);
        panelCabecera.Size = new Size(1100, 72);
        panelCabecera.BackColor = Color.White;
        panelCabecera.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        Controls.Add(panelCabecera);
        // lblCabecera
        lblCabecera.Name = "lblCabecera";
        lblCabecera.Location = new Point(24, 24);
        lblCabecera.Size = new Size(500, 26);
        lblCabecera.Text = "Administración académica";
        lblCabecera.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        panelCabecera.Controls.Add(lblCabecera);
        // lblOperador
        lblOperador.Name = "lblOperador";
        lblOperador.Location = new Point(850, 26);
        lblOperador.Size = new Size(225, 24);
        lblOperador.Text = "Operador local";
        lblOperador.TextAlign = ContentAlignment.MiddleRight;
        lblOperador.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        panelCabecera.Controls.Add(lblOperador);
        // panelContenido
        panelContenido.Name = "panelContenido";
        panelContenido.Location = new Point(220, 72);
        panelContenido.Size = new Size(1100, 728);
        panelContenido.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        panelContenido.AutoScroll = true;
        Controls.Add(panelContenido);
        // panelInicio
        panelInicio.Name = "panelInicio";
        panelInicio.Location = new Point(0, 0);
        panelInicio.Size = new Size(1100, 728);
        panelInicio.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        panelInicio.AutoScroll = true;
        panelContenido.Controls.Add(panelInicio);
        // lblResumen
        lblResumen.Name = "lblResumen";
        lblResumen.Location = new Point(24, 25);
        lblResumen.Size = new Size(740, 35);
        lblResumen.Text = "Resumen del centro educativo";
        lblResumen.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        panelInicio.Controls.Add(lblResumen);
        // lblDescripcion
        lblDescripcion.Name = "lblDescripcion";
        lblDescripcion.Location = new Point(24, 66);
        lblDescripcion.Size = new Size(740, 24);
        lblDescripcion.Text = "Consulta el estado general y accede a las funciones del sistema.";
        panelInicio.Controls.Add(lblDescripcion);
        // btnNuevaMatricula
        btnNuevaMatricula.Name = "btnNuevaMatricula";
        btnNuevaMatricula.Location = new Point(900, 28);
        btnNuevaMatricula.Size = new Size(175, 37);
        btnNuevaMatricula.Text = "Nueva matrícula";
        panelInicio.Controls.Add(btnNuevaMatricula);
        // grupoIndicador0
        grupoIndicador0.Name = "grupoIndicador0";
        grupoIndicador0.Location = new Point(24, 111);
        grupoIndicador0.Size = new Size(250, 126);
        grupoIndicador0.Text = "Estudiantes activos";
        grupoIndicador0.BackColor = Color.White;
        panelInicio.Controls.Add(grupoIndicador0);
        // lblEstudiantesActivos
        lblEstudiantesActivos.Name = "lblEstudiantesActivos";
        lblEstudiantesActivos.Location = new Point(16, 32);
        lblEstudiantesActivos.Size = new Size(215, 38);
        lblEstudiantesActivos.Text = "—";
        lblEstudiantesActivos.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
        grupoIndicador0.Controls.Add(lblEstudiantesActivos);
        // lblDetalleEstudiantes
        lblDetalleEstudiantes.Name = "lblDetalleEstudiantes";
        lblDetalleEstudiantes.Location = new Point(16, 83);
        lblDetalleEstudiantes.Size = new Size(215, 25);
        lblDetalleEstudiantes.Text = "Registro de estudiantes";
        lblDetalleEstudiantes.ForeColor = Color.DimGray;
        grupoIndicador0.Controls.Add(lblDetalleEstudiantes);
        // grupoIndicador1
        grupoIndicador1.Name = "grupoIndicador1";
        grupoIndicador1.Location = new Point(291, 111);
        grupoIndicador1.Size = new Size(250, 126);
        grupoIndicador1.Text = "Matrículas activas";
        grupoIndicador1.BackColor = Color.White;
        panelInicio.Controls.Add(grupoIndicador1);
        // lblMatriculasActivas
        lblMatriculasActivas.Name = "lblMatriculasActivas";
        lblMatriculasActivas.Location = new Point(16, 32);
        lblMatriculasActivas.Size = new Size(215, 38);
        lblMatriculasActivas.Text = "—";
        lblMatriculasActivas.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
        grupoIndicador1.Controls.Add(lblMatriculasActivas);
        // lblAnioMatriculas
        lblAnioMatriculas.Name = "lblAnioMatriculas";
        lblAnioMatriculas.Location = new Point(16, 83);
        lblAnioMatriculas.Size = new Size(215, 25);
        lblAnioMatriculas.Text = "Año escolar";
        lblAnioMatriculas.ForeColor = Color.DimGray;
        grupoIndicador1.Controls.Add(lblAnioMatriculas);
        // grupoIndicador2
        grupoIndicador2.Name = "grupoIndicador2";
        grupoIndicador2.Location = new Point(558, 111);
        grupoIndicador2.Size = new Size(250, 126);
        grupoIndicador2.Text = "Cupos disponibles";
        grupoIndicador2.BackColor = Color.White;
        panelInicio.Controls.Add(grupoIndicador2);
        // lblCuposDisponibles
        lblCuposDisponibles.Name = "lblCuposDisponibles";
        lblCuposDisponibles.Location = new Point(16, 32);
        lblCuposDisponibles.Size = new Size(215, 38);
        lblCuposDisponibles.Text = "—";
        lblCuposDisponibles.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
        grupoIndicador2.Controls.Add(lblCuposDisponibles);
        // lblDetalleCupos
        lblDetalleCupos.Name = "lblDetalleCupos";
        lblDetalleCupos.Location = new Point(16, 83);
        lblDetalleCupos.Size = new Size(215, 25);
        lblDetalleCupos.Text = "Distribución por aulas";
        lblDetalleCupos.ForeColor = Color.DimGray;
        grupoIndicador2.Controls.Add(lblDetalleCupos);
        // grupoIndicador3
        grupoIndicador3.Name = "grupoIndicador3";
        grupoIndicador3.Location = new Point(825, 111);
        grupoIndicador3.Size = new Size(250, 126);
        grupoIndicador3.Text = "Registros de asistencia";
        grupoIndicador3.BackColor = Color.White;
        panelInicio.Controls.Add(grupoIndicador3);
        // lblAsistenciasRegistradas
        lblAsistenciasRegistradas.Name = "lblAsistenciasRegistradas";
        lblAsistenciasRegistradas.Location = new Point(16, 32);
        lblAsistenciasRegistradas.Size = new Size(215, 38);
        lblAsistenciasRegistradas.Text = "—";
        lblAsistenciasRegistradas.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
        grupoIndicador3.Controls.Add(lblAsistenciasRegistradas);
        // lblEstadosAsistencia
        lblEstadosAsistencia.Name = "lblEstadosAsistencia";
        lblEstadosAsistencia.Location = new Point(16, 83);
        lblEstadosAsistencia.Size = new Size(215, 25);
        lblEstadosAsistencia.Text = "Presente, tardanza o falta";
        lblEstadosAsistencia.ForeColor = Color.DimGray;
        grupoIndicador3.Controls.Add(lblEstadosAsistencia);
        // grupoOcupacion
        grupoOcupacion.Name = "grupoOcupacion";
        grupoOcupacion.Location = new Point(24, 260);
        grupoOcupacion.Size = new Size(650, 202);
        grupoOcupacion.Text = "Ocupación por aula";
        grupoOcupacion.BackColor = Color.White;
        panelInicio.Controls.Add(grupoOcupacion);
        // lblAula0
        lblAula0.Name = "lblAula0";
        lblAula0.Location = new Point(18, 38);
        lblAula0.Size = new Size(170, 24);
        lblAula0.Text = "Aula";
        grupoOcupacion.Controls.Add(lblAula0);
        // barraAula0
        barraAula0.Name = "barraAula0";
        barraAula0.Location = new Point(200, 38);
        barraAula0.Size = new Size(335, 22);
        barraAula0.Value = 0;
        grupoOcupacion.Controls.Add(barraAula0);
        // lblCupo0
        lblCupo0.Name = "lblCupo0";
        lblCupo0.Location = new Point(550, 38);
        lblCupo0.Size = new Size(80, 24);
        lblCupo0.Text = "Sin datos";
        grupoOcupacion.Controls.Add(lblCupo0);
        // lblAula1
        lblAula1.Name = "lblAula1";
        lblAula1.Location = new Point(18, 86);
        lblAula1.Size = new Size(170, 24);
        lblAula1.Text = "Aula";
        grupoOcupacion.Controls.Add(lblAula1);
        // barraAula1
        barraAula1.Name = "barraAula1";
        barraAula1.Location = new Point(200, 86);
        barraAula1.Size = new Size(335, 22);
        barraAula1.Value = 0;
        grupoOcupacion.Controls.Add(barraAula1);
        // lblCupo1
        lblCupo1.Name = "lblCupo1";
        lblCupo1.Location = new Point(550, 86);
        lblCupo1.Size = new Size(80, 24);
        lblCupo1.Text = "Sin datos";
        grupoOcupacion.Controls.Add(lblCupo1);
        // lblAula2
        lblAula2.Name = "lblAula2";
        lblAula2.Location = new Point(18, 134);
        lblAula2.Size = new Size(170, 24);
        lblAula2.Text = "Aula";
        grupoOcupacion.Controls.Add(lblAula2);
        // barraAula2
        barraAula2.Name = "barraAula2";
        barraAula2.Location = new Point(200, 134);
        barraAula2.Size = new Size(335, 22);
        barraAula2.Value = 0;
        grupoOcupacion.Controls.Add(barraAula2);
        // lblCupo2
        lblCupo2.Name = "lblCupo2";
        lblCupo2.Location = new Point(550, 134);
        lblCupo2.Size = new Size(80, 24);
        lblCupo2.Text = "Sin datos";
        grupoOcupacion.Controls.Add(lblCupo2);
        // grupoAcciones
        grupoAcciones.Name = "grupoAcciones";
        grupoAcciones.Location = new Point(698, 260);
        grupoAcciones.Size = new Size(377, 248);
        grupoAcciones.Text = "Acciones frecuentes";
        grupoAcciones.BackColor = Color.White;
        panelInicio.Controls.Add(grupoAcciones);
        // lblAcciones
        lblAcciones.Name = "lblAcciones";
        lblAcciones.Location = new Point(18, 28);
        lblAcciones.Size = new Size(340, 42);
        lblAcciones.Text = "Continúa con el registro y seguimiento de tus estudiantes.";
        grupoAcciones.Controls.Add(lblAcciones);
        // btnRegistrar
        btnRegistrar.Name = "btnRegistrar";
        btnRegistrar.Location = new Point(18, 85);
        btnRegistrar.Size = new Size(340, 38);
        btnRegistrar.Text = "Registrar estudiante";
        grupoAcciones.Controls.Add(btnRegistrar);
        // btnTomarAsistencia
        btnTomarAsistencia.Name = "btnTomarAsistencia";
        btnTomarAsistencia.Location = new Point(18, 134);
        btnTomarAsistencia.Size = new Size(340, 38);
        btnTomarAsistencia.Text = "Tomar asistencia";
        grupoAcciones.Controls.Add(btnTomarAsistencia);
        // btnConsultarReportes
        btnConsultarReportes.Name = "btnConsultarReportes";
        btnConsultarReportes.Location = new Point(18, 183);
        btnConsultarReportes.Size = new Size(340, 38);
        btnConsultarReportes.Text = "Consultar reportes";
        grupoAcciones.Controls.Add(btnConsultarReportes);
        // grupoArchivo
        grupoArchivo.Name = "grupoArchivo";
        grupoArchivo.Location = new Point(24, 532);
        grupoArchivo.Size = new Size(1051, 100);
        grupoArchivo.Text = "Información del archivo";
        grupoArchivo.BackColor = Color.White;
        panelInicio.Controls.Add(grupoArchivo);
        // lblCarpetaDatos
        lblCarpetaDatos.Name = "lblCarpetaDatos";
        lblCarpetaDatos.Location = new Point(18, 30);
        lblCarpetaDatos.Size = new Size(1010, 50);
        lblCarpetaDatos.Text = "Los cambios se guardan automáticamente en archivos TXT.";
        grupoArchivo.Controls.Add(lblCarpetaDatos);
        // lblPie
        lblPie.Name = "lblPie";
        lblPie.Location = new Point(24, 660);
        lblPie.Size = new Size(1040, 26);
        lblPie.Text = "Gestión Escolar / Registro, matrícula y asistencia";
        panelInicio.Controls.Add(lblPie);
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        Font = new Font("Segoe UI", 9F);
        ClientSize = new Size(1320, 800);
        MinimumSize = new Size(1336, 839);
        Name = "FrmInicio";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Gestión Escolar - Inicio";
        BackColor = SystemColors.Control;
        btnInicio.Click += btnInicio_Click;
        btnEstudiantes.Click += btnEstudiantes_Click;
        btnAulas.Click += btnAulas_Click;
        btnMatriculas.Click += btnMatriculas_Click;
        btnAsistencia.Click += btnAsistencia_Click;
        btnReportes.Click += btnReportes_Click;
        btnArchivos.Click += btnArchivos_Click;
        btnSalir.Click += btnSalir_Click;
        btnRegistrar.Click += btnRegistrarAcceso_Click;
        btnNuevaMatricula.Click += btnNuevaMatriculaAcceso_Click;
        btnTomarAsistencia.Click += btnAsistencia_Click;
        btnConsultarReportes.Click += btnReportes_Click;
        ResumeLayout(false);
    }
}
