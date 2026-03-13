using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Player : MonoBehaviour
{
    public GameObject ricePaddyTilePrefab;

    public int riceAmount;
    public TextMeshProUGUI riceText;
    public TextMeshProUGUI unitNameText;
    public TextMeshProUGUI unitDescText;

    public Unit selectedUnit;

    public LayerMask groundLayer;
    public LayerMask unitLayer;

    private void Start()
    {
        unitNameText.text = "";
        unitDescText.text = "";
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            HandleLeftClick();
        }

        if (Input.GetMouseButtonDown(1))
        {
            HandleRightClick();
        }

        riceText.text = "Rice: " + riceAmount;
    }

    void HandleLeftClick()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, 9999, unitLayer))
        {
            // Try selecting a unit
            Unit unit = hit.collider.GetComponent<Unit>();

            if (unit != null && unit.team == 1)
            {
                SelectUnit(unit);

                unitNameText.text = unit.unitName;
                unitDescText.text = unit.description;
                return;
            }
            else
            {
                if(selectedUnit)
                selectedUnit.SetSelected(false);
                selectedUnit = null;

                unitNameText.text = "";
                unitDescText.text = "";
            }
        }
        else if (Physics.Raycast(ray, out hit, 9999, groundLayer))
        {
            Tile tile = hit.collider.GetComponent<Tile>();

            if (tile != null && tile.isMudTile)
            {
                Vector3 thisTilePos = tile.transform.position;

                Destroy(tile.gameObject);
                Instantiate(ricePaddyTilePrefab, thisTilePos, Quaternion.identity);
            }
        }
    }

    void HandleRightClick()
    {
        if (selectedUnit == null)
            return;

        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, 9999, unitLayer))
        {
            Unit unit = hit.collider.GetComponent<Unit>();

            if (unit != null && unit.team == 1)
            {
                return;
            }
            else
            {
                //attack
            }
        }
        else if (Physics.Raycast(ray, out hit, 9999, groundLayer))
        {
            Tile tile = hit.collider.GetComponent<Tile>();

            if (tile.isMountainTile || tile.isWaterTile) return;

            selectedUnit.anchorPosition = new Vector3(hit.point.x, selectedUnit.unitY, hit.point.z);
        }
    }

    void SelectUnit(Unit unit)
    {
        if (selectedUnit != null)
            selectedUnit.SetSelected(false);

        selectedUnit = unit;
        selectedUnit.SetSelected(true);
    }
}
