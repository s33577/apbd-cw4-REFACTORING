using System.Collections.Generic;

namespace LegacyRenewalApp;

public class DiscountCalc
{
    public DiscountResult CalculateDiscount(Customer customer, SubscriptionPlan plan, int seatCount, decimal baseAmount,
        bool useLoyalPoints)
    {
        decimal totalDiscount = 0m;
        
        var noteList = new List<string>();
        
        // Segment discount
        if (customer.Segment == "Silver")
        {
            totalDiscount += baseAmount * 0.05m;
            noteList.Add("silver discount");
        } else if (customer.Segment == "Gold")
        {
            totalDiscount+= baseAmount *  0.10m;
            noteList.Add($"gold discount");
        } else if (customer.Segment == "Platinum")
        {
            totalDiscount+=baseAmount * 0.15m;
            noteList.Add($"platinum discount");
        } else if (customer.Segment == "Education" && plan.IsEducationEligible)
        {
            totalDiscount+=baseAmount * 0.20m;
            noteList.Add("education discount");
        }
        
        //loyalty
        if (customer.YearsWithCompany >= 5)
        {
            totalDiscount += baseAmount * 0.07m;
            noteList.Add($"long-term loyalty discount");
        }
        else if (customer.YearsWithCompany >= 2)
        {
            totalDiscount += baseAmount * 0.03m;
            noteList.Add($"basic loyalty discount");
            
        }
        
        // seat count
        
        if (seatCount >= 50)
        {
            totalDiscount += baseAmount * 0.12m;
            noteList.Add("large team discount");
        }
        else if (seatCount >= 20)
        {
            totalDiscount += baseAmount * 0.08m;
            noteList.Add($"small team discount");
        }
        else if (seatCount >= 10)
        {
            totalDiscount += baseAmount * 0.04m;
            noteList.Add($"small team discount");
        }
        
        // lolay points
        
        if (useLoyalPoints && customer.LoyaltyPoints > 0)
        {
            int pointsToUse = customer.LoyaltyPoints > 200 ? 200 : customer.LoyaltyPoints;
            totalDiscount += pointsToUse;
            noteList.Add($"loyalty points used: {pointsToUse}");
        }

        return new DiscountResult
        {
            Amount = totalDiscount,
            Notes = noteList.Count > 0 ? string.Join("; ", noteList) + "; " : ""
        };
        




    }
}