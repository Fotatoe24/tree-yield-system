''' <summary>Which per-tree yield value the calculator uses.</summary>
Public Enum YieldScenario
    Low = 0
    Typical = 1
    High = 2
End Enum

''' <summary>
''' Pure calculation logic for yield and revenue projections.
''' Kept separate from the forms so the formulas are easy to explain and test.
'''
'''   Annual Yield          = Yield per Tree (scenario) x Tree Count
'''   Estimated Gross Sales = Annual Yield x Unit Price
'''   Projected Sales       = Estimated Gross Sales x Number of Years
''' </summary>
Public Module YieldCalculator

    Public Function YieldPerTree(s As SpeciesInfo, scenario As YieldScenario) As Double
        If s Is Nothing OrElse Not s.IsFruitBearing Then Return 0
        Select Case scenario
            Case YieldScenario.Low
                Return s.MinYield
            Case YieldScenario.High
                Return s.MaxYield
            Case Else
                Return s.TypicalYield
        End Select
    End Function

    Public Function AnnualYield(s As SpeciesInfo, treeCount As Integer, scenario As YieldScenario) As Double
        If treeCount < 0 Then Throw New ArgumentOutOfRangeException(NameOf(treeCount), "Tree count cannot be negative.")
        Return YieldPerTree(s, scenario) * treeCount
    End Function

    Public Function Revenue(quantity As Double, unitPrice As Decimal) As Decimal
        Return Math.Round(CDec(quantity) * unitPrice, 2, MidpointRounding.AwayFromZero)
    End Function

    Public Function AnnualSales(s As SpeciesInfo, treeCount As Integer, scenario As YieldScenario,
                                unitPrice As Decimal) As Decimal
        Return Revenue(AnnualYield(s, treeCount, scenario), unitPrice)
    End Function

    ''' <summary>Cumulative gross sales at the end of each year (index 0 = year 1).</summary>
    Public Function CumulativeSales(s As SpeciesInfo, treeCount As Integer, scenario As YieldScenario,
                                    unitPrice As Decimal, years As Integer) As Decimal()
        Dim result(Math.Max(years, 1) - 1) As Decimal
        Dim perYear As Decimal = AnnualSales(s, treeCount, scenario, unitPrice)
        For i As Integer = 0 To result.Length - 1
            result(i) = perYear * (i + 1)
        Next
        Return result
    End Function

End Module
