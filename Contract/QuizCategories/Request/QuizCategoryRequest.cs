using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contract.QuizCategories.Request
{
    public sealed class QuizCategoryRequest
    {
        [Required] public string Name { get; set; } = null!;

        public string? Description { get; set; }

    }
}
