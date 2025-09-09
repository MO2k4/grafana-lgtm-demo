<!-- Use this file to provide workspace-specific custom instructions to Copilot. For more details, visit https://code.visualstudio.com/docs/copilot/copilot-customization#_use-a-githubcopilotinstructionsmd-file -->
- [x] Verify that the copilot-instructions.md file in the .github directory is created.

- [x] Clarify Project Requirements
	<!-- Project requirements are clear: .NET 8 Web API with OpenTelemetry showcase -->

- [x] Scaffold the Project
	<!--
	Ensure that the previous step has been marked as completed.
	Call project setup tool with projectType parameter.
	Run scaffolding command to create project files and folders.
	Use '.' as the working directory.
	If no appropriate projectType is available, search documentation using available tools.
	Otherwise, create the project structure manually using available file creation tools.
	-->

- [x] Customize the Project
	<!-- Project has been fully customized with OpenTelemetry, EF Core, TestContainers, and observability stack -->

- [x] Install Required Extensions
	<!-- No specific extensions required for this project -->

- [x] Compile the Project
	<!-- Project builds successfully with all dependencies resolved -->

- [x] Create and Run Task
	<!-- Task created and successfully running the application with TestContainers -->

- [x] Launch the Project
	<!-- Application is successfully running on http://localhost:5085 -->

- [x] Ensure Documentation is Complete
	<!-- README.md and copilot-instructions.md are complete with comprehensive project documentation -->

## Project Details
This is a .NET 8 Web API project showcasing OpenTelemetry integration with:
- Minimal Web API setup
- OpenTelemetry instrumentation 
- Grafana LGTM stack via TestContainers
- SQL Server database with Entity Framework Core
- HTTP and database call logging
- Comprehensive documentation
