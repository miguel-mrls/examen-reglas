Public Class eClase

    Private _IdClase As Integer
    Private _IdCategoria As Integer
    Private _IdBalotario As Integer
    Private _Orden As Integer
    Private _Activo As Boolean
    Private _msgError As String

    Public Property IdClase As Integer
        Get
            Return _IdClase
        End Get
        Set(value As Integer)
            _IdClase = value
        End Set
    End Property

    Public Property IdCategoria As Integer
        Get
            Return _IdCategoria
        End Get
        Set(value As Integer)
            _IdCategoria = value
        End Set
    End Property

    Public Property IdBalotario As Integer
        Get
            Return _IdBalotario
        End Get
        Set(value As Integer)
            _IdBalotario = value
        End Set
    End Property

    Public Property Orden As Integer
        Get
            Return _Orden
        End Get
        Set(value As Integer)
            _Orden = value
        End Set
    End Property

    Public Property Activo As Boolean
        Get
            Return _Activo
        End Get
        Set(value As Boolean)
            _Activo = value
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
