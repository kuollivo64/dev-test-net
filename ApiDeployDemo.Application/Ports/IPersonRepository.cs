using ApiDeployDemo.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ApiDeployDemo.Application.Ports
{
    public interface IPersonRepository
    {
        Task<Person?> GetByIdAsync(int id);
    }
}
