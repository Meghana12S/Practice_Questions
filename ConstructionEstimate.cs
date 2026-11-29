using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Oopsconcept
{
    class ConstructionEstimateException : Exception
    {
        public ConstructionEstimateException(string msg) : base(msg) { }
    }
    public class EstimateDetails
    {
        public float constructionArea, SiteArea;
        public static EstimateDetails  ValidateConstructionEstimate(float constructionArea, float siteArea)
        {
            if (constructionArea > siteArea)
                throw new ConstructionEstimateException("Sorry your Construction Estimate is not approved.");
            return new EstimateDetails();//constructionarea<=sitearea handles this condition
        }

       
        
    }
    public class ConstructionEstimate
    {
        

        public static void Main(string[] args)
        {
            Console.WriteLine("enter construction area:");
            float constructionArea = float.Parse(Console.ReadLine());
            Console.WriteLine("enter site area");
            float sitearea = float.Parse(Console.ReadLine());
            try
            {
                EstimateDetails.ValidateConstructionEstimate(constructionArea, sitearea);
                Console.WriteLine("construction estimate approved");

            }
            catch(ConstructionEstimateException e)
            {
                Console.WriteLine(e.Message);
            } 
        }
    }
}
