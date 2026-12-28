Public Class eUsuario

    Private _IdUsuario As Integer
    Private _Usuario As String
    Private _Contraseña As String
    Private _IdRol As Integer
    Private _Nivel As Integer
    Private _Estado As Boolean
    Private _msgError As String

    Public Property IdUsuario As Integer
        Get
            Return _IdUsuario
        End Get
        Set(value As Integer)
            _IdUsuario = value
        End Set
    End Property

    Public Property Usuario As String
        Get
            Return _Usuario
        End Get
        Set(value As String)
            _Usuario = value
        End Set
    End Property

    Public Property Contraseña As String
        Get
            Return _Contraseña
        End Get
        Set(value As String)
            _Contraseña = value
        End Set
    End Property

    Public Property IdRol As Integer
        Get
            Return _IdRol
        End Get
        Set(value As Integer)
            _IdRol = value
        End Set
    End Property

    Public Property Nivel As Integer
        Get
            Return _Nivel
        End Get
        Set(value As Integer)
            _Nivel = value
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
