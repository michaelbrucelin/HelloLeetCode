using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.QuestionBank.Question1226
{
    public interface Interface1226
    {
        // public DiningPhilosophers(){ }

        // call the run() method of any runnable to execute its code
        public void WantsToEat(int philosopher,
                               Action pickLeftFork,
                               Action pickRightFork,
                               Action eat,
                               Action putLeftFork,
                               Action putRightFork);
    }
}
