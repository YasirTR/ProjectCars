#if UNITY_EDITOR
using System.Collections;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace CarsTrainer.TrafficRacer.Tests
{
    public sealed class TrafficRacerPlayModeTests
    {
        TrafficRacerGame game;
        Keyboard keyboard;
        [UnitySetUp] public IEnumerator Setup()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/TrafficRacer.unity", new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
            game = Object.FindFirstObjectByType<TrafficRacerGame>();
            keyboard = InputSystem.AddDevice<Keyboard>();
            game.traffic.enabled = false;
            foreach (var car in game.traffic.Vehicles) car.gameObject.SetActive(false);
            yield return new WaitForSeconds(0.5f);
        }
        [TearDown] public void Cleanup() { if (keyboard != null) InputSystem.RemoveDevice(keyboard); }
        [UnityTest] public IEnumerator WheelsDriveSteerBrakeAndReadLiveStats()
        {
            var car = game.player.movement;
            Assert.IsFalse(game.player.Body.isKinematic);
            Assert.IsTrue(car.rearLeft.isGrounded);
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.W));
            yield return new WaitForSeconds(3);
            Assert.Greater(game.player.Speed, 2);
            Assert.Greater(game.Distance, 3);
            game.player.stats.torque = 900;
            game.player.stats.grip = 15;
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.W, Key.D));
            yield return new WaitForSeconds(0.3f);
            Assert.AreEqual(900, car.rearLeft.motorTorque);
            Assert.Greater(car.frontLeft.steerAngle, 0);
            Assert.AreEqual(15, car.maxSteerAngle);
            float speed = game.player.Speed;
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.S));
            yield return new WaitForSeconds(1);
            Assert.Less(game.player.Speed, speed);
            Assert.Greater(car.rearLeft.brakeTorque, 0);
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.W));
            yield return new WaitForSeconds(0.2f);
            Assert.AreEqual(0, car.rearLeft.brakeTorque);
            game.player.stats.maxSpeed = 1;
            yield return new WaitForSeconds(0.1f);
            Assert.AreEqual(0, car.rearLeft.motorTorque);
        }
        [UnityTest] public IEnumerator CollisionAndDistantRestartResetPhysicsAndRoad()
        {
            var traffic = game.traffic.Vehicles[0];
            traffic.Spawn(1, game.laneWidth, game.player.Body.position.z, 1, game.traffic.vehicleColors[0]);
            Physics.SyncTransforms();
            yield return new WaitForFixedUpdate();
            yield return new WaitForFixedUpdate();
            Assert.IsFalse(game.IsRunning);
            Assert.IsTrue(game.player.Body.isKinematic);
            Assert.IsFalse(game.player.movement.enabled);
            game.RestartRun();
            game.player.Teleport(new Vector3(-1.75f, 0.85f, 1200));
            yield return null;
            game.EndRun();
            game.RestartRun();
            Assert.AreEqual(0, game.player.Body.position.z);
            Assert.AreEqual(0, game.player.transform.position.z);
            Assert.IsFalse(game.player.Body.isKinematic);
            Assert.AreEqual(Vector3.zero, game.player.Body.linearVelocity);
            Assert.AreEqual(-60, game.road.segments[0].position.z);
            Assert.IsTrue(game.player.movement.enabled);
        }
        [UnityTest] public IEnumerator TouchInputsReachCarMovementAndReleaseOnRestart()
        {
            var controls = game.hud.touchControls;
            var pointer = new UnityEngine.EventSystems.PointerEventData(UnityEngine.EventSystems.EventSystem.current)
                { pointerId = 12, button = UnityEngine.EventSystems.PointerEventData.InputButton.Left };
            controls.throttle.OnPointerDown(pointer);
            controls.right.OnPointerDown(pointer);
            yield return new WaitForFixedUpdate();
            yield return new WaitForFixedUpdate();
            Assert.Greater(game.player.movement.rearRight.motorTorque, 0);
            Assert.Greater(game.player.movement.frontRight.steerAngle, 0);
            controls.brake.OnPointerDown(pointer);
            yield return new WaitForFixedUpdate();
            yield return new WaitForFixedUpdate();
            Assert.AreEqual(0, game.player.movement.rearRight.motorTorque);
            Assert.Greater(game.player.movement.frontRight.brakeTorque, 0);
            game.EndRun(); game.RestartRun();
            Assert.IsFalse(controls.Throttle || controls.Brake);
            Assert.AreEqual(0, controls.Steering);
        }
    }
}
#endif
