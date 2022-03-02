using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dabit
{
    public class DabitMaker
    {
        public DabitMaker()
        {

        }

        #region // 전광판 데이터

        public class LED_Data
        {
            #region // 전송 데이터

            #region // 프로토콜 시작, 종료 코드
            byte DLE = 0x10;
            byte STX = 0x02;
            byte ETX = 0x03;
            #endregion

            byte DST = 0x00; // 싱글 모드

            //byte LEN = 0x00; // 데이터 길이 (CMD + DATA)
            //byte CMD = 0x00; // 커맨드


            #region // 표시 속성

            public Message_Type message_type = Message_Type.Real_Time;
            public Section_No section_no = Section_No.Standard_Screen;
            public Display_Control display_control = Display_Control.Loop_ON;
            public Display_Method display_method = Display_Method.Clear;
            public Text_Code text_code = Text_Code.Standard;
            public Font_Size font_size = Font_Size.Size_32;
            public Display_Effect entry_effect = Display_Effect.Shift_Left;
            public Display_Effect exit_effect = Display_Effect.Shift_Left;
            byte spare = 0x00;
            public Effect_Speed effect_speed = Effect_Speed.SPD_20;
            public Stay_Time stay_time = Stay_Time.Time_8;

            byte X_Start = 0x00;
            byte Y_Start = 0x00;
            byte X_End = 0x00;
            byte Y_End = 0x00;

            byte Background_Picture = 0x00;

            #endregion

            #endregion

            #region // 입력 정보

            //string text = "";
            //string fg = "";
            //string bg = "";
            //int cmd;

            #endregion

            //public LED_Data(string ip, int port, string cmd, string text, string fg, string bg, Client_Message Standard_Message)
            //{
            //    this.ip = ip;
            //    this.port = port;
            //    this.cmd = 0;   /// 정하지 않음
            //    this.text = text;
            //    this.fg = fg;
            //    this.bg = bg;
            //    this.Standard_Message = Standard_Message;
            //}

            //public LED_Data(string ip, int port, Client_Message Standard_Message)
            //{
            //    this.ip = ip;
            //    this.port = port;
            //    this.Standard_Message = Standard_Message;
            //}


            public void Send(string text, string fg, string bg)
            {
                byte[] Text = Encoding.Default.GetBytes(text);
                byte[] Text_Color = Get_Text_Color(text, fg, bg);

                byte[] Send_Data = new byte[22 + Text_Color.Length + Text.Length + 2];
                // (DLE + STX + DST + LEN + CMD + 표시 속성) + ( 문구 생상 + 문구) + (DLE + ETX)
                Array.Clear(Send_Data, 0, Send_Data.Length);

                Send_Data[0] = DLE;
                Send_Data[1] = STX;
                Send_Data[2] = DST;

                byte[] Length = BitConverter.GetBytes(17 + Text.Length + Text_Color.Length); // CMD + DATA
                Send_Data[3] = Length[1];
                Send_Data[4] = Length[0]; // 빅엔디언

                Send_Data[5] = (byte)Command_List.Show_Message;

                // 표시속성
                Send_Data[6] = (byte)message_type;
                Send_Data[7] = (byte)section_no;
                Send_Data[8] = (byte)display_control;
                Send_Data[9] = (byte)display_method;
                Send_Data[10] = (byte)text_code;
                Send_Data[11] = (byte)font_size;
                Send_Data[12] = (byte)entry_effect;
                Send_Data[13] = (byte)exit_effect;
                Send_Data[14] = (byte)spare;
                Send_Data[15] = (byte)effect_speed;
                Send_Data[16] = (byte)stay_time;
                Send_Data[17] = (byte)X_Start;
                Send_Data[18] = (byte)Y_Start;
                Send_Data[19] = (byte)X_End;
                Send_Data[20] = (byte)Y_End;
                Send_Data[21] = (byte)Background_Picture;

                // 문자 색상
                Array.Copy(Text_Color, 0, Send_Data, 22, Text_Color.Length);
                Array.Copy(Text, 0, Send_Data, 22 + Text_Color.Length, Text.Length);

                Send_Data[Send_Data.Length - 2] = DLE;
                Send_Data[Send_Data.Length - 1] = ETX;


            }

            public void Send_Room_Num(int room_num)
            {
                byte[] Send_Data = new byte[9];

                Send_Data[0] = DLE;
                Send_Data[1] = STX;
                Send_Data[2] = DST;

                Send_Data[3] = 0;
                Send_Data[4] = 2;
                Send_Data[5] = 0x4C;
                Send_Data[6] = (byte)room_num;

                Send_Data[Send_Data.Length - 2] = DLE;
                Send_Data[Send_Data.Length - 1] = ETX;


            }

            public void Set_Brightness(LED_Brightness data)
            {
                byte[] Send_Data = new byte[9];

                Send_Data[0] = DLE;
                Send_Data[1] = STX;
                Send_Data[2] = DST;

                Send_Data[3] = 0;
                Send_Data[4] = 2;
                Send_Data[5] = 0x44;
                Send_Data[6] = (byte)data;

                Send_Data[Send_Data.Length - 2] = DLE;
                Send_Data[Send_Data.Length - 1] = ETX;


            }

            #region // 색 바이트 배열

            private byte[] Get_Text_Color(string text, string fg, string bg)
            {
                byte[] Text_Color = new byte[Encoding.Default.GetBytes(text).Length];

                int color_index = 0;
                for (int i = 0; i < text.Length; i++)
                {
                    if (IsKorean(text[i]))
                    {
                        Text_Color[color_index] = Get_Color(fg[i], bg[i]);
                        color_index++;
                        Text_Color[color_index] = 0x00;
                    }
                    else
                    {
                        Text_Color[color_index] = Get_Color(fg[i], bg[i]);
                    }

                    color_index++;
                }

                return Text_Color;
            }

            private bool IsKorean(char ch)
            {
                if ((0xAC00 <= ch && ch <= 0xD7A3) || (0x3131 <= ch && ch <= 0x318E))
                    return true;
                else
                    return false;
            }

            public enum LED_Color // 다빛
            {
                Black = 0x00,
                White = 0x07,
                Red = 0x01,
                Green = 0x02,
                Yellow = 0x03,
                Blue = 0x04,
            }

            private byte Get_Color(char fg, char bg)
            {
                byte fg_value = 0;
                if (fg == 'B')
                    fg_value = (byte)LED_Color.Black;
                else if (fg == 'W')
                    fg_value = (byte)LED_Color.White;
                else if (fg == 'r')
                    fg_value = (byte)LED_Color.Red;
                else if (fg == 'g')
                    fg_value = (byte)LED_Color.Green;
                else if (fg == 'b')
                    fg_value = (byte)LED_Color.Blue;
                else if (fg == 'y')
                    fg_value = (byte)LED_Color.Yellow;
                else
                    fg_value = (byte)LED_Color.Red;

                byte bg_value = 0;
                if (bg == 'B')
                    bg_value = (byte)LED_Color.Black;
                else if (bg == 'W')
                    bg_value = (byte)LED_Color.White;
                else if (bg == 'r')
                    bg_value = (byte)LED_Color.Red;
                else if (bg == 'g')
                    bg_value = (byte)LED_Color.Green;
                else if (bg == 'b')
                    bg_value = (byte)LED_Color.Blue;
                else if (bg == 'y')
                    bg_value = (byte)LED_Color.Yellow;
                else
                    bg_value = (byte)LED_Color.Black;


                byte value = (byte)(fg_value | bg_value << 4);

                return value;
            }


            #endregion
        }

        #region [설정 변경]

        public enum LED_Brightness
        {
            Brightness_25 = 0x19,
            Brightness_50 = 0x32,
            Brightness_75 = 0x4b,
            Brightness_100 = 0x64,
        }

        #endregion

        #region // 표시 속성

        #region // 명령 형식

        public enum Command_List
        {
            Show_Message = 0x94,
        }

        #endregion

        #region // 문구형식

        public enum Message_Type
        {
            Real_Time = 0x00,
            Page_1 = 0x01,
            Page_2 = 0x02,
            Page_3 = 0x03,
            Page_4 = 0x04,
            Page_5 = 0x05,
            Page_6 = 0x06,
            Page_7 = 0x07,
            Page_8 = 0x08,
            Page_9 = 0x09,
            Page_10 = 0x0A,
        }

        #endregion

        #region // 색션 번호

        public enum Section_No
        {
            Standard_Screen = 0x00,
            No1_Screen = 0x01,
            No2_Screen = 0x02,
            No3_Screen = 0x03,
        }

        #endregion

        #region // 표시제어

        public enum Display_Control
        {
            Loop_OFF = 0x00, // 반복안함
            Loop_ON = 0x63, // 무한 반복
            Loop_1 = 0x01,
            Loop_2 = 0x02,
            Loop_3 = 0x03,
            Loop_4 = 0x04,
            Loop_5 = 0x05,

        }

        #endregion

        #region // 표시방법

        public enum Display_Method
        {
            Normal = 0x00, // 현재 문구 표시 종료 후 표시
            Clear = 0x01, // 현재 문구 표시 중단 후 표시
        }

        #endregion

        #region // 문자 코드

        public enum Text_Code
        {
            Standard = 0x00, // ASCII 문자, 한글
            Unicode = 0x01, // 중국어, 일본어, 아랍어
        }

        #endregion

        #region // 폰트 크기

        public enum Font_Size
        {
            Size_12 = 0x01,
            Size_16 = 0x03,
            Size_20 = 0x04,
            Size_24 = 0x05,
            Size_28 = 0x06,
            Size_32 = 0x07,
        }



        #endregion

        #region // 입장, 퇴장 효과

        public enum Display_Effect
        {
            None = 0x01,
            #region // 정지 효과
            //Stop_None = 0x01,
            //Stop_BrightOn = 0x02, // 텍스트가 점차 밝아진다.
            //Stop_BrightOff = 0x03, // 텍스트가 점차 어두워진다.
            #endregion

            #region // 이동하기
            Shift_Left = 0x06, // 왼쪽
            //Shift_Right = 0x07, // 오른쪽
            Shift_Up = 0x08, // 위쪽
            Shift_Down = 0x09, // 아래쪽
            #endregion
        }

        #endregion

        #region // 효과속도

        public enum Effect_Speed
        {
            SPD_0 = 0x00,
            SPD_10 = 0x0A,
            SPD_20 = 0x14,
            SPD_30 = 0x1E,
            SPD_50 = 0x32,
            SPD_70 = 0x46,
            SPD_100 = 0x64,
        }

        #endregion

        #region // 유지시간

        public enum Stay_Time
        {
            Time_0 = 0x00,
            Time_2 = 0x02,
            Time_4 = 0x04,
            Time_8 = 0x08,
            Time_10 = 0x0A,
            Time_15 = 0x0F,
            Time_20 = 0x14,
            Time_2M = 0x78,
            Time_5M = 0xF2,
            Time_10M = 0xF3,
        }

        #endregion

        #endregion

        #region // 속성 값 가져오기

        public Message_Type Get_Message_Type(int Index)
        {
            Message_Type value = Message_Type.Page_1;

            switch (Index)
            {
                case 0:
                    {
                        value = Message_Type.Page_1;
                        break;
                    }
                case 1:
                    {
                        value = Message_Type.Page_2;
                        break;
                    }
                case 2:
                    {
                        value = Message_Type.Page_3;
                        break;
                    }
                case 3:
                    {
                        value = Message_Type.Page_4;
                        break;
                    }
                case 4:
                    {
                        value = Message_Type.Page_5;
                        break;
                    }
                case 5:
                    {
                        value = Message_Type.Page_6;
                        break;
                    }
                case 6:
                    {
                        value = Message_Type.Page_7;
                        break;
                    }
                case 7:
                    {
                        value = Message_Type.Page_8;
                        break;
                    }
                case 8:
                    {
                        value = Message_Type.Page_9;
                        break;
                    }
                case 9:
                    {
                        value = Message_Type.Page_10;
                        break;
                    }
            }

            return value;
        }

        public Font_Size Get_Font_Size(int Index)
        {
            Font_Size value = Font_Size.Size_12;

            switch (Index)
            {
                case 0:
                    {
                        value = Font_Size.Size_12;
                        break;
                    }
                case 1:
                    {
                        value = Font_Size.Size_16;
                        break;
                    }
                case 2:
                    {
                        value = Font_Size.Size_20;
                        break;
                    }
                case 3:
                    {
                        value = Font_Size.Size_24;
                        break;
                    }
                case 4:
                    {
                        value = Font_Size.Size_28;
                        break;
                    }
                case 5:
                    {
                        value = Font_Size.Size_32;
                        break;
                    }
            }

            return value;
        }

        public Display_Effect Get_Display_Effect(int Index)
        {
            Display_Effect value = Display_Effect.None;

            switch (Index)
            {
                case 0:
                    {
                        value = Display_Effect.None;
                        break;
                    }
                case 1:
                    {
                        value = Display_Effect.Shift_Left;
                        break;
                    }
                case 2:
                    {
                        value = Display_Effect.Shift_Up;
                        break;
                    }
                case 3:
                    {
                        value = Display_Effect.Shift_Down;
                        break;
                    }
            }

            return value;
        }

        public Effect_Speed Get_Effect_Speed(int Index)
        {
            Effect_Speed value = Effect_Speed.SPD_0;

            switch (Index)
            {
                case 0:
                    {
                        value = Effect_Speed.SPD_0;
                        break;
                    }
                case 1:
                    {
                        value = Effect_Speed.SPD_10;
                        break;
                    }
                case 2:
                    {
                        value = Effect_Speed.SPD_20;
                        break;
                    }
                case 3:
                    {
                        value = Effect_Speed.SPD_30;
                        break;
                    }
                case 4:
                    {
                        value = Effect_Speed.SPD_50;
                        break;
                    }
                case 5:
                    {
                        value = Effect_Speed.SPD_70;
                        break;
                    }
                case 6:
                    {
                        value = Effect_Speed.SPD_100;
                        break;
                    }
            }

            return value;
        }

        public Stay_Time Get_Stay_Time(int Index)
        {
            Stay_Time value = Stay_Time.Time_0;

            switch (Index)
            {
                case 0:
                    {
                        value = Stay_Time.Time_0;
                        break;
                    }
                case 1:
                    {
                        value = Stay_Time.Time_2;
                        break;
                    }
                case 2:
                    {
                        value = Stay_Time.Time_4;
                        break;
                    }
                case 3:
                    {
                        value = Stay_Time.Time_8;
                        break;
                    }
                case 4:
                    {
                        value = Stay_Time.Time_10;
                        break;
                    }
                case 5:
                    {
                        value = Stay_Time.Time_15;
                        break;
                    }
                case 6:
                    {
                        value = Stay_Time.Time_20;
                        break;
                    }
                case 7:
                    {
                        value = Stay_Time.Time_2M;
                        break;
                    }
                case 8:
                    {
                        value = Stay_Time.Time_5M;
                        break;
                    }
                case 9:
                    {
                        value = Stay_Time.Time_10M;
                        break;
                    }
            }

            return value;
        }

        public Font_Size Get_Font_FromStr(string font_weight)
        {
            Font_Size value = Font_Size.Size_12;

            if (font_weight == "12")
            {
                value = Font_Size.Size_12;
            }
            else if (font_weight == "16")
            {
                value = Font_Size.Size_16;
            }
            else if (font_weight == "20")
            {
                value = Font_Size.Size_20;
            }
            else if (font_weight == "24")
            {
                value = Font_Size.Size_24;
            }
            else if (font_weight == "28")
            {
                value = Font_Size.Size_28;
            }
            else if (font_weight == "32")
            {
                value = Font_Size.Size_32;
            }

            return value;
        }

        #endregion

        static void StandardResponse(byte[] data)
        {


        }


        #endregion
    }
}
