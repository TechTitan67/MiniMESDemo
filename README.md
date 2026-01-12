MiniMESDemo
===========

MiniMESDemo is a lightweight, interview‑ready Manufacturing Execution System (MES) simulation
designed to demonstrate real‑world equipment integration, data flow, and lifecycle tracking. 
It models how a factory test bench communicates with an MES, how the MES evaluates results, and
how traceability is maintained over time.

This project intentionally focuses on a narrow, high‑value slice of MES functionality:
- Receiving test results from equipment
- Managing the lifecycle of test orders
- Tracking pass/fail status
- Maintaining historical traceability
- Simulating multiple test benches
- Persisting results for review

MiniMESDemo/
│
├── Mes.WebApi/              # Minimal API acting as the MES
│   ├── Models/              # TestOrder, TestResultMessage, etc.
│   ├── Services/            # TestOrderStore (state + history)
│   └── Program.cs           # API endpoints (/testresults, /testorders)
│
├── MsmqBridge/              # Bridge between MSMQ and the MES API
│   └── Program.cs
│
└── TestBench.Simulator/     # Simulated test bench producing results
    └── Program.cs

    Components
    ----------------
    MES WebAPI
    - Exposes endpoints to receive test results and manage test orders.
    - Stores test orders and results in memory for simplicity.
    - Evaluates test results and updates order status.
    - Provides historical traceability of test results.
   
   MSMQ Bridge
   A lightweight bridge that:
    - Listens for test result messages on an MSMQ queue.
    - Parses messages into TestResultMessage objects.
    - Forwards received messages to the MES Web API.

   Test Bench Simulator
    - Simulates a test bench generating test results.
    - Sends test results to the MSMQ queue.
    - Configurable to simulate different test scenarios.
   
   Getting Started
    ----------------
   Prerequisites
    - .NET 6.0 SDK or later
    - MSMQ installed and configured on your machine
    - An IDE like Visual Studio or VS Code
    
    Running the MES Web API
    1. Navigate to the Mes.WebApi directory:
        cd Mes.WebApi
    2. Run the API:
        dotnet run
    3. The API will be accessible at http://localhost:5000 by default.

    Running the MSMQ Bridge
    1. Open a new terminal and navigate to the MsmqBridge directory:
        cd MsmqBridge
    2. Run the bridge:
        dotnet run
    3. Ensure MSMQ is running and the queue is set up.
    
    Running the Test Bench Simulator
    1. Open another terminal and navigate to the TestBench.Simulator directory:
        cd TestBench.Simulator
    2. Run the simulator:
        dotnet run
    3. The simulator will start sending test results to the MSMQ queue.

    Testing the System
    - Use tools like Postman or curl to interact with the MES API endpoints.
    - Monitor the MSMQ queue to see messages being sent from the Test Bench Simulator.
    - Check the MES API logs to verify that test results are being processed correctly.