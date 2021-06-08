using CudoIntellivixLib;
using System;
using System.Collections.Generic;
using System.Linq;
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
            if(cudoConnector == null)
            {
                CreateCudoConnector();
            }
            
            cudoConnector.Login(txtID.Text, txtPwd.Password);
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
