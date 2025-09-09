using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using TestCellManager.SystemTCM.MessageHandler;
using TestCellManager.Views;

namespace TestCellManager.SystemTCM.Exec
{
    public class TesterEventInterfaceObj : TCMComponentClass
    {
        LotSetType m_tEvent_lot_set;
        WaferBeginType m_tEvent_wafer_begin;
        WaferEndType m_tEvent_wafer_end;
        CassetteEndType m_tEvent_cassette_end;
        TestBeginType m_tEvent_test_begin;
        TestCompletedType m_tEvent_test_completed;
        TestMapCodeType m_tEvent_test_map_code;
        TProgLoadedType m_tEvent_tprog_loaded;



        public TesterEventInterfaceObj() : base(OBJECTNAME.TESTER_EVENT_INTERFACE.ToString())
        {
            instance_mssg_obj();
            OnRegisterMessage(OBJECTNAME.TESTER_EVENT_INTERFACE, MESSAGEID.TM_SYS_INITILIZE, args => OnInitialize());
            OnRegisterMessage(OBJECTNAME.TESTER_EVENT_INTERFACE, MESSAGEID.TM_SYS_START_SVC, args => OnStartService());
            OnRegisterMessage(OBJECTNAME.TESTER_EVENT_INTERFACE, MESSAGEID.TM_SYS_STOP_SVC, args => OnStopService());
            OnRegisterMessage(OBJECTNAME.TESTER_EVENT_INTERFACE, MESSAGEID.TR_LOT_SET, args => lot_set((IntPtr)args[0], (IntPtr)args[0]));
            InitializeView();
        }
        //================================================================================
        //                              DERIVED FUNCTIONS
        //--------------------------------------------------------------------------------
        protected override IntPtr WindowProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            bool isHandled = true;
            foreach (var item in m_mssg_id)
            {
                if ((int)item.Key == msg)
                {
                    object[] args = new object[] { wParam, lParam };
                    Execute(item.Value, args);
                }
            }
            return base.WindowProc(hwnd, msg, wParam, lParam, ref isHandled);
        }

        protected override void OnInitialize()
        {
            _view?.LogInboundMessage("OnInitialize called");
            base.OnInitialize();
        }
        protected override void OnShutdown()
        {

            _view?.LogInboundMessage("OnInitialize called");
            base.OnShutdown();
        }
        protected override void OnStartService()
        {
            _view?.LogInboundMessage("OnStartService called");
            base.OnStartService();
        }
        protected override void OnStopService()
        {
            _view?.LogInboundMessage("OnStopService called");
            base.OnStopService();
        }


        //================================================================================
        //                              PRIVATE FUNCTIONS
        //--------------------------------------------------------------------------------
        private void instance_mssg_obj()
        {
            m_tEvent_lot_set = new LotSetType(MESSAGEDATATYPE.INBOUND);
            m_tEvent_wafer_begin = new WaferBeginType(MESSAGEDATATYPE.INBOUND);
            m_tEvent_wafer_end = new WaferEndType(MESSAGEDATATYPE.INBOUND);
            m_tEvent_cassette_end = new CassetteEndType(MESSAGEDATATYPE.INBOUND);
            m_tEvent_test_begin = new TestBeginType(MESSAGEDATATYPE.INBOUND);
            m_tEvent_test_completed = new TestCompletedType(MESSAGEDATATYPE.OUTBOUND);
            m_tEvent_test_map_code = new TestMapCodeType(MESSAGEDATATYPE.OUTBOUND);
            m_tEvent_tprog_loaded = new TProgLoadedType(MESSAGEDATATYPE.OUTBOUND);
        }

        private void lot_set(IntPtr wParam, IntPtr lParam)
        {
            m_tEvent_lot_set = Marshal.PtrToStructure<LotSetType>(wParam);
            _view?.LogInboundMessage($"[RCVD] : LOT SET { m_tEvent_lot_set.LotID }");
            Marshal.FreeHGlobal(wParam); 
        }
        //================================================================================
        //                              PUBLIC FUNCTIONS
        //--------------------------------------------------------------------------------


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
        #endregion


        private TesterEventInterfaceView _view;
        public TesterEventInterfaceView View => _view;
        private void InitializeView()
        {
            try
            {
                Dispatcher.Invoke(() =>
                {
                    _view = new TesterEventInterfaceView();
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

    }
}
