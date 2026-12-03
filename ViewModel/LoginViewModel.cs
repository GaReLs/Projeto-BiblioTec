using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace BiblioTec.ViewModel
{
    public class LoginViewModel
    {
        [Required(ErrorMessage ="Informe o e-mail")]
        [EmailAddress(ErrorMessage ="Informa um e-mail valido")]

        public string Email {get;set;} = string.Empty;

        [Required(ErrorMessage = "Informe a senha")]
        public string Senha {get;set;} = string.Empty;
    }
}