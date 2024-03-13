using Model;
using Repository;
using System;
using System.Collections.Generic;

namespace Service
{
    public class BonusService
    {
        private readonly BonusRepo repo;

        public BonusService()
        {
            repo = new BonusRepo();
        }

        public List<Bonus> CalcBonusForEmplAtFunc(int emplNo, DateTime date, int bonusType, int funcNo)
        {
            return repo.CalcBonusForEmplAtFunc(emplNo, date, bonusType, funcNo);
        }

        public List<Bonus> CalcBonusForEmplOnDate(int emplNo, DateTime date, int bonusType)
        {
            return repo.CalcBonusForEmplOnDate(emplNo, date, bonusType);
        }

        public List<Bonus> CalcBonusAtFunc(List<Employee> emps, DateTime date, int bonusType, int funcNo)
        {
            return repo.CalcBonusAtFunc(emps, date, bonusType, funcNo);
        }

        public List<Bonus> CalcBonusOnDate(List<Employee> emps, DateTime date, int bonusType)
        {
            return repo.CalcBonusOnDate(emps, date, bonusType);
        }
    }
}
