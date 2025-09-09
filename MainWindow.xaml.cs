using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using TestCellManager.SystemTCM.Exec;
using TestCellManager.SystemTCM.MessageHandler;

namespace TestCellManager
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            TCMSystem.m_msgHandler.AssertPostMessage(MESSAGEID.TM_SYS_INITILIZE, IntPtr.Zero, IntPtr.Zero);
            //TCMSystem.m_msgHandler.OnInitializeShutdown();
        }

        private void btnInitialize_Click(object sender, RoutedEventArgs e)
        {
            TCMSystem.m_msgHandler.AssertPostMessage(MESSAGEID.TM_SYS_INITILIZE, IntPtr.Zero, IntPtr.Zero);
        }

        private void btnStartSvc_Click(object sender, RoutedEventArgs e)
        {
            TCMSystem.m_msgHandler.AssertPostMessage(MESSAGEID.TM_SYS_START_SVC, IntPtr.Zero, IntPtr.Zero);
        }

        private void btnStopSvc_Click(object sender, RoutedEventArgs e)
        {
            TCMSystem.m_msgHandler.AssertPostMessage(MESSAGEID.TM_SYS_STOP_SVC, IntPtr.Zero, IntPtr.Zero);
        }

        private void btnSHowDiag_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var view = TCMSystem.m_tcm_exec.m_tester_event_interface.View;
                var view1 = TCMSystem.m_tcm_exec.m_prober_interface.View;
                if (view == null)
                {
                    MessageBox.Show("View is null!");
                    return;
                }

                // Clear existing children
                pnl.Children.Clear();
                pnlProber.Children.Clear();

                // Add the view
                pnl.Children.Add(view);
                pnlProber.Children.Add(view1);

                // Test logging a message
                view.LogInboundMessage("Dialog shown - test message");
                view1.LogInboundMessage("Dialog shown - test message");


            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error showing dialog: {ex.Message}");
            }
        }

        ~MainWindow()
        {
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            //TCMSystem.m_msgHandler.AssertPostMessage(MessageID.TM_SYS_CLOSING, IntPtr.Zero, IntPtr.Zero);
            Application.Current.Shutdown(); 
        }

        private void btnLotSet_Click(object sender, RoutedEventArgs e)
        {
            LotSetType lotSetType = new LotSetType(MESSAGEDATATYPE.OUTBOUND)
            {
                LotID = "LOT12345"
            };

            IntPtr lotSetPtr = ToIntPtr(lotSetType);
            TCMSystem.m_msgHandler.AssertPostMessage(MESSAGEID.TR_LOT_SET, lotSetPtr, IntPtr.Zero);
        }

        public static IntPtr ToIntPtr(object obj)
        {
            // Serialize object to JSON
            string json = System.Text.Json.JsonSerializer.Serialize(obj);
            byte[] bytes = System.Text.Encoding.UTF8.GetBytes(json);

            // Allocate unmanaged memory
            IntPtr ptr = Marshal.AllocHGlobal(bytes.Length + 1); // +1 for null terminator
            Marshal.Copy(bytes, 0, ptr, bytes.Length);
            Marshal.WriteByte(ptr, bytes.Length, 0); // null terminator

            return ptr;
        }
    }
}