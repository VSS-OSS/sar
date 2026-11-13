namespace SAR.LibraryMessage
{
    public partial class Message
    {
        private string GetMessage(Enum enumBC)
        {
            string message = "";
            if (Language == LanguageEnum.Vietnamese)
            {
                switch (enumBC)
                {
                    case Enum.Common__ThieuThongTinBatBuoc: message = MessageViResource.Common__ThieuThongTinBatBuoc; break;
                    case Enum.Common__MaDaTonTaiTrenHeThong: message = MessageViResource.Common__MaDaTonTaiTrenHeThong; break;
                    case Enum.Common__DuLieuDangBiKhoa: message = MessageViResource.Common__DuLieuDangBiKhoa; break;
                    case Enum.Common__LoiCauHinhHeThong: message = MessageViResource.Common__LoiCauHinhHeThong; break;
                    case Enum.SdaGroup_ChaMoiCuaDonViKhongDuocLaConHienTai: message = MessageViResource.SdaGroup_ChaMoiCuaDonViKhongDuocLaConHienTai; break;
                    case Enum.SarReportType_BaoCaoChuaCoDuLieuThietLap: message = MessageViResource.SarReportType_BaoCaoChuaCoDuLieuThietLap; break;
                    case Enum.SarReportType_NguoiDungChuaCoDuLieuThietLap: message = MessageViResource.SarReportType_NguoiDungChuaCoDuLieuThietLap; break;
                    case Enum.SarReportType_DAOMakeFromStoreRunScriptThatBai: message = MessageViResource.SarReportType_DAOMakeFromStoreRunScriptThatBai; break;
                    case Enum.SarReportType_MaBaoCaoKhongChinhXac: message = MessageViResource.SarReportType_MaBaoCaoKhongChinhXac; break;
                    case Enum.SarReportTemplate_KhongTaoDuocMauBaoCao: message = MessageViResource.SarReportTemplate_KhongTaoDuocMauBaoCao; break;
                    case Enum.SarReportType_CapNhatBaoCaoThatBai: message = MessageViResource.SarReportType_CapNhatBaoCaoThatBai; break;
                    case Enum.SarReportTemplate_TepMauBaoCaoKhongTonTai: message = MessageViResource.SarReportTemplate_TepMauBaoCaoKhongTonTai; break;
                    case Enum.SarReport_SendMail__NguoiGuiChuaKhaiBaoEmail: message = MessageViResource.SarReport_SendMail__NguoiGuiChuaKhaiBaoEmail; break;
                    case Enum.SarReport_SendMail__BaoCaoChuaHoanThanh: message = MessageViResource.SarReport_SendMail__BaoCaoChuaHoanThanh; break;
                    case Enum.SarReport_SendMail__KhongLayDuocTepBaoCao: message = MessageViResource.SarReport_SendMail__KhongLayDuocTepBaoCao; break;
                    case Enum.SarReport_SendMail__TepVuotDungLuongChoPhep: message = MessageViResource.SarReport_SendMail__TepVuotDungLuongChoPhep; break;
                    case Enum.SarReport_SendMail__NguoiNhanChuaKhaiBaoEmail: message = MessageViResource.SarReport_SendMail__NguoiNhanChuaKhaiBaoEmail; break;
                    case Enum.SarReport_SendMail__GuiThatBai: message = MessageViResource.SarReport_SendMail__GuiThatBai; break;
                    case Enum.SarReport_SendMail__ChuaKhaiBaoCauHinhMayChuThu: message = MessageViResource.SarReport_SendMail__ChuaKhaiBaoCauHinhMayChuThu; break;
                    case Enum.SarReport_SendMail__GuiThanhCong: message = MessageViResource.SarReport_SendMail__GuiThanhCong; break;

                    default: message = defaultViMessage; break;
                }
            }
            else if (Language == LanguageEnum.English)
            {
                switch (enumBC)
                {

                    default: message = defaultEnMessage; break;
                }
            }
            return message;
        }
    }
}
