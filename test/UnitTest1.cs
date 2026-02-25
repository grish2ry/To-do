using System.ComponentModel.DataAnnotations;
using System.ComponentModel.Design;
using System.Data.Common;
using System.Reflection;
using System.Security.Cryptography;
using ConsoleApp1;
using ConsoleApp1.Repositories;
using ConsoleApp1.Services;
using Microsoft.Extensions.DependencyInjection;


public class Tests
{
    private ITaskRepository repo; 
    private ITaskService ts;


    [SetUp]
    public void Setup()
    {
        repo = new InMemoryTaskRepository();
        ts = new TaskService(repo);


    }

    [Test]
    public void Test1()
    {
       
        ts.CreateTask("My mr p is big");
        Assert.That(repo.GetAllTasks().Count(), Is.EqualTo(1));
        Assert.That(repo.GetAllTasks()[0].Description, Is.EqualTo("My mr p is big"));
        Assert.That(repo.GetAllTasks()[0].IsCompleted, Is.EqualTo(false));
        Assert.Pass();
 
    }
    [Test]
    public void Test2()
    {
        ts.CreateTask("1");
        ts.CreateTask("2");
        ts.DeleteTask(1);
        Assert.That(repo.GetAllTasks().Count(), Is.EqualTo(1));
        Assert.That(repo.GetAllTasks()[0].Description, Is.EqualTo("2"));
        Assert.Pass();
    }


    [Test]
    public void Test3()
    {
        ts.CreateTask("1");
        ts.CreateTask("2");
        ts.CompleteTask(2);
        Assert.That(repo.GetAllTasks().Count(), Is.EqualTo(2));
        Assert.That(repo.GetAllTasks()[1].IsCompleted, Is.EqualTo(true));
        Assert.Pass();
    }   

    [Test]
    public void Test4()
    {
        ts.CreateTask("1");
        ts.CreateTask("2");
        ts.CreateTask("3");
        Assert.That(repo.GetAllTasks().Count(), Is.EqualTo(3));
        Assert.That(repo.GetAllTasks()[2].Description, Is.EqualTo("3"));
        Assert.That(repo.GetAllTasks()[2].IsCompleted, Is.EqualTo(false));
        Assert.Pass();
    }

}
