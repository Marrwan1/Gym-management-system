using System;
using System.Text.Json.Serialization;

namespace GymManagementSystem.Models
{
    public class Member
    {
        public int Id { get; set; }
        public string FullName { get; set; } = "";
        public string Phone { get; set; } = "";
        public int Age { get; set; } = 25;
        public string Gender { get; set; } = "Male";
        public string MembershipType { get; set; } = "";
        public DateTime JoinDate { get; set; } = DateTime.Today;
        public DateTime ExpiryDate { get; set; } = DateTime.Today.AddMonths(1);

        // Calculated from the expiry date (not saved in the file).
        [JsonIgnore]
        public bool IsActive { get { return ExpiryDate.Date >= DateTime.Today; } }

        [JsonIgnore]
        public string Status { get { return IsActive ? "Active" : "Expired"; } }

        public Member Clone() { return (Member)MemberwiseClone(); }
    }

    public class MembershipPlan
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public int DurationMonths { get; set; } = 1;
        public decimal Price { get; set; }
        public string Description { get; set; } = "";

        [JsonIgnore]
        public string DurationText
        {
            get
            {
                if (DurationMonths % 12 == 0)
                {
                    int years = DurationMonths / 12;
                    return years == 1 ? "1 Year" : years + " Years";
                }
                return DurationMonths == 1 ? "1 Month" : DurationMonths + " Months";
            }
        }

        public MembershipPlan Clone() { return (MembershipPlan)MemberwiseClone(); }
    }

    public class Payment
    {
        public static readonly string[] Methods = { "Cash", "Credit Card", "Debit Card", "Bank Transfer", "Mobile Wallet" };
        public static readonly string[] Statuses = { "Paid", "Pending", "Failed" };

        public int Id { get; set; }
        public int MemberId { get; set; }
        public string MemberName { get; set; } = "";
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; } = DateTime.Today;
        public string Method { get; set; } = "Cash";
        public string Status { get; set; } = "Paid";
    }
}
