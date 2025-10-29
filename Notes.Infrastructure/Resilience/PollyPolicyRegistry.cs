using Polly;

namespace Notes.Infrastructure.Resilience
{
    public static class PollyPolicyRegistry
    {
        public static IAsyncPolicy RetryPolicyAsync => Policy
                .Handle<Exception>()
                .WaitAndRetryAsync(3, retryCount => TimeSpan.FromSeconds(5));

        public static IAsyncPolicy TimeoutPolicyAsync => Policy
                .TimeoutAsync(TimeSpan.FromSeconds(5));
        public static IAsyncPolicy FallbackPolicyAsync =>
        Policy
               .Handle<Exception>()
               .FallbackAsync(async ct =>
               {
                   await Task.CompletedTask;
               }
                );
        public static IAsyncPolicy CircuitBreakerPolicyAsync => Policy
               .Handle<Exception>()
               .CircuitBreakerAsync(3, TimeSpan.FromSeconds(5));
    }
}
