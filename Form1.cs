
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Ports;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;


namespace DerbyAppTimeProc
{
    public partial class Form1 : Form
    {
        /// <summary>
        /// Helper delagate
        /// </summary>
        /// <param name="text"></param>
        private delegate void SafeCallDelegate( string text);



        /// <summary>
        /// The serial port to read data from
        /// </summary>
        static System.IO.Ports.SerialPort _serialPort = null;

        /// <summary>
        /// Init Form
        /// </summary>
        public Form1()
        {
            InitializeComponent();

            // Open Serial Port
            OpenPort();

            // Read Data from Serial
            ReadDataAsync();
        }



        #region Serial


        /// <summary>
        /// Open serial port and start listening
        /// </summary>
        private void OpenPort()
        {
            try
            {
                if (_serialPort == null)
                    _serialPort = new SerialPort(Settings1.Default.ComPort, 9600, Parity.None, 8, StopBits.One);

                if (!_serialPort.IsOpen)
                    _serialPort.Open();

                Console.Write("Open...");
            }
            catch (Exception ex)
            {
                ClosePort();
                MessageBox.Show(ex.ToString());
            }
        }

        /// <summary>
        /// Close Serial Port
        /// </summary>
        private void ClosePort()
        {
            if (_serialPort == null) return;

            if (_serialPort.IsOpen)
                _serialPort.Close();

            _serialPort.Dispose();

            _serialPort = null;

            Console.WriteLine("Close");
        }

        /// <summary>
        /// Wait for data to come in from serial port and send  data to file
        /// </summary>
        /// <returns></returns>
        private async Task ReadDataAsync()
        {
            try
            {
                if (_serialPort != null)
                {
                    byte[] buffer = new byte[4096];
                    Task<int> readStringTask = _serialPort.BaseStream.ReadAsync(buffer, 0, 100);

                    if (!readStringTask.IsCompleted)
                        Console.WriteLine("Waiting...");

                    int bytesRead = await readStringTask;

                    string data = Encoding.ASCII.GetString(buffer, 0, bytesRead);
                    System.Threading.Thread.Sleep(100);
                    data += _serialPort.ReadLine();


                    // Display data on console:
                    Console.WriteLine(data);

                    // Display text
                    DisplayText(data);

                    // Send To Derby App:
                    SendTimeAndLaneToDerbyApp(data);

                    // Wait for next line from string  Start waiting for next serial data.
                    await ReadDataAsync();

                    // Send to file:
                    System.IO.File.AppendAllText("C:\\DerbyFiles\\DerbyTims.txt", data);
                    //System.IO.File.WriteAllText(, data);
                    //System.IO.File.WriteAllText(Properties.Settings.Default.WiteSerialDataToFileCopy, data);
                }
            }
            catch (Exception ex)
            {
                DisplayText("Error: " + ex.ToString());
            }
        }

        #endregion Serial

        #region Display

        /// <summary>
        /// Display text on screen
        /// </summary>
        /// <param name="newLine"></param>
        void DisplayText(string newLine)
        {
            if (txtStatus.InvokeRequired)
            {
                var d = new SafeCallDelegate(DisplayText);
                txtStatus.Invoke(d, new object[] { newLine });
            }

            // Append to text box:
            txtStatus.AppendText(DateTime.Now.ToString("G") + "   " + newLine + "\r\n\r\n");
            txtStatus.SelectionStart = txtStatus.TextLength;
            txtStatus.ScrollToCaret();

        }
        #endregion Display

        #region DerbyApp


        /// <summary>
        /// This will take passed in string unmodified from talking timer and send it to
        /// timer app current heat on track.
        /// </summary>
        /// <param name="laneAndTime"> Lane and time unmodified from talking timer serial string</param>
        public static void SendTimeAndLaneToDerbyApp(string laneAndTime)
        {


            Socket sock = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
            IPAddress serverAddr = IPAddress.Parse("127.0.0.1");
            IPEndPoint endPoint = new IPEndPoint(serverAddr, 41234);
            string text = laneAndTime;  // Time and Lane from talking timer
            byte[] send_buffer = Encoding.ASCII.GetBytes(text);

            sock.SendTo(send_buffer, endPoint);

            sock.Close();

        }

        #endregion DerbyApp
    }
}
