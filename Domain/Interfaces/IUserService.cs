using System;
using Domain.Entities;
namespace Domain.Interfaces;
public interface IUserService
{
 void CreateUser(User user);
    void UpdateUser(User user);
    void DeletUser(int Id);
    void GetUser(int Id);
    List<User> GetAll();

}
