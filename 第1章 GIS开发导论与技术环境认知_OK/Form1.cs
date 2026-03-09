using SuperMap.Data;
using SuperMap.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Demo
{
    public partial class Form1: Form
    {
        private Workspace workspace1;
        private MapControl mapControl1;
        public Form1()
        {
            InitializeComponent();

            mapControl1 = new MapControl();
            mapControl1.Dock = DockStyle.Fill;
            mapControl1.Location = new Point(0, 0);
            mapControl1.Name = "mapControl1";
            mapControl1.Action = SuperMap.UI.Action.Pan;//默认为Pan
            this.Controls.Add(mapControl1);

            workspace1 = new Workspace();
            mapControl1.Map.Workspace = workspace1;

            string fileName = @"C:\SuperMap\supermap-iobjectsdotnet-11.3.0-all\SampleData\World\World.smwu";
            WorkspaceConnectionInfo workspaceConnectionInfo1 = new WorkspaceConnectionInfo(fileName);
            workspace1.Open(workspaceConnectionInfo1);

            mapControl1.Map.Open("世界地图");
        }
    }
}
