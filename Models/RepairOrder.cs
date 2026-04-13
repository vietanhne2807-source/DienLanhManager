using System;
using System.ComponentModel.DataAnnotations;

namespace DienLanhManager.Models
{
    public class RepairOrder
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên không được để trống nha bro")]
        [Display(Name = "Tên Khách Hàng")]
        public string CustomerName { get; set; }

        [Required(ErrorMessage = "Phải có số điện thoại để thợ còn chốt đơn chứ")]
        [Display(Name = "Số Điện Thoại")]
        public string Phone { get; set; }

        [Display(Name = "Loại Dịch Vụ")]
        public string ServiceType { get; set; }

        [Display(Name = "Tình trạng hỏng hóc")]
        public string IssueDescription { get; set; }

        [Display(Name = "Ngày Đặt")]
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        [Display(Name = "Trạng thái")]
        public string Status { get; set; } = "Chờ xử lý";
    }
}