using System;
using Domain.Entities;

namespace Infrastructure.Interfaces;

public interface IMentorService
{
    void Create(Mentor mentor);
    List<Mentor> GetAll();
    Mentor? GetById(int id);
    void Update(Mentor mentor);
    void Delete(int id);
}
