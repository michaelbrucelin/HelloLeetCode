using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.LCR.LCR0121
{
    public class Solution0121 : Interface0121
    {
        /// <summary>
        /// 二维二分
        /// 
        /// 整体思路就是错的
        /// </summary>
        /// <param name="plants"></param>
        /// <param name="target"></param>
        /// <returns></returns>
        public bool FindTargetIn2DPlants(int[][] plants, int target)
        {
            if (plants.Length == 0 || plants[0].Length == 0) return false;

            int rcnt = plants.Length, ccnt = plants[0].Length;
            int rlo = 0, rhi = rcnt - 1, clo = 0, chi = ccnt - 1, rmid, cmid;
            while (rlo <= rhi && clo <= chi)
            {
                rmid = rlo + ((rhi - rlo) >> 1); cmid = clo + ((chi - clo) >> 1);
                switch (plants[rmid][cmid] - target)
                {
                    case < 0:
                        if (FindTargetIn1DPlants(plants, target, rmid, rmid, cmid + 1, ccnt - 1)) return true;
                        if (FindTargetIn1DPlants(plants, target, rmid + 1, rcnt - 1, cmid, cmid)) return true;
                        rlo = rmid + 1; clo = cmid + 1; break;
                    case > 0:
                        if (FindTargetIn1DPlants(plants, target, rmid, rmid, 0, cmid - 1)) return true;
                        if (FindTargetIn1DPlants(plants, target, 0, rmid - 1, cmid, cmid)) return true;
                        rhi = rmid - 1; chi = cmid - 1; break;
                    default: return true;
                }
            }

            return false;

            static bool FindTargetIn1DPlants(int[][] plants, int target, int rlo, int rhi, int clo, int chi)
            {
                int mid;
                if (rlo == rhi) while (clo <= chi)
                    {
                        mid = clo + ((chi - clo) >> 1);
                        switch (plants[rlo][mid] - target)
                        {
                            case < 0: clo = mid + 1; break;
                            case > 0: chi = mid - 1; break;
                            default: return true;
                        }
                    }
                else while (rlo <= rhi)  // if (clo == chi)
                    {
                        mid = rlo + ((rhi - rlo) >> 1);
                        switch (plants[mid][clo] - target)
                        {
                            case < 0: rlo = mid + 1; break;
                            case > 0: rhi = mid - 1; break;
                            default: return true;
                        }
                    }

                return false;
            }
        }
    }
}
