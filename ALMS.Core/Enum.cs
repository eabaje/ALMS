using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ALMS.Core
{


    public enum Roles
    {
        [Description("System Administrator")]
         SysAdmin = 1,
        [Description("User Administrator")]
        UserAdmin = 2,
        [Description("Lab Administrator")]
        LabAdmin = 3,
        [Description("Lab Technician")]
        LabTech = 4,
        [Description("Customer")]
        Customer = 5,
       

    }
    public enum Status
    {
        [Description("Inactive")]
        Inactive = 0,
        [Description("Active")]
        Active = 1,
        [Description("Unopened")]
        Unopened =2,
        [Description("Opened")]
        Opened =3,
        [Description("Bad")]
        Bad = 4,
        [Description("Good")]
        Good = 5
        
    }

    public enum JobStatus
    {
        [Description("Task yet to be started")]
        NotStarted = 0,
        [Description("Task has been started")]
        Started = 1,
        [Description("Sample Preparation Started and Completed")]
        SampleCompleted = 2,
        [Description("Analysis Started and Completed")] 
        AnalysisFinished =3,
        [Description("Quality Control.Project Completion on course.")]
        QCdone = 4,
        [Description("Final Result been Documented.Project Close Out.")]
        ResultDocumented = 5
    }
    public enum ApproveStatus
    {
        [Description("Pending")]
        Pending = 1,
        [Description("Approved")]
        Approved = 2,
        [Description("Rejected")]
        Rejected =3,
        [Description("Accepted")]
         Accepted = 4
    }
    public enum Scope
    {
        Global = 1,
        Branch = 2,
        Individual
    }

    public enum NotificationType
    {
        Email=1 ,
        SMS=2
        
    }
    public enum PreservationMethod
    {
        [Description("Refrigeration")]
        Refrigeration = 1,
        [Description("Drying")]
        Drying = 2,
        [Description("Chemicals")]
        Chemicals = 3,
        [Description("Salting")]
        Salting = 4
    }
    public enum IncidentType
    {
        [Description("Expired")]
        Expired =1,
        [Description("Broken")]
        Broken =2,
        [Description("Missing")]
        Missing =3,
        [Description("UnAccounted For")]
        UnAccounted = 4
    }
    public enum Maintain
    {
        Yes = 1,
        No = 0,
       
    }
    public enum SampleType
    {
        [Description("Water")]
        Water = 1,
        [Description("Soil")]
        Soil = 2,
        [Description("Waste Water")]
        WasteWater = 3,
        [Description("Crude")]
        Crude = 4,
        [Description("Solvent Extract")]
        SolventExtract =5,
        [Description("Others,Fill in comments")]
        Others =6
    }
    public enum UnitType
    {
        [Description("Not Available")]
        NA =0,
        [Description("Litre")]
        L =1,
        [Description("Gramms")]
        g =2,
        [Description("Kilogram")]
        Kg =3,
        [Description("MilliLitre")]
        ml =4,
        [Description("MilliGram")]
        mg =5,
        [Description("Unit")]
        unit =6,
        [Description("Packs")]
        Pack =7
        

    }
    public enum EmailType
    {
        [Display(Name = "New Agent")]
        NewAgent = 1,
        [Display(Name = "New Customer")]
        NewCustomer,
        [Display(Name = "Account Confirmation")]
        AccountConfirmation,
        [Display(Name = "Forgot Password")]
        ForgotPassword,
        [Display(Name = "Resend Activation Link")]
        ActivationLink,
        [Display(Name = "Pin Reset")]
        PinReset,
        [Display(Name = "Agent Request Confirmation")]
        AgentRequestConfirmation,
        [Display(Name = "Wallet Credit")]
        WalletCredit,
        [Display(Name = "Wallet Debit")]
        WalletDebit

    }

    public enum MessageType
    {
        [EnumMemberAttribute]
        SMS = 1,

        [EnumMemberAttribute]
        Mail = 2
    }


    public class EmailModel
    {
        public string Othernames { get; set; }
        public string Lastname { get; set; }
        public string Url { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Pin { get; set; }
        public string Code { get; set; }
        public string Amount { get; set; }
        public string Narration { get; set; }
        public string Date { get; set; }
        public string Balance { get; set; }
        public string FullName
        {
            get
            {
                return Lastname + ", " + Othernames;
            }
        }
        public EmailType EmailType { get; set; }
    }
    [DataContractAttribute]
    [Serializable]
    public enum MsgStatus
    {
        [EnumMemberAttribute]
        Failed,

        [EnumMemberAttribute]
        Pending,

        [EnumMemberAttribute]
        Successful
    }

    public enum SMSChargeType
    {
        Chargable,
        NonChargable
    }
}