using System;
using System.Collections.Generic;

namespace Example.PDF.PDF.Models.Surgery
{
    public class SurgeryPdfModel
    {
        public DateTime SchedulingDate { get; set; }
        public string Note { get; set; }
        public string SellerName { get; set; }
        public string DoctorName { get; set; }
        public string ClientName { get; set; }
        public string HospitalName { get; set; }
        public string SurgeryTypeName { get; set; }
        public string SurgeryTypeImage { get; set; }
        public string SurgeryGroupName { get; set; }
        public string HealthInsuranceName { get; set; }
        public IEnumerable<Note.Note> Notes { get; set; }
        public IEnumerable<Product.ProductPdfModel> Products { get; set; }
        public IEnumerable<Package.PackagePdfModel> Packages { get; set; }
        public IEnumerable<Classification.Classification> Classifications { get; set; }
        public IEnumerable<Attachment.Attachment> Attachments { get; set; }
        public IEnumerable<Instrumentator.Instrumentator> Instrumentators { get; set; }
    }
}
