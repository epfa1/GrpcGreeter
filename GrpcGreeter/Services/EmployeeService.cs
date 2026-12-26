using System.Collections.Concurrent;
using Grpc.Core;

namespace GrpcGreeter.Services
{
    public class EmployeeService : GrpcGreeter.EmployeeService.EmployeeServiceBase
    {
        private readonly ILogger<EmployeeService> logger;
        private static readonly ConcurrentDictionary<int, Employee> Employees = new();

        public EmployeeService(ILogger<EmployeeService> logger)
        {
            this.logger = logger;
            Employees.TryAdd(1, new Employee
            {
                Id = 1,
                FirstName = "John",
                LastName = "Doe",
                Email = "john.doe@example.com",
                PhoneNumber = "555-1234",
                HireDate = Google.Protobuf.WellKnownTypes.Timestamp.FromDateTime(DateTime.UtcNow.AddYears(-1)),
                Salary = 50000,
                Departements =
                {
                    new Departement { Id = 1, Name = "HR" },
                    new Departement { Id = 2, Name = "IT" }
                }
            });

            Employees.TryAdd(2, new Employee
            {
                Id = 2,
                FirstName = "Jane",
                LastName = "Doe",
                Email = "jane.doe@example.com",
                PhoneNumber = "555-1234",
                HireDate = Google.Protobuf.WellKnownTypes.Timestamp.FromDateTime(DateTime.UtcNow.AddYears(-2)),
                Salary = 60000,
                Departements =
                {
                    new Departement { Id = 1, Name = "HR" },
                    new Departement { Id = 2, Name = "IT" },
                    new Departement { Id = 3, Name = "Finance" }
                }
            });

        }


        public override Task<Employee> GetEmployee(
            Employee request, ServerCallContext context)
        {
            logger.LogInformation("Received employee lookup for ID {Id}", request.Id);
            if (!Employees.TryGetValue(request.Id, out var employee))
            {
                logger.LogWarning("Employee with ID {Id} not found!", request.Id);
                throw new RpcException(new Status(StatusCode.NotFound, "Employee not found!"));
            }
            return Task.FromResult(employee.Clone());
        }

        public override Task<Employee> AddEmployee(
            Employee request, ServerCallContext context)
        {
            var employee = request.Clone();
            logger.LogInformation("Received employee add request for {Name} with ID {Id}",
                $"{employee.FirstName} {employee.LastName}", employee.Id);
            if (!Employees.TryAdd(employee.Id, employee))
            {
                logger.LogWarning("Failed to add employee {Name} with ID {Id}! ID already exists!",
                    $"{employee.FirstName} {employee.LastName}", employee.Id);
                throw new RpcException(new Status(StatusCode.AlreadyExists, "ID already exists!"));
            }
            return Task.FromResult(employee);
        }

        public override Task<Employee> UpdateEmployee(
            Employee request, ServerCallContext context)
        {
            var employee = request.Clone();
            if (Employees.TryGetValue(employee.Id, out var _))
            {
                Employees[employee.Id] = employee;
                logger.LogInformation("Updated employee {Name} with ID {Id}",
                    $"{employee.FirstName} {employee.LastName}", employee.Id);
            }
            else
            {
                logger.LogWarning("Failed to update employee {Name} with ID {Id}",
                    $"{employee.FirstName} {employee.LastName}", employee.Id);
                throw new RpcException(new Status(StatusCode.NotFound, "Employee not found!"));
            }
            return Task.FromResult(employee);
        }

        public override Task<Google.Protobuf.WellKnownTypes.Empty> DeleteEmployee(
            Employee request, ServerCallContext context)
        {
            if (Employees.TryRemove(request.Id, out var employee))
            {
                logger.LogInformation("Deleted employee {Name} with ID {Id}",
                    $"{employee.FirstName} {employee.LastName}", request.Id);
            }
            else
            {
                logger.LogWarning("Failed to delete employee with ID {Id}", request.Id);
                throw new RpcException(new Status(StatusCode.NotFound, "Employee not found!"));
            }
            return Task.FromResult(new Google.Protobuf.WellKnownTypes.Empty());
        }

        public override Task<EmployeeList> GetEmployeeList(
            Empty request, ServerCallContext context)
        {
            if(Employees.IsEmpty)
            {
                logger.LogWarning("No employees found");
            }
            else
            {
                logger.LogInformation("Retrieved employee list with {Count} employees", Employees.Count);
            }
            var employeeList = new EmployeeList();
            employeeList.Employees.AddRange(Employees.Values.Select(e => e.Clone()));
            return Task.FromResult(employeeList);
        }

        public override Task<Google.Protobuf.WellKnownTypes.BoolValue> ClearEmployeeList(
            Empty request, ServerCallContext context)
        {
            Employees.Clear();
            logger.LogInformation("All employees deleted");
            return Task.FromResult(new Google.Protobuf.WellKnownTypes.BoolValue { Value = Employees.IsEmpty });
        }


    }
}           

