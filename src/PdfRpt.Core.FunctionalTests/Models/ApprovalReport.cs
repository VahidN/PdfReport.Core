namespace PdfRpt.Core.FunctionalTests.Models;

public class ApprovalReport
{
    public string ReportTitle => "Approval Report";

    public required string DocumentTitle { get; set; }

    public DateTime? StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public required string WorkflowInitiator { get; set; }

    public required string WorkflowInitiatorUrl { get; set; }

    public required IEnumerable<Approval> Approvals { get; set; }

    public Guid InstanceId { get; set; }

    public class Approval
    {
        public required string Url { get; set; }

        public required string Number { get; set; }

        public required string Approver { get; set; }

        public required string ApproverUrl { get; set; }

        public DateTime? ApprovalDate { get; set; }

        public required string Result { get; set; }

        public required string Commentary { get; set; }

        public required string Department { get; set; }

        public required string Position { get; set; }
    }
}
