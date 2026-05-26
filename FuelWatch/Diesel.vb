Public Class Diesel
    Inherits Fuel

    Public Sub New()
        MyBase.New()
        Me.FuelType = "Diesel"
    End Sub

    Public Sub New(fuelID As Integer)
        MyBase.New(fuelID, "Diesel")
    End Sub
End Class
