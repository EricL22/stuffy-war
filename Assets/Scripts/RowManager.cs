using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class RowManager : MonoBehaviour
{
    public static RowManager instance;

    public float playerRootX = -35f; // Starting x-position for the first row
    public float enemyRootX = 35f;
    public float rowSpacingX = 1.5f; // Horizontal spacing between rows
    public float lowerY = -4.7f;
    public float upperY = -2.8f;

    private List<List<GameObject>> playerRows = new List<List<GameObject>>();
    private List<List<GameObject>> enemyRows = new List<List<GameObject>>();
    private List<GameObject> playerGuardRow = new List<GameObject>();
    private List<GameObject> enemyGuardRow = new List<GameObject>();

    private void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);
    }

    public void UpdateFurthestX(Team team, float posX)
    {
        if (team == Team.Player && posX + 2f > playerRootX)
        {
            playerRootX = posX + 2f;
            RecalculateRowX(team);
        }
        if (team == Team.Enemy && posX - 2f < enemyRootX)
        {
            enemyRootX = posX - 2f;
            RecalculateRowX(team);
        }
    }

    public Vector3 RegisterUnitWithTarget(GameObject unit)
    {
        Team t = unit.GetComponent<UnitController>().team;
        List<List<GameObject>> rows = GetTeamList(t);
        float startXPosition = GetTeamX(t);

        // Find the row that will have the most of the same type of unit
        int targetRowIndex = FindBestRow(rows, unit);

        // Add the unit to the appropriate row
        AddToRow(rows[targetRowIndex], unit);

        // Calculate the y-position for the new unit based on the row's existing units
        float targetYPosition = CalculateYPositionForRow(rows[targetRowIndex].Count, rows[targetRowIndex].Count - 1);

        // Calculate the x-position for the new unit
        float targetXPosition = t == Team.Player ? startXPosition - rowSpacingX * targetRowIndex
            : startXPosition + rowSpacingX * targetRowIndex;

        // Save the row index for easy removal in case of death
        unit.GetComponent<UnitController>().rowIndex = targetRowIndex;

        return new Vector3(targetXPosition, targetYPosition);
    }

    public void UnregisterUnit(GameObject unit, int rowIndex)
    {
        Team t = unit.GetComponent<UnitController>().team;
        List<List<GameObject>> rows = GetTeamList(t);
        rows[rowIndex].Remove(unit);

        // Reshuffle rows to fill up the front
        for (int i = 0; i < rows.Count; i++)
        {
            if (rows[i].Count == 0)
            {
                for (int j = i + 1; j < rows.Count; j++)
                {
                    // update the row index for all units in subsequent rows
                    foreach (GameObject existing in rows[j])
                    {
                        existing.GetComponent<UnitController>().rowIndex--;
                    }
                }
                rows.RemoveAt(i);
                i--;
            }
            else
            {
                while (rows[i].Count < 6)
                {
                    var unitCount = CountEachUnitTypeInRow(rows[i]);
                    var mostFrequentUnitType = unitCount.OrderByDescending(x => x.Value).FirstOrDefault().Key;
                    bool unitMoved = false;

                    // Check subsequent rows for units to fill the current row
                    // Since there is an outer while loop we have to limit adding one unit per iteration
                    for (int j = i + 1; j < rows.Count; j++)
                    {
                        // Look for units of the same type as the most common in the current row
                        GameObject matchingUnit = rows[j].Find(unit => unit.name == mostFrequentUnitType);
                            //?? rows[j].Count > 0 ? rows[j][0] : null;

                        if (matchingUnit != null)
                        {
                            // Move the unit to the current row
                            rows[j].Remove(matchingUnit);
                            rows[i].Add(matchingUnit);

                            // Update the rowIndex of the moved unit
                            matchingUnit.GetComponent<UnitController>().rowIndex = i;

                            unitMoved = true;
                            break; // Exit the inner loop as we've added a unit
                        }
                    }

                    // If no units are found in any subsequent row then we stop filling
                    if (!unitMoved) break;
                }
            }
        }

        // Recalculate positions based on reassignment
        RecalculateRowX(t);
        RecalculateRowY(t);
    }

    public void RegisterGuard(GameObject unit)
    {
        Team t = unit.GetComponent<UnitController>().team;
        List<GameObject> row = t == Team.Player ? playerGuardRow : enemyGuardRow;
        float rootX = t == Team.Player ? -34f : 34f;

        row.Add(unit);
        unit.GetComponent<UnitController>().holdPos.x = rootX;
        for (int i = 0; i < row.Count; i++)
        {
            row[i].GetComponent<UnitController>().holdPos.y = CalculateYPositionForRow(row.Count, i);
        }
    }

    public void UnregisterGuard(GameObject unit)
    {
        Team t = unit.GetComponent<UnitController>().team;
        List<GameObject> row = t == Team.Player ? playerGuardRow : enemyGuardRow;
        row.Remove(unit);
    }

    private void RecalculateRowX(Team t)
    {
        List<List<GameObject>> rows = GetTeamList(t);
        float startXPosition = GetTeamX(t);

        foreach (var row in rows)
        {
            foreach (var go in row)
            {
                var unit = go.GetComponent<UnitController>();
                int targetRowIndex = unit.rowIndex;
                float targetXPosition = t == Team.Player ? startXPosition - rowSpacingX * targetRowIndex
                    : startXPosition + rowSpacingX * targetRowIndex;
                unit.holdPos.x = targetXPosition;
            }
        }
    }

    private void RecalculateRowY(Team t)
    {
        List<List<GameObject>> rows = GetTeamList(t);

        foreach (var row in rows)
        {
            for (int i = 0; i < row.Count - 1; i++)
            {
                row[i].GetComponent<UnitController>().holdPos.y = CalculateYPositionForRow(row.Count, i);
            }
        }
    }

    private int FindBestRow(List<List<GameObject>> rows, GameObject unitPrefab)
    {
        // Try to place the unit in a row with the most of the same unit type
        int targetRowIndex = -1;
        int maxCount = 0;

        // Look for an existing row with the same unit type
        for (int i = 0; i < rows.Count; i++)
        {
            int currentCount = rows[i].FindAll(unit => unit.name == unitPrefab.name).Count;
            if (currentCount > maxCount && currentCount < 6)
            {
                maxCount = currentCount;
                targetRowIndex = i;
            }
        }

        // If no such row exists, create a new row
        // Prefer grouping but allow flexibility if the row with the most similar units is not ideal (less than half of the units)
        if (targetRowIndex == -1 || maxCount < (rows[targetRowIndex].Count / 2))
        {
            rows.Add(new List<GameObject>());
            targetRowIndex = rows.Count - 1;
        }

        return targetRowIndex;
    }

    private void AddToRow(List<GameObject> row, GameObject unit)
    {
        // If the row is full, find the least common unit and select one to replace
        // Then re-register the replaced unit
        // Important: this code should only run if there are more than one types of units!
        if (row.Count == 6)
        {
            // Group units by type and count the number of each type in the row
            var unitCount = CountEachUnitTypeInRow(row);

            // Find the least frequent unit type
            var leastFrequentUnitType = unitCount.OrderBy(x => x.Value).FirstOrDefault().Key;

            for (int i = 0; i < row.Count; i++)
            {
                GameObject unitToReplace = row[i];
                if (unitToReplace.name == leastFrequentUnitType)
                {
                    row.RemoveAt(i);
                    row.Insert(i, unit);
                    unitToReplace.GetComponent<UnitController>().holdPos = RegisterUnitWithTarget(unitToReplace);
                    break;
                }
            }
        }
        // If the row is not empty, recalculate y positions of all existing units
        else if (row.Count > 0)
        {
            row.Add(unit);
            for (int i = 0; i < row.Count - 1; i++)
            {
                row[i].GetComponent<UnitController>().holdPos.y = CalculateYPositionForRow(row.Count, i);
            }
        }
        else row.Add(unit);
    }

    private Dictionary<string, int> CountEachUnitTypeInRow(List<GameObject> row)
    {
        var unitCount = new Dictionary<string, int>();
        foreach (GameObject existing in row)
        {
            string unitType = existing.name;
            if (!unitCount.ContainsKey(unitType))
            {
                unitCount[unitType] = 0;
            }
            unitCount[unitType]++;
        }
        return unitCount;
    }

    private float CalculateYPositionForRow(int rowLength, int indexInRow)
    {
        // Adjust the y-position so that units are spaced evenly vertically
        float rowSpacingY = (upperY - lowerY) / (rowLength + 1);
        return upperY - rowSpacingY * (indexInRow + 1);
    }

    private List<List<GameObject>> GetTeamList(Team team)
    {
        switch (team)
        {
            case Team.Player:
                return playerRows;
            case Team.Enemy:
                return enemyRows;
            default:
                return null;
        }
    }

    private float GetTeamX(Team team)
    {
        switch (team)
        {
            case Team.Player:
                return playerRootX;
            case Team.Enemy:
                return enemyRootX;
            default:
                return 0f;
        }
    }
}
