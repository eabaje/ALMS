using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALMS.Core {
    public interface IDbInitializer {
       // void Initialize();
        Task InitializeAsync();
    }
}
