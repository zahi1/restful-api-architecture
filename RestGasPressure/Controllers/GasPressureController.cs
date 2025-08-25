using Microsoft.AspNetCore.Mvc;

namespace GasPressure;

/// <summary>
/// Controller for managing gas pressure operations. This controller handles requests from clients for mass management and pressure retrieval.
/// </summary>
[Route("/gasPressure")]
[ApiController]
public class GasPressureController : ControllerBase
{
    /// <summary>
    /// Service logic for gas pressure management. This is instantiated in the server setup and received through DI in the constructor.
    /// </summary>
    private readonly GasPressureLogic mLogic;

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="logic">Injected logic instance for managing gas pressure operations.</param>
    public GasPressureController(GasPressureLogic logic)
    {
        this.mLogic = logic;
    }

    /// <summary>
    /// Increase the gas mass from the input client.
    /// </summary>
    /// <param name="mass">Amount of mass to add to the container.</param>
    /// <returns>OK if operation successful</returns>
    [HttpPost("/increaseMass")]
    public ActionResult IncreaseMass(double mass)
    {
        mLogic.IncreaseMass(mass);
        return Ok();
    }

    /// <summary>
    /// Decrease the gas mass from the output client.
    /// </summary>
    /// <param name="mass">Amount of mass to remove from the container.</param>
    /// <returns>OK if operation successful</returns>
    [HttpPost("/decreaseMass")]
    public ActionResult DecreaseMass(double mass)
    {
        mLogic.DecreaseMass(mass);
        return Ok();
    }

    /// <summary>
    /// Get the current pressure inside the gas container.
    /// </summary>
    /// <returns>Current pressure as a double value</returns>
    [HttpGet("/getPressure")]
    public ActionResult<double> GetPressure()
    {
        return mLogic.GetPressure();
    }

    /// <summary>
    /// Check if the gas container has been destroyed due to high or low pressure.
    /// </summary>
    /// <returns>True if container is destroyed, otherwise false</returns>
    [HttpGet("/isContainerDestroyed")]
    public ActionResult<bool> IsContainerDestroyed()
    {
        return mLogic.IsDestroyed();
    }
}
