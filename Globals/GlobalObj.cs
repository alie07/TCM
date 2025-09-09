using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestCellManager
{

    public enum OBJECTNAME
    {
        TCM_SYSTEM,
        TCM_EXEC,
        TCM_MESSAGE_OBJECT,
        TCM_ALARM_OBJECT,
        EAI_MODULE,
        TESTER_EVENT_INTERFACE,
        PROBER_EQUIPMENT_INTERFACE,
        TEST_DATA_RECORD_SVC,
        WAFER_MAP_DATA_SVC
    }

    public enum MESSAGEDATAOBJECT
    {
        //=============================
        // TEST PROGRAM LOADING MESSAGE
        //-----------------------------
        TETS_PGM_INFO,
        TESTER_PARAM,
        LOTSET_PARAM,
        TESTER_READY,
        //=============================
        // MESSAGE WAFER EVENTS
        //-----------------------------
        WAFER_BEGIN,
        WAFER_BEGIN_REPLY,
        WAFER_END,
        WAFER_END_REPLY,
        //=============================
        // MESSAGE BATCH EXEC EVENTS
        //-----------------------------
        BATCH_BEGIN,
        BATCH_BEGIN_REPLY,
        BATCH_END,
        BATCH_END_REPLY,
        PGM_EXIT,
        PGM_EXIT_REPLY,
        //=============================
        // TEST PROGRAM EXECUTION MESSAGE
        //-----------------------------
        TEST_BEGIN,
        TEST_COMPLETED,
        XFER_MAPCOD,
        NEXT_MAPCOD
    }

    public enum MESSAGEDATATYPE
    {
        INBOUND, OUTBOUND
    }

    public enum MESSAGEID
    {
        //=============================
        //  SYTEM MESSAGE
        //-----------------------------
        TM_SYS_CLOSING = 0xCCCD + 1,
        TM_SYS_MSGBOX,
        TM_SYS_MSGLOG,
        TM_SYS_ALARM,
        TM_SYS_TRACE,
        TM_SYS_INITILIZE,//<= [CONSIDERATION]THIS IS NOT DOCUMENTED, SHOULD WE ADD THIS??
        TM_SYS_START_SVC,
        TM_SYS_STOP_SVC,

        //=============================
        //  TESTER EQPT MESSAGE
        //-----------------------------
        TE_LOAD_TPGM,
        TE_TGPM_LOADED,
        TE_PGM_EXIT,
        TE_WAFER_BEGIN,
        TE_WAFER_END,
        TE_CASSETTE_END,
        TE_TEST_BEGIN,
        TE_TEST_COMPLETED,
        TE_TEST_MAPCOD,
        TE_EQPT_ONLINE,
        TE_EQPT_OFFLINE,
        TE_STOP_PROBER,
        TE_CLEAN_NEEDLE,

        //=============================
        //  LOT PRODUCTION RUN
        //-----------------------------
        TR_LOT_SET,
        TR_SMOM_SEND,
        TR_SMOM_RCVD,
        TR_LOT_END,
        TR_LOT_CLOSE,
        TR_YIELD_ALARM,
        TR_TFAIL_ALARM,
        TR_EQPT_DOWN
    }

    public enum ALARMTYPE
    {
        NOTIFICATION, EXCEPTION, FATAL
    }


}
