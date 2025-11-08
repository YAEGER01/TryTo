Public Class Form2
    ' Define the Meal class
    Public Class Meal
        ' Properties
        Public Property Rank As Integer
        Public Property Name As String
        Public Property Quantity As Integer
        Public Property Ratings As Double

        ' Constructor
        Public Sub New(rank As Integer, name As String, quantity As Integer, ratings As Double)
            Me.Rank = rank
            Me.Name = name
            Me.Quantity = quantity
            Me.Ratings = ratings
        End Sub
    End Class

    ' A list to store Meal objects
    Private Meals As List(Of Meal)

    ' Load the form and populate data
    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ' calls the predefined meals since we didn't use a database for this
        PinoyMeals()

        ' Populate the DataGridView
        PopulateDataGridView(DataGridViewMeals)
    End Sub

    ' List of meals
    Private Sub PinoyMeals()
        Meals = New List(Of Meal) From {
        New Meal(1, "Adobo", 120, 4.8),
        New Meal(2, "Sinigang", 100, 4.6),
        New Meal(3, "Lechon", 80, 4.9),
        New Meal(4, "Kare-Kare", 70, 4.7),
        New Meal(5, "Bulalo", 90, 4.5),
        New Meal(6, "Tinola", 60, 4.4),
        New Meal(7, "Sisig", 110, 4.8),
        New Meal(8, "Pancit", 150, 4.5),
        New Meal(9, "Lumpiang Shanghai", 200, 4.9),
        New Meal(10, "Halo-Halo", 140, 4.7),
        New Meal(11, "Tocino", 130, 4.3),
        New Meal(12, "Tapa", 90, 4.2),
        New Meal(13, "Longganisa", 80, 4.4),
        New Meal(14, "Laing", 70, 4.1),
        New Meal(15, "Dinuguan", 85, 4.6),
        New Meal(16, "Paksiw na Lechon", 60, 4.5),
        New Meal(17, "Bangus", 110, 4.7),
        New Meal(18, "Tinapa", 70, 4.3),
        New Meal(19, "Inasal", 100, 4.8),
        New Meal(20, "Pinakbet", 50, 4.4),
        New Meal(21, "Ginataang Gulay", 65, 4.5),
        New Meal(22, "Bicol Express", 95, 4.6),
        New Meal(23, "Batchoy", 80, 4.7),
        New Meal(24, "Chicharon", 120, 4.8),
        New Meal(25, "Kaldereta", 85, 4.5),
        New Meal(26, "Ginisang Monggo", 70, 4.4),
        New Meal(27, "Champorado", 150, 4.6),
        New Meal(28, "Taho", 200, 4.7),
        New Meal(29, "Turon", 160, 4.9),
        New Meal(30, "Arroz Caldo", 100, 4.3),
        New Meal(31, "Balut", 50, 3.8),
        New Meal(32, "Isaw", 70, 4.2),
        New Meal(33, "Betamax", 65, 4.1),
        New Meal(34, "Kwek-Kwek", 95, 4.3),
        New Meal(35, "Fishball", 120, 4.5),
        New Meal(36, "Banana Cue", 140, 4.6),
        New Meal(37, "Camote Cue", 100, 4.2),
        New Meal(38, "Puto", 150, 4.7),
        New Meal(39, "Kutsinta", 130, 4.4),
        New Meal(40, "Biko", 90, 4.3),
        New Meal(41, "Bibingka", 120, 4.8),
        New Meal(42, "Suman", 110, 4.6),
        New Meal(43, "Espasol", 80, 4.5),
        New Meal(44, "Cassava Cake", 140, 4.7),
        New Meal(45, "Ginataang Bilo-Bilo", 100, 4.6),
        New Meal(46, "Leche Flan", 190, 4.9),
        New Meal(47, "Polvoron", 150, 4.4),
        New Meal(48, "Ube Halaya", 140, 4.7),
        New Meal(49, "Pichi-Pichi", 110, 4.5),
        New Meal(50, "Macapuno", 120, 4.6),
        New Meal(51, "Pianono", 60, 4.3),
        New Meal(52, "Pandesal", 200, 4.8),
        New Meal(53, "Empanada", 170, 4.7),
        New Meal(54, "Paksiw na Bangus", 80, 4.5),
        New Meal(55, "Ensaladang Talong", 75, 4.2),
        New Meal(56, "Tinolang Manok", 90, 4.6),
        New Meal(57, "Binagoongan", 70, 4.4),
        New Meal(58, "Inihaw na Liempo", 100, 4.7),
        New Meal(59, "Tokwa't Baboy", 85, 4.5),
        New Meal(60, "Pangat na Isda", 65, 4.3)
    }
    End Sub


    ' Populate the DataGridView
    Private Sub PopulateDataGridView(dgv As DataGridView)
        dgv.DataSource = Nothing
        dgv.DataSource = Meals
    End Sub

    ' Merge sort
    Private Function MergeSort(ByVal list As List(Of Meal), ByVal comparison As Comparison(Of Meal)) As List(Of Meal)
        If list.Count <= 1 Then Return list

        Dim middle As Integer = list.Count \ 2
        Dim left = MergeSort(list.GetRange(0, middle), comparison)
        Dim right = MergeSort(list.GetRange(middle, list.Count - middle), comparison)

        Return Merge(left, right, comparison)
    End Function

    Private Function Merge(ByVal left As List(Of Meal), ByVal right As List(Of Meal), ByVal comparison As Comparison(Of Meal)) As List(Of Meal)
        Dim result As New List(Of Meal)
        Dim i As Integer = 0, j As Integer = 0

        While i < left.Count AndAlso j < right.Count
            If comparison(left(i), right(j)) <= 0 Then
                result.Add(left(i))
                i += 1
            Else
                result.Add(right(j))
                j += 1
            End If
        End While

        While i < left.Count
            result.Add(left(i))
            i += 1
        End While

        While j < right.Count
            result.Add(right(j))
            j += 1
        End While

        Return result
    End Function
    ' end of mergge sort

    ' Recalculate rankings based on ratings and quantity
    Private Sub RecalculateRankings()
        Meals = MergeSort(Meals, Function(x, y)
                                     ' First compare by ratings, then by quantity if ratings are equal
                                     Dim result = y.Ratings.CompareTo(x.Ratings)
                                     If result = 0 Then
                                         result = y.Quantity.CompareTo(x.Quantity)
                                     End If
                                     Return result
                                 End Function)

        ' Reassign ranks based on the sorted order
        For i As Integer = 0 To Meals.Count - 1
            Meals(i).Rank = i + 1
        Next
    End Sub

    ' Sorting event handlers for the buttons
    Private Sub btnSortByName_Click(sender As Object, e As EventArgs) Handles btnSortByName.Click
        Meals = MergeSort(Meals, Function(x, y) x.Name.CompareTo(y.Name))
        PopulateDataGridView(DataGridViewMeals)
    End Sub

    Private Sub btnSortByDynamicRank_Click(sender As Object, e As EventArgs) Handles btnSortByDynamicRank.Click
        RecalculateRankings()
        PopulateDataGridView(DataGridViewMeals)
    End Sub

    Private Sub btnSortByRatings_Click(sender As Object, e As EventArgs)
        Meals = MergeSort(Meals, Function(x, y) y.Ratings.CompareTo(x.Ratings)) ' Descending order
        PopulateDataGridView(DataGridViewMeals)
    End Sub


    Private Sub btnCloseForm2_Click(sender As Object, e As EventArgs) Handles btnCloseForm2.Click
        Me.Close() ' Close Form2
    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub

End Class
