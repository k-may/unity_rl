using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Sensors;
using UnityEngine;
using UnityEngine.InputSystem;


public class RollingAgent : Agent
{
	public Transform Target;
    protected Rigidbody rBody;
	public float forceMultiplier = 1.0f;

	InputAction moveAction;

	// Start is called once before the first execution of Update after the MonoBehaviour is created
	void Start()
    {
        rBody = GetComponent<Rigidbody>();
		moveAction = InputSystem.actions.FindAction("Move");
	}

	public override void OnEpisodeBegin()
	{
		if(transform.localPosition.y < 0)
		{
			rBody.angularVelocity = Vector3.zero;
			rBody.linearVelocity = Vector3.zero;
			transform.localPosition = new Vector3(0, 0.5f, 0);
		}

		Target.localPosition = new Vector3(Random.value * 8 - 4, 0.5f, Random.value * 8 - 4);
	}

	public override void CollectObservations(VectorSensor sensor)
	{

		sensor.AddObservation(transform.localPosition);
		sensor.AddObservation(Target.localPosition);

		// Agent velocity
		sensor.AddObservation(rBody.linearVelocity.x);
		sensor.AddObservation(rBody.linearVelocity.z);
	}

	public override void OnActionReceived(ActionBuffers actions)
	{
		Vector3 controlSignal = Vector3.zero;
		controlSignal.x = actions.ContinuousActions[0];
		controlSignal.z = actions.ContinuousActions[1];
		rBody.AddForce(controlSignal * forceMultiplier);

		float distanceToTarget = Vector3.Distance(transform.localPosition, Target.localPosition);

		if(distanceToTarget < 1.42f)
		{
			SetReward(1.0f);
			EndEpisode();
		}
		else if(transform.localPosition.y < 0)
		{
			EndEpisode();
		}
	}

	public override void Heuristic(in ActionBuffers actionsOut)
	{
		var continuousActionsOut = actionsOut.ContinuousActions;

		Vector2 moveValue = moveAction.ReadValue<Vector2>();
		continuousActionsOut[0] = moveValue[0];
		continuousActionsOut[1] = moveValue[1];
	}
}
