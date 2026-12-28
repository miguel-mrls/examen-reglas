Public Class nPregunta

    Private Pregunta As New dPreguntas

    Public Function PreguntasCargaInicial(ByVal dts As eCategoria) As DataTable
        Return Pregunta.CargaInicialPreguntas(dts)
    End Function

    Public Function AlternativasCargaInicial(ByVal dts As eCategoria) As DataTable
        Return Pregunta.CargaInicialAlternativas(dts)
    End Function

End Class
