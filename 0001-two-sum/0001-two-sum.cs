// public class Solution {
//     public int[] TwoSum(int[] nums, int target) {
        
//           var sortedArray = nums.Select((val, index) => new { Value = val, Index = index }).OrderBy(x => x.Value).ToArray();
//   int[] resArr = new int[2];

//   int left = 0;
//   int right = sortedArray.Length - 1;

//   while (left < right)
//   {
//       int sum = sortedArray[left].Value + sortedArray[right].Value;

//       if(sum == target)
//       {
//           resArr[0] = sortedArray[left].Index;
//           resArr[1] = sortedArray[right].Index;
//           return resArr;
//       }
//       else if(sum < target)
//       {
//           left++;
//       }
//       else
//       {
//           right--;
//       }
//   }
//   return Array.Empty<int>();


//     }
// }

public class Solution {
    public int[] TwoSum(int[] nums, int target) {

        Dictionary<int, int> dic = new Dictionary<int, int>();
        int[] result = new int[2];

      
for(int i =0; i<nums.Length; i++)
{
    if (dic.ContainsKey(target - nums[i]))
    {
        result[0] = dic[target - nums[i]];
        result[1] = i;
        break;
    }
    else
    {
        if (!dic.ContainsKey(nums[i]))
        {
            dic.Add(nums[i], i);
        }

    }
}

        return result;

    }
}