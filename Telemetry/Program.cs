using Telemetry;

Console.WriteLine("Hello, World!");

Telemetry.Telemetry telemetry = new Telemetry.Telemetry();

telemetry.PrintMe();

telemetry.UpdateTelemetry(1, 150.0);

telemetry.PrintMe();



