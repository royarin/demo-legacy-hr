# LegacyHR

LegacyHR is a legacy ASP.NET WebForms employee management system for HR departments. It includes classic WebForms pages, an ASMX service, and a separate WCF service library that read and write employee, department, leave, and document data stored in SQL Server LocalDB or SQL Server Express.

## Prerequisites
- Windows with .NET SDK 10 installed
- .NET Framework 4.7.2 targeting pack installed
- SQL Server LocalDB or SQL Server Express
- IIS Express or IIS for hosting the WebForms site

## Setup
1. Create the database by running `Database\\CreateDatabase.sql`.
2. Seed sample data by running `Database\\SeedData.sql`.
3. Confirm the `HRDatabase` connection string in `LegacyHR.Web\\Web.config` points to your SQL Server instance.
4. Build the solution with `dotnet build LegacyHR.sln`.
5. Host `LegacyHR.Web` in IIS Express or IIS as a .NET Framework 4.7.2 site.

## Intentional Legacy Patterns
1. **System.Web.Mail** — `LegacyHR.Web\\App_Code\\Services\\EmailService.cs`, `SendEmployeeNotification` uses `System.Web.Mail.MailMessage` and `SmtpMail.Send()`.
2. **HttpContext.Current** — used in `Default.aspx.cs`, `Detail.aspx.cs`, `LeaveRequest.aspx.cs`, and `Site.Master.cs` to access the current user directly.
3. **FormsAuthentication** — `Login.aspx.cs` uses `FormsAuthentication.SetAuthCookie()` and `FormsAuthentication.SignOut()`.
4. **Session state** — `Login.aspx.cs` and `AuthService.cs` store `Session["UserId"]`, `Session["UserName"]`, and `Session["DeptId"]`.
5. **BinaryFormatter** — `LegacyHR.Web\\App_Code\\Services\\DocumentService.cs` serializes leave attachment bytes with `BinaryFormatter`.
6. **Thread.Abort** — `LegacyHR.Web\\Admin\\Reports.aspx.cs`, `btnGenerateReport_Click` aborts a worker thread on timeout.
7. **Raw ADO.NET** — repository classes in `LegacyHR.Web\\App_Code\\DataAccess\\` use `SqlConnection`, `SqlCommand`, `SqlDataAdapter`, `DataSet`, and `DataTable`.
8. **ConfigurationManager** — `DatabaseHelper.cs` and `EmailService.cs` read connection strings and app settings via `ConfigurationManager`.
9. **Global.asax** — `LegacyHR.Web\\Global.asax` and `Global.asax.cs` implement `Application_Start`, `Session_Start`, and `Application_Error`.
10. **ViewState** — `Employees\\Detail.aspx.cs` stores `ViewState["EmployeeId"]`; `Employees\\List.aspx.cs` and `Admin\\Departments.aspx.cs` store `ViewState["DeptList"]`.
11. **WebForms code-behind** — all `.aspx.cs` files use `Page_Load`, `Button_Click`, and event-driven UI code.
12. **WCF Service** — `LegacyHR.WCF\\IEmployeeWcfService.cs`, `EmployeeWcfService.cs`, and `DataContracts\\EmployeeDto.cs` use `[ServiceContract]`, `[OperationContract]`, `[DataContract]`, and `[DataMember]`.
13. **ASMX Service** — `LegacyHR.Web\\Services\\EmployeeService.asmx.cs` uses `[WebService]` and `[WebMethod]`.
14. **System.Net.ServicePointManager** — `LegacyHR.Web\\Global.asax.cs`, `Application_Start` sets `SecurityProtocol` to `Tls12`.
15. **ResourceManager** — `LegacyHR.Web\\Default.aspx.cs` directly constructs `new ResourceManager("LegacyHR.Web.App_Code.Localization.Resources", Assembly.GetExecutingAssembly())`.
16. **Hardcoded SQL** — `Default.aspx.cs`, `Detail.aspx.cs`, and `Reports.aspx.cs` contain inline SQL, including string-concatenated legacy queries.
17. **Thread.Sleep** — `LegacyHR.Web\\App_Code\\Services\\EmailService.cs` uses retry delays with `Thread.Sleep`.

## Why These Patterns Need Modernization
- `System.Web`, WebForms, ASMX, and WCF tie the app to IIS and full .NET Framework, limiting cross-platform hosting and cloud-native deployment.
- `HttpContext.Current`, Session state, and Forms Authentication couple business logic to the web runtime, making testing and scaling harder.
- `BinaryFormatter`, `Thread.Abort`, and `System.Web.Mail` are obsolete or unsupported in modern .NET and introduce security or reliability risks.
- Raw ADO.NET, ViewState-heavy pages, and hardcoded SQL increase maintenance cost and make modernization to APIs or microservices more difficult.
- `ConfigurationManager` and direct `ResourceManager` usage should move toward modern configuration, dependency injection, and localization abstractions.
