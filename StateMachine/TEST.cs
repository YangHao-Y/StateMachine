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

namespace StateMachine
{
    public partial class TEST : Form
    {
        public TEST()
        {
            InitializeComponent();
        }

        public bool ShouldQuit = false;

        private void NextMethod(StateMachine.ActionState action)
        {
            StateMachine._currentState = action;
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            StateMachine._currentState = MethodA;

            Task task = Task.Run(() => {

                while (!ShouldQuit)
                {
                    StateMachine.Run();
                    Thread.Sleep(100);
                }
            });

            await task;

            ShouldQuit = false;

            OutMsg("流程执行完成");
        }

        private void MethodA()
        {
            Thread.Sleep(1500);
            OutMsg("MethodA 执行完成");

            NextMethod(MethodB);
        }

        private void MethodB()
        {
            Thread.Sleep(1500);
            OutMsg("MethodB 执行完成");

            NextMethod(MethodC);
        }

        private void MethodC()
        {
            Thread.Sleep(1500);
            OutMsg("MethodC 执行完成");

            NextMethod(MethodD);
        }

        private void MethodD()
        {
            Thread.Sleep(1500);
            OutMsg("MethodD 执行完成");

            NextMethod(MethodE);
        }

        private void MethodE()
        {
            Thread.Sleep(1500);
            OutMsg("MethodE 执行完成");

            NextMethod(MethodF);
        }

        private void MethodF()
        {
            Thread.Sleep(1500);
            OutMsg("MethodF 执行完成");

            ShouldQuit = true;
        }

        private void OutMsg(string msg)
        {
            msg = System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss ") + "读取到：" + msg;
            richTextBox1.Invoke(new EventHandler(delegate
            {
                richTextBox1.SelectionStart = richTextBox1.Text.Length;
                richTextBox1.SelectionColor = Color.Black;
                richTextBox1.AppendText(msg + "\r\n");
                richTextBox1.ScrollToCaret();
            }));

        }

        private void button2_Click(object sender, EventArgs e)
        {
            ShouldQuit = true;
        }
    }
}
