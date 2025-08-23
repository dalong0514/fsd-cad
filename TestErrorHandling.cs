using System;
using dataflow_cs.Utils.Helpers;

class TestErrorHandling
{
    static void Main()
    {
        Console.WriteLine("Testing Error Handling Components...");
        
        // Test ExceptionHelper
        Console.WriteLine("\n1. Testing ExceptionHelper:");
        var exception = new Exception("eInvalidInput");
        string message = ExceptionHelper.GetExceptionMessage(exception);
        Console.WriteLine($"Input: eInvalidInput, Output: {message}");
        
        // Test ErrorHandler
        Console.WriteLine("\n2. Testing ErrorHandler:");
        try
        {
            ErrorHandler.HandleError("Test error message", false);
            Console.WriteLine("ErrorHandler.HandleError completed successfully");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"ErrorHandler.HandleError failed: {ex.Message}");
        }
        
        Console.WriteLine("\nError handling test completed!");
    }
}