Public Class eTema

    Private _IdTema As Integer
    Private _Tema As String
    Private _Estado As Boolean
    Private _msgError As String

    Public Property IdTema As Integer
        Get
            Return _IdTema
        End Get
        Set(value As Integer)
            _IdTema = value
        End Set
    End Property

    Public Property Tema As String
        Get
            Return _Tema
        End Get
        Set(value As String)
            _Tema = value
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
