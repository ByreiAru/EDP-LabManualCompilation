Public Class Program

    'LABORATORY EXERCISE 2 ======================================================================================================
    Private Sub opnSimpleCalculator_Click(sender As Object, e As EventArgs) Handles opnSimpleCalculator.Click
        Dim calc As New SimpleCalculator()
        calc.ShowDialog()
    End Sub

    Private Sub opnTempConverter_Click(sender As Object, e As EventArgs) Handles opnTempConverter.Click
        Dim TempConv As New TemperatureConverter()
        TempConv.ShowDialog()
    End Sub

    Private Sub opnCountdown_Click(sender As Object, e As EventArgs) Handles opnCountdown.Click
        Dim Countdown As New SimpleCountdown()
        Countdown.ShowDialog()
    End Sub

    Private Sub opnSimpleToDoList_Click(sender As Object, e As EventArgs) Handles opnSimpleToDoList.Click
        Dim ToDoList As New SimpleToDoList()
        ToDoList.ShowDialog()
    End Sub

    'LABORATORY EXERCISE 3 ======================================================================================================
    Private Sub opnAgeChecker_Click(sender As Object, e As EventArgs) Handles opnAgeChecker.Click
        Dim AgeChecker As New AgeChecker()
        AgeChecker.ShowDialog()
    End Sub

    Private Sub opnDisplayName_Click(sender As Object, e As EventArgs) Handles opnDisplayName.Click
        Dim nameDisplayer As New NameDisplayer()
        nameDisplayer.ShowDialog()
    End Sub

    Private Sub opnColorChanger_Click(sender As Object, e As EventArgs) Handles opnColorChanger.Click
        Dim colorChanger As New ColorChanger()
        colorChanger.ShowDialog()
    End Sub

    Private Sub opnLoginForm_Click(sender As Object, e As EventArgs) Handles opnLoginForm.Click
        Dim loginForm As New LoginForm()
        loginForm.ShowDialog()
    End Sub

    Private Sub opnTrafficLightSimulator_Click(sender As Object, e As EventArgs) Handles opnTrafficLightSimulator.Click
        Dim trafficLightSimulator As New TrafficLightSimulator()
        trafficLightSimulator.ShowDialog()
    End Sub

    Private Sub opnGradeCalculator_Click(sender As Object, e As EventArgs) Handles opnGradeCalculator.Click
        Dim gradeCalculator As New GradeCalculator()
        gradeCalculator.ShowDialog()
    End Sub

    Private Sub opnConverter_Click(sender As Object, e As EventArgs) Handles opnConverter.Click
        Dim measurementConverter As New UnitConverter()
        measurementConverter.ShowDialog()
    End Sub

    Private Sub opnEmployeeManagementSystem_Click(sender As Object, e As EventArgs) Handles opnEmployeeManagementSystem.Click
        Dim employeeManagementSystem As New EmployeeManagementSystem()
        employeeManagementSystem.ShowDialog()
    End Sub

    Private Sub opnQuizApplication_Click(sender As Object, e As EventArgs) Handles opnQuizApplication.Click
        Dim quizApplication As New QuizApplication()
        quizApplication.ShowDialog()
    End Sub

    Private Sub opnStudentEnrollmentSystem_Click(sender As Object, e As EventArgs) Handles opnStudentEnrollmentSystem.Click
        Dim studentEnrollmentSystem As New StudentEnrollmentSystem()
        studentEnrollmentSystem.ShowDialog()
    End Sub

    Private Sub opnExpenseTracker_Click(sender As Object, e As EventArgs) Handles opnExpenseTracker.Click
        Dim expenseTracker As New ExpenseTracker()
        expenseTracker.ShowDialog()
    End Sub

    Private Sub opnInformationManagementSystem_Click(sender As Object, e As EventArgs) Handles opnInformationManagementSystem.Click
        Dim informationManagementSystem As New InformationManagementSystem()
        informationManagementSystem.ShowDialog()
    End Sub





    'LABORATORY EXERCISE 7 ======================================================================================================
    Private Sub opnUserInputValidator_Click(sender As Object, e As EventArgs) Handles opnUserInputValidator.Click
        Dim UIV As New UserInputValidator()
        UIV.ShowDialog()
    End Sub

    Private Sub opnLoginSystem_Click(sender As Object, e As EventArgs) Handles opnLoginSystem.Click
        Dim loginSystem As New LogInSystem()
        loginSystem.ShowDialog()
    End Sub

    Private Sub opnNumberConverter_Click(sender As Object, e As EventArgs) Handles opnNumberConverter.Click
        Dim NumConv = New NumberConverter()
        NumConv.ShowDialog()
    End Sub

End Class
