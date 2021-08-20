using CudoIntellivixLib;
using RestSharp;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace CudoIntellivixLibTester
{
    /// <summary>
    /// MainWindow.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class MainWindow : Window
    {
        CudoIntellivixConnector cudoConnector = null;

        public MainWindow()
        {
            InitializeComponent();
            //cudoConnector = new CudoIntellivixConnector("192.168.219.12", 7681);
        }
        
        private void CreateCudoConnector()
        {
            cudoConnector = new CudoIntellivixConnector(txtIP.Text, Convert.ToInt32(txtPort.Text));
            cudoConnector.Error += CudoConnector_Error;
            cudoConnector.MessageReceived += CudoConnector_MessageReceived;
            cudoConnector.Opened += CudoConnector_Opened;
            cudoConnector.Closed += CudoConnector_Closed;
        }

        private void DestroyCudoConnector()
        {
            if (cudoConnector == null)
                return;

            cudoConnector.Error -= CudoConnector_Error;
            cudoConnector.MessageReceived -= CudoConnector_MessageReceived;
            cudoConnector.Opened -= CudoConnector_Opened;
            cudoConnector.Closed -= CudoConnector_Closed;

            cudoConnector.Stop();
            cudoConnector = null;
        }


        private void CudoConnector_Closed(object sender, EventArgs e)
        {
            Dispatcher.Invoke(() => {
                txtStatus.Text = "Connect Closed !!";
            });
            
        }

        private void CudoConnector_Opened(object sender, EventArgs e)
        {
            Dispatcher.Invoke(() =>
            {
                txtStatus.Text = "Connection Open !!";
            });
        }

        private void CudoConnector_MessageReceived(object sender, string e)
        {
            Dispatcher.Invoke(() =>
            {
                txtStatus.Text = $"Connection Recv Message !! - [{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")}]";
                txtMsg.Text = e;
            });
        }

        private void CudoConnector_Error(object sender, Exception e)
        {
            Dispatcher.Invoke(() =>
            {
                txtStatus.Text = "Connection Error !!";
                txtMsg.Text = e.Message;
            });
        }


        private void BtnConnect_Click(object sender, RoutedEventArgs e)
        {
            
            /**/
            String callUrl = "http://192.168.219.12:7681/users/login";

            var body = @"{
" + "\n" +
@"  ""id"": ""intellivix"",
" + "\n" +
@"  ""pw"": ""********""
" + "\n" +
@"}";

            string strSendData = "POST /users/login HTTP/1.1\r\n";
            strSendData += "Content-Type: application/json\r\n";
            //strSendData += "Host: 192.168.219.12:7681\r\n";
            strSendData += $"Content-Length: {body.Length}\r\n";
            strSendData += "\r\n";
            strSendData += body;

            TcpClient tc = new TcpClient("192.168.219.12", 7681);
            //TcpClient tc = new TcpClient("localhost", 7000);

            byte[] buff = Encoding.ASCII.GetBytes(strSendData);

            // (2) NetworkStream을 얻어옴 
            NetworkStream stream = tc.GetStream();

            // (3) 스트림에 바이트 데이타 전송
            stream.Write(buff, 0, buff.Length);

            // (4) 스트림으로부터 바이트 데이타 읽기
            byte[] outbuf = new byte[4096];
            int nbytes = stream.Read(outbuf, 0, outbuf.Length);
            string header = Encoding.ASCII.GetString(outbuf, 0, nbytes);

            if(header.Contains("HTTP/1.1 200 OK"))
            {
                nbytes = stream.Read(outbuf, 0, outbuf.Length);
                string output = Encoding.Default.GetString(outbuf, 0, nbytes);

                Console.WriteLine($"{nbytes} bytes: {output}");
            }

            // (5) 스트림과 TcpClient 객체 닫기
            stream.Close();
            tc.Close();
            
            /**/
            /*
            string url = "http://192.168.219.12:7681/users/login";
            string url1 = "http://192.168.219.12:7681/";

            string data = "{ \"id\": \"intellivix\", \"pw\" : \"********\" }";
            try
            {
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url1);
                request.Method = "HEAD";
                request.Timeout = 10000;
                HttpWebResponse resp1 = (HttpWebResponse)request.GetResponse();
                resp1.Close();
            }
            catch (Exception ex)
            {
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                request.Method = "POST";
                request.ContentType = "application/json";
                request.AllowWriteStreamBuffering = false;
                //request.SendChunked = false;

                // POST할 데이타를 Request Stream에 쓴다
                byte[] bytes = Encoding.ASCII.GetBytes(data);
                request.ContentLength = bytes.Length; // 바이트수 지정

                using (Stream reqStream = request.GetRequestStream())
                {
                    reqStream.Write(bytes, 0, bytes.Length);
                    reqStream.Flush();
                }

                // Response 처리
                string responseText = string.Empty;
                using (WebResponse resp = request.GetResponse())
                {
                    Stream respStream = resp.GetResponseStream();
                    using (StreamReader sr = new StreamReader(respStream))
                    {
                        responseText = sr.ReadToEnd();
                    }
                }

                Console.WriteLine(responseText);
            }
            /**/

            /*
            if (cudoConnector == null)
            {
                CreateCudoConnector();
            }

            cudoConnector.Login(txtID.Text, txtPwd.Password);
            /**/
        }

        private void BtnKeepAlive_Click(object sender, RoutedEventArgs e)
        {
            if (cudoConnector == null)
            {
                MessageBox.Show("먼저 접속을 진행해 주세요");
                return;
            }

            cudoConnector.SendKeepAliveMessage();
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            if (cudoConnector == null)
            {
                MessageBox.Show("먼저 접속을 진행해 주세요");
                return;
            }

            cudoConnector.Logout();

        }

        private void BtnGetChannelInfo_Click(object sender, RoutedEventArgs e)
        {
            if (cudoConnector == null)
            {
                MessageBox.Show("먼저 접속을 진행해 주세요");
                return;
            }

            cudoConnector.GetChannelInfo();
        }

        private void BtnWebConnect_Click(object sender, RoutedEventArgs e)
        {
            if (cudoConnector == null)
            {
                MessageBox.Show("먼저 접속을 진행해 주세요");
                return;
            }

            cudoConnector.ConnectWebSocket();
        }


        private void BtnStart_Click(object sender, RoutedEventArgs e)
        {
            if (cudoConnector == null)
            {
                CreateCudoConnector();
            }

            cudoConnector.Start(txtID.Text, txtPwd.Password);
        }

        private void BtnStop_Click(object sender, RoutedEventArgs e)
        {
            DestroyCudoConnector();
        }
    }
}
