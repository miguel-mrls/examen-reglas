Public Class eAlternativa

    Private _IdAlternativa As Integer
    Private _IdBalotario As Integer
    Private _Letra As String
    Private _Alternativa As String
    Private _Imagen_Alt As Byte()
    Private _msgError As String

    Public Property IdAlternativa As Integer
        Get
            Return _IdAlternativa
        End Get
        Set(value As Integer)
            _IdAlternativa = value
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

    Public Property Letra As String
        Get
            Return _Letra
        End Get
        Set(value As String)
            _Letra = value
        End Set
    End Property

    Public Property Alternativa As String
        Get
            Return _Alternativa
        End Get
        Set(value As String)
            _Alternativa = value
        End Set
    End Property

    Public Property Imagen_Alt As Byte()
        Get
            Return _Imagen_Alt
        End Get
        Set(value As Byte())
            _Imagen_Alt = value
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
