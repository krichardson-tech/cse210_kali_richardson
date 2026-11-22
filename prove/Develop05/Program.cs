using System;

class Program
{
    static void Main(string[] args)
    {
        List<BaseGoal> goalList = new List<BaseGoal>();
        Goals goals = new Goals(goalList, "", 0);
        Menu menu = new Menu();

        int choice = 0;

        while (choice != 6)
        {
            goals.DisplayScore();

            choice = menu.DisplayMenu();

            if (choice == 1)
            {
                int choice2 = menu.DisplayGoalMenu();

                if (choice2 == 1)
                {
                    SimpleGoal goal = new SimpleGoal();
                    goals.AddGoal(goal);
                }
                else if (choice2 == 2)
                {
                    EternalGoal goal = new EternalGoal();
                    goals.AddGoal(goal);
                }
                else if (choice2 == 3)
                {
                    ChecklistGoal goal = new ChecklistGoal();
                    goals.AddGoal(goal);
                }
            }
            else if (choice == 2)
            {
                goals.DisplayGoals();
            }
            else if (choice == 3)
            {
                goals.SaveGoals();
            }
            else if (choice == 4)
            {
                goals.LoadGoals();
            }
            else if (choice == 5)
            {
                goals.RecordEvent();
            }
        }
    }
}