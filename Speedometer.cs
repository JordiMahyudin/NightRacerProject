using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Speedometer : MonoBehaviour
{

    private const float MAX_SPEED_ANGLE = -20;
    private const float ZERO_SPEED_ANGLE = 230;

    private Transform needleTranform;
    private Transform speedLabelTemplateTransform;

    private float speedMax;
    private float speed;

    private void Awake()
    {
        //zoekt de namen op van objecten die dit script nodig heeft
        needleTranform = transform.Find("needle");
        speedLabelTemplateTransform = transform.Find("speedLabelTemplate");
        speedLabelTemplateTransform.gameObject.SetActive(false);

        speed = 0f;
        speedMax = 200f;

        CreateSpeedLabels();
    }

    private void Update()
    {
        HandlePlayerInput();
        needleTranform.eulerAngles = new Vector3(0, 0, GetSpeedRotation());
    }

    private void HandlePlayerInput()
    {

        //wannneer deze knop wordt ingedrukt gaat de snelheidsmeter omhoog
        if (Input.GetKey(KeyCode.W))
        {
            float acceleration = 30f;
            speed += acceleration * Time.deltaTime;
        }
        //wanneer er niks wordt gedaan en de speed naar beneden gaat gaat de snelheids meter ook omlaag
        else
        {
            float deceleration = 200f;
            speed -= deceleration * Time.deltaTime;
        }
        //wanneer deze key wordt ingedrukt gaat de snelheidsmeter sneller omlaag en de snelheid komt hierdoor sneller tot stilstand
        if (Input.GetKey(KeyCode.S))
        {
            float brakeSpeed = 200f;
            speed -= brakeSpeed * Time.deltaTime;
        }

        speed = Mathf.Clamp(speed, 0f, speedMax);
    }

    private void CreateSpeedLabels()
    {
        //dit print elk getal op de goede plek van 0 tot 200 en zet de rotation ook goed
        int labelAmount = 10;
        float totalAngleSize = ZERO_SPEED_ANGLE - MAX_SPEED_ANGLE;

        for (int i = 0; i <= labelAmount; i++)
        {
            Transform speedLabelTransform = Instantiate(speedLabelTemplateTransform, transform);
            float labelSpeedNormalized = (float)i / labelAmount;
            float speedLabelAngle = ZERO_SPEED_ANGLE - labelSpeedNormalized * totalAngleSize;
            speedLabelTransform.eulerAngles = new Vector3(0, 0, speedLabelAngle);
            speedLabelTransform.Find("speedText").GetComponent<Text>().text = Mathf.RoundToInt(labelSpeedNormalized * speedMax).ToString();
            speedLabelTransform.Find("speedText").eulerAngles = Vector3.zero;
            speedLabelTransform.gameObject.SetActive(true);
        }

        needleTranform.SetAsLastSibling();
    }

    private float GetSpeedRotation()
    {
        //bepaald de speed hoesnel de wijzer draaid
        float totalAngleSize = ZERO_SPEED_ANGLE - MAX_SPEED_ANGLE;

        float speedNormalized = speed / speedMax;

        return ZERO_SPEED_ANGLE - speedNormalized * totalAngleSize;
    }
}
