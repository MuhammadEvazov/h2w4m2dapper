using System;
using System.Text.RegularExpressions;
using Domain.Entities;

namespace Infrastructure.Interfaces;

public interface IGroupService
{
    void Create(Groupp group);
    List<Groupp> GetAll();
    Groupp? GetById(int id);
    void Update(Groupp group);
    void Delete(int id);
}
