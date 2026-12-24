using System;
using System.Collections.Generic;
using System.Text;
using CommunityToolkit.Mvvm.ComponentModel;
namespace TaxAssistant.ViewModels
{
    //Базовый класс для всех View-моделей проекта
    //ObservableObjects из CommunityToolkit.четотам берёт на себя
    //Уведомления интерфейса об изменениях - этого нам не надо писать руками

    public abstract class ViewModelBase : ObservableObject
    {

    }
}
