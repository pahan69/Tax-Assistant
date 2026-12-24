using System;
using System.Collections.Generic;
using System.Text;

namespace TaxAssistant.Services.Abstractions
{
    //Контракт модуля М4 (Декларатор): сбор данных для декларации
    public interface IDeclarationService
    {
        //Собрать декларацию для налогоплательщика по его Id
        string BuildDeclaration(int taxpayerId);
    }
}
