using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Catelog.Pattern.Command
{
    public class DeleteProductCommand:IRequest<bool>
    {
        public string _Id { get; set; }
        public DeleteProductCommand(string Id)
        {
            _Id = Id;
        }
    }
}
