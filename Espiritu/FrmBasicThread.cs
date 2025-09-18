using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Espiritu
{
    public partial class FrmBasicThread : Form
    {
        public FrmBasicThread()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            label1.Text = "        -End of Thread-"; 
       
            Thread ThreadA = new Thread(new ThreadStart(MyThreadClass.Thread1));
            Thread ThreadB = new Thread(new ThreadStart(MyThreadClass.Thread1));

            ThreadA.Name = "Thread A";
            ThreadB.Name = "Thread B";

            Console.WriteLine("-Before starting thread-");

          
            ThreadA.Start();
            ThreadB.Start();

            
            ThreadA.Join();
            ThreadB.Join();

            Console.WriteLine("-End of Thread-");
        }
    }
}
