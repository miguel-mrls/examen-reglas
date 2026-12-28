Public Class ePermiso

    Private _IdPermiso As Integer
    Private _IdRol As Integer
    Private _IdOpcion As Integer
    Private _Permiso As Boolean
    Private _msgError As String

    Public Property IdPermiso As Integer
        Get
            Return _IdPermiso
        End Get
        Set(value As Integer)
            _IdPermiso = value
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

    Public Property IdOpcion As Integer
        Get
            Return _IdOpcion
        End Get
        Set(value As Integer)
            _IdOpcion = value
        End Set
    End Property

    Public Property Permiso As Boolean
        Get
            Return _Permiso
        End Get
        Set(value As Boolean)
            _Permiso = value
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
