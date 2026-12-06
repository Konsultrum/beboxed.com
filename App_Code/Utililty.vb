Imports System.Data
Imports System.IO
Imports System.IO.Compression
Imports System.Security.Cryptography

Public Class NullValues
    Public Const NullDate As Date = #12:00:00 AM#       ' Date.MinValue
    Public Const NullInteger As Integer = Integer.MinValue
    Public Const NullDecimal As Decimal = Decimal.MinValue
    Public Const NullShort As Short = Short.MinValue
    Public Const NullByte As Byte = Byte.MinValue
    Public ReadOnly NullTimeSpan As TimeSpan = TimeSpan.MinValue
    Public Const NullBigInteger As Int64 = Int64.MinValue
    Public Const NullFloat As Double = Double.MinValue
    Public Const NullSingle As Single = Single.MinValue
    Public Const NullChar As Char = Char.MinValue

End Class

Public Module Generic

    Public Function IfNull(ByVal Value As TimeSpan, ByRef ValueIfNull As Object) As Object
        If Value <> New NullValues().NullTimeSpan Then
            Return Value
        Else
            Return ValueIfNull
        End If
    End Function
    Public Function IfNull(ByVal Value As Integer, ByRef ValueIfNull As Object) As Object
        If Value <> NullValues.NullInteger Then
            Return Value
        Else
            Return ValueIfNull
        End If
    End Function
    Public Function IfNull(ByVal Value As Int64, ByRef ValueIfNull As Object) As Object
        If Value <> NullValues.NullBigInteger Then
            Return Value
        Else
            Return ValueIfNull
        End If
    End Function
    Public Function IfNull(ByVal Value As Short, ByRef ValueIfNull As Object) As Object
        If Value <> NullValues.NullShort Then
            Return Value
        Else
            Return ValueIfNull
        End If
    End Function
    Public Function IfNull(ByVal Value As Byte, ByRef ValueIfNull As Object) As Object
        If Value <> NullValues.NullByte Then
            Return Value
        Else
            Return ValueIfNull
        End If
    End Function
    Public Function IfNull(ByVal Value As Date, ByRef ValueIfNull As Object) As Object
        If Value <> NullValues.NullDate Then
            Return Value
        Else
            Return ValueIfNull
        End If
    End Function
    Public Function IfNull(ByVal Value As Decimal, ByRef ValueIfNull As Object) As Object
        If Value <> NullValues.NullDecimal Then
            Return Value
        Else
            Return ValueIfNull
        End If
    End Function
    Public Function IfNull(ByVal Value As Single, ByRef ValueIfNull As Object) As Object
        If Value <> NullValues.NullSingle Then
            Return Value
        Else
            Return ValueIfNull
        End If
    End Function
    Public Function IfNull(ByVal Value As Double, ByRef ValueIfNull As Object) As Object
        If Value <> NullValues.NullFloat Then
            Return Value
        Else
            Return ValueIfNull
        End If
    End Function
    Public Function IfNull(ByVal Value As String, ByRef ValueIfNull As Object) As Object
        If Value Is Nothing Then
            Return ValueIfNull
        Else
            Return Value
        End If
    End Function
    Public Function IfNull(ByVal objField As Object, ByVal objValue As Object) As Object
        If objField Is DBNull.Value Then
            Return objValue
        Else
            Return objField
        End If
    End Function
    Public Function IfNull(ByVal Value As String) As Object
        If Value Is String.Empty Then
            Return DBNull.Value
        Else
            Return EncryptStringToBytes(Value)
        End If
    End Function
    Public Function IfNullTimeSpan(ByVal Value As TimeSpan, ByRef ValueIfNull As Object) As Object
        If Value <> New NullValues().NullTimeSpan Then
            Return Value
        Else
            Return ValueIfNull
        End If
    End Function
    Public Function IfDBNull(ByRef Value As Object) As Object
        If Value Is Nothing = True Or Value Is DBNull.Value Then
            Return String.Empty
        Else
            Return DecryptStringFromBytes(Value)
        End If
    End Function
    Public Function IfDBNull(ByRef Value As Object, ByRef ValueIfDBNull As Object) As Object
        If Value Is DBNull.Value Then
            Return ValueIfDBNull
        Else
            Return Value
        End If
    End Function

    Public Function IsID(ByVal strID As String) As Boolean
        If strID Is Nothing = True Then
            Return False
        Else
            Return System.Text.RegularExpressions.Regex.IsMatch(strID, "^\d{1,9}$", System.Text.RegularExpressions.RegexOptions.IgnoreCase)
        End If
    End Function

    Public Function GetOnlyDigitsFromString(ByVal strInput As String) As String
        If strInput Is Nothing Then
            Return String.Empty
        End If
        Return New System.Text.RegularExpressions.Regex("[^0-9]").Replace(strInput, String.Empty)
    End Function

    Public Function GetYearsIncludingCurrent(ByVal NumberOfYears As Integer) As DataTable
        Dim dt As New DataTable()
        Dim dr As DataRow
        Dim currentYear = DateTime.Now.Year
        dt.Columns.Add("year")
        For i As Integer = 0 To NumberOfYears
            dr = dt.NewRow()
            dr("year") = currentYear
            currentYear += 1
            dt.Rows.Add(dr)
        Next
        Return dt

    End Function

    Public Function GetUserIPAddress() As String

        Dim IPAddress As String = HttpContext.Current.Request.UserHostAddress.ToString()
        Dim X_Forwarded_For As String = HttpContext.Current.Request.ServerVariables("HTTP_X_FORWARDED_FOR")
        Dim X_Forward As String = HttpContext.Current.Request.ServerVariables("HTTP_X_FORWARD")
        Dim AkamaiTrueClientIPAddress As String = HttpContext.Current.Request.ServerVariables("True-Client-IP")

        Dim strXFFInformation As String

        If AkamaiTrueClientIPAddress Is Nothing = False AndAlso AkamaiTrueClientIPAddress.Trim() <> String.Empty Then
            IPAddress = AkamaiTrueClientIPAddress
        End If

        If X_Forwarded_For Is Nothing = False AndAlso X_Forwarded_For.Trim() <> String.Empty Then
            strXFFInformation = X_Forwarded_For
        ElseIf X_Forward Is Nothing = False AndAlso X_Forward.Trim() <> String.Empty Then
            strXFFInformation = X_Forward
        Else
            strXFFInformation = Nothing
        End If

        If strXFFInformation Is Nothing = True Then
            Return IPAddress
        End If

        Dim strXFFInformationArray() As String = strXFFInformation.Split(",")

        If strXFFInformationArray.Length = 0 Then
            Return IPAddress
        End If

        If strXFFInformationArray(0) Is Nothing = True OrElse strXFFInformationArray(0).Trim() = "" Then
            Return IPAddress
        ElseIf AkamaiTrueClientIPAddress Is Nothing = False AndAlso AkamaiTrueClientIPAddress.Trim() <> String.Empty Then
            Return IPAddress
        Else
            Return strXFFInformationArray(0).Trim()
        End If

    End Function

    Public Function GetUserXFFInformationForErrorLog() As String

        Dim IPAddress As String = HttpContext.Current.Request.UserHostAddress.ToString()
        Dim X_Forwarded_For As String = HttpContext.Current.Request.ServerVariables("HTTP_X_FORWARDED_FOR")
        Dim X_Forward As String = HttpContext.Current.Request.ServerVariables("HTTP_X_FORWARD")
        Dim AkamaiTrueClientIPAddress As String = HttpContext.Current.Request.ServerVariables("True-Client-IP")


        If AkamaiTrueClientIPAddress Is Nothing = False AndAlso AkamaiTrueClientIPAddress.Trim() <> String.Empty Then
            IPAddress = AkamaiTrueClientIPAddress & ", " & IPAddress
        End If

        If X_Forwarded_For Is Nothing = True OrElse X_Forwarded_For.Trim() = String.Empty Then
            If X_Forward Is Nothing = False AndAlso X_Forward.Trim() <> String.Empty Then
                Return "XFF" & ControlChars.CrLf & "===" & ControlChars.CrLf & X_Forward & ", " & IPAddress
            End If
            Return String.Empty
        Else
            Return "XFF" & ControlChars.CrLf & "===" & ControlChars.CrLf & X_Forwarded_For & ", " & IPAddress
        End If

    End Function

    Public Function GetSubString(ByVal obj As Object, ByVal length As Integer, ByVal StringToAppend As String)

        If obj Is Nothing = True Then
            Return String.Empty
        End If

        Dim Str As String = Convert.ToString(obj)

        If Str.Length > length Then
            Return Str.Substring(0, length).Trim() & StringToAppend
        Else
            Return Str
        End If


    End Function

    Public Function RemoveBetweenTags(ByVal strInput As String, ByVal strStartingTag As String, ByVal strEndingTag As String) As String
        Dim intStartingTagPos As Integer
        Dim intEndingTagPos As Integer
        intStartingTagPos = strInput.IndexOf(strStartingTag)
        intEndingTagPos = strInput.LastIndexOf(strEndingTag)
        If intStartingTagPos >= 0 And intEndingTagPos >= 0 And intStartingTagPos <= intEndingTagPos Then
            Return strInput.Substring(0, intStartingTagPos) & strInput.Substring(intEndingTagPos + strEndingTag.Length)
        Else
            Return strInput
        End If
    End Function

    Public Function GetBetweenTags(ByVal strInput As String, ByVal strStartingTag As String, ByVal strEndingTag As String) As String

        Dim intStartingTagPos As Integer
        Dim intEndingTagPos As Integer
        intStartingTagPos = strInput.IndexOf(strStartingTag) + strStartingTag.Length
        intEndingTagPos = strInput.LastIndexOf(strEndingTag)
        If intStartingTagPos >= 0 And intEndingTagPos >= 0 And intStartingTagPos <= intEndingTagPos Then
            Return strInput.Substring(intStartingTagPos, intEndingTagPos - intStartingTagPos)
        Else
            Return String.Empty
        End If

    End Function

    Public Function CompressData(ByVal ds As DataSet) As Byte()
        Try
            Dim data As Byte()
            Dim memStream As New MemoryStream()
            Dim zipStream As GZipStream = New GZipStream(memStream, CompressionMode.Compress)
            ds.WriteXml(zipStream, XmlWriteMode.WriteSchema)
            zipStream.Close()
            data = memStream.ToArray()
            memStream.Close()
            Return data
        Catch ex As Exception
            'ErrorLog.Add(ex, "Functions.CompressData")
            Return Nothing
        End Try
    End Function

    Public Function DecompressData(ByVal data As Byte()) As DataSet
        Try
            Dim memStream As New MemoryStream(data)
            Dim unzipStream As New GZipStream(memStream, CompressionMode.Decompress)
            Dim objDataSet As New DataSet()
            objDataSet.ReadXml(unzipStream, XmlReadMode.ReadSchema)
            unzipStream.Close()
            memStream.Close()
            Return objDataSet
        Catch ex As Exception
            'ErrorLog.Add(ex, "Functions.DecompressData")
            Return Nothing
        End Try
    End Function

    Public Function EncryptStringToBytes(ByVal plainText As String) As Byte()
        ' Check arguments.

        If plainText Is Nothing OrElse plainText.Length <= 0 Then
            Throw New ArgumentNullException("plainText")
        End If
        ' Declare the RijndaelManaged object
        ' used to encrypt the data.
        Dim aesAlg As RijndaelManaged = Nothing

        ' Declare the stream used to encrypt to an in memory
        ' array of bytes.
        Dim msEncrypt As MemoryStream = Nothing

        Try
            ' Create a RijndaelManaged object
            ' with the specified key and IV.
            aesAlg = New RijndaelManaged()

            aesAlg.Key = Convert.FromBase64String(System.Web.Configuration.WebConfigurationManager.AppSettings("EncryptionKey"))
            aesAlg.IV = Convert.FromBase64String(System.Web.Configuration.WebConfigurationManager.AppSettings("EncryptionVector"))

            ' Create a decrytor to perform the stream transform.
            Dim encryptor As ICryptoTransform = aesAlg.CreateEncryptor(aesAlg.Key, aesAlg.IV)

            ' Create the streams used for encryption.
            msEncrypt = New MemoryStream()
            Using csEncrypt As New CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write)
                Using swEncrypt As New StreamWriter(csEncrypt)

                    'Write all data to the stream.
                    swEncrypt.Write(plainText)
                End Using
            End Using

        Finally
            ' Clear the RijndaelManaged object.
            If Not (aesAlg Is Nothing) Then
                aesAlg.Clear()
            End If
        End Try
        ' Return the encrypted bytes from the memory stream.
        Return msEncrypt.ToArray()

    End Function

    Public Function DecryptStringFromBytes(ByVal cipherText() As Byte) As String
        ' Check arguments.
        If cipherText Is Nothing OrElse cipherText.Length <= 0 Then
            Throw New ArgumentNullException("cipherText")
        End If

        ' Declare the RijndaelManaged object
        ' used to decrypt the data.
        Dim aesAlg As RijndaelManaged = Nothing



        ' Declare the string used to hold
        ' the decrypted text.
        Dim plaintext As String = Nothing

        Try
            ' Create a RijndaelManaged object
            ' with the specified key and IV.
            aesAlg = New RijndaelManaged()

            aesAlg.Key = Convert.FromBase64String(System.Web.Configuration.WebConfigurationManager.AppSettings("EncryptionKey"))
            aesAlg.IV = Convert.FromBase64String(System.Web.Configuration.WebConfigurationManager.AppSettings("EncryptionVector"))

            ' Create a decrytor to perform the stream transform.
            Dim decryptor As ICryptoTransform = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV)

            ' Create the streams used for decryption.
            Using msDecrypt As New MemoryStream(cipherText)
                Using csDecrypt As New CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read)
                    Using srDecrypt As New StreamReader(csDecrypt)

                        ' Read the decrypted bytes from the decrypting stream
                        ' and place them in a string.
                        plaintext = srDecrypt.ReadToEnd()
                    End Using
                End Using
            End Using

        Finally

            ' Clear the RijndaelManaged object.
            If Not (aesAlg Is Nothing) Then
                aesAlg.Clear()
            End If
        End Try
        Return plaintext

    End Function

    Public Function EncryptString(ByVal plainText As String) As String
        ' Check arguments.

        If plainText Is Nothing OrElse plainText.Length <= 0 Then
            Throw New ArgumentNullException("plainText")
        End If
        ' Declare the RijndaelManaged object
        ' used to encrypt the data.
        Dim aesAlg As RijndaelManaged = Nothing

        ' Declare the stream used to encrypt to an in memory
        ' array of bytes.
        Dim msEncrypt As MemoryStream = Nothing

        Try
            ' Create a RijndaelManaged object
            ' with the specified key and IV.
            aesAlg = New RijndaelManaged()

            aesAlg.Key = Convert.FromBase64String(System.Web.Configuration.WebConfigurationManager.AppSettings("EncryptionKey"))
            aesAlg.IV = Convert.FromBase64String(System.Web.Configuration.WebConfigurationManager.AppSettings("EncryptionVector"))

            ' Create a decrytor to perform the stream transform.
            Dim encryptor As ICryptoTransform = aesAlg.CreateEncryptor(aesAlg.Key, aesAlg.IV)

            ' Create the streams used for encryption.
            msEncrypt = New MemoryStream()
            Using csEncrypt As New CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write)
                Using swEncrypt As New StreamWriter(csEncrypt)

                    'Write all data to the stream.
                    swEncrypt.Write(plainText)
                End Using
            End Using

        Finally
            ' Clear the RijndaelManaged object.
            If Not (aesAlg Is Nothing) Then
                aesAlg.Clear()
            End If
        End Try
        ' Return the encrypted bytes from the memory stream.
        Return Convert.ToBase64String(msEncrypt.ToArray())

    End Function

    Public Function DecryptString(ByVal value As String) As String
        Dim cipherText As Byte() = Convert.FromBase64String(value)
        ' Check arguments.
        If cipherText Is Nothing OrElse cipherText.Length <= 0 Then
            Throw New ArgumentNullException("cipherText")
        End If

        ' Declare the RijndaelManaged object
        ' used to decrypt the data.
        Dim aesAlg As RijndaelManaged = Nothing



        ' Declare the string used to hold
        ' the decrypted text.
        Dim plaintext As String = Nothing

        Try
            ' Create a RijndaelManaged object
            ' with the specified key and IV.
            aesAlg = New RijndaelManaged()

            aesAlg.Key = Convert.FromBase64String(System.Web.Configuration.WebConfigurationManager.AppSettings("EncryptionKey"))
            aesAlg.IV = Convert.FromBase64String(System.Web.Configuration.WebConfigurationManager.AppSettings("EncryptionVector"))

            ' Create a decrytor to perform the stream transform.
            Dim decryptor As ICryptoTransform = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV)

            ' Create the streams used for decryption.
            Using msDecrypt As New MemoryStream(cipherText)
                Using csDecrypt As New CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read)
                    Using srDecrypt As New StreamReader(csDecrypt)

                        ' Read the decrypted bytes from the decrypting stream
                        ' and place them in a string.
                        plaintext = srDecrypt.ReadToEnd()
                    End Using
                End Using
            End Using

        Finally

            ' Clear the RijndaelManaged object.
            If Not (aesAlg Is Nothing) Then
                aesAlg.Clear()
            End If
        End Try
        Return plaintext

    End Function

    Public Function GeneratePinCode() As Long
        Dim GeneratedPinCode As Long
        Dim RandomNumber As Long
        Dim ValidNumbersLength As Integer
        Dim ValidNumbers As Integer = "0123456789"
        ValidNumbersLength = Len(ValidNumbers)
        Randomize() 'init random 
        For Count = 1 To 4
            RandomNumber = Int((ValidNumbersLength * Rnd()) + 1)
            GeneratedPinCode = GeneratedPinCode & Mid(ValidNumbers, RandomNumber, 1)
        Next
        GeneratePinCode = GeneratedPinCode
    End Function

    Public Function ValidatePinCode(ByVal PinCode As String, ByVal EnteredPin As String) As Boolean
        Dim keycode_sum As String

        Dim keycode_1 As Int16 = Mid(PinCode, 1, 1)
        Dim keycode_2 As Int16 = Mid(PinCode, 2, 1)
        Dim keycode_3 As Int16 = Mid(PinCode, 3, 1)
        Dim keycode_4 As Int16 = Mid(PinCode, 4, 1)

        keycode_sum = Int(Int(keycode_1) + Int(keycode_2) + Int(keycode_3) + Int(keycode_4))

        If keycode_sum.Length < 2 Then
            keycode_sum = "0" & keycode_sum
        End If

        Dim result As String = keycode_sum & keycode_sum
        If EnteredPin <> result Then
            Return False
        End If

        Return True

    End Function

    Public Sub SendEmail(ByVal MailFrom As String, ByVal MailTo As String, ByVal MailSubject As String, ByVal MailBody As String)
        If System.Web.Configuration.WebConfigurationManager.AppSettings("SendEmails") <> "False" Then
            Dim SmtpMail As New System.Net.Mail.SmtpClient
            SmtpMail.Host = "localhost"
            Try
                SmtpMail.Send(MailFrom, MailTo, MailSubject, MailBody)
            Catch ex As Exception
                Throw ex
            End Try
        End If
    End Sub

    Public Sub SendEmailHTMLMessage(ByVal MailFrom As String, ByVal MailTo As String, ByVal MailSubject As String, ByVal MailBody As String)
        Dim Message As New Net.Mail.MailMessage(MailFrom, MailTo, MailSubject, "")
        Message.IsBodyHtml = True
        Message.BodyEncoding = System.Text.Encoding.UTF8
        Message.Body = MailBody
        If System.Web.Configuration.WebConfigurationManager.AppSettings("SendEmails") <> "False" Then
            Dim SmtpMail As New System.Net.Mail.SmtpClient
            SmtpMail.Host = "localhost"
            Try
                SmtpMail.Send(Message)
            Catch ex As Exception
                Throw ex
            End Try
        End If
    End Sub

    Public Function RemoveHTML(ByVal strText As String) As String
        Dim RegEx As New System.Text.RegularExpressions.Regex("<[^>]*>")
        strText = strText.Replace(vbCrLf, "<br />")
        Return RegEx.Replace(strText, "")
    End Function

    Public Function ToTitleCase(ByVal str As String) As String
        Dim result As String = str
        If Not String.IsNullOrEmpty(str) Then
            Dim words = str.Split(" ")
            For index As Integer = 0 To words.Length - 1
                Dim s = words(index)
                If s.Length > 0 Then
                    words(index) = s(0).ToString().ToUpper() + s.Substring(1).ToLower()
                End If
            Next
            result = String.Join(" ", words)
        End If
        Return result
    End Function

    Public Function WrapWords(ByVal text As String, ByVal maxLength As Integer) As String

        Dim words() As String = text.Split(" ")
        Dim wrapedText As String = ""
        For Each word As String In words
            If word.Length > maxLength Then
                word = word.Insert(maxLength, " ")
                word = WrapWords(word, maxLength)
            End If
            If wrapedText = "" Then
                wrapedText = word
            Else
                wrapedText = wrapedText & " " & word
            End If
        Next
        Return wrapedText

    End Function

End Module
