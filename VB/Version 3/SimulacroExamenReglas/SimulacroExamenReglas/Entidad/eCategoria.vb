Public Class eCategoria

    Private _IdCategoria As Integer
    Private _Grupo As Integer
    Private _Categoria As String
    Private _Descripcion As String
    Private _CatGlobal As Boolean
    Private _Global_ As Integer
    Private _Especifica As Integer
    Private _Estado As Boolean
    Private _msgError As String

    Public Property IdCategoria As Integer
        Get
            Return _IdCategoria
        End Get
        Set(value As Integer)
            _IdCategoria = value
        End Set
    End Property

    Public Property Grupo As Integer
        Get
            Return _Grupo
        End Get
        Set(value As Integer)
            _Grupo = value
        End Set
    End Property

    Public Property Categoria As String
        Get
            Return _Categoria
        End Get
        Set(value As String)
            _Categoria = value
        End Set
    End Property

    Public Property Descripcion As String
        Get
            Return _Descripcion
        End Get
        Set(value As String)
            _Descripcion = value
        End Set
    End Property

    Public Property CatGlobal As Boolean
        Get
            Return _CatGlobal
        End Get
        Set(value As Boolean)
            _CatGlobal = value
        End Set
    End Property

    Public Property Global_ As Integer
        Get
            Return _Global_
        End Get
        Set(value As Integer)
            _Global_ = value
        End Set
    End Property

    Public Property Especifica As Integer
        Get
            Return _Especifica
        End Get
        Set(value As Integer)
            _Especifica = value
        End Set
    End Property

    Public Property Estado As Boolean
        Get
            Return _Estado
        End Get
        Set(value As Boolean)
            _Estado = value
        End Set
    End Property

    Public Property MsgError As String
        Get
            Return _msgError
        End Get
        Set(value As String)
            _msgError = value
        End Set
    End Property


End Class
