Public Class Gasoline
    Inherits Fuel

    Public Sub New()
        MyBase.New()
        Me.FuelType = "Gasoline"
    End Sub

    Public Sub New(fuelID As Integer)
        MyBase.New(fuelID, "Gasoline")
    End Sub
End Class
