Public Class nCategoria

    Private Categoria As New dCategoria

    Public Function CategoriaInsertar(ByVal dts As eCategoria) As Boolean
        Return Categoria.InsertarCategoria(dts)
    End Function
    Public Function CategoriaActualizar(ByVal dts As eCategoria) As Boolean
        Return Categoria.ActualizarCategoria(dts)
    End Function

    Public Function CategoriaEliminar(ByVal dts As eCategoria) As Boolean
        Return Categoria.EliminarCategoria(dts)
    End Function

    Public Function CategoriaMostrar(ByVal dts As eCategoria) As DataTable
        Return Categoria.MostrarCategoria(dts)
    End Function

    Public Function GrupoListar(ByVal dts As eCategoria) As DataTable
        Return Categoria.ListarGrupos(dts)
    End Function

    Public Function CategoriaListar(ByVal dts As eCategoria) As DataTable
        Return Categoria.ListarCategoria(dts)
    End Function

    Public Function CategoriaCargarVarGlobales() As Boolean
        Return Categoria.CargarVarGlobalesCategoria()
    End Function

End Class
