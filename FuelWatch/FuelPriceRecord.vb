Public Class FuelPriceRecord
    Public Property RecordID As Integer
    Public Property Fuel As Fuel
    Public Property PricePerLiter As Decimal
    Public Property DateUpdated As Date
    Public Property ChangeType As String

    Public Sub New(fuelObj As Fuel, price As Decimal, updateDate As Date)
        Fuel = fuelObj
        PricePerLiter = price
        DateUpdated = updateDate
    End Sub
End Class
