Imports System.Data.SqlClient
Imports System.Data
Imports Controller

Public Class SqlQuery
    Private _field As String = String.Empty
    Private _table As String = String.Empty
    Private _where As New ArrayList()
    Private _orderBy As String = String.Empty
    Private _groupBy As String = String.Empty
    Private _havingBy As String = String.Empty

    Public Property Field() As String
        Get
            Return _field
        End Get
        Set(value As String)
            _field = value
        End Set
    End Property

    Public Property Table() As String
        Get
            Return _table
        End Get
        Set(value As String)
            _table = value
        End Set
    End Property

    Public Property Where() As ArrayList
        Get
            Return _where
        End Get
        Set(value As ArrayList)
            _where = value
        End Set
    End Property

    Public Property GroupBy() As String
        Get
            Return _groupBy
        End Get
        Set(value As String)
            _groupBy = value
        End Set
    End Property

    Public Property OrderBy() As String
        Get
            Return _orderBy
        End Get
        Set(value As String)
            _orderBy = value
        End Set
    End Property

    Public Property HavingBy() As String
        Get
            Return _havingBy
        End Get
        Set(value As String)
            If (_havingBy = value) Then
                Return
            End If
            _havingBy = value
        End Set
    End Property

    '    public void ExecuteQuery(ref DataTable tbl, Boolean param=false) 
    '    {
    '        GlobalData.STRERROR = String.Empty;
    '        provider.Connect();
    '        if (GlobalData.STRERROR != String.Empty) return;              
    '        try 
    '        {
    '            string strSQL = "";
    '            if ((this.Field != null) && (this.Field != ""))
    '            {
    '                strSQL = "SELECT " + this.Field;
    '            }
    '            else 
    '            {
    '                strSQL = "SELECT *";
    '            }
    '            if ((this.Table != null) && (this.Table != ""))
    '            {
    '                strSQL +=" FROM " + this.Table;
    '            }
    '            else 
    '            {
    '                GlobalData.STRERROR = "Miss FromTable";
    '            }
    '            if (param == true)
    '            {
    '                int index = 1;
    '                if ((this.Where != null) && (this.Where.Count > 0))
    '                {
    '                    strSQL += " WHERE ";
    '                    provider.cmd.Parameters.Clear();
    '                    SqlParameter para;
    '                    SqlParameterInfo info;
    '                    for (int i = 0; i <= this.Where.Count - 1; i++)
    '                    {
    '                        para = new SqlParameter();
    '                        info = new SqlParameterInfo();
    '                        info = (SqlParameterInfo)this.Where[i];

    '                        strSQL += info.FieldName;
    '                        para.ParameterName = ("@AA" + (i + index));
    '                        para.Value = info.Value1;
    '                        switch (info.OperatorName.Trim().ToUpper())
    '                        {
    '                            case "LIKE":
    '                                string temp = info.Value1.ToString().Substring(0, 1).Trim();
    '                                if ((temp == "%"))
    '                                {
    '                                    strSQL += " LIKE '%'+@AA" + i + index + "+'%'";
    '                                    para.Value = info.Value1.ToString().Remove(0, 1);
    '                                }
    '                                else
    '                                {
    '                                    strSQL += " LIKE '+@AA" + i + index + "+'%'";                             
    '                                }
    '                                break;
    '                            case "BETWEEN":
    '                                strSQL += " BETWEEN @AA" + i + index + " AND @AA" + i + (index + 1);
    '                                break;
    '                            default:
    '                                strSQL += "@AA" + (i + index);
    '                                break;
    '                        }
    '                        switch (info.FieldType.ToUpper())
    '                        {
    '                            case "NVARCHAR":
    '                                para.SqlDbType = SqlDbType.NVarChar;
    '                                break;
    '                            case "INTEGER":
    '                                para.SqlDbType = SqlDbType.Int;
    '                                break;
    '                            case "DECIMAL":
    '                                para.SqlDbType = SqlDbType.Decimal;
    '                                break;
    '                            case "DATETIME":
    '                                para.SqlDbType = SqlDbType.DateTime;
    '                                break;
    '                        }
    '                         listSqlParam.Add(para);
    '                        index++;
    '                        if (i < this.Where.Count - 1)
    '                        {
    '                            strSQL +=" AND ";
    '                        }
    '                    }
    '                }
    '            }
    '            else if ((this.Where != null) && (this.Where.Count > 0))
    '            {
    '                strSQL += " WHERE ";
    '                for (int i = 0; i<= this.Where.Count - 1; i++) 
    '                {
    '                    strSQL += this.Where[i].ToString();
    '                    if (i<this.Where.Count - 1)
    '                    {
    '                        strSQL += " AND ";
    '                    }
    '                }
    '            }
    '            if (this.OrderBy != "")
    '            {
    '               strSQL +=" ORDER BY " + this.OrderBy;
    '            }
    '            if (this.GroupBy != "")
    '            {
    '                strSQL +=" GROUP BY " + this.GroupBy;
    '            }
    '            if (this.HavingBy != "")
    '            {
    '                strSQL += " HAVING " + this.HavingBy;
    '            }
    '            provider.cmd.CommandText = strSQL;
    '            tbl = provider.GetData();
    '        }
    '        catch (Exception ex) 
    '        {
    '            GlobalData.STRERROR = ex.Message;
    '        }
    '        finally 
    '        {
    '            provider.Disconnect();
    '        }
    '    }

    Public Function ExecuteQuery(Optional param As [Boolean] = False) As DataTable
        Dim dataSource As New DataTable()
        Dim lstSQLParam As New List(Of SqlParameter)()

        GlobalData.STRERROR = [String].Empty
        'provider.Connect();
        If GlobalData.STRERROR <> [String].Empty Then
            Return dataSource
        End If
        Try
            Dim strSQL As String = ""
            If (Me.Field IsNot Nothing) AndAlso (Me.Field <> "") Then
                strSQL = Convert.ToString("SELECT ") & Me.Field
            Else
                strSQL = "SELECT *"
            End If
            If (Me.Table IsNot Nothing) AndAlso (Me.Table <> "") Then
                strSQL &= Convert.ToString(" FROM ") & Me.Table
            Else
                GlobalData.STRERROR = "Miss FromTable"
            End If
            If param = True Then
                Dim index As Integer = 1
                If (Me.Where IsNot Nothing) AndAlso (Me.Where.Count > 0) Then
                    strSQL += " WHERE "
                    'provider.cmd.Parameters.Clear();
                    Dim para As SqlParameter = Nothing
                    Dim info As SqlParameterInfo = Nothing

                    For i As Integer = 0 To Me.Where.Count - 1
                        para = New SqlParameter()
                        info = New SqlParameterInfo()
                        info = DirectCast(Me.Where(i), SqlParameterInfo)

                        strSQL &= info.FieldName
                        para.ParameterName = ("@AA" & (i + index))
                        para.Value = info.Value1
                        Select Case info.OperatorName.Trim().ToUpper()
                            Case "LIKE"
                                Dim temp As String = info.Value1.ToString().Substring(0, 1).Trim()
                                If (temp = "%") Then
                                    strSQL &= " LIKE '%'+@AA" & i & index & "+'%'"
                                    para.Value = info.Value1.ToString().Remove(0, 1)
                                Else
                                    strSQL &= " LIKE '+@AA" & i & index & "+'%'"
                                End If
                                Exit Select
                            Case "BETWEEN"
                                strSQL &= " BETWEEN @AA" & i & index & " AND @AA" & i & (index + 1)
                                Exit Select
                            Case Else
                                strSQL &= "@AA" & (i + index)
                                Exit Select
                        End Select
                        Select Case info.FieldType.ToUpper()
                            Case "NVARCHAR"
                                para.SqlDbType = SqlDbType.NVarChar
                                Exit Select
                            Case "INTEGER"
                                para.SqlDbType = SqlDbType.Int
                                Exit Select
                            Case "DECIMAL"
                                para.SqlDbType = SqlDbType.[Decimal]
                                Exit Select
                            Case "DATETIME"
                                para.SqlDbType = SqlDbType.DateTime
                                Exit Select
                        End Select
                        ' listSqlParam.Add(para);
                        lstSQLParam.Add(para)
                        index &= 1
                        If i < Me.Where.Count - 1 Then
                            strSQL &= " AND "
                        End If
                    Next
                End If
            ElseIf (Me.Where IsNot Nothing) AndAlso (Me.Where.Count > 0) Then
                strSQL &= " WHERE "
                For i As Integer = 0 To Me.Where.Count - 1
                    strSQL &= Me.Where(i).ToString()
                    If i < Me.Where.Count - 1 Then
                        strSQL &= " AND "
                    End If
                Next
            End If
            If Me.OrderBy <> "" Then
                strSQL &= Convert.ToString(" ORDER BY ") & Me.OrderBy
            End If
            If Me.GroupBy <> "" Then
                strSQL &= Convert.ToString(" GROUP BY ") & Me.GroupBy
            End If
            If Me.HavingBy <> "" Then
                strSQL &= Convert.ToString(" HAVING ") & Me.HavingBy
            End If
            dataSource = SqlQueryCtrl.ExecuteQueryByStringSQL(strSQL, lstSQLParam, GlobalData.STRERROR)
        Catch ex As Exception
            GlobalData.STRERROR = ex.Message
        End Try

        Return dataSource
    End Function

    '    //public void ExecuteQueryWithDataSet(string tableName, ref DataSet ds)
    '    //{
    '    //    string strSQL = String.Empty;
    '    //    GlobalData.STRERROR = String.Empty;
    '    //    provider.Connect();
    '    //    if (GlobalData.STRERROR != "") return;
    '    //    try
    '    //    {
    '    //        if ((this.Field != null) && (this.Field != ""))
    '    //        {
    '    //            strSQL = "SELECT " + this.Field;
    '    //        }
    '    //        else
    '    //        {
    '    //            strSQL = "SELECT *";
    '    //        }
    '    //        if ((this.Table != null) && (this.Field != ""))
    '    //        {
    '    //            strSQL +=" FROM " + this.Table;
    '    //        }
    '    //        else
    '    //        {
    '    //            GlobalData.STRERROR = "Miss FromTable";
    '    //        }
    '    //        if ((this.Where != null) && (this.Where.Count > 0))
    '    //        {
    '    //            strSQL +=" WHERE ";
    '    //            for (int i = 0; i<= this.Where.Count - 1; i++)
    '    //            {
    '    //                strSQL += this.Where[i];
    '    //                if (i < this.Where.Count - 1)
    '    //                {
    '    //                    strSQL += " AND ";
    '    //                }
    '    //            }
    '    //        }
    '    //        if (this.OrderBy != "")
    '    //        {
    '    //            strSQL +=" ORDER BY " + this.OrderBy;
    '    //        }
    '    //        if (this.GroupBy != "")
    '    //        {
    '    //            strSQL +=" GROUP BY " + this.GroupBy;
    '    //        }
    '    //        if (this.HavingBy != "")
    '    //        {
    '    //            strSQL +=" HAVING " + this.HavingBy;
    '    //        }
    '    //        provider.GetData(strSQL, tableName,ref ds);
    '    //    }
    '    //    catch (Exception ex)
    '    //    {
    '    //        GlobalData.STRERROR = ex.Message;
    '    //    }
    '    //    finally
    '    //    {
    '    //        provider.Disconnect();
    '    //    }
    '    //}

    '    //public void ExecuteQueryWithDataSet(string strSQL,string tableName, ref DataSet ds)
    '    //{
    '    //    try
    '    //    {
    '    //        GlobalData.STRERROR = String.Empty;
    '    //        provider.Connect();
    '    //        if (GlobalData.STRERROR != "") return;
    '    //        try
    '    //        {
    '    //            provider.GetData(strSQL,tableName,ref ds);
    '    //        }
    '    //        catch (Exception ex)
    '    //        {
    '    //            GlobalData.STRERROR = ex.Message;
    '    //        }
    '    //        finally
    '    //        {
    '    //            provider.Disconnect();
    '    //        }
    '    //    }
    '    //    catch (Exception ex)
    '    //    {
    '    //        GlobalData.STRERROR = ex.Message;
    '    //    }
    '    //    finally
    '    //    {
    '    //        provider.Disconnect();
    '    //    }
    '    //}

    '    public void ExecuteQueryWithParameter(ref DataTable list)
    '    {
    '        GlobalData.STRERROR = String.Empty;
    '        provider.Connect();
    '        if (GlobalData.STRERROR != "") return;        
    '        try
    '        {
    '            string strSQL = "";
    '            int index = 1;
    '            if ((this.Field != null)&& (this.Field != ""))
    '            {
    '                strSQL = ("SELECT " + this.Field);
    '            }
    '            else
    '            {
    '                strSQL = "SELECT *";
    '            }
    '            if ((this.Table == null) && (this.Field != ""))
    '            {
    '                strSQL +=" FROM " + this.Table;
    '            }
    '            else
    '            {
    '                GlobalData.STRERROR = "Miss FromTable";
    '                return;
    '            }
    '            if ((this.Where != null) && (this.Where.Count > 0))
    '            {
    '                strSQL += " WHERE ";
    '                provider.cmd.Parameters.Clear();
    '                SqlParameter para;
    '                SqlParameterInfo info;
    '                for (int i = 0; i <= this.Where.Count - 1; i++)
    '                {
    '                    para = new SqlParameter();
    '                    info = new SqlParameterInfo();
    '                    info =(SqlParameterInfo)this.Where[i];
    '                    strSQL +=info.FieldName;
    '                    para.ParameterName = ("@AA"+ (i + index));
    '                    para.Value = info.Value1;
    '                    switch (info.OperatorName.ToUpper())
    '                    {
    '                        case "LIKE":
    '                            string temp = info.Value1.ToString().Substring(0, 1).Trim();
    '                            if (temp == "%")
    '                            {
    '                                strSQL +=" LIKE \'%\'+@AA" + i + (index + "+\'%\'");
    '                                para.Value = info.Value1.ToString().Remove(0, 1);
    '                            }
    '                            else
    '                            {
    '                                 strSQL +=" LIKE @AA" + i + (index + "+\'%\'");
    '                            }
    '                            break;
    '                        case "BETWEEN":
    '                           strSQL +=" BETWEEN @AA"+ i + index + " AND @AA" + i + (index + 1);
    '                            break;
    '                        default:
    '                            strSQL +="@AA" + (i + index);
    '                            break;
    '                    }
    '                    switch (info.FieldType.ToUpper())
    '                    {
    '                        case "NVARCHAR":
    '                            para.SqlDbType = SqlDbType.NVarChar;
    '                            break;
    '                        case "INTEGER":
    '                            para.SqlDbType = SqlDbType.Int;
    '                            break;
    '                        case "DECIMAL":
    '                            para.SqlDbType = SqlDbType.Decimal;
    '                            break;
    '                        case "DATETIME":
    '                            para.SqlDbType = SqlDbType.DateTime;
    '                            break;
    '                    }
    '                     listSqlParam.Add(para);
    '                    index++;
    '                    if (i < this.Where.Count - 1)
    '                    {
    '                        strSQL +=" AND ";
    '                    }
    '                }
    '            }
    '            if ((this.OrderBy != ""))
    '            {
    '               strSQL +=" ORDER BY " + this.OrderBy;
    '            }
    '            if (this.GroupBy != "")
    '            {
    '                strSQL += " GROUP BY " + this.GroupBy;
    '            }
    '            if (this.HavingBy != "")
    '            {
    '                strSQL += " HAVING " + this.HavingBy;
    '            }
    '            provider.cmd.CommandText = strSQL;
    '            list = provider.GetData();
    '        }
    '        catch (Exception ex)
    '        {
    '            GlobalData.STRERROR = ex.Message;
    '        }
    '        finally
    '        {
    '            provider.Disconnect();
    '        }
    '    }

    '    public void Delete()
    '    {
    '        string strSQL = String.Empty;
    '        GlobalData.STRERROR = String.Empty;
    '        provider.Connect();
    '        if (GlobalData.STRERROR != "") return;

    '        provider.BeginTrans();
    '        try
    '        {
    '            strSQL = "DELETE FROM ";
    '            if ((this.Table != null) && (this.Table != ""))
    '            {
    '                strSQL += this.Table;
    '            }
    '            else
    '            {
    '                GlobalData.STRERROR = "Miss FromTable";
    '            }
    '            if ((this.Where != null) && (this.Where.Count > 0))
    '            {
    '                strSQL +=" WHERE ";
    '                for (int i = 0; i<=this.Where.Count - 1; i++)
    '                {
    '                    strSQL +=this.Where[i];
    '                    if (i<this.Where.Count - 1)
    '                    {
    '                        strSQL += " AND ";
    '                    }
    '                }
    '            }
    '            provider.cmd.CommandText = strSQL;
    '            provider.cmd.ExecuteNonQuery();
    '            provider.CommitTrans();
    '        }
    '        catch (Exception ex)
    '        {
    '            GlobalData.STRERROR = ex.Message;
    '            provider.RollbackTrans();
    '        }
    '        finally
    '        {
    '            provider.Disconnect();
    '        }
    '    }

    '    public void Execute(ref DataTable tbl, Boolean param=false) 
    '    {
    '        GlobalData.STRERROR = String.Empty;
    '        // Warning!!! Optional parameters not supported
    '        // cmd.Connection = provider.Connection( GlobalData.STRERROR)
    '        provider.Connect();
    '        if (GlobalData.STRERROR != "") return;

    '        try
    '        {
    '            string strSQL = "";
    '            if ((this.Field != null) && (this.Field != ""))
    '            {
    '                strSQL = ("SELECT " + this.Field);
    '            }
    '            else
    '            {
    '                strSQL = "SELECT *";
    '            }
    '            if ((this.Table != null) && (this.Table != ""))
    '            {
    '                strSQL += " FROM " + this.Table;
    '            }
    '            else
    '            {
    '                GlobalData.STRERROR = "Miss FromTable";
    '            }
    '            if (param == true)
    '            {
    '                int index = 1;
    '                if ((this.Where != null) && (this.Where.Count > 0))
    '                {
    '                    strSQL += " WHERE ";
    '                    provider.cmd.Parameters.Clear();
    '                    SqlParameter para;
    '                    SqlParameterInfo info;
    '                    for (int i = 0; i <= this.Where.Count - 1; i++)
    '                    {
    '                        para = new SqlParameter();
    '                        info = new SqlParameterInfo();
    '                        info = (SqlParameterInfo)this.Where[i];
    '                        strSQL += this.Field;
    '                        para.ParameterName = "@AA" + (i + index);
    '                        para.Value = info.Value1;
    '                        switch (info.OperatorName.ToUpper())
    '                        {
    '                            case "LIKE":
    '                                string temp = info.Value1.ToString().Substring(0, 1).Trim();
    '                                if (temp == "%")
    '                                {
    '                                    strSQL += " LIKE \'%\'+@AA" + i + index + "+\'%\'";
    '                                    para.Value = info.Value1.ToString().Remove(0, 1);
    '                                }
    '                                else
    '                                {
    '                                    strSQL += " LIKE @AA" + i + index + "+\'%\'";
    '                                }
    '                                break;
    '                            case "BETWEEN":
    '                                strSQL += " BETWEEN @AA" + i + index + " AND @AA" + i + (index + 1);
    '                                break;
    '                            default:
    '                                strSQL += "@AA" + (i + index);
    '                                break;
    '                        }
    '                        switch (info.FieldType.ToUpper())
    '                        {
    '                            case "NVARCHAR":
    '                                para.SqlDbType = SqlDbType.NVarChar;
    '                                break;
    '                            case "INTEGER":
    '                                para.SqlDbType = SqlDbType.Int;
    '                                break;
    '                            case "DECIMAL":
    '                                para.SqlDbType = SqlDbType.Decimal;
    '                                break;
    '                            case "DATETIME":
    '                                para.SqlDbType = SqlDbType.DateTime;
    '                                break;
    '                        }
    '                         listSqlParam.Add(para);
    '                        index++;
    '                        if (i < this.Where.Count - 1)
    '                        {
    '                            strSQL += " AND ";
    '                        }
    '                    }
    '                }
    '            }
    '            else
    '            {
    '                if ((this.Where != null) && (this.Where.Count > 0))
    '                {
    '                    strSQL += " WHERE ";
    '                    for (int i = 0; i <= this.Where.Count - 1; i++)
    '                    {
    '                        strSQL += this.Where[i];
    '                        if (i < this.Where.Count - 1)
    '                        {
    '                            strSQL += " AND ";
    '                        }
    '                    }
    '                }
    '            }

    '            if (this.OrderBy != "")
    '            {
    '                strSQL += " ORDER BY " + this.OrderBy;
    '            }
    '            if (this.GroupBy != "")
    '            {
    '                strSQL += " GROUP BY " + this.GroupBy;
    '            }
    '            if (this.HavingBy != "")
    '            {
    '                strSQL += " HAVING " + this.HavingBy;
    '            }
    '            provider.cmd.CommandText = strSQL;
    '            // tbl = provider.GetData(cmd)
    '            tbl = provider.GetData();
    '        }
    '        catch (Exception ex) { GlobalData.STRERROR = ex.Message; }
    '        finally {provider.Disconnect();}
    '}

    '    public void ExecuteQueryByStringSQL(ref DataTable tbl, string query)
    '    {
    '        GlobalData.STRERROR = String.Empty;
    '        // cmd.Connection = provider.Connection( GlobalData.STRERROR)
    '        provider.Connect();
    '        if (GlobalData.STRERROR != "") return;
    '        try
    '        {
    '            provider.cmd.CommandText = query;
    '            // tbl = provider.GetData(cmd)
    '            tbl = provider.GetData();
    '        }
    '        catch (Exception ex)
    '        {
    '            GlobalData.STRERROR = ex.Message;
    '        }
    '        finally { provider.Disconnect(); }
    '    }
End Class
