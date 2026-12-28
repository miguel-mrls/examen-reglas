Public Class frmPermiso

    Private NegConex As New nConexion
    Private cFunc As New cFuncionesGlobales

    Public mProceso As String
    Private mCerrarbtn As Boolean = False

    Public mIdRol As Integer
    Public mRol As String
    Public ListPerm As New List(Of ePermiso)
    Public mVentDirect As Boolean

    Public Event EventCerrar(ByVal sender As Object, ByVal e As EventArgs)

    Public Sub New()
        InitializeComponent()
        RaiseEvent EventCerrar(Nothing, Nothing)
    End Sub

    Private Sub frmPermiso_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        sInitial()
        sAjustarPanelTOP()

        If mProceso <> gc_Nuevo Then
            sCargarOpciones()
            If mVentDirect = True Then
                sBloquearOpciones()
                btnAceptar.Enabled = False
            End If
        Else
            'txtCodigo.Clear()
        End If
    End Sub

    Private Sub panelContenedor_Resize(sender As Object, e As EventArgs) Handles PanelContenedor.Resize
        sAjustarPanelTOP()
    End Sub

    Private Sub sInitial()
        Me.Text = My.Application.Info.Title & " - " & String.Format("Versión {0}", My.Application.Info.Version.ToString)
        lblRol.Text = mRol
        sNuevo()

        cFunc.fCheckPermisos(PanelBotones, True)
    End Sub

    Public Function ObtenerPermisos() As List(Of ePermiso)
        ListPerm.Clear()

        For Each groupBox As GroupBox In PanelContenedor.Controls.OfType(Of GroupBox)()
            For Each checkBox As CheckBox In groupBox.Controls.OfType(Of CheckBox)()
                Dim dts_ As New ePermiso
                dts_.IdRol = mIdRol
                dts_.IdOpcion = checkBox.Tag.ToString
                dts_.Permiso = checkBox.Checked
                ListPerm.Add(dts_)
            Next
        Next
        Return ListPerm
    End Function

    Private Sub sBloquearOpciones()
        For Each groupBox As GroupBox In PanelContenedor.Controls.OfType(Of GroupBox)()
            For Each checkBox As CheckBox In groupBox.Controls.OfType(Of CheckBox)()
                checkBox.Enabled = False
            Next
        Next
    End Sub

    Private Sub sAjustarPanelTOP()
        Dim vPos As Integer = panelTop.Width - (lblRol.Width + 15)
        lblRol.Location = New Size(vPos, lblRol.Location.Y)
        lblRol.Visible = True
    End Sub

    '------------------------------------------------------------------------------------------
    Private Sub sNuevo()
        'mProceso = gc_Nuevo

        chbxEscuela_Ver.Checked = False
        chbxEscuela_Refrescar.Checked = False
        chbxEscuela_Guardar.Checked = False

        chbxTemas_Ver.Checked = False
        chbxTemas_Refrescar.Checked = False
        chbxTemas_Nuevo.Checked = False
        chbxTemas_Guardar.Checked = False
        chbxTemas_Eliminar.Checked = False

        chbxCategorias_Ver.Checked = False
        chbxCategorias_Refrescar.Checked = False
        chbxCategorias_Nuevo.Checked = False
        chbxCategorias_Guardar.Checked = False
        chbxCategorias_Eliminar.Checked = False

        chbxBalotario_Ver.Checked = False
        chbxBalotario_Refrescar.Checked = False
        chbxBalotario_Nuevo.Checked = False
        chbxBalotario_Modificar.Checked = False
        chbxBalotario_Guardar.Checked = False
        chbxBalotario_Eliminar.Checked = False

        chbxOrden_Ver.Checked = False
        chbxOrden_Refrescar.Checked = False
        chbxOrden_Reordenar.Checked = False
        chbxOrden_NOrden.Checked = False
        chbxOrden_Actualizar.Checked = False

        chbxCadena_Ver.Checked = False
        chbxCadena_Reset.Checked = False
        chbxCadena_Ir.Checked = False
        chbxCadena_Archivo.Checked = False
        chbxCadena_Generar.Checked = False
        chbxCadena_Establecer.Checked = False

        chbxBase_Ver.Checked = False
        chbxBase_Archivo.Checked = False
        chbxBase_Actualizar.Checked = False
        chbxBase_Carpeta.Checked = False
        chbxBase_Descargar.Checked = False

        chbxUsuarios_Ver.Checked = False
        chbxUsuarios_Refrescar.Checked = False
        chbxUsuarios_Nuevo.Checked = False
        chbxUsuarios_Guardar.Checked = False
        chbxUsuarios_Eliminar.Checked = False
        chbxUsuarios_Permisos.Checked = False

        chbxSerial_Ver.Checked = False
        chbxSerial_Activar.Checked = False

        chbxRoles_Ver.Checked = False
        chbxRoles_Refrescar.Checked = False
        chbxRoles_Nuevo.Checked = False
        chbxRoles_Guardar.Checked = False
        chbxRoles_Eliminar.Checked = False
        chbxRoles_VerPermisos.Checked = False
        chbxRoles_ModPermisos.Checked = False
    End Sub

    Private Sub sGuardar()
        Dim NegPermiso As New nPermiso
        Dim dts As New ePermiso
        Try
            If NegConex.ConexionAbrir = False Then
                MessageBox.Show("Error al establecer conexion con la Base de Datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            dts.IdRol = mIdRol

            Dim ListPermiso As New List(Of ePermiso)
            For Each groupBox As GroupBox In PanelContenedor.Controls.OfType(Of GroupBox)()
                For Each checkBox As CheckBox In groupBox.Controls.OfType(Of CheckBox)()
                    Dim dts_ As New ePermiso
                    dts_.IdRol = mIdRol
                    dts_.IdOpcion = checkBox.Tag.ToString
                    dts_.Permiso = checkBox.Checked
                    ListPermiso.Add(dts_)
                Next
            Next

            Dim vFlag As Boolean
            vFlag = NegPermiso.PermisoActualizar(dts, ListPermiso)

            If vFlag = True Then
                MessageBox.Show("Guardado correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                If dts.MsgError = "" Then
                    MessageBox.Show("Error al guardar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Exit Sub
                Else
                    MessageBox.Show(dts.MsgError, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Exit Sub
                End If
            End If

            mCerrarbtn = True
        Catch ex As Exception
        Finally
            If NegConex.ConexionCerrar = False Then
                MessageBox.Show("Error al cerrar conexion con la Base de Datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End Try
    End Sub

    Private Sub sCargarOpciones()
        Dim NegPermiso As New nPermiso
        Dim dts As New ePermiso
        Dim dtPermiso As New DataTable

        Dim NegClase As New nClase
        Dim dtClase As New DataTable
        Try
            If mProceso = gc_EditarDirecto Then
                If NegConex.ConexionAbrir = False Then
                    MessageBox.Show("Error al establecer conexion con la Base de Datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Exit Sub
                End If
            End If

            dts.IdRol = mIdRol

            dtPermiso = NegPermiso.PermisoMostrarRol(dts)
            If dts.MsgError <> "" Then
                MessageBox.Show(dts.MsgError, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If
            If dtPermiso Is Nothing Then
                Exit Sub
            End If
            If dtPermiso.Rows.Count <= 0 Then
                Exit Sub
            End If

            Dim vIsFirstRow As Boolean = True

            For Each row As DataRow In dtPermiso.Rows
                Dim vIdOpcion As String = row("IdOpcion").ToString()

                For Each groupBox As GroupBox In PanelContenedor.Controls.OfType(Of GroupBox)()
                    Dim checkBox As CheckBox = groupBox.Controls.OfType(Of CheckBox)().FirstOrDefault(Function(cb) cb.Tag IsNot Nothing AndAlso cb.Tag.ToString() = vIdOpcion)

                    If checkBox IsNot Nothing Then
                        Dim tienePermiso As Boolean = DirectCast(row("Permiso"), Boolean)
                        checkBox.Checked = tienePermiso
                        Exit For
                    End If
                Next
            Next

        Catch ex As Exception
        Finally
            If mProceso = gc_EditarDirecto Then
                If NegConex.ConexionCerrar = False Then
                    MessageBox.Show("Error al cerrar conexion con la Base de Datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            End If
        End Try
    End Sub

    '----------------------------B O T O N E S----------------------------

    Private Sub btnAceptar_Click(sender As Object, e As EventArgs) Handles btnAceptar.Click
        If mProceso = gc_Nuevo Or mProceso = gc_Editar Then
            ObtenerPermisos()
            Me.Close()
        ElseIf mProceso = gc_EditarDirecto Then
            sGuardar()
        End If
    End Sub

    Private Sub btnCancelar_Click(sender As Object, e As EventArgs) Handles btnCancelar.Click
        If mCerrarbtn = False Then
            RaiseEvent EventCerrar(sender, e)
        End If
        Me.Close()
    End Sub
End Class