using NSwag.Generation.Processors;
using NSwag.Generation.Processors.Contexts;

namespace TaskTracker.API.Middleware
{
    public class CustomNSwagOperationProcessor : IOperationProcessor
    {
        public bool Process(OperationProcessorContext context)
        {
            context.OperationDescription.Operation.OperationId = context.MethodInfo.Name;
            return true; // return false to exclude the operation from the document
        }
    }
}
