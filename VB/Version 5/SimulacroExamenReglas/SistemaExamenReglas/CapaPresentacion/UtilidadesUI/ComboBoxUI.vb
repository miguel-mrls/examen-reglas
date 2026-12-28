Module ComboBoxUI

    Public Sub IniciarEstado(comboBx As ComboBox)
        comboBx.Items.Clear()

        comboBx.Items.Add(New ComboBoxItems With {.Key = "TODOS", .Nombre = "Todos"})
        comboBx.Items.Add(New ComboBoxItems With {.Key = "ACTIVO", .Nombre = "Activos"})
        comboBx.Items.Add(New ComboBoxItems With {.Key = "INACTIVO", .Nombre = "Inactivos"})
    End Sub

    Public Sub IniciarMostrar(comboBx As ComboBox)
        comboBx.Items.Clear()

        comboBx.Items.Add(New ComboBoxItems With {.Key = "AUTO", .Nombre = "Auto"})
        comboBx.Items.Add(New ComboBoxItems With {.Key = "1", .Nombre = "1"})
        comboBx.Items.Add(New ComboBoxItems With {.Key = "2", .Nombre = "2"})
        comboBx.Items.Add(New ComboBoxItems With {.Key = "3", .Nombre = "3"})
        comboBx.Items.Add(New ComboBoxItems With {.Key = "40", .Nombre = "40"})
        comboBx.Items.Add(New ComboBoxItems With {.Key = "50", .Nombre = "50"})
        comboBx.Items.Add(New ComboBoxItems With {.Key = "100", .Nombre = "100"})
        comboBx.Items.Add(New ComboBoxItems With {.Key = "150", .Nombre = "150"})
        comboBx.Items.Add(New ComboBoxItems With {.Key = "250", .Nombre = "250"})
    End Sub

End Module
