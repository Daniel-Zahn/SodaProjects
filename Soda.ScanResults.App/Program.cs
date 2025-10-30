using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using Newtonsoft.Json;
using Newtonsoft.Json.Schema;
using Newtonsoft.Json.Linq;
using System.Data;
using System.Data.SqlClient;



namespace Soda.ScanResults.App
{
    class Program
    {
        static void Main(string[] args)
        {
            string conDB = @"bla,bla,bla";
            string scan_results = "scan_results.json";
            string scan_resultssqlserver_xxx_xxx = "scan_resultssqlserver_xxx_xxx.json";
            string scan_resultssqlserver_xxx_xxxx = "scan_resultssqlserver_xxx_xxxx.json";

            string path = @"..\..\..\Files\";
            string doc = scan_resultssqlserver_xxx_xxxx;

            string filePath = Path.Combine(path, doc);

            string scanresultsText;

            using (StreamReader file = File.OpenText(filePath))
            {
                using (JsonTextReader reader = new JsonTextReader(file))
                {
                    JToken json = JToken.ReadFrom(reader);

                    scanresultsText = json.ToString();
                }
            }

            JObject scanResults = JObject.Parse(scanresultsText);

            JToken scanresult = scanResults["scan_result"];
            
            SodaScanResult sodaScan = scanresult.ToObject<SodaScanResult>();

            DataTable table = new DataTable("dbo.Monitoring");
            DataColumn column;
            DataRow row;

            column = new DataColumn("DataSource", typeof(string));
            table.Columns.Add(column);
            column = new DataColumn("DataTimestamp", typeof(DateTime));
            table.Columns.Add(column);
            column = new DataColumn("ScanStartTimestamp", typeof(DateTime));
            table.Columns.Add(column);
            column = new DataColumn("ScanEndTimestamp", typeof(DateTime));
            table.Columns.Add(column);
            column = new DataColumn("HasErrors", typeof(bool));
            table.Columns.Add(column);
            column = new DataColumn("HasWarnings", typeof(bool));
            table.Columns.Add(column);
            column = new DataColumn("HasFailure", typeof(bool));
            table.Columns.Add(column);
            column = new DataColumn("MetricName", typeof(string));
            table.Columns.Add(column);
            column = new DataColumn("TableName", typeof(string));
            table.Columns.Add(column);
            column = new DataColumn("ColumnName", typeof(string));
            table.Columns.Add(column);
            column = new DataColumn("Value", typeof(int));
            table.Columns.Add(column);
            column = new DataColumn("Outcome", typeof(string));
            table.Columns.Add(column);

            foreach (Check check in sodaScan.Checks)
            {
                row = table.NewRow();
                row["DataSource"] = check.DataSource;
                row["DataTimestamp"] = sodaScan.DataTimestamp;
                row["ScanStartTimestamp"] = sodaScan.ScanStartTimestamp;
                row["ScanEndTimestamp"] = sodaScan.ScanEndTimestamp;
                row["HasErrors"] = sodaScan.HasErrors;
                row["HasWarnings"] = sodaScan.HasWarnings;
                row["HasFailure"] = sodaScan.HasFailures;
                row["MetricName"] = check.Name;
                row["TableName"] = check.Table;
                row["ColumnName"] = check.Column;
                row["Value"] = check.Diagnostics.Value;
                row["Outcome"] = check.Outcome;
                table.Rows.Add(row);
            }

            DataSet dataSet = new DataSet();
            dataSet.Tables.Add(table);

            using (SqlConnection connection = new SqlConnection(conDB))
            {
                connection.Open();

                using (SqlBulkCopy bulkCopy = new SqlBulkCopy(conDB))
                {
                    bulkCopy.DestinationTableName = "dbo.Monitoring";

                    try
                    {
                        bulkCopy.WriteToServer(table);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                }
            }



            Console.WriteLine("Finish");
            Console.ReadLine();
        }

        #region CodeSnippets

        //IList<string> errorMessages;
        //JSchema schema;

        //bool isValid;



        //using (StreamReader file = File.OpenText(filePath))
        //{
        //    using (JsonTextReader reader = new JsonTextReader(file))
        //    {
        //        schema = JSchema.Load(reader);
        //    }
        //}


        //using (StreamReader file = File.OpenText(filePath))
        //{
        //    using (JsonTextReader reader = new JsonTextReader(file))
        //    {
        //        JToken json = JToken.ReadFrom(reader);

        //        isValid = json.IsValid(schema, out errorMessages);
        //    }
        //}

        //IList<Check> checkList = new List<Check>();

        //IList<JToken> checks = scanResults["scan_result"]["checks"].Children().ToList();
        //foreach (JToken result in checks)
        //{
        //    Check check = result.ToObject<Check>();
        //    checkList.Add(check);
        //}


        #endregion
    }
}
