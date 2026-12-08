using LittleHorse.Sdk.Worker;

namespace Quickstart;

public class QuickstartTasks
{
    [LHTaskMethod(QuickstartWorkflow.VerifyIdentityTask)]
    public Task<string> VerifyIdentity(string fullName, string email, int ssn)
    {
        return Task.FromResult($"Verification request accepted for {fullName} at {email}");
    }

    [LHTaskMethod(QuickstartWorkflow.NotifyVerifiedTask)]
    public Task<string> NotifyCustomerVerified(string fullName, string email)
    {
        return Task.FromResult($"Notified {fullName} at {email} that their identity was verified");
    }

    [LHTaskMethod(QuickstartWorkflow.NotifyNotVerifiedTask)]
    public Task<string> NotifyCustomerNotVerified(string fullName, string email)
    {
        return Task.FromResult($"Notified {fullName} at {email} that their identity was not verified");
    }
}
