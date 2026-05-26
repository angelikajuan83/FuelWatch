Public Class Fuel
    Public Property FuelID As Integer
    Public Property FuelType As String
    Public Property CurrentPrice As Decimal

    Public Sub New()
    End Sub

    Public Sub New(fuelType As String)
        Me.FuelType = fuelType
    End Sub

    Public Sub New(fuelID As Integer, fuelType As String)
        Me.FuelID = fuelID
        Me.FuelType = fuelType
    End Sub
End Class
