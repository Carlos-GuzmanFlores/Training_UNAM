#region Using directives
using System;
using UAManagedCore;
using OpcUa = UAManagedCore.OpcUa;
using FTOptix.UI;
using FTOptix.DataLogger;
using FTOptix.HMIProject;
using FTOptix.WebUI;
using FTOptix.NativeUI;
using FTOptix.Alarm;
using FTOptix.EventLogger;
using FTOptix.SQLiteStore;
using FTOptix.Store;
using FTOptix.ODBCStore;
using FTOptix.Retentivity;
using FTOptix.CoreBase;
using FTOptix.NetLogic;
using FTOptix.SerialPort;
using FTOptix.Core;
using FTOptix.AuditSigning;
using FTOptix.Report;
using System.Runtime.CompilerServices;
using FTOptix.OPCUAClient;

#endregion

public class RuntimeNetLogic1 : BaseNetLogic
{
    private Store myStore;
    private Table myTable;
    private object[,] resultSet;
    private string[] header;

    public override void Start()
    {
        // Insert code to be executed when the user-defined logic is started
        myStore = Project.Current.Get<Store>("DataStores/EmbeddedDatabase2");
        myTable = myStore.Tables.Get<Table>("Table1");

    }
    public override void Stop()
    {
        // Insert code to be executed when the user-defined logic is stopped
    }
    [ExportMethod]
    public void Insert(string Lot, string Prod, uint Quantity)
    {
        object[,] rawValues= new object[1,3];
        rawValues[0,0] = Lot;
        rawValues[0,1] = Prod;
        rawValues[0,2] = Quantity;
        string[] columns = new string[3] { "Lot", "Product", "Quantity" };
        myTable.Insert(columns, rawValues);


    }


   
}
