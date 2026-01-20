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
#endregion

public class DesignTimeNetLogic1 : BaseNetLogic
{
    [ExportMethod]
    public void Method1()
    {
      
        // Insert code to be executed by the method
        var myFolder = Project.Current.Get<Folder>("Model/Variables");
        if (myFolder != null)
        {
            myFolder.Delete();

        }
        myFolder = InformationModel.Make<Folder>("Variables");

        for (int i = 1; i <= 3; i++)
        {
            var myVar = InformationModel.MakeVariable("Variable" + i, OpcUa.DataTypes.UInt16);
            myFolder.Add(myVar);

        }
        Project.Current.Get("Model").Add(myFolder);

       


    
    }

    [ExportMethod]
    public void CreateMotorType()
    {
        var motorType = InformationModel.MakeObjectType("MotorType");
        var speed = InformationModel.MakeVariable("Speed", OpcUa.DataTypes.UInt16);
        var running = InformationModel.MakeVariable("Running", OpcUa.DataTypes.UInt16);
        motorType.Add(speed);
        motorType.Add(running);
        Project.Current.Get("Model").Add(motorType);

    }

    [ExportMethod]
    public void CreateMotorInstances()
    {
        var motorInstancesFolder = InformationModel.Make<Folder>("MotorInstances");
        for (int i = 1; i <= 3; i++)
        {
            var motorType = Project.Current.Get("Model/MotorType");
            var motorInstance =InformationModel.MakeObject("Motor" + i, motorType.NodeId);
            motorInstancesFolder.Add(motorInstance);
            

        }
        Project.Current.Get("Model").Add(motorInstancesFolder);

    }

}
