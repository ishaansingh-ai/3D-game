using System.Collections.Generic;
using UnityEngine;

public class CarSwitcher : MonoBehaviour
{
    public List<CarController> cars = new List<CarController>();

    private int currentIndex = 0;

    public CameraFollow cameraFollow; // drag your camera script here

    void Start()
    {
        ActivateCar(currentIndex);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.C))
        {
            SwitchCar();
        }
    }

    void SwitchCar()
    {
        // deactivate current
        cars[currentIndex].isActive = false;

        // next index
        currentIndex++;
        if (currentIndex >= cars.Count)
            currentIndex = 0;

        ActivateCar(currentIndex);
    }

    void ActivateCar(int index)
    {
        var car = cars[index];

        car.isActive = true;

        // ⭐ Reset physics (VERY important for WheelColliders)
        Rigidbody rb = car.GetComponent<Rigidbody>();
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        // ⭐ switch camera
        cameraFollow.SetTarget(car.transform);

        Debug.Log("Driving: " + car.name);
    }
}