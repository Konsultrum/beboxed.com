
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports System.Configuration


Public Class DBHelper

#Region "Members"


    Dim Command As SqlCommand
    Dim CommandAdapter As SqlDataAdapter
    Dim CommandParameter As SqlParameter
    Dim CommandTransaction As SqlTransaction

#End Region

#Region "Properties"

    Public ReadOnly Property Parameters() As SqlParameterCollection
        Get
            Return Me.Command.Parameters
        End Get
    End Property

#End Region

#Region "Constructors"

    Public Sub New(Optional ByVal objTransactionDB As TransactionDB = Nothing)

        Me.Command = New SqlCommand()
        Me.Command.CommandType = CommandType.StoredProcedure

        If objTransactionDB Is Nothing = False Then
            Me.Command.Connection = objTransactionDB.Connection
            Me.Command.Transaction = objTransactionDB.DBTransaction
        Else
            Me.Command.Connection = Me.EstablishConnection()
        End If

    End Sub

    Public Sub New(ByVal ConnectionTimeOutInSeconds As Integer, Optional ByVal objTransactionDB As TransactionDB = Nothing)
        Me.Command = New SqlCommand()
        Me.Command.CommandType = CommandType.StoredProcedure
        Me.Command.CommandTimeout = ConnectionTimeOutInSeconds
        If objTransactionDB Is Nothing = False Then
            Me.Command.Connection = objTransactionDB.Connection
            Me.Command.Transaction = objTransactionDB.DBTransaction
        Else
            Me.Command.Connection = Me.EstablishConnection()
        End If
    End Sub
    Public Sub New(ByVal DataBaseConnection As DataBase, Optional ByVal objTransactionDB As TransactionDB = Nothing)

        Me.Command = New SqlCommand()
        Me.Command.CommandType = CommandType.StoredProcedure

        If objTransactionDB Is Nothing = False Then
            Me.Command.Connection = objTransactionDB.Connection
            Me.Command.Transaction = objTransactionDB.DBTransaction
        Else
            Me.Command.Connection = Me.EstablishConnection(DataBaseConnection)
        End If

    End Sub
#End Region

#Region "Public Functions"

    Public Function ExecuteScalar(ByVal commandText As String) As Object

        Dim returnValue As Object
        Me.Command.CommandText = commandText
        OpenConnection()
        returnValue = Me.Command.ExecuteScalar()
        CloseConnection()
        Return returnValue
    End Function

    Public Function ExecuteNonQuery(ByVal commandText As String) As Integer
        Dim returnValue As Integer
        Me.Command.CommandText = commandText

        OpenConnection()

        returnValue = Me.Command.ExecuteNonQuery()
        If Parameters.Contains("ID") = True Then
            returnValue = Parameters("ID").Value
        End If

        CloseConnection()

        Return returnValue

    End Function

    Public Function ExecuteNonQuery(ByVal commandText As String, ByVal commandTimeOut As Integer) As Integer
        Dim returnValue As Integer
        Me.Command.CommandText = commandText
        Me.Command.CommandTimeout = commandTimeOut

        OpenConnection()

        returnValue = Me.Command.ExecuteNonQuery()
        If Parameters.Contains("ID") = True Then
            returnValue = Parameters("ID").Value
        End If

        CloseConnection()

        Return returnValue

    End Function

    Public Function ExecuteReader(ByVal commandText As String) As SqlDataReader
        Me.Command.CommandText = commandText

        OpenConnection()

        Return Me.Command.ExecuteReader(CommandBehavior.Default Or CommandBehavior.CloseConnection)

    End Function

    Public Function ExecuteSingleRowReader(ByVal commandText As String) As SqlDataReader
        Me.Command.CommandText = commandText

        OpenConnection()

        Return Me.Command.ExecuteReader(CommandBehavior.SingleRow Or CommandBehavior.CloseConnection)

    End Function

    Public Function ExecuteDataTable(ByVal commandText As String) As DataTable
        Dim dtResults As New DataTable()
        Me.CommandAdapter = New SqlDataAdapter()
        Me.Command.CommandText = commandText
        Me.CommandAdapter.SelectCommand = Me.Command

        OpenConnection()

        Me.CommandAdapter.Fill(dtResults)

        CloseConnection()

        Return dtResults

    End Function

    Public Function ExecuteDataTable(ByVal commandText As String, ByVal commandTimeOut As Integer) As DataTable
        Dim dtResults As New DataTable()
        Me.CommandAdapter = New SqlDataAdapter()
        Me.Command.CommandText = commandText
        Me.Command.CommandTimeout = commandTimeOut
        Me.CommandAdapter.SelectCommand = Me.Command

        OpenConnection()

        Me.CommandAdapter.Fill(dtResults)

        CloseConnection()

        Return dtResults

    End Function

    Public Function ExecuteDataTable(ByVal commandText As String, ByVal AcceptChanges As Boolean) As DataTable
        Dim dtResults As New DataTable()
        Me.CommandAdapter = New SqlDataAdapter()
        Me.Command.CommandText = commandText
        Me.CommandAdapter.SelectCommand = Me.Command

        OpenConnection()
        Me.CommandAdapter.AcceptChangesDuringFill = AcceptChanges
        Me.CommandAdapter.Fill(dtResults)

        CloseConnection()

        Return dtResults

    End Function

    Public Function ExecuteDataSet(ByVal commandText As String) As DataSet
        Dim dsResults As New DataSet()
        Me.CommandAdapter = New SqlDataAdapter()
        Me.Command.CommandText = commandText
        Me.CommandAdapter.SelectCommand = Me.Command

        OpenConnection()

        Me.CommandAdapter.Fill(dsResults)

        CloseConnection()

        Return dsResults

    End Function

    Public Sub AddParameter(ByVal parameterName As String, ByVal parameterValue As Object, ByVal parameterType As SqlDbType, ByVal size As Integer)

        Me.Command.Parameters.Add(parameterName, parameterType, size, parameterName).Value = parameterValue

    End Sub
    Public Sub AddParameter(ByVal parameterName As String, ByVal parameterValue As Object, ByVal parameterType As SqlDbType)

        Me.Command.Parameters.Add(parameterName, parameterType, -1, parameterName).Value = parameterValue

    End Sub

    Public Sub AddParameter(ByVal parameterName As String, ByVal parameterValue As Object, ByVal parameterType As SqlDbType, ByVal size As Integer, ByVal parameterDirection As ParameterDirection)

        Dim param As New SqlParameter(parameterName, parameterType, size, parameterName)
        param.Direction = parameterDirection
        param.Value = parameterValue
        Me.Command.Parameters.Add(param)

    End Sub

    Public Sub AddParameter(ByVal parameterName As String, ByVal parameterType As SqlDbType, ByVal size As Integer)

        Me.Command.Parameters.Add(parameterName, parameterType, size, parameterName)

    End Sub
    Public Sub AddParameter(ByVal parameterName As String, ByVal parameterType As SqlDbType, ByVal size As Integer, ByVal parameterDirection As ParameterDirection)

        Me.Command.Parameters.Add(parameterName, parameterType, size, parameterName)

    End Sub
    ''' <summary>
    ''' Created By:  M.Usman Ali
    ''' </summary>
    Public Sub AddParameter(ByVal parameterName As String, ByVal parameterType As SqlDbType, ByVal size As Integer, ByVal sourceColumn As String)
        Me.Command.Parameters.Add(New SqlParameter(parameterName, parameterType, size, sourceColumn))
    End Sub
    Public Sub UpdateDataTable(ByVal commandText As String, ByVal inputTable As DataTable)
        Me.CommandAdapter = New SqlDataAdapter()
        Me.Command.CommandText = commandText
        Me.CommandAdapter.UpdateCommand = Me.Command
        Me.CommandAdapter.Update(inputTable)
    End Sub

    Public Sub OpenConnection()
        If Me.Command.Transaction Is Nothing = True Then
            Me.Command.Connection.Open()
        End If
    End Sub

    Public Sub CloseConnection()
        If Me.Command.Transaction Is Nothing = True Then
            If Me.Command.Connection.State <> ConnectionState.Closed Then
                Me.Command.Connection.Close()
            End If
        End If
    End Sub

    Public Sub Dispose()

        GC.SuppressFinalize(Me)
        If Me.Command.Connection.State <> ConnectionState.Closed Then
            Me.Command.Connection.Close()
        End If
        Me.Command = Nothing
        Me.CommandAdapter = Nothing
    End Sub

    Public Function InsertDataTable(ByVal commandText As String, ByVal dtRecords As DataTable) As Integer
        Me.commandAdapter = New SqlDataAdapter()
        Me.command.CommandText = commandText
        Me.commandAdapter.InsertCommand = Me.command
        Try
            OpenConnection()
            Me.CommandAdapter.Update(dtRecords)
        Catch ex As Exception
            Throw ex
        Finally
            CloseConnection()
        End Try
    End Function


#End Region

#Region "Private Functions"

    Public Function EstablishConnection(Optional ByVal DataBaseConnection As DataBase = DataBase.CS) As SqlConnection
        Dim connBMS As New SqlConnection
        Select Case DataBaseConnection
            Case DataBase.CS
                connBMS.ConnectionString = System.Web.Configuration.WebConfigurationManager.ConnectionStrings("CS").ConnectionString
        End Select

        Return connBMS
    End Function


#End Region

    Enum DataBase
        CS = 1
    End Enum

End Class
