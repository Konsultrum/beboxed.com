Imports System.Data.SqlClient

Public Class TransactionDB
    Private _Connection As SqlConnection
    Private _DBTransaction As SqlTransaction
    Private _IsInTransaction As Boolean = False
    Private _ConnectionStringName As String = String.Empty

    Sub New(Optional ByVal connectionStringName As String = "")

        If connectionStringName = String.Empty Then
            _ConnectionStringName = System.Web.Configuration.WebConfigurationManager.ConnectionStrings("CS").ConnectionString

        Else
            _ConnectionStringName = connectionStringName
        End If
        _Connection = New SqlConnection
        _Connection.ConnectionString = _ConnectionStringName

    End Sub


    Public ReadOnly Property ConnectionStringName() As String
        Get
            Return _ConnectionStringName
        End Get
    End Property
        

    Public ReadOnly Property Connection() As SqlConnection
        Get
            Return _Connection
        End Get
    End Property
        

    Public ReadOnly Property DBTransaction() As SqlTransaction
        Get
            Return _DBTransaction
        End Get
    End Property
        

    Public ReadOnly Property IsInTransaction() As Boolean
        Get
            Return _IsInTransaction
        End Get
    End Property
        
    Public Sub StartTransaction()

        _Connection.Open()
        _DBTransaction = _Connection.BeginTransaction()

        _IsInTransaction = True
    End Sub
        

    Public Sub CommitTransaction()
        _DBTransaction.Commit()

        If (_Connection.State <> System.Data.ConnectionState.Closed) Then

            _Connection.Close()
            _Connection.Dispose()
        End If

        _DBTransaction.Dispose()

        _DBTransaction = Nothing
        _Connection = Nothing

        _IsInTransaction = False
    End Sub

    Public Sub RollbackTransaction()

        _DBTransaction.Rollback()

        If _Connection.State <> System.Data.ConnectionState.Closed Then
            _Connection.Close()
            _Connection.Dispose()
        End If

        _DBTransaction.Dispose()

        _DBTransaction = Nothing
        _Connection = Nothing

        _IsInTransaction = False
    End Sub

    Private Shared Function GetTransaction(ByVal transactionDB As TransactionDB) As SqlTransaction

        Dim dbTransaction As SqlTransaction
        If (transactionDB Is Nothing = True) Then
            dbTransaction = Nothing
        Else
            dbTransaction = transactionDB.DBTransaction
        End If

        Return dbTransaction

    End Function
        
End Class
