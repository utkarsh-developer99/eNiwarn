using eNiwarn.Domain.Entities.PP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Interface.PP
{
    public interface IConstructionCompletionDetails
    {
        public Task<(ConstructionCompletionM, int, string)> constructionCompletionDetails(long ApplicationCode, String ConstructionYes, String NOCTakenYes, String NOCNo, DateTime DateConstructionValid, Int32 ConstructionQuantum, DateTime StartDateConstruction, DateTime DateOfCompletion, long OutputID);

        //  public Task<IEnumerable<MangruM>> GetMangruDetails();
        public Task<(IEnumerable<ConstructionCompletionM>,int,string)> GetConstructionCompletionDetails(long appCode);
        public Task<(ConstructionCompletionM,int,string)> updateConstructionCompletionDetails(long ApplicationCode, String ConstructionYes, String NOCTakenYes, String NOCNo, DateTime DateConstructionValid, Int32 ConstructionQuantum, DateTime StartDateConstruction, DateTime DateOfCompletion, long OutputID);
    }
}
