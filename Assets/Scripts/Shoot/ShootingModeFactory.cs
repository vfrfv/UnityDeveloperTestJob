using System.Collections.Generic;
using UnityEngine;

public class ShootingModeFactory : MonoBehaviour
{
    [SerializeField] private GameObject _predictiveProjectilePrefab;
    [SerializeField] private GameObject _trajectoryProjectilePrefab;

    private List<IShootingMode> _modes;

    public List<IShootingMode> GetAllModes()
    {
        if (_modes != null) return _modes;

        _modes = new List<IShootingMode>();

        var predictive = new PredictiveShot();
        predictive.SetProjectilePrefab(_predictiveProjectilePrefab);

        var trajectory = new TrajectoryShooting();
        trajectory.SetProjectilePrefab(_trajectoryProjectilePrefab);

        _modes.Add(predictive);
        _modes.Add(trajectory);

        return _modes;
    }
}