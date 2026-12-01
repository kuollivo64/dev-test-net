using System;
using System.Collections.Generic;
using System.Text;

namespace ApiDeployDemo.Application.UseCases
{
    public class SumNumbersUseCase
    {
        public double Execute(double numero1, double numero2)
        {
            return numero1 + numero2;
        }
    }
}
