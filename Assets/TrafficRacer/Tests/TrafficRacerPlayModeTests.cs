#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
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
        Touchscreen touchscreen;
        float originalTimeScale;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            originalTimeScale = Time.timeScale;
            Time.timeScale = 1;
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/TrafficRacer.unity", new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
            game = Object.FindFirstObjectByType<TrafficRacerGame>();
            // Rendering is checked separately; headless/editor software rendering can stall physics tests.
            game.followCamera.GetComponent<Camera>().enabled = false;
            game.hud.GetComponent<Canvas>().enabled = false;
            keyboard = InputSystem.AddDevice<Keyboard>();
            keyboard.MakeCurrent();
            yield return null;
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            if (keyboard != null) InputSystem.RemoveDevice(keyboard);
            if (touchscreen != null) InputSystem.RemoveDevice(touchscreen);
            touchscreen = null;
            Time.timeScale = originalTimeScale;
            yield return null;
        }

        void Keys(params Key[] keys) => InputSystem.QueueStateEvent(keyboard, new KeyboardState(keys));
        void ClearTraffic()
        {
            game.traffic.enabled = false;
            foreach (var vehicle in game.traffic.Vehicles) vehicle.gameObject.SetActive(false);
        }

        void EnableTouchscreen()
        {
            game.hud.GetComponent<Canvas>().enabled = true;
            touchscreen = InputSystem.AddDevice<Touchscreen>();
            Canvas.ForceUpdateCanvases();
        }
        Vector2 ButtonCenter(TouchHoldButton button)
        {
            var rect = (RectTransform)button.transform;
            return RectTransformUtility.WorldToScreenPoint(null, rect.TransformPoint(rect.rect.center));
        }
        void Touch(int id, UnityEngine.InputSystem.TouchPhase phase, Vector2 position)
        {
            InputSystem.QueueStateEvent(touchscreen, new TouchState { touchId = id, phase = phase, position = position });
        }

        [UnityTest]
        public IEnumerator TouchscreenSupportsSimultaneousPedalAndSteeringAndBrakePriority()
        {
            ClearTraffic();
            EnableTouchscreen();
            yield return null;
            var controls = game.hud.touchControls;
            float speed = game.player.Speed;
            float x = game.player.Body.position.x;
            Touch(1, UnityEngine.InputSystem.TouchPhase.Began, ButtonCenter(controls.throttle));
            Touch(2, UnityEngine.InputSystem.TouchPhase.Began, ButtonCenter(controls.right));
            yield return null;
            yield return null;
            Assert.IsTrue(controls.Throttle);
            Assert.AreEqual(1, controls.Steering);
            yield return new WaitForSeconds(0.5f);
            Assert.Greater(game.player.Speed, speed + 2);
            Assert.Greater(game.player.Body.position.x, x + 1);

            Touch(2, UnityEngine.InputSystem.TouchPhase.Ended, ButtonCenter(controls.right));
            yield return null;
            yield return null;
            Assert.AreEqual(0, controls.Steering);
            Assert.IsTrue(controls.Throttle, "Releasing steering must not release another finger's accelerator.");
            x = game.player.Body.position.x;
            Touch(3, UnityEngine.InputSystem.TouchPhase.Began, ButtonCenter(controls.left));
            yield return new WaitForSeconds(0.7f);
            Assert.AreEqual(-1, controls.Steering);
            Assert.Less(game.player.Body.position.x, x - 1);
            Touch(3, UnityEngine.InputSystem.TouchPhase.Ended, ButtonCenter(controls.left));

            speed = game.player.Speed;
            Touch(4, UnityEngine.InputSystem.TouchPhase.Began, ButtonCenter(controls.brake));
            yield return new WaitForSeconds(0.5f);
            Assert.IsTrue(controls.Throttle && controls.Brake);
            Assert.Less(game.player.Speed, speed - 3, "Brake must win over throttle.");
            Touch(4, UnityEngine.InputSystem.TouchPhase.Canceled, ButtonCenter(controls.brake));
            Touch(1, UnityEngine.InputSystem.TouchPhase.Ended, ButtonCenter(controls.throttle));
            yield return null;
            yield return null;
            Assert.IsFalse(controls.Throttle || controls.Brake);
        }

        [UnityTest]
        public IEnumerator TouchHoldsReleaseOnExitFocusPauseDisableAndRestart()
        {
            ClearTraffic();
            EnableTouchscreen();
            yield return null;
            var controls = game.hud.touchControls;
            Vector2 gas = ButtonCenter(controls.throttle);
            Touch(1, UnityEngine.InputSystem.TouchPhase.Began, gas);
            Touch(2, UnityEngine.InputSystem.TouchPhase.Began, gas);
            yield return null;
            yield return null;
            Touch(1, UnityEngine.InputSystem.TouchPhase.Ended, gas);
            yield return null;
            yield return null;
            Assert.IsTrue(controls.Throttle, "Two fingers on one button must be tracked separately.");
            Touch(2, UnityEngine.InputSystem.TouchPhase.Moved, new Vector2(Screen.width * 0.5f, Screen.height * 0.6f));
            yield return null;
            yield return null;
            Assert.IsFalse(controls.Throttle, "Dragging off the button must release it.");
            Touch(2, UnityEngine.InputSystem.TouchPhase.Ended, gas);
            yield return null;

            var pointer = new PointerEventData(EventSystem.current) { pointerId = 99, button = PointerEventData.InputButton.Left };
            controls.throttle.OnPointerDown(pointer);
            Assert.IsTrue(controls.Throttle);
            controls.throttle.SendMessage("OnApplicationFocus", false);
            Assert.IsFalse(controls.Throttle);
            controls.throttle.OnPointerDown(pointer);
            controls.throttle.SendMessage("OnApplicationPause", true);
            Assert.IsFalse(controls.Throttle);
            controls.throttle.OnPointerDown(pointer);
            controls.gameObject.SetActive(false);
            controls.gameObject.SetActive(true);
            Assert.IsFalse(controls.Throttle);

            controls.throttle.OnPointerDown(pointer);
            controls.left.OnPointerDown(pointer);
            game.EndRun();
            Assert.IsFalse(controls.gameObject.activeSelf);
            Assert.IsFalse(controls.throttle.IsPressed || controls.left.IsPressed);
            game.RestartRun();
            Assert.IsTrue(controls.gameObject.activeSelf);
            Assert.IsFalse(controls.Throttle || controls.Brake);
            Assert.AreEqual(0, controls.Steering);
            yield return null;
            Assert.IsFalse(controls.Throttle);
        }

        [UnityTest]
        public IEnumerator KeyboardAccelerationBrakingSteeringAndRoadBounds()
        {
            ClearTraffic();
            float initialSpeed = game.player.Speed;
            float initialX = game.player.Body.position.x;
            Keys(Key.W, Key.D);
            yield return new WaitForSeconds(0.8f);
            Assert.Greater(game.player.Speed, initialSpeed + 4);
            Assert.Greater(game.player.Body.position.x, initialX + 2);
            Assert.Greater(game.Distance, 10);
            Keys(Key.W, Key.D);
            yield return new WaitForSeconds(1.8f);
            Assert.That(game.player.Body.position.x, Is.EqualTo(game.player.MaximumX).Within(0.05f));
            Keys(Key.W, Key.A);
            yield return new WaitForSeconds(2.4f);
            Assert.That(game.player.Body.position.x, Is.EqualTo(-game.player.MaximumX).Within(0.05f));
            Keys(Key.S);
            yield return new WaitForSeconds(3);
            Assert.That(game.player.Speed, Is.EqualTo(0).Within(0.01f));
            Assert.That(game.player.Body.position.y, Is.EqualTo(0.8f).Within(0.01f));
            Assert.Less(Quaternion.Angle(game.player.Body.rotation, Quaternion.identity), 0.01f);
        }

        [UnityTest]
        public IEnumerator RealCollisionStopsTrafficAndButtonAndKeyboardRestart()
        {
            ClearTraffic();
            var vehicle = game.traffic.Vehicles[0];
            vehicle.Spawn(1, game.laneWidth, game.player.Body.position.z + 9f, 1, game.traffic.vehicleColors[0]);
            yield return new WaitForSeconds(0.5f);
            Assert.IsFalse(game.IsRunning, "Actual collider contact must end the run.");
            Assert.IsTrue(game.hud.gameOverPanel.activeSelf);
            game.traffic.enabled = true;
            Vector3 playerPosition = game.player.Body.position;
            Vector3 trafficPosition = vehicle.Position;
            double distance = game.Distance;
            yield return new WaitForSeconds(0.2f);
            Assert.AreEqual(playerPosition, game.player.Body.position);
            Assert.AreEqual(trafficPosition, vehicle.Position);
            Assert.AreEqual(distance, game.Distance);
            ExecuteEvents.Execute(game.hud.restartButton.gameObject,
                new PointerEventData(EventSystem.current) { button = PointerEventData.InputButton.Left }, ExecuteEvents.pointerClickHandler);
            Assert.IsTrue(game.IsRunning);
            Assert.IsFalse(game.hud.gameOverPanel.activeSelf);
            Assert.That(game.Distance, Is.EqualTo(0).Within(0.01));
            yield return new WaitForSeconds(0.15f);
            Assert.IsTrue(game.IsRunning, "Pooled cars must not respawn on the player.");
            Assert.Greater(game.Distance, 0);
            game.EndRun();
            Keys(Key.R);
            yield return null;
            yield return null;
            Assert.IsTrue(game.IsRunning);
        }

        [UnityTest]
        public IEnumerator RestartAfterRoadRecyclingKeepsPlayerCameraAndRoadTogether()
        {
            // Include repeated button/keyboard restarts, and a run that crosses the origin shift.
            float[] crashPositions = { 1200, 1900, 2200, 1400 };
            for (int i = 0; i < crashPositions.Length; i++)
            {
                ClearTraffic();
                Keys();
                game.player.Body.position = new Vector3(-game.laneWidth * 0.5f, 0.8f, crashPositions[i]);
                yield return new WaitForFixedUpdate();
                yield return null;
                yield return null;
                Assert.Greater(game.Distance, 1000);
                Assert.Greater(game.road.segments.Min(s => s.position.z), 0,
                    "The road must have recycled before testing restart.");
                game.EndRun();
                if (i % 2 == 0)
                {
                    ExecuteEvents.Execute(game.hud.restartButton.gameObject,
                        new PointerEventData(EventSystem.current) { button = PointerEventData.InputButton.Left }, ExecuteEvents.pointerClickHandler);
                    Assert.Less(Vector3.Distance(game.player.transform.position, game.player.Body.position), 0.01f,
                        "Restart must synchronize the rendered and physics poses in the same frame.");
                    Assert.That(game.followCamera.transform.position.z, Is.EqualTo(game.followCamera.offset.z).Within(0.01f));
                }
                else
                {
                    Keys(Key.R);
                }
                yield return null;
                yield return null;
                Assert.IsTrue(game.IsRunning);
                Assert.Less(game.Distance, 40);
                Assert.Less(Vector3.Distance(game.followCamera.transform.position, game.player.transform.position), 35);
                for (int frame = 0; frame < 5; frame++)
                {
                    Assert.IsTrue(game.road.segments.Any(s =>
                        Mathf.Abs(s.position.z - game.player.Body.position.z) <= game.road.segmentLength * 0.5f),
                        "Road recycling must not move the reset road ahead of the player.");
                    yield return null;
                }
            }
        }

        [UnityTest]
        public IEnumerator TrafficPoolingSafeGroupsAndFloatingOriginSurviveFiveKilometres()
        {
            game.player.startingSpeed = game.player.maximumSpeed;
            game.player.coastDeceleration = 0;
            game.RestartRun();
            // This is a traffic/road soak test; collision behavior is tested separately above.
            foreach (var car in game.traffic.Vehicles) car.GetComponent<Collider>().enabled = false;
            int initialSpawned = game.traffic.TotalSpawned;
            int poolCount = game.traffic.Vehicles.Count;
            Time.timeScale = 20;
            double previousDistance = 0;
            float deadline = Time.realtimeSinceStartup + 45;
            while (game.Distance < 5100 && Time.realtimeSinceStartup < deadline)
            {
                yield return null;
                Assert.IsTrue(game.IsRunning);
                Assert.GreaterOrEqual(game.Distance, previousDistance);
                previousDistance = game.Distance;
                Assert.AreEqual(poolCount, game.traffic.Vehicles.Count);
                var active = game.traffic.Vehicles.Where(v => v.gameObject.activeSelf).ToArray();
                foreach (var car in active)
                {
                    Assert.Greater(car.Speed, 0);
                    Assert.That(car.Position.x, Is.EqualTo((car.Lane - 1.5f) * game.laneWidth).Within(0.01f));
                    Assert.LessOrEqual(active.Count(v => Mathf.Abs(v.Position.z - car.Position.z) < 5), 2);
                    foreach (var other in active)
                        if (other != car && other.Lane == car.Lane)
                            Assert.Greater(Mathf.Abs(car.Position.z - other.Position.z), 10);
                }
                Assert.IsTrue(game.road.segments.Any(s => Mathf.Abs(s.position.z - game.player.Body.position.z) < game.road.segmentLength));
            }
            Assert.GreaterOrEqual(game.Distance, 5100);
            Assert.Less(game.player.Body.position.z, 2001);
            Assert.Greater(game.traffic.TotalSpawned, initialSpawned + 20);
            Assert.AreEqual(10, game.road.segments.Length);
            // Coroutine resumes before LateUpdate; let the camera settle at real-time speed.
            Time.timeScale = 1;
            yield return new WaitForSeconds(0.8f);
            yield return null;
            Assert.Less(Vector3.Distance(game.followCamera.transform.position, game.player.transform.position), 50);
        }

        [UnityTest]
        public IEnumerator TrafficAdvancesWhenPlayerStopsAndHighSpeedSweepStillHits()
        {
            game.player.startingSpeed = 0;
            game.RestartRun();
            var car = game.traffic.Vehicles.First(v => v.gameObject.activeSelf);
            float z = car.Position.z;
            yield return new WaitForSeconds(0.3f);
            Assert.Greater(car.Position.z, z + 3);
            Assert.That(game.Distance, Is.EqualTo(0).Within(0.01));
            ClearTraffic();
            game.player.maximumSpeed = 1500;
            game.player.startingSpeed = 1500;
            game.player.ResetVehicle();
            car.Spawn(1, game.laneWidth, 15, 1, game.traffic.vehicleColors[0]);
            Physics.SyncTransforms();
            yield return new WaitForFixedUpdate();
            yield return new WaitForFixedUpdate();
            Assert.IsFalse(game.IsRunning, "Swept collider must catch a car crossed within one physics step.");
        }
    }
}
#endif
