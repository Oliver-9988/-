using Modbus.Device;
using Sunny.UI;
using System;
using System.IO.Ports;
using System.Threading;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrayNotify;

namespace 欧姆龙温控表通讯程序
{
    public partial class Form1 : UIForm
    {
        private SerialPort serialPort;      //普通串口
        private Thread readThread; // 存储读取线程的引用
        private bool isReading = false; // 控制读取循环的状态
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                //创建串口对象
                serialPort = new SerialPort("COM4", 9600, Parity.Even, 8, StopBits.One);
                //串口对象启用DTR
                serialPort.DtrEnable = true;
                serialPort.Open();
                if (serialPort.IsOpen) this.label1.Text = "串口已打开";
                else this.label1.Text = "串口打开失败";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                this.label1.Text = "串口打开失败";
            }
        }
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            // 停止读取线程
            isReading = false;
            if (readThread != null && readThread.IsAlive)
            {
                readThread.Join(100); // 等待线程结束
            }

            //清空发送缓存
            serialPort.DiscardOutBuffer();
            //清空接收缓存
            serialPort.DiscardInBuffer();
            //关闭串口
            serialPort.Close();
            serialPort.Dispose();
        }

        private void btnContinnueRead_Click(object sender, EventArgs e)
        {
            if (this.label1.Text == "串口打开失败") return;
            {
                // 如果当前正在读取，点击按钮则停止读取
                if (isReading)
                {
                    isReading = false;
                    if (readThread != null && readThread.IsAlive)
                    {
                        readThread.Join(1000); // 等待线程结束，最多等待1秒
                    }
                    // 更改按钮文本为开始读取
                    btnContinnueRead.Text = "开始读取";
                    return;
                }
                // 开始新的读取任务
                isReading = true;
                readThread = new Thread(() =>
                {
                    try
                    {
                        // 创建ModbusSerialMaster的RTU对象
                        ModbusSerialMaster master = ModbusSerialMaster.CreateRtu(serialPort);
                        // 循环读取
                        while (isReading)
                        {
                            Thread.Sleep(50); // 每50ms读取一次数据
                            if (serialPort.IsOpen && isReading) // 检查串口是否打开且仍在读取状态
                            {
                                try
                                {
                                    // 读取指定地址的寄存器 温度当前值十六进制地址2000转换成十进制8192
                                    ushort[] data = master.ReadHoldingRegisters(slaveAddress: 1, startAddress: 8192, numberOfPoints: 1);
                                    if (data != null && data.Length > 0)
                                    {
                                        // 由于不能在非UI线程中更新UI控件，需要使用Invoke方法
                                        this.Invoke(new Action(() => txtReceive.Text = data[0].ToString()));
                                    }
                                }
                                catch (Exception ex)
                                {
                                    // 如果读取出现异常，也在UI线程中更新错误信息
                                    this.Invoke((MethodInvoker)delegate
                                    {
                                        txtReceive.Text = "读取错误: " + ex.Message;
                                    });
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        // 线程级别的异常处理
                        this.Invoke((MethodInvoker)delegate
                        {
                            txtReceive.Text = "线程错误: " + ex.Message;
                        });
                    }
                });
                // 设置线程为后台线程
                readThread.IsBackground = true;
                readThread.Start();
                // 更改按钮文本为停止读取
                btnContinnueRead.Text = "停止读取";
            }
        }
    }
}
