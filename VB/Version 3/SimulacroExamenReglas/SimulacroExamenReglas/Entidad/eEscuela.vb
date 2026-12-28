Public Class eEscuela

    Private _IdEscuela As Integer
    Private _Escuela As String
    Private _Direccion As String
    Private _Logo As Byte()
    Private _msgError As String

    Public Property IdEscuela As Integer
        Get
            Return _IdEscuela
        End Get
        Set(value As Integer)
            _IdEscuela = value
        End Set
    End Property

    Public Property Escuela As String
        Get
            Return _Escuela
        End Get
        Set(value As String)
            _Escuela = value
        End Set
    End Property

    Public Property Direccion As String
        Get
            Return _Direccion
        End Get
        Set(value As String)
            _Direccion = value
        End Set
    End Property

    Public Property Logo As Byte()
        Get
            Return _Logo
        End Get
        Set(value As Byte())
            _Logo = value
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
