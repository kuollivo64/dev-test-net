using ApiDeployDemo.Application.Ports;
using ApiDeployDemo.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ApiDeployDemo.Application.UseCases
{
    public class GetPersonByIdUseCase
    {
        private readonly IPersonRepository _repository;

        public GetPersonByIdUseCase(IPersonRepository repository)
        {
            _repository = repository;
        }

        public Task<Person?> ExecuteAsync(int id)
        {
            return _repository.GetByIdAsync(id);
        }
    }
}
