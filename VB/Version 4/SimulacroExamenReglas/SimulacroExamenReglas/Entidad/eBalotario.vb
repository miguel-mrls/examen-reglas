Public Class eBalotario

    Private _IdBalotario As Integer
    Private _IdTema As Integer
    Private _Materia As String
    Private _Pregunta As String
    Private _Respuesta As String
    Private _Fundamento As String
    Private _Imagen As Byte()
    Private _Alt_Aleatorio As Boolean
    Private _Estado As Boolean
    Private _msgError As String
    Private _Filtro As Integer

    Public Property IdBalotario As Integer
        Get
            Return _IdBalotario
        End Get
        Set(value As Integer)
            _IdBalotario = value
        End Set
    End Property

    Public Property IdTema As Integer
        Get
            Return _IdTema
        End Get
        Set(value As Integer)
            _IdTema = value
        End Set
    End Property

    Public Property Materia As String
        Get
            Return _Materia
        End Get
        Set(value As String)
            _Materia = value
        End Set
    End Property

    Public Property Pregunta As String
        Get
            Return _Pregunta
        End Get
        Set(value As String)
            _Pregunta = value
        End Set
    End Property

    Public Property Respuesta As String
        Get
            Return _Respuesta
        End Get
        Set(value As String)
            _Respuesta = value
        End Set
    End Property

    Public Property Fundamento As String
        Get
            Return _Fundamento
        End Get
        Set(value As String)
            _Fundamento = value
        End Set
    End Property

    Public Property Imagen As Byte()
        Get
            Return _Imagen
        End Get
        Set(value As Byte())
            _Imagen = value
        End Set
    End Property

    Public Property Alt_Aleatorio As Boolean
        Get
            Return _Alt_Aleatorio
        End Get
        Set(value As Boolean)
            _Alt_Aleatorio = value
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

    Public Property Filtro As Integer
        Get
            Return _Filtro
        End Get
        Set(value As Integer)
            _Filtro = value
        End Set
    End Property
End Class
