using System;
using Domain.Entities;
using Domain.Interfaces;

namespace Infrastructure.Services;
public class UserService : IUserService
{
  List<User> users = [];
    public void CreateUser(User user)
    {
        users.Add(user);
    }
    public void DeletUser(int Id)
    {
        var hama = users.Find(user => user.Id == Id);
        if(hama == null)
        {
            System.Console.WriteLine("User is not found!");
        }
        users.Remove(hama);
    }
    public void GetUser(int Id)
    {
        var hama = users.Find(f => f.Id == Id);
        foreach (var item in users)
        {
            if(item.Id == hama.Id)
            {
                System.Console.WriteLine(item.Name);
                System.Console.WriteLine(item.Surname);
                System.Console.WriteLine(item.Age);
            }
        }
    }
    public List<User> GetAll()
    {
        return users;
    }
    public void UpdateUser(User user)
    {
        var hama = users.Find(f => f.Id == user.Id);
        hama.Name = user.Name;
        hama.Surname = user.Surname;
        hama.Age = user.Age;
        hama.Email = user.Email;
    }
}
