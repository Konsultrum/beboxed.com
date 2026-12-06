
Imports System.Data.SqlClient
Imports System.Data

Partial Public Class AccountDB

#Region "Auto-Generated Methods"

    Public Sub Initialize(ByVal objAccount As Account)

        objAccount.ID = NullValues.NullInteger
        objAccount.Name = String.Empty
        objAccount.Email = String.Empty
        objAccount.Password = String.Empty
        objAccount.Phone = String.Empty
        objAccount.CreatedOnDate = NullValues.NullDate
        objAccount.LastLoginDate = NullValues.NullDate
        objAccount.CreditHistory = String.Empty
        objAccount.Credit = NullValues.NullInteger
        objAccount.CreditUsed = NullValues.NullInteger
        objAccount.Level = Short.MinValue
        objAccount.Subscribed = False
        objAccount.Inactive = False
        objAccount.Deleted = False

    End Sub

    Public Function Add(ByVal objAccount As Account, Optional ByVal objTransactionDB As TransactionDB = Nothing) As Integer

        Dim DB As New DBHelper(objTransactionDB)

        Try

            DB.AddParameter("ID", objAccount.ID, SqlDbType.Int, 4, ParameterDirection.Output)

            DB.AddParameter("Name", objAccount.Name, SqlDbType.NVarChar, 100)
            DB.AddParameter("Email", objAccount.Email, SqlDbType.NVarChar, 200)
            DB.AddParameter("Password", objAccount.Password, SqlDbType.NVarChar, 20)
            DB.AddParameter("Phone", objAccount.Phone, SqlDbType.NVarChar, 20)
            DB.AddParameter("CreatedOnDate", objAccount.CreatedOnDate, SqlDbType.DateTime, 8)
            DB.AddParameter("LastLoginDate", IfNull(objAccount.LastLoginDate, DBNull.Value), SqlDbType.DateTime, 8)
            DB.AddParameter("CreditHistory", objAccount.CreditHistory, SqlDbType.NVarChar, 1000)
            DB.AddParameter("Credit", IfNull(objAccount.Credit, DBNull.Value), SqlDbType.Int, 4)
            DB.AddParameter("CreditUsed", IfNull(objAccount.CreditUsed, DBNull.Value), SqlDbType.Int, 4)
            DB.AddParameter("Level", IfNull(objAccount.Level, DBNull.Value), SqlDbType.SmallInt, 2)
            DB.AddParameter("Subscribed", objAccount.Subscribed, SqlDbType.Bit, 1)
            DB.AddParameter("Inactive", objAccount.Inactive, SqlDbType.Bit, 1)
            DB.AddParameter("Deleted", objAccount.Deleted, SqlDbType.Bit, 1)

            DB.ExecuteNonQuery("Account_Add")

            objAccount.ID = DB.Parameters("ID").Value

        Catch ex As Exception

            Throw ex

        End Try

        Return objAccount.ID

    End Function

    Public Function Update(ByVal objAccount As Account, Optional ByVal objTransactionDB As TransactionDB = Nothing) As Integer

        Dim DB As New DBHelper(objTransactionDB)
        Dim ReturnValue As Integer

        Try

            DB.AddParameter("ID", objAccount.ID, SqlDbType.Int, 4)

            DB.AddParameter("Name", objAccount.Name, SqlDbType.NVarChar, 100)
            DB.AddParameter("Email", objAccount.Email, SqlDbType.NVarChar, 200)
            DB.AddParameter("Password", objAccount.Password, SqlDbType.NVarChar, 20)
            DB.AddParameter("Phone", objAccount.Phone, SqlDbType.NVarChar, 20)
            DB.AddParameter("CreatedOnDate", objAccount.CreatedOnDate, SqlDbType.DateTime, 8)
            DB.AddParameter("LastLoginDate", IfNull(objAccount.LastLoginDate, DBNull.Value), SqlDbType.DateTime, 8)
            DB.AddParameter("CreditHistory", objAccount.CreditHistory, SqlDbType.NVarChar, 1000)
            DB.AddParameter("Credit", IfNull(objAccount.Credit, DBNull.Value), SqlDbType.Int, 4)
            DB.AddParameter("CreditUsed", IfNull(objAccount.CreditUsed, DBNull.Value), SqlDbType.Int, 4)
            DB.AddParameter("Level", IfNull(objAccount.Level, DBNull.Value), SqlDbType.SmallInt, 2)
            DB.AddParameter("Subscribed", objAccount.Subscribed, SqlDbType.Bit, 1)
            DB.AddParameter("Inactive", objAccount.Inactive, SqlDbType.Bit, 1)
            DB.AddParameter("Deleted", objAccount.Deleted, SqlDbType.Bit, 1)

            ReturnValue = DB.ExecuteNonQuery("Account_Update")

        Catch ex As Exception

            Throw ex

        End Try

        Return ReturnValue

    End Function

    Public Function Delete(ByVal objAccount As Account, Optional ByVal objTransactionDB As TransactionDB = Nothing) As Integer

        Try

            Dim DB As New DBHelper(objTransactionDB)
            DB.AddParameter("ID", objAccount.ID, SqlDbType.Int, 4)
            DB.ExecuteNonQuery("Account_Delete")

        Catch ex As Exception

            Throw ex

        End Try

    End Function

    Public Function Delete(ByVal ID As Integer, Optional ByVal objTransactionDB As TransactionDB = Nothing) As Integer

        Try

            Dim DB As New DBHelper(objTransactionDB)
            DB.AddParameter("ID", ID, SqlDbType.Int, 4)
            DB.ExecuteNonQuery("Account_Delete")

        Catch ex As Exception

            Throw ex

        End Try

    End Function


    Public Function GetByID(ByVal ID As Integer, Optional ByVal objTransactionDB As TransactionDB = Nothing) As Account

        Try

            Dim DB As New DBHelper(objTransactionDB)
            DB.AddParameter("ID", ID, SqlDbType.Int, 4)

            Return LoadFromDataReader(DB.ExecuteReader("Account_GetByID"))

        Catch ex As Exception

            Throw ex

        End Try

    End Function


    Public Function GetAll(Optional ByVal objTransactionDB As TransactionDB = Nothing) As SqlDataReader

        Try

            Dim DB As New DBHelper(objTransactionDB)
            Return DB.ExecuteReader("Account_GetAll")

        Catch ex As Exception

            Throw ex

        End Try

    End Function
    Public Function GetAll(ByVal Inactive As Boolean) As SqlDataReader

        Try

            Dim DB As New DBHelper()

            DB.AddParameter("Inactive", Inactive, SqlDbType.Bit, 1)

            Return DB.ExecuteReader("Account_GetAll")

        Catch ex As Exception

            Throw ex

        End Try

    End Function

    Public Function GetAllAsList(Optional ByVal objTransactionDB As TransactionDB = Nothing) As AccountList

        Try

            Dim DB As New DBHelper(objTransactionDB)
            Return LoadListFromDataReader(DB.ExecuteReader("Account_GetAll"))

        Catch ex As Exception

            Throw ex

        End Try

    End Function

    Public Function GetAllAsDataTable(Optional ByVal objTransactionDB As TransactionDB = Nothing) As DataTable

        Try

            Dim DB As New DBHelper(objTransactionDB)
            Return DB.ExecuteDataTable("Account_GetAll")

        Catch ex As Exception

            Throw ex

        End Try

    End Function

    Public Function GetAllAsDataSet(Optional ByVal objTransactionDB As TransactionDB = Nothing) As DataSet

        Try

            Dim DB As New DBHelper(objTransactionDB)
            Return DB.ExecuteDataSet("Account_GetAll")

        Catch ex As Exception

            Throw ex

        End Try

    End Function

    Public Function LoadFromDataReader(ByVal SourceDataReader As System.Data.SqlClient.SqlDataReader, Optional ByVal CloseReader As Boolean = True) As Account

        Dim objAccount As Account

        Try

            If SourceDataReader.HasRows Then

                SourceDataReader.Read()
                objAccount = New Account()
                PopulateFromReaderRow(objAccount, SourceDataReader)

            End If

            If CloseReader = True Then
                SourceDataReader.Close()
            End If

        Catch ex As Exception

            Throw ex

        End Try

        Return objAccount

    End Function


    Public Function LoadFromDataTable(ByVal SourceDataTable As DataTable) As Account

        Dim objAccount As Account

        Try

            If SourceDataTable.Rows.Count > 0 Then

                Dim dr As DataRow = SourceDataTable.Rows(0)
                objAccount = New Account
                PopulateFromDataRow(objAccount, dr)

            End If

        Catch ex As Exception

            Throw ex

        End Try

        Return objAccount

    End Function

    Public Function LoadListFromDataReader(ByVal SourceDataReader As System.Data.SqlClient.SqlDataReader, Optional ByVal CloseReader As Boolean = True) As AccountList

        Dim objAccountList As New AccountList
        Dim objAccount As Account

        Try

            While SourceDataReader.Read()

                objAccount = New Account()
                PopulateFromReaderRow(objAccount, SourceDataReader)
                objAccountList.Add(objAccount)

            End While

            If CloseReader = True Then
                SourceDataReader.Close()
            End If

        Catch ex As Exception

            Throw ex

        End Try

        Return objAccountList

    End Function


    Public Function LoadListFromDataTable(ByVal SourceDataTable As DataTable) As AccountList

        Dim objAccount As Account
        Dim objAccountList As AccountList
        Dim dr As DataRow

        Try

            If SourceDataTable.Rows.Count > 0 Then

                objAccountList = New AccountList

                For Each dr In SourceDataTable.Rows

                    objAccount = New Account
                    PopulateFromDataRow(objAccount, dr)
                    objAccountList.Add(objAccount)

                Next

            End If

        Catch ex As Exception

            Throw ex

        End Try

        Return objAccountList

    End Function

    Private Sub PopulateFromReaderRow(ByVal objAccount As Account, ByVal objReader As System.Data.SqlClient.SqlDataReader)

        objAccount.ID = objReader("ID")
        objAccount.Name = objReader("Name")
        objAccount.Email = objReader("Email")
        objAccount.Password = objReader("Password")
        objAccount.Phone = objReader("Phone")
        objAccount.CreatedOnDate = objReader("CreatedOnDate")
        objAccount.LastLoginDate = IfDBNull(objReader("LastLoginDate"), NullValues.NullDate)
        objAccount.CreditHistory = objReader("CreditHistory")
        objAccount.Credit = IfDBNull(objReader("Credit"), NullValues.NullInteger)
        objAccount.CreditUsed = IfDBNull(objReader("CreditUsed"), NullValues.NullInteger)
        objAccount.Level = IfDBNull(objReader("Level"), Short.MinValue)
        objAccount.Subscribed = objReader("Subscribed")
        objAccount.Inactive = objReader("Inactive")
        objAccount.Deleted = objReader("Deleted")

    End Sub

    Private Sub PopulateFromDataRow(ByVal objAccount As Account, ByVal objDataRow As DataRow)

        objAccount.ID = objDataRow("ID")
        objAccount.Name = objDataRow("Name")
        objAccount.Email = objDataRow("Email")
        objAccount.Password = objDataRow("Password")
        objAccount.Phone = objDataRow("Phone")
        objAccount.CreatedOnDate = objDataRow("CreatedOnDate")
        objAccount.LastLoginDate = IfDBNull(objDataRow("LastLoginDate"), NullValues.NullDate)
        objAccount.CreditHistory = objDataRow("CreditHistory")
        objAccount.Credit = IfDBNull(objDataRow("Credit"), NullValues.NullInteger)
        objAccount.CreditUsed = IfDBNull(objDataRow("CreditUsed"), NullValues.NullInteger)
        objAccount.Level = IfDBNull(objDataRow("Level"), Short.MinValue)
        objAccount.Subscribed = objDataRow("Subscribed")
        objAccount.Inactive = objDataRow("Inactive")
        objAccount.Deleted = objDataRow("Deleted")

    End Sub

    Public Function Validate(ByVal objAccount As Account, Optional ByVal IsUpdate As Boolean = False) As Integer

    End Function

#End Region

#Region "Custom Methods"

#End Region

End Class


Partial Public Class AdDB


#Region "Auto-Generated Methods"

    Public Sub Initialize(ByVal objAd As Ad)

        objAd.ID = NullValues.NullInteger
        objAd.AdText = String.Empty
        objAd.Tags = String.Empty
        objAd.Phone1 = String.Empty
        objAd.Phone2 = String.Empty
        objAd.Email1 = String.Empty
        objAd.Email2 = String.Empty
        objAd.Link = String.Empty
        objAd.Fax = String.Empty
        objAd.CreatedOnDate = NullValues.NullDate
        objAd.CreatedByAccountID = NullValues.NullInteger
        objAd.UpdatedOnDate = NullValues.NullDate
        objAd.UpdatedByAccountID = NullValues.NullInteger
        objAd.IP = String.Empty
        objAd.CategoryID = NullValues.NullInteger
        objAd.SubCategoryID = NullValues.NullInteger
        objAd.CityID = NullValues.NullInteger
        objAd.CountryID = NullValues.NullInteger
        objAd.Inactive = False
        objAd.Deleted = False

    End Sub

    Public Function Add(ByVal objAd As Ad, Optional ByVal objTransactionDB As TransactionDB = Nothing) As Integer

        Dim DB As New DBHelper(objTransactionDB)

        Try

            DB.AddParameter("ID", objAd.ID, SqlDbType.Int, 4, ParameterDirection.Output)

            DB.AddParameter("AdText", objAd.AdText, SqlDbType.NVarChar, 500)
            DB.AddParameter("Tags", objAd.Tags, SqlDbType.NVarChar, 500)
            DB.AddParameter("Phone1", objAd.Phone1, SqlDbType.NVarChar, 20)
            DB.AddParameter("Phone2", objAd.Phone2, SqlDbType.NVarChar, 20)
            DB.AddParameter("Email1", objAd.Email1, SqlDbType.NVarChar, 100)
            DB.AddParameter("Email2", objAd.Email2, SqlDbType.NVarChar, 100)
            DB.AddParameter("Link", objAd.Link, SqlDbType.NVarChar, 200)
            DB.AddParameter("Fax", objAd.Fax, SqlDbType.NVarChar, 20)
            DB.AddParameter("CreatedOnDate", objAd.CreatedOnDate, SqlDbType.DateTime, 8)
            DB.AddParameter("CreatedByAccountID", objAd.CreatedByAccountID, SqlDbType.Int, 4)
            DB.AddParameter("UpdatedOnDate", IfNull(objAd.UpdatedOnDate, DBNull.Value), SqlDbType.DateTime, 8)
            DB.AddParameter("UpdatedByAccountID", IfNull(objAd.UpdatedByAccountID, DBNull.Value), SqlDbType.Int, 4)
            DB.AddParameter("IP", objAd.IP, SqlDbType.NVarChar, 15)
            DB.AddParameter("CategoryID", objAd.CategoryID, SqlDbType.Int, 4)
            DB.AddParameter("SubCategoryID", objAd.SubCategoryID, SqlDbType.Int, 4)
            DB.AddParameter("CityID", objAd.CityID, SqlDbType.Int, 4)
            DB.AddParameter("CountryID", objAd.CountryID, SqlDbType.Int, 4)
            DB.AddParameter("Inactive", objAd.Inactive, SqlDbType.Bit, 1)
            DB.AddParameter("Deleted", objAd.Deleted, SqlDbType.Bit, 1)

            DB.ExecuteNonQuery("Ad_Add")

            objAd.ID = DB.Parameters("ID").Value

        Catch ex As Exception

            Throw ex

        End Try

        Return objAd.ID

    End Function

    Public Function Update(ByVal objAd As Ad, Optional ByVal objTransactionDB As TransactionDB = Nothing) As Integer

        Dim DB As New DBHelper(objTransactionDB)
        Dim ReturnValue As Integer

        Try

            DB.AddParameter("ID", objAd.ID, SqlDbType.Int, 4)

            DB.AddParameter("AdText", objAd.AdText, SqlDbType.NVarChar, 500)
            DB.AddParameter("Tags", objAd.Tags, SqlDbType.NVarChar, 500)
            DB.AddParameter("Phone1", objAd.Phone1, SqlDbType.NVarChar, 20)
            DB.AddParameter("Phone2", objAd.Phone2, SqlDbType.NVarChar, 20)
            DB.AddParameter("Email1", objAd.Email1, SqlDbType.NVarChar, 100)
            DB.AddParameter("Email2", objAd.Email2, SqlDbType.NVarChar, 100)
            DB.AddParameter("Link", objAd.Link, SqlDbType.NVarChar, 200)
            DB.AddParameter("Fax", objAd.Fax, SqlDbType.NVarChar, 20)
            DB.AddParameter("CreatedOnDate", objAd.CreatedOnDate, SqlDbType.DateTime, 8)
            DB.AddParameter("CreatedByAccountID", objAd.CreatedByAccountID, SqlDbType.Int, 4)
            DB.AddParameter("UpdatedOnDate", IfNull(objAd.UpdatedOnDate, DBNull.Value), SqlDbType.DateTime, 8)
            DB.AddParameter("UpdatedByAccountID", IfNull(objAd.UpdatedByAccountID, DBNull.Value), SqlDbType.Int, 4)
            DB.AddParameter("IP", objAd.IP, SqlDbType.NVarChar, 15)
            DB.AddParameter("CategoryID", objAd.CategoryID, SqlDbType.Int, 4)
            DB.AddParameter("SubCategoryID", objAd.SubCategoryID, SqlDbType.Int, 4)
            DB.AddParameter("CityID", objAd.CityID, SqlDbType.Int, 4)
            DB.AddParameter("CountryID", objAd.CountryID, SqlDbType.Int, 4)
            DB.AddParameter("Inactive", objAd.Inactive, SqlDbType.Bit, 1)
            DB.AddParameter("Deleted", objAd.Deleted, SqlDbType.Bit, 1)

            ReturnValue = DB.ExecuteNonQuery("Ad_Update")

        Catch ex As Exception

            Throw ex

        End Try

        Return ReturnValue

    End Function

    Public Function Delete(ByVal objAd As Ad, Optional ByVal objTransactionDB As TransactionDB = Nothing) As Integer

        Try

            Dim DB As New DBHelper(objTransactionDB)
            DB.AddParameter("ID", objAd.ID, SqlDbType.Int, 4)
            DB.ExecuteNonQuery("Ad_Delete")

        Catch ex As Exception

            Throw ex

        End Try

    End Function

    Public Function Delete(ByVal ID As Integer, Optional ByVal objTransactionDB As TransactionDB = Nothing) As Integer

        Try

            Dim DB As New DBHelper(objTransactionDB)
            DB.AddParameter("ID", ID, SqlDbType.Int, 4)
            DB.ExecuteNonQuery("Ad_Delete")

        Catch ex As Exception

            Throw ex

        End Try

    End Function


    Public Function GetByID(ByVal ID As Integer, Optional ByVal objTransactionDB As TransactionDB = Nothing) As Ad

        Try

            Dim DB As New DBHelper(objTransactionDB)
            DB.AddParameter("ID", ID, SqlDbType.Int, 4)

            Return LoadFromDataReader(DB.ExecuteReader("Ad_GetByID"))

        Catch ex As Exception

            Throw ex

        End Try

    End Function


    Public Function GetAll(Optional ByVal objTransactionDB As TransactionDB = Nothing) As SqlDataReader

        Try

            Dim DB As New DBHelper(objTransactionDB)
            Return DB.ExecuteReader("Ad_GetAll")

        Catch ex As Exception

            Throw ex

        End Try

    End Function
    Public Function GetAll(ByVal Inactive As Boolean) As SqlDataReader

        Try

            Dim DB As New DBHelper()

            DB.AddParameter("Inactive", Inactive, SqlDbType.Bit, 1)

            Return DB.ExecuteReader("Ad_GetAll")

        Catch ex As Exception

            Throw ex

        End Try

    End Function

    Public Function GetAllAsList(Optional ByVal objTransactionDB As TransactionDB = Nothing) As AdList

        Try

            Dim DB As New DBHelper(objTransactionDB)
            Return LoadListFromDataReader(DB.ExecuteReader("Ad_GetAll"))

        Catch ex As Exception

            Throw ex

        End Try

    End Function

    Public Function GetAllAsDataTable(Optional ByVal objTransactionDB As TransactionDB = Nothing) As DataTable

        Try

            Dim DB As New DBHelper(objTransactionDB)
            Return DB.ExecuteDataTable("Ad_GetAll")

        Catch ex As Exception

            Throw ex

        End Try

    End Function

    Public Function GetAllAsDataSet(Optional ByVal objTransactionDB As TransactionDB = Nothing) As DataSet

        Try

            Dim DB As New DBHelper(objTransactionDB)
            Return DB.ExecuteDataSet("Ad_GetAll")

        Catch ex As Exception

            Throw ex

        End Try

    End Function

    Public Function LoadFromDataReader(ByVal SourceDataReader As System.Data.SqlClient.SqlDataReader, Optional ByVal CloseReader As Boolean = True) As Ad

        Dim objAd As Ad

        Try

            If SourceDataReader.HasRows Then

                SourceDataReader.Read()
                objAd = New Ad()
                PopulateFromReaderRow(objAd, SourceDataReader)

            End If

            If CloseReader = True Then
                SourceDataReader.Close()
            End If

        Catch ex As Exception

            Throw ex

        End Try

        Return objAd

    End Function


    Public Function LoadFromDataTable(ByVal SourceDataTable As DataTable) As Ad

        Dim objAd As Ad

        Try

            If SourceDataTable.Rows.Count > 0 Then

                Dim dr As DataRow = SourceDataTable.Rows(0)
                objAd = New Ad
                PopulateFromDataRow(objAd, dr)

            End If

        Catch ex As Exception

            Throw ex

        End Try

        Return objAd

    End Function

    Public Function LoadListFromDataReader(ByVal SourceDataReader As System.Data.SqlClient.SqlDataReader, Optional ByVal CloseReader As Boolean = True) As AdList

        Dim objAdList As New AdList
        Dim objAd As Ad

        Try

            While SourceDataReader.Read()

                objAd = New Ad()
                PopulateFromReaderRow(objAd, SourceDataReader)
                objAdList.Add(objAd)

            End While

            If CloseReader = True Then
                SourceDataReader.Close()
            End If

        Catch ex As Exception

            Throw ex

        End Try

        Return objAdList

    End Function


    Public Function LoadListFromDataTable(ByVal SourceDataTable As DataTable) As AdList

        Dim objAd As Ad
        Dim objAdList As AdList
        Dim dr As DataRow

        Try

            If SourceDataTable.Rows.Count > 0 Then

                objAdList = New AdList

                For Each dr In SourceDataTable.Rows

                    objAd = New Ad
                    PopulateFromDataRow(objAd, dr)
                    objAdList.Add(objAd)

                Next

            End If

        Catch ex As Exception

            Throw ex

        End Try

        Return objAdList

    End Function

    Private Sub PopulateFromReaderRow(ByVal objAd As Ad, ByVal objReader As System.Data.SqlClient.SqlDataReader)

        objAd.ID = objReader("ID")
        objAd.AdText = objReader("AdText")
        objAd.Tags = objReader("Tags")
        objAd.Phone1 = objReader("Phone1")
        objAd.Phone2 = objReader("Phone2")
        objAd.Email1 = objReader("Email1")
        objAd.Email2 = objReader("Email2")
        objAd.Link = objReader("Link")
        objAd.Fax = objReader("Fax")
        objAd.CreatedOnDate = objReader("CreatedOnDate")
        objAd.CreatedByAccountID = objReader("CreatedByAccountID")
        objAd.UpdatedOnDate = IfDBNull(objReader("UpdatedOnDate"), NullValues.NullDate)
        objAd.UpdatedByAccountID = IfDBNull(objReader("UpdatedByAccountID"), NullValues.NullInteger)
        objAd.IP = objReader("IP")
        objAd.CategoryID = objReader("CategoryID")
        objAd.SubCategoryID = objReader("SubCategoryID")
        objAd.CityID = objReader("CityID")
        objAd.CountryID = objReader("CountryID")
        objAd.Inactive = objReader("Inactive")
        objAd.Deleted = objReader("Deleted")

    End Sub

    Private Sub PopulateFromDataRow(ByVal objAd As Ad, ByVal objDataRow As DataRow)

        objAd.ID = objDataRow("ID")
        objAd.AdText = objDataRow("AdText")
        objAd.Tags = objDataRow("Tags")
        objAd.Phone1 = objDataRow("Phone1")
        objAd.Phone2 = objDataRow("Phone2")
        objAd.Email1 = objDataRow("Email1")
        objAd.Email2 = objDataRow("Email2")
        objAd.Link = objDataRow("Link")
        objAd.Fax = objDataRow("Fax")
        objAd.CreatedOnDate = objDataRow("CreatedOnDate")
        objAd.CreatedByAccountID = objDataRow("CreatedByAccountID")
        objAd.UpdatedOnDate = IfDBNull(objDataRow("UpdatedOnDate"), NullValues.NullDate)
        objAd.UpdatedByAccountID = IfDBNull(objDataRow("UpdatedByAccountID"), NullValues.NullInteger)
        objAd.IP = objDataRow("IP")
        objAd.CategoryID = objDataRow("CategoryID")
        objAd.SubCategoryID = objDataRow("SubCategoryID")
        objAd.CityID = objDataRow("CityID")
        objAd.CountryID = objDataRow("CountryID")
        objAd.Inactive = objDataRow("Inactive")
        objAd.Deleted = objDataRow("Deleted")

    End Sub

    Public Function Validate(ByVal objAd As Ad, Optional ByVal IsUpdate As Boolean = False) As Integer

    End Function

#End Region

#Region "Custom Methods"

#End Region

End Class

Partial Public Class CategoryDB


#Region "Auto-Generated Methods"

    Public Sub Initialize(ByVal objCategory As Category)

        objCategory.ID = NullValues.NullInteger
        objCategory.Name = String.Empty
        objCategory.Inactive = False
        objCategory.Deleted = False

    End Sub

    Public Function Add(ByVal objCategory As Category, Optional ByVal objTransactionDB As TransactionDB = Nothing) As Integer

        Dim DB As New DBHelper(objTransactionDB)

        Try

            DB.AddParameter("ID", objCategory.ID, SqlDbType.Int, 4, ParameterDirection.Output)

            DB.AddParameter("Name", objCategory.Name, SqlDbType.NVarChar, 100)
            DB.AddParameter("Inactive", objCategory.Inactive, SqlDbType.Bit, 1)
            DB.AddParameter("Deleted", objCategory.Deleted, SqlDbType.Bit, 1)

            DB.ExecuteNonQuery("Category_Add")

            objCategory.ID = DB.Parameters("ID").Value

        Catch ex As Exception

            Throw ex

        End Try

        Return objCategory.ID

    End Function

    Public Function Update(ByVal objCategory As Category, Optional ByVal objTransactionDB As TransactionDB = Nothing) As Integer

        Dim DB As New DBHelper(objTransactionDB)
        Dim ReturnValue As Integer

        Try

            DB.AddParameter("ID", objCategory.ID, SqlDbType.Int, 4)

            DB.AddParameter("Name", objCategory.Name, SqlDbType.NVarChar, 100)
            DB.AddParameter("Inactive", objCategory.Inactive, SqlDbType.Bit, 1)
            DB.AddParameter("Deleted", objCategory.Deleted, SqlDbType.Bit, 1)

            ReturnValue = DB.ExecuteNonQuery("Category_Update")

        Catch ex As Exception

            Throw ex

        End Try

        Return ReturnValue

    End Function

    Public Function Delete(ByVal objCategory As Category, Optional ByVal objTransactionDB As TransactionDB = Nothing) As Integer

        Try

            Dim DB As New DBHelper(objTransactionDB)
            DB.AddParameter("ID", objCategory.ID, SqlDbType.Int, 4)
            DB.ExecuteNonQuery("Category_Delete")

        Catch ex As Exception

            Throw ex

        End Try

    End Function

    Public Function Delete(ByVal ID As Integer, Optional ByVal objTransactionDB As TransactionDB = Nothing) As Integer

        Try

            Dim DB As New DBHelper(objTransactionDB)
            DB.AddParameter("ID", ID, SqlDbType.Int, 4)
            DB.ExecuteNonQuery("Category_Delete")

        Catch ex As Exception

            Throw ex

        End Try

    End Function


    Public Function GetByID(ByVal ID As Integer, Optional ByVal objTransactionDB As TransactionDB = Nothing) As Category

        Try

            Dim DB As New DBHelper(objTransactionDB)
            DB.AddParameter("ID", ID, SqlDbType.Int, 4)

            Return LoadFromDataReader(DB.ExecuteReader("Category_GetByID"))

        Catch ex As Exception

            Throw ex

        End Try

    End Function


    Public Function GetAll(Optional ByVal objTransactionDB As TransactionDB = Nothing) As SqlDataReader

        Try

            Dim DB As New DBHelper(objTransactionDB)
            Return DB.ExecuteReader("Category_GetAll")

        Catch ex As Exception

            Throw ex

        End Try

    End Function
    Public Function GetAll(ByVal Inactive As Boolean) As SqlDataReader

        Try

            Dim DB As New DBHelper()

            DB.AddParameter("Inactive", Inactive, SqlDbType.Bit, 1)

            Return DB.ExecuteReader("Category_GetAll")

        Catch ex As Exception

            Throw ex

        End Try

    End Function

    Public Function GetAllAsList(Optional ByVal objTransactionDB As TransactionDB = Nothing) As CategoryList

        Try

            Dim DB As New DBHelper(objTransactionDB)
            Return LoadListFromDataReader(DB.ExecuteReader("Category_GetAll"))

        Catch ex As Exception

            Throw ex

        End Try

    End Function

    Public Function GetAllAsDataTable(Optional ByVal objTransactionDB As TransactionDB = Nothing) As DataTable

        Try

            Dim DB As New DBHelper(objTransactionDB)
            Return DB.ExecuteDataTable("Category_GetAll")

        Catch ex As Exception

            Throw ex

        End Try

    End Function

    Public Function GetAllAsDataSet(Optional ByVal objTransactionDB As TransactionDB = Nothing) As DataSet

        Try

            Dim DB As New DBHelper(objTransactionDB)
            Return DB.ExecuteDataSet("Category_GetAll")

        Catch ex As Exception

            Throw ex

        End Try

    End Function

    Public Function LoadFromDataReader(ByVal SourceDataReader As System.Data.SqlClient.SqlDataReader, Optional ByVal CloseReader As Boolean = True) As Category

        Dim objCategory As Category

        Try

            If SourceDataReader.HasRows Then

                SourceDataReader.Read()
                objCategory = New Category()
                PopulateFromReaderRow(objCategory, SourceDataReader)

            End If

            If CloseReader = True Then
                SourceDataReader.Close()
            End If

        Catch ex As Exception

            Throw ex

        End Try

        Return objCategory

    End Function


    Public Function LoadFromDataTable(ByVal SourceDataTable As DataTable) As Category

        Dim objCategory As Category

        Try

            If SourceDataTable.Rows.Count > 0 Then

                Dim dr As DataRow = SourceDataTable.Rows(0)
                objCategory = New Category
                PopulateFromDataRow(objCategory, dr)

            End If

        Catch ex As Exception

            Throw ex

        End Try

        Return objCategory

    End Function

    Public Function LoadListFromDataReader(ByVal SourceDataReader As System.Data.SqlClient.SqlDataReader, Optional ByVal CloseReader As Boolean = True) As CategoryList

        Dim objCategoryList As New CategoryList
        Dim objCategory As Category

        Try

            While SourceDataReader.Read()

                objCategory = New Category()
                PopulateFromReaderRow(objCategory, SourceDataReader)
                objCategoryList.Add(objCategory)

            End While

            If CloseReader = True Then
                SourceDataReader.Close()
            End If

        Catch ex As Exception

            Throw ex

        End Try

        Return objCategoryList

    End Function


    Public Function LoadListFromDataTable(ByVal SourceDataTable As DataTable) As CategoryList

        Dim objCategory As Category
        Dim objCategoryList As CategoryList
        Dim dr As DataRow

        Try

            If SourceDataTable.Rows.Count > 0 Then

                objCategoryList = New CategoryList

                For Each dr In SourceDataTable.Rows

                    objCategory = New Category
                    PopulateFromDataRow(objCategory, dr)
                    objCategoryList.Add(objCategory)

                Next

            End If

        Catch ex As Exception

            Throw ex

        End Try

        Return objCategoryList

    End Function

    Private Sub PopulateFromReaderRow(ByVal objCategory As Category, ByVal objReader As System.Data.SqlClient.SqlDataReader)

        objCategory.ID = objReader("ID")
        objCategory.Name = objReader("Name")
        objCategory.Inactive = objReader("Inactive")
        objCategory.Deleted = objReader("Deleted")

    End Sub

    Private Sub PopulateFromDataRow(ByVal objCategory As Category, ByVal objDataRow As DataRow)

        objCategory.ID = objDataRow("ID")
        objCategory.Name = objDataRow("Name")
        objCategory.Inactive = objDataRow("Inactive")
        objCategory.Deleted = objDataRow("Deleted")

    End Sub

    Public Function Validate(ByVal objCategory As Category, Optional ByVal IsUpdate As Boolean = False) As Integer

    End Function

#End Region

#Region "Custom Methods"

#End Region

End Class


Partial Public Class CityDB


#Region "Auto-Generated Methods"

    Public Sub Initialize(ByVal objCity As City)

        objCity.ID = NullValues.NullInteger
        objCity.Name = String.Empty
        objCity.CountryID = NullValues.NullInteger
        objCity.DialingCode = String.Empty
        objCity.Inactive = False
        objCity.Deleted = False

    End Sub

    Public Function Add(ByVal objCity As City, Optional ByVal objTransactionDB As TransactionDB = Nothing) As Integer

        Dim DB As New DBHelper(objTransactionDB)

        Try

            DB.AddParameter("ID", objCity.ID, SqlDbType.Int, 4, ParameterDirection.Output)

            DB.AddParameter("Name", objCity.Name, SqlDbType.NVarChar, 200)
            DB.AddParameter("CountryID", objCity.CountryID, SqlDbType.Int, 4)
            DB.AddParameter("DialingCode", objCity.DialingCode, SqlDbType.NVarChar, 10)
            DB.AddParameter("Inactive", objCity.Inactive, SqlDbType.Bit, 1)
            DB.AddParameter("Deleted", objCity.Deleted, SqlDbType.Bit, 1)

            DB.ExecuteNonQuery("City_Add")

            objCity.ID = DB.Parameters("ID").Value

        Catch ex As Exception

            Throw ex

        End Try

        Return objCity.ID

    End Function

    Public Function Update(ByVal objCity As City, Optional ByVal objTransactionDB As TransactionDB = Nothing) As Integer

        Dim DB As New DBHelper(objTransactionDB)
        Dim ReturnValue As Integer

        Try

            DB.AddParameter("ID", objCity.ID, SqlDbType.Int, 4)

            DB.AddParameter("Name", objCity.Name, SqlDbType.NVarChar, 200)
            DB.AddParameter("CountryID", objCity.CountryID, SqlDbType.Int, 4)
            DB.AddParameter("DialingCode", objCity.DialingCode, SqlDbType.NVarChar, 10)
            DB.AddParameter("Inactive", objCity.Inactive, SqlDbType.Bit, 1)
            DB.AddParameter("Deleted", objCity.Deleted, SqlDbType.Bit, 1)

            ReturnValue = DB.ExecuteNonQuery("City_Update")

        Catch ex As Exception

            Throw ex

        End Try

        Return ReturnValue

    End Function

    Public Function Delete(ByVal objCity As City, Optional ByVal objTransactionDB As TransactionDB = Nothing) As Integer

        Try

            Dim DB As New DBHelper(objTransactionDB)
            DB.AddParameter("ID", objCity.ID, SqlDbType.Int, 4)
            DB.ExecuteNonQuery("City_Delete")

        Catch ex As Exception

            Throw ex

        End Try

    End Function

    Public Function Delete(ByVal ID As Integer, Optional ByVal objTransactionDB As TransactionDB = Nothing) As Integer

        Try

            Dim DB As New DBHelper(objTransactionDB)
            DB.AddParameter("ID", ID, SqlDbType.Int, 4)
            DB.ExecuteNonQuery("City_Delete")

        Catch ex As Exception

            Throw ex

        End Try

    End Function


    Public Function GetByID(ByVal ID As Integer, Optional ByVal objTransactionDB As TransactionDB = Nothing) As City

        Try

            Dim DB As New DBHelper(objTransactionDB)
            DB.AddParameter("ID", ID, SqlDbType.Int, 4)

            Return LoadFromDataReader(DB.ExecuteReader("City_GetByID"))

        Catch ex As Exception

            Throw ex

        End Try

    End Function


    Public Function GetAll(Optional ByVal objTransactionDB As TransactionDB = Nothing) As SqlDataReader

        Try

            Dim DB As New DBHelper(objTransactionDB)
            Return DB.ExecuteReader("City_GetAll")

        Catch ex As Exception

            Throw ex

        End Try

    End Function
    Public Function GetAll(ByVal Inactive As Boolean) As SqlDataReader

        Try

            Dim DB As New DBHelper()

            DB.AddParameter("Inactive", Inactive, SqlDbType.Bit, 1)

            Return DB.ExecuteReader("City_GetAll")

        Catch ex As Exception

            Throw ex

        End Try

    End Function

    Public Function GetAllAsList(Optional ByVal objTransactionDB As TransactionDB = Nothing) As CityList

        Try

            Dim DB As New DBHelper(objTransactionDB)
            Return LoadListFromDataReader(DB.ExecuteReader("City_GetAll"))

        Catch ex As Exception

            Throw ex

        End Try

    End Function

    Public Function GetAllAsDataTable(Optional ByVal objTransactionDB As TransactionDB = Nothing) As DataTable

        Try

            Dim DB As New DBHelper(objTransactionDB)
            Return DB.ExecuteDataTable("City_GetAll")

        Catch ex As Exception

            Throw ex

        End Try

    End Function

    Public Function GetAllAsDataSet(Optional ByVal objTransactionDB As TransactionDB = Nothing) As DataSet

        Try

            Dim DB As New DBHelper(objTransactionDB)
            Return DB.ExecuteDataSet("City_GetAll")

        Catch ex As Exception

            Throw ex

        End Try

    End Function

    Public Function LoadFromDataReader(ByVal SourceDataReader As System.Data.SqlClient.SqlDataReader, Optional ByVal CloseReader As Boolean = True) As City

        Dim objCity As City

        Try

            If SourceDataReader.HasRows Then

                SourceDataReader.Read()
                objCity = New City()
                PopulateFromReaderRow(objCity, SourceDataReader)

            End If

            If CloseReader = True Then
                SourceDataReader.Close()
            End If

        Catch ex As Exception

            Throw ex

        End Try

        Return objCity

    End Function


    Public Function LoadFromDataTable(ByVal SourceDataTable As DataTable) As City

        Dim objCity As City

        Try

            If SourceDataTable.Rows.Count > 0 Then

                Dim dr As DataRow = SourceDataTable.Rows(0)
                objCity = New City
                PopulateFromDataRow(objCity, dr)

            End If

        Catch ex As Exception

            Throw ex

        End Try

        Return objCity

    End Function

    Public Function LoadListFromDataReader(ByVal SourceDataReader As System.Data.SqlClient.SqlDataReader, Optional ByVal CloseReader As Boolean = True) As CityList

        Dim objCityList As New CityList
        Dim objCity As City

        Try

            While SourceDataReader.Read()

                objCity = New City()
                PopulateFromReaderRow(objCity, SourceDataReader)
                objCityList.Add(objCity)

            End While

            If CloseReader = True Then
                SourceDataReader.Close()
            End If

        Catch ex As Exception

            Throw ex

        End Try

        Return objCityList

    End Function


    Public Function LoadListFromDataTable(ByVal SourceDataTable As DataTable) As CityList

        Dim objCity As City
        Dim objCityList As CityList
        Dim dr As DataRow

        Try

            If SourceDataTable.Rows.Count > 0 Then

                objCityList = New CityList

                For Each dr In SourceDataTable.Rows

                    objCity = New City
                    PopulateFromDataRow(objCity, dr)
                    objCityList.Add(objCity)

                Next

            End If

        Catch ex As Exception

            Throw ex

        End Try

        Return objCityList

    End Function

    Private Sub PopulateFromReaderRow(ByVal objCity As City, ByVal objReader As System.Data.SqlClient.SqlDataReader)

        objCity.ID = objReader("ID")
        objCity.Name = objReader("Name")
        objCity.CountryID = objReader("CountryID")
        objCity.DialingCode = objReader("DialingCode")
        objCity.Inactive = objReader("Inactive")
        objCity.Deleted = objReader("Deleted")

    End Sub

    Private Sub PopulateFromDataRow(ByVal objCity As City, ByVal objDataRow As DataRow)

        objCity.ID = objDataRow("ID")
        objCity.Name = objDataRow("Name")
        objCity.CountryID = objDataRow("CountryID")
        objCity.DialingCode = objDataRow("DialingCode")
        objCity.Inactive = objDataRow("Inactive")
        objCity.Deleted = objDataRow("Deleted")

    End Sub

    Public Function Validate(ByVal objCity As City, Optional ByVal IsUpdate As Boolean = False) As Integer

    End Function

#End Region

#Region "Custom Methods"

#End Region

End Class


Partial Public Class CountryDB


#Region "Auto-Generated Methods"

    Public Sub Initialize(ByVal objCountry As Country)

        objCountry.ID = NullValues.NullInteger
        objCountry.Name = String.Empty
        objCountry.Code = String.Empty
        objCountry.Inactive = False
        objCountry.Deleted = False

    End Sub

    Public Function Add(ByVal objCountry As Country, Optional ByVal objTransactionDB As TransactionDB = Nothing) As Integer

        Dim DB As New DBHelper(objTransactionDB)

        Try

            DB.AddParameter("ID", objCountry.ID, SqlDbType.Int, 4, ParameterDirection.Output)

            DB.AddParameter("Name", objCountry.Name, SqlDbType.NVarChar, 200)
            DB.AddParameter("Code", objCountry.Code, SqlDbType.NVarChar, 5)
            DB.AddParameter("Inactive", objCountry.Inactive, SqlDbType.Bit, 1)
            DB.AddParameter("Deleted", objCountry.Deleted, SqlDbType.Bit, 1)

            DB.ExecuteNonQuery("Country_Add")

            objCountry.ID = DB.Parameters("ID").Value

        Catch ex As Exception

            Throw ex

        End Try

        Return objCountry.ID

    End Function

    Public Function Update(ByVal objCountry As Country, Optional ByVal objTransactionDB As TransactionDB = Nothing) As Integer

        Dim DB As New DBHelper(objTransactionDB)
        Dim ReturnValue As Integer

        Try

            DB.AddParameter("ID", objCountry.ID, SqlDbType.Int, 4)

            DB.AddParameter("Name", objCountry.Name, SqlDbType.NVarChar, 200)
            DB.AddParameter("Code", objCountry.Code, SqlDbType.NVarChar, 5)
            DB.AddParameter("Inactive", objCountry.Inactive, SqlDbType.Bit, 1)
            DB.AddParameter("Deleted", objCountry.Deleted, SqlDbType.Bit, 1)

            ReturnValue = DB.ExecuteNonQuery("Country_Update")

        Catch ex As Exception

            Throw ex

        End Try

        Return ReturnValue

    End Function

    Public Function Delete(ByVal objCountry As Country, Optional ByVal objTransactionDB As TransactionDB = Nothing) As Integer

        Try

            Dim DB As New DBHelper(objTransactionDB)
            DB.AddParameter("ID", objCountry.ID, SqlDbType.Int, 4)
            DB.ExecuteNonQuery("Country_Delete")

        Catch ex As Exception

            Throw ex

        End Try

    End Function

    Public Function Delete(ByVal ID As Integer, Optional ByVal objTransactionDB As TransactionDB = Nothing) As Integer

        Try

            Dim DB As New DBHelper(objTransactionDB)
            DB.AddParameter("ID", ID, SqlDbType.Int, 4)
            DB.ExecuteNonQuery("Country_Delete")

        Catch ex As Exception

            Throw ex

        End Try

    End Function


    Public Function GetByID(ByVal ID As Integer, Optional ByVal objTransactionDB As TransactionDB = Nothing) As Country

        Try

            Dim DB As New DBHelper(objTransactionDB)
            DB.AddParameter("ID", ID, SqlDbType.Int, 4)

            Return LoadFromDataReader(DB.ExecuteReader("Country_GetByID"))

        Catch ex As Exception

            Throw ex

        End Try

    End Function


    Public Function GetAll(Optional ByVal objTransactionDB As TransactionDB = Nothing) As SqlDataReader

        Try

            Dim DB As New DBHelper(objTransactionDB)
            Return DB.ExecuteReader("Country_GetAll")

        Catch ex As Exception

            Throw ex

        End Try

    End Function
    Public Function GetAll(ByVal Inactive As Boolean) As SqlDataReader

        Try

            Dim DB As New DBHelper()

            DB.AddParameter("Inactive", Inactive, SqlDbType.Bit, 1)

            Return DB.ExecuteReader("Country_GetAll")

        Catch ex As Exception

            Throw ex

        End Try

    End Function

    Public Function GetAllAsList(Optional ByVal objTransactionDB As TransactionDB = Nothing) As CountryList

        Try

            Dim DB As New DBHelper(objTransactionDB)
            Return LoadListFromDataReader(DB.ExecuteReader("Country_GetAll"))

        Catch ex As Exception

            Throw ex

        End Try

    End Function

    Public Function GetAllAsDataTable(Optional ByVal objTransactionDB As TransactionDB = Nothing) As DataTable

        Try

            Dim DB As New DBHelper(objTransactionDB)
            Return DB.ExecuteDataTable("Country_GetAll")

        Catch ex As Exception

            Throw ex

        End Try

    End Function

    Public Function GetAllAsDataSet(Optional ByVal objTransactionDB As TransactionDB = Nothing) As DataSet

        Try

            Dim DB As New DBHelper(objTransactionDB)
            Return DB.ExecuteDataSet("Country_GetAll")

        Catch ex As Exception

            Throw ex

        End Try

    End Function

    Public Function LoadFromDataReader(ByVal SourceDataReader As System.Data.SqlClient.SqlDataReader, Optional ByVal CloseReader As Boolean = True) As Country

        Dim objCountry As Country

        Try

            If SourceDataReader.HasRows Then

                SourceDataReader.Read()
                objCountry = New Country()
                PopulateFromReaderRow(objCountry, SourceDataReader)

            End If

            If CloseReader = True Then
                SourceDataReader.Close()
            End If

        Catch ex As Exception

            Throw ex

        End Try

        Return objCountry

    End Function


    Public Function LoadFromDataTable(ByVal SourceDataTable As DataTable) As Country

        Dim objCountry As Country

        Try

            If SourceDataTable.Rows.Count > 0 Then

                Dim dr As DataRow = SourceDataTable.Rows(0)
                objCountry = New Country
                PopulateFromDataRow(objCountry, dr)

            End If

        Catch ex As Exception

            Throw ex

        End Try

        Return objCountry

    End Function

    Public Function LoadListFromDataReader(ByVal SourceDataReader As System.Data.SqlClient.SqlDataReader, Optional ByVal CloseReader As Boolean = True) As CountryList

        Dim objCountryList As New CountryList
        Dim objCountry As Country

        Try

            While SourceDataReader.Read()

                objCountry = New Country()
                PopulateFromReaderRow(objCountry, SourceDataReader)
                objCountryList.Add(objCountry)

            End While

            If CloseReader = True Then
                SourceDataReader.Close()
            End If

        Catch ex As Exception

            Throw ex

        End Try

        Return objCountryList

    End Function


    Public Function LoadListFromDataTable(ByVal SourceDataTable As DataTable) As CountryList

        Dim objCountry As Country
        Dim objCountryList As CountryList
        Dim dr As DataRow

        Try

            If SourceDataTable.Rows.Count > 0 Then

                objCountryList = New CountryList

                For Each dr In SourceDataTable.Rows

                    objCountry = New Country
                    PopulateFromDataRow(objCountry, dr)
                    objCountryList.Add(objCountry)

                Next

            End If

        Catch ex As Exception

            Throw ex

        End Try

        Return objCountryList

    End Function

    Private Sub PopulateFromReaderRow(ByVal objCountry As Country, ByVal objReader As System.Data.SqlClient.SqlDataReader)

        objCountry.ID = objReader("ID")
        objCountry.Name = objReader("Name")
        objCountry.Code = objReader("Code")
        objCountry.Inactive = objReader("Inactive")
        objCountry.Deleted = objReader("Deleted")

    End Sub

    Private Sub PopulateFromDataRow(ByVal objCountry As Country, ByVal objDataRow As DataRow)

        objCountry.ID = objDataRow("ID")
        objCountry.Name = objDataRow("Name")
        objCountry.Code = objDataRow("Code")
        objCountry.Inactive = objDataRow("Inactive")
        objCountry.Deleted = objDataRow("Deleted")

    End Sub

    Public Function Validate(ByVal objCountry As Country, Optional ByVal IsUpdate As Boolean = False) As Integer

    End Function

#End Region

#Region "Custom Methods"

#End Region

End Class



Partial Public Class SubCategoryDB


#Region "Auto-Generated Methods"

    Public Sub Initialize(ByVal objSubCategory As SubCategory)

        objSubCategory.ID = NullValues.NullInteger
        objSubCategory.Name = String.Empty
        objSubCategory.CategoryID = NullValues.NullInteger
        objSubCategory.Inactive = False
        objSubCategory.Deleted = False

    End Sub

    Public Function Add(ByVal objSubCategory As SubCategory, Optional ByVal objTransactionDB As TransactionDB = Nothing) As Integer

        Dim DB As New DBHelper(objTransactionDB)

        Try

            DB.AddParameter("ID", objSubCategory.ID, SqlDbType.Int, 4, ParameterDirection.Output)

            DB.AddParameter("Name", objSubCategory.Name, SqlDbType.NVarChar, 200)
            DB.AddParameter("CategoryID", objSubCategory.CategoryID, SqlDbType.Int, 4)
            DB.AddParameter("Inactive", objSubCategory.Inactive, SqlDbType.Bit, 1)
            DB.AddParameter("Deleted", objSubCategory.Deleted, SqlDbType.Bit, 1)

            DB.ExecuteNonQuery("SubCategory_Add")

            objSubCategory.ID = DB.Parameters("ID").Value

        Catch ex As Exception

            Throw ex

        End Try

        Return objSubCategory.ID

    End Function

    Public Function Update(ByVal objSubCategory As SubCategory, Optional ByVal objTransactionDB As TransactionDB = Nothing) As Integer

        Dim DB As New DBHelper(objTransactionDB)
        Dim ReturnValue As Integer

        Try

            DB.AddParameter("ID", objSubCategory.ID, SqlDbType.Int, 4)

            DB.AddParameter("Name", objSubCategory.Name, SqlDbType.NVarChar, 200)
            DB.AddParameter("CategoryID", objSubCategory.CategoryID, SqlDbType.Int, 4)
            DB.AddParameter("Inactive", objSubCategory.Inactive, SqlDbType.Bit, 1)
            DB.AddParameter("Deleted", objSubCategory.Deleted, SqlDbType.Bit, 1)

            ReturnValue = DB.ExecuteNonQuery("SubCategory_Update")

        Catch ex As Exception

            Throw ex

        End Try

        Return ReturnValue

    End Function

    Public Function Delete(ByVal objSubCategory As SubCategory, Optional ByVal objTransactionDB As TransactionDB = Nothing) As Integer

        Try

            Dim DB As New DBHelper(objTransactionDB)
            DB.AddParameter("ID", objSubCategory.ID, SqlDbType.Int, 4)
            DB.ExecuteNonQuery("SubCategory_Delete")

        Catch ex As Exception

            Throw ex

        End Try

    End Function

    Public Function Delete(ByVal ID As Integer, Optional ByVal objTransactionDB As TransactionDB = Nothing) As Integer

        Try

            Dim DB As New DBHelper(objTransactionDB)
            DB.AddParameter("ID", ID, SqlDbType.Int, 4)
            DB.ExecuteNonQuery("SubCategory_Delete")

        Catch ex As Exception

            Throw ex

        End Try

    End Function


    Public Function GetByID(ByVal ID As Integer, Optional ByVal objTransactionDB As TransactionDB = Nothing) As SubCategory

        Try

            Dim DB As New DBHelper(objTransactionDB)
            DB.AddParameter("ID", ID, SqlDbType.Int, 4)

            Return LoadFromDataReader(DB.ExecuteReader("SubCategory_GetByID"))

        Catch ex As Exception

            Throw ex

        End Try

    End Function


    Public Function GetByCategoryID(ByVal ID As Integer, Optional ByVal objTransactionDB As TransactionDB = Nothing) As SubCategoryList

        Try

            Dim DB As New DBHelper(objTransactionDB)
            DB.AddParameter("CategoryID", ID, SqlDbType.Int, 4)

            Return LoadListFromDataReader(DB.ExecuteReader("SubCategory_GetByCategoryID"))

        Catch ex As Exception

            Throw ex

        End Try

    End Function


    Public Function GetAll(Optional ByVal objTransactionDB As TransactionDB = Nothing) As SqlDataReader

        Try

            Dim DB As New DBHelper(objTransactionDB)
            Return DB.ExecuteReader("SubCategory_GetAll")

        Catch ex As Exception

            Throw ex

        End Try

    End Function
    Public Function GetAll(ByVal Inactive As Boolean) As SqlDataReader

        Try

            Dim DB As New DBHelper()

            DB.AddParameter("Inactive", Inactive, SqlDbType.Bit, 1)

            Return DB.ExecuteReader("SubCategory_GetAll")

        Catch ex As Exception

            Throw ex

        End Try

    End Function

    Public Function GetAllAsList(Optional ByVal objTransactionDB As TransactionDB = Nothing) As SubCategoryList

        Try

            Dim DB As New DBHelper(objTransactionDB)
            Return LoadListFromDataReader(DB.ExecuteReader("SubCategory_GetAll"))

        Catch ex As Exception

            Throw ex

        End Try

    End Function

    Public Function GetAllAsDataTable(Optional ByVal objTransactionDB As TransactionDB = Nothing) As DataTable

        Try

            Dim DB As New DBHelper(objTransactionDB)
            Return DB.ExecuteDataTable("SubCategory_GetAll")

        Catch ex As Exception

            Throw ex

        End Try

    End Function

    Public Function GetAllAsDataSet(Optional ByVal objTransactionDB As TransactionDB = Nothing) As DataSet

        Try

            Dim DB As New DBHelper(objTransactionDB)
            Return DB.ExecuteDataSet("SubCategory_GetAll")

        Catch ex As Exception

            Throw ex

        End Try

    End Function

    Public Function LoadFromDataReader(ByVal SourceDataReader As System.Data.SqlClient.SqlDataReader, Optional ByVal CloseReader As Boolean = True) As SubCategory

        Dim objSubCategory As SubCategory

        Try

            If SourceDataReader.HasRows Then

                SourceDataReader.Read()
                objSubCategory = New SubCategory()
                PopulateFromReaderRow(objSubCategory, SourceDataReader)

            End If

            If CloseReader = True Then
                SourceDataReader.Close()
            End If

        Catch ex As Exception

            Throw ex

        End Try

        Return objSubCategory

    End Function


    Public Function LoadFromDataTable(ByVal SourceDataTable As DataTable) As SubCategory

        Dim objSubCategory As SubCategory

        Try

            If SourceDataTable.Rows.Count > 0 Then

                Dim dr As DataRow = SourceDataTable.Rows(0)
                objSubCategory = New SubCategory
                PopulateFromDataRow(objSubCategory, dr)

            End If

        Catch ex As Exception

            Throw ex

        End Try

        Return objSubCategory

    End Function

    Public Function LoadListFromDataReader(ByVal SourceDataReader As System.Data.SqlClient.SqlDataReader, Optional ByVal CloseReader As Boolean = True) As SubCategoryList

        Dim objSubCategoryList As New SubCategoryList
        Dim objSubCategory As SubCategory

        Try

            While SourceDataReader.Read()

                objSubCategory = New SubCategory()
                PopulateFromReaderRow(objSubCategory, SourceDataReader)
                objSubCategoryList.Add(objSubCategory)

            End While

            If CloseReader = True Then
                SourceDataReader.Close()
            End If

        Catch ex As Exception

            Throw ex

        End Try

        Return objSubCategoryList

    End Function


    Public Function LoadListFromDataTable(ByVal SourceDataTable As DataTable) As SubCategoryList

        Dim objSubCategory As SubCategory
        Dim objSubCategoryList As SubCategoryList
        Dim dr As DataRow

        Try

            If SourceDataTable.Rows.Count > 0 Then

                objSubCategoryList = New SubCategoryList

                For Each dr In SourceDataTable.Rows

                    objSubCategory = New SubCategory
                    PopulateFromDataRow(objSubCategory, dr)
                    objSubCategoryList.Add(objSubCategory)

                Next

            End If

        Catch ex As Exception

            Throw ex

        End Try

        Return objSubCategoryList

    End Function

    Private Sub PopulateFromReaderRow(ByVal objSubCategory As SubCategory, ByVal objReader As System.Data.SqlClient.SqlDataReader)

        objSubCategory.ID = objReader("ID")
        objSubCategory.Name = objReader("Name")
        objSubCategory.CategoryID = objReader("CategoryID")
        objSubCategory.Inactive = objReader("Inactive")
        objSubCategory.Deleted = objReader("Deleted")

    End Sub

    Private Sub PopulateFromDataRow(ByVal objSubCategory As SubCategory, ByVal objDataRow As DataRow)

        objSubCategory.ID = objDataRow("ID")
        objSubCategory.Name = objDataRow("Name")
        objSubCategory.CategoryID = objDataRow("CategoryID")
        objSubCategory.Inactive = objDataRow("Inactive")
        objSubCategory.Deleted = objDataRow("Deleted")

    End Sub

    Public Function Validate(ByVal objSubCategory As SubCategory, Optional ByVal IsUpdate As Boolean = False) As Integer

    End Function

#End Region

#Region "Custom Methods"

#End Region

End Class

