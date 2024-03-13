using Model;
using Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class SetupService
    {
        private readonly SetupRepo repo;

        public SetupService()
        {
            repo = new SetupRepo();
        }

        #region Functions
        public List<Function> GetFunctions()
        {
            return repo.GetFunctions();
        }

        public Function GetFunction(int functionNo)
        {
            return repo.GetFunction(functionNo);
        }

        public bool EditFunction(Function info)
        {
            return repo.EditFunction(info);
        }

        public bool AddFunction(Function info)
        {
            return repo.AddFunction(info);
        }

        public int GetNextFunctionNo()
        {
            return repo.GetNextFunctionNo();
        }

        public int ValidateFunctionNo(int funcNo)
        {
            return repo.ValidateFunctionNo(funcNo);
        }
        #endregion

        #region Departments
        public List<Department> GetDepartments()
        {
            return repo.GetDepartments();
        }

        public Department GetDepartment(int departmentNo)
        {
            return repo.GetDepartment(departmentNo);
        }

        public bool EditDepartment(Department info)
        {
            return repo.EditDepartment(info);
        }

        public bool AddDepartment(Department info)
        {
            return repo.AddDepartment(info);
        }

        public int GetNextDepartmentNo()
        {
            return repo.GetNextDepartmentNo();
        }

        public int ValidateDepartmentNo(int depNo)
        {
            return repo.ValidateDepartmentNo(depNo);
        }
        #endregion

        #region Pay Rates
        public List<PayRate> GetPayRates()
        {
            return repo.GetPayRates();
        }

        public PayRate GetPayRate(string payCode)
        {
            return repo.GetPayRate(payCode);
        }

        public bool EditPayRate(PayRate info)
        {
            return repo.EditPayRate(info);
        }

        public bool AddPayRate(PayRate info)
        {
            return repo.AddPayRate(info);
        }

        public int ValidatePayCode(string payCode)
        {
            return repo.ValidatePayCode(payCode);
        }
        #endregion

        #region Employees
        public List<Employee> GetEmployees()
        {
            return repo.GetEmployees();
        }

        public Employee GetEmployee(int emplNo)
        {
            return repo.GetEmployee(emplNo);
        }

        public bool EditEmployee(Employee info)
        {
            return repo.EditEmployee(info);
        }

        public bool AddEmployee(Employee info)
        {
            return repo.AddEmployee(info);
        }

        public int GetNextEmployeeNo()
        {
            return repo.GetNextEmployeeNo();
        }

        public int ValidateEmployeeNo(int emplNo)
        {
            return repo.ValidateEmployeeNo(emplNo);
        }
        #endregion

        #region Cards
        public List<Card> GetCards()
        {
            return repo.GetCards();
        }

        public int ValidateCardNo(int cardNo)
        {
            return repo.ValidateCardNo(cardNo);
        }

        public bool AddCard(int cardNo, int emplNo, string hidCardLocation)
        {
            if (int.TryParse(hidCardLocation, out int hidCard))
                return repo.AddCard(cardNo, emplNo, hidCard);
            else
                return repo.AddCard(cardNo, emplNo);
        }

        public bool DeleteCard(int cardNo, int emplNo)
        {
            return repo.DeleteCard(cardNo, emplNo);
        }

        public int GetEmplCardCount(int cardNo, int emplNo)
        {
            return repo.GetEmplCardCount(cardNo, emplNo);
        }
        #endregion

        #region Locations
        public List<Location> GetLocations()
        {
            return repo.GetLocations();
        }

        public Location GetLocation(int locationID)
        {
            return repo.GetLocation(locationID);
        }

        public bool AddLocation(Location info)
        {
            return repo.AddLocation(info);
        }

        public bool EditLocation(Location info)
        {
            return repo.EditLocation(info);
        }
        #endregion

        #region Shifts
        public List<Shift> GetShifts()
        {
            return repo.GetShifts();
        }

        public Shift GetShift(int shiftID)
        {
            return repo.GetShift(shiftID);
        }

        public bool AddShift(Shift info)
        {
            return repo.AddShift(info);
        }

        public bool EditShift(Shift info)
        {
            return repo.EditShift(info);
        }

        public int GetNextShiftNo()
        {
            return repo.GetNextShiftNo();
        }

        public int ValidatShiftNo(int shiftNo)
        {
            return repo.ValidatShiftNo(shiftNo);
        }
        #endregion

        #region Supervisors
        public List<Supervisor> GetSupervisors()
        {
            return repo.GetSupervisors();
        }

        public bool CreateSupervisor(int id)
        {
            return repo.CreateSupervisor(id);
        }

        public bool DemoteSupervisor(int id)
        {
            return repo.DemoteSupervisor(id);
        }
        #endregion
    }
}
