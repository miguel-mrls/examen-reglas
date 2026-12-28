Public Class eAjuste

    Private _IdAjuste As Integer
    Private _Tipo As String
    Private _TipoDesc As String
    Private _Tiempo_Min As Integer
    Private _Correctas As Integer
    Private _Aleatorio_Preguntas As Boolean
    Private _Aleatorio_Alternativas As Boolean
    Private _Alternar_Preguntas As Integer
    Private _msgError As String

    Public Property IdAjuste As Integer
        Get
            Return _IdAjuste
        End Get
        Set(value As Integer)
            _IdAjuste = value
        End Set
    End Property

    Public Property Tipo As String
        Get
            Return _Tipo
        End Get
        Set(value As String)
            _Tipo = value
        End Set
    End Property

    Public Property TipoDesc As String
        Get
            Return _TipoDesc
        End Get
        Set(value As String)
            _TipoDesc = value
        End Set
    End Property

    Public Property Tiempo_Min As Integer
        Get
            Return _Tiempo_Min
        End Get
        Set(value As Integer)
            _Tiempo_Min = value
        End Set
    End Property

    Public Property Correctas As Integer
        Get
            Return _Correctas
        End Get
        Set(value As Integer)
            _Correctas = value
        End Set
    End Property

    Public Property Aleatorio_Preguntas As Boolean
        Get
            Return _Aleatorio_Preguntas
        End Get
        Set(value As Boolean)
            _Aleatorio_Preguntas = value
        End Set
    End Property

    Public Property Aleatorio_Alternativas As Boolean
        Get
            Return _Aleatorio_Alternativas
        End Get
        Set(value As Boolean)
            _Aleatorio_Alternativas = value
        End Set
    End Property

    Public Property Alternar_Preguntas As Integer
        Get
            Return _Alternar_Preguntas
        End Get
        Set(value As Integer)
            _Alternar_Preguntas = value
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
