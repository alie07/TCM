using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace TestCellManager.SystemTCM.MessageHandler
{
    public class MessageObjectBase
    {
        MESSAGEID m_mssg_id;
        string m_mssg_data_payload;


        public MessageObjectBase(MESSAGEID eMssgID) 
        {
            m_mssg_id = eMssgID;
        }
    }

    public class LotSetType : MessageObjectBase
    {
        MESSAGEDATATYPE m_mssg_data_type;
        public LotSetType(MESSAGEDATATYPE mssg_data_type) : base(MESSAGEID.TR_LOT_SET)
        {
            m_mssg_data_type = mssg_data_type;
        }
        public string LotID { get; set; }
    }

    public class WaferBeginType : MessageObjectBase
    {
        MESSAGEDATATYPE m_mssg_data_type;
        public WaferBeginType(MESSAGEDATATYPE mssg_data_type) : base(MESSAGEID.TE_WAFER_BEGIN)
        {
            m_mssg_data_type = mssg_data_type;
        }
    }

    public class WaferEndType : MessageObjectBase
    {
        MESSAGEDATATYPE m_mssg_data_type;
        public WaferEndType(MESSAGEDATATYPE mssg_data_type) : base(MESSAGEID.TE_WAFER_END)
        {
            m_mssg_data_type = mssg_data_type;
        }
    }

    public class CassetteEndType : MessageObjectBase
    {
        MESSAGEDATATYPE m_mssg_data_type;
        public CassetteEndType(MESSAGEDATATYPE mssg_data_type) : base(MESSAGEID.TE_CASSETTE_END)
        {
            m_mssg_data_type = mssg_data_type;
        }
    }

    public class TestBeginType : MessageObjectBase
    {
        MESSAGEDATATYPE m_mssg_data_type;
        public TestBeginType(MESSAGEDATATYPE mssg_data_type) : base(MESSAGEID.TE_TEST_BEGIN)
        {
            m_mssg_data_type = mssg_data_type;
        }
    }

    public class TestCompletedType : MessageObjectBase
    {
        MESSAGEDATATYPE m_mssg_data_type;
        public TestCompletedType(MESSAGEDATATYPE mssg_data_type) : base(MESSAGEID.TE_TEST_COMPLETED)
        {
            m_mssg_data_type = mssg_data_type;
        }
    }

    public class TestMapCodeType : MessageObjectBase
    {
        MESSAGEDATATYPE m_mssg_data_type;
        public TestMapCodeType(MESSAGEDATATYPE mssg_data_type) : base(MESSAGEID.TE_TEST_MAPCOD)
        {
            m_mssg_data_type = mssg_data_type;
        }
    }

    public class TProgLoadedType : MessageObjectBase
    {
        MESSAGEDATATYPE m_mssg_data_type;
        public TProgLoadedType(MESSAGEDATATYPE mssg_data_type) : base(MESSAGEID.TE_TGPM_LOADED)
        {
            m_mssg_data_type = mssg_data_type;
        }
    }







}
