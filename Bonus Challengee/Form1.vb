Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Dim grades As Integer() = {90, 85, 90, 75, 88, 92, 85, 78, 95, 95}

        Dim topGrades = grades _
            .Distinct() _
            .OrderByDescending(Function(g) g) _
            .Take(3)

        lstTopGrades.Items.Clear()
        lstTopGrades.Items.Add("Top 3 Unique Grades:")
        For Each grade In topGrades
            lstTopGrades.Items.Add(grade)
        Next
    End Sub

End Class

'Real-World Use Case:
'SENARIO:
'A teacher wants To view the top 3 unique student grades (In descending order) from a list that may contain duplicates.
'LINQ Methods Used
'istinct() – Removes duplicate grades.
'OrderByDescending() – Sorts the grades from highest To lowest.
'Take() – Gets only the top 3 grades.

'EXPLANATION:
'Distinct() → removes duplicate grades.
'OrderByDescending() → sorts grades from highest To lowest.
'Take(3) → gets the top 3 unique grades.