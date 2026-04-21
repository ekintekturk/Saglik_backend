using System;

namespace Tekturk.Domain.Dtos
{
    public class DiagnosisDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}