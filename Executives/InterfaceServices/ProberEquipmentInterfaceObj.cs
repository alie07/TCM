using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TCMProberDriver;
using TestCellManager.Views;

namespace TestCellManager.SystemTCM.Exec
{
    class ProberDriverInterface : ITCMSystemCallbacks
    {
        CTCMProberDriver m_tcm_driver_dll;
        public ProberDriverInterface()
        {

            m_tcm_driver_dll = new CTCMProberDriver(this);
        }



        public bool on_driver_rcvd(string strMssg)
        {
            return true;
        }
        public bool on_wafer_begin(string msg)
        {
            return true;
        }

    }
   

    public class ProberEquipmentInterfaceObj : TCMComponentClass
    {
        ProberDriverInterface m_tcm_driver_dll;

        public ProberEquipmentInterfaceObj() : base(OBJECTNAME.PROBER_EQUIPMENT_INTERFACE.ToString())
        {
            m_tcm_driver_dll = new ProberDriverInterface();
            OnRegisterMessage(OBJECTNAME.PROBER_EQUIPMENT_INTERFACE, MESSAGEID.TM_SYS_INITILIZE, args => OnInitialize());
            OnRegisterMessage(OBJECTNAME.PROBER_EQUIPMENT_INTERFACE, MESSAGEID.TM_SYS_START_SVC, args => OnStartService());
            OnRegisterMessage(OBJECTNAME.PROBER_EQUIPMENT_INTERFACE, MESSAGEID.TM_SYS_STOP_SVC, args => OnStopService());
            InitializeView();
        }
        //================================================================================
        //                              DERIVED FUNCTIONS
        //--------------------------------------------------------------------------------
        #region <Derived Functions>
        protected override nint WindowProc(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            bool isHandled = true;
            foreach (var item in m_mssg_id)
            {
                if ((int)item.Key == msg)
                {
                    Execute(item.Value);
                }
            }
            return base.WindowProc(hWnd, msg, wParam, lParam, ref isHandled);
        }

        protected override void OnInitialize()
        {
            _view?.LogInboundMessage("OnInitialize called");
            base.OnInitialize();
        }
        protected override void OnStartService()
        {
            _view?.LogInboundMessage("OnStartService called");
            //start_service_polling();
            base.OnStartService();
        }
        protected override void OnStopService()
        {
            _view?.LogInboundMessage("OnStopService called");
            //stop_service_polling();
            base.OnStopService();
        }

        #endregion
        //================================================================================
        //                              PRIVATE FUNCTIONS
        //--------------------------------------------------------------------------------
        #region <Private Functions>
        private void get_prober_list()
        {

        }

        //private bool connect_to_gpib()// argument must include the gpib settings for connection (primary address, secondary address, eos, timeout, etc)
        //{
        //    return m_tcm_driver_dll.connect_to_gpib();
        //}

        //private bool connect_to_tcp()// argument must include the tcp settings for connection (ip address, port, etc)
        //{
        //    return m_tcm_driver_dll.connect_to_tcp();
        //}
        //private bool disconnect()// argument must include the tcp settings for connection (ip address, port, etc)
        //{
        //    return m_tcm_driver_dll.disconnect();
        //}
        //private bool start_service_polling()
        //{
        //    return m_tcm_driver_dll.start_service_polling();
        //}
        //private void stop_service_polling()
        //{
        //    m_tcm_driver_dll.stop_service_polling();
        //}
        #endregion
        //================================================================================
        //                              PUBLIC FUNCTIONS
        //--------------------------------------------------------------------------------
        #region <Public Functions>

        #endregion
        //================================================================================
        //                              DRIVER DLL
        //--------------------------------------------------------------------------------
        #region <Public Functions>

        public bool on_driver_rcvd(string strMssg)
        {
            _view?.LogInboundMessage($"{ClassName}: [RCV FROM DRIVER | ON DRIVER RCV] {strMssg}.");
            Debug.WriteLine($"{ClassName}: [RCV FROM DRIVER | ON DRIVER RCV] {strMssg}.");
            return true;
        }
        public bool on_wafer_begin(string msg)
        {
            _view?.LogInboundMessage($"{ClassName}: [RCV FROM DRIVER | ON DRIVER RCV] {msg}.");
            Debug.WriteLine($"{ClassName}: [RCV FROM DRIVER | ON WAFER BEGIN] {msg}.");
            return true;
        }
        #endregion



        //================================================================================
        //                              VIEW FUNCTIONS
        //--------------------------------------------------------------------------------
        #region <MODEL>
        private string m_mssg;
        public string MSSG
        {
            get => m_mssg;
            set
            {
                if (m_mssg != value)
                {
                    m_mssg = value;
                    OnPropertyChanged();

                    // Log message changes to the view
                    System.Windows.Application.Current?.Dispatcher.Invoke(() =>
                    {
                        _view?.LogOutboundMessage($"MSSG property changed to: {value}");
                    });
                }
            }
        }
        private ProberInterfaceView _view;
        public ProberInterfaceView View => _view;
        private void InitializeView()
        {
            try
            {
                Dispatcher.Invoke(() =>
                {
                    _view = new ProberInterfaceView();
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Failed to initialize view: {ex.Message}");
            }
        }


        // And update LogSafeMessage:
        public void LogSafeMessage(string message, bool isOutbound)
        {
            if (_view != null)
            {
                if (isOutbound)
                    _view.LogOutboundMessage(message);
                else
                    _view.LogInboundMessage(message);
            }
        }
        #endregion
    }
}
