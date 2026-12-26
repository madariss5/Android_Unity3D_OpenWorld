using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace Hafen.Runtime
{
    public static class HafenBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void StartGame()
        {
            if (Object.FindObjectOfType<HafenWorld>() != null) return;
            var root = new GameObject("HAFENKURVE_RUNTIME");
            root.AddComponent<HafenWorld>();
        }
    }

    public sealed class HafenWorld : MonoBehaviour
    {
        public static HafenWorld Instance;
        public VehicleController Player { get; private set; }
        private readonly List<VehicleController> cars = new List<VehicleController>();
        private int selectedCar;
        private bool garageOpen;
        private Text hud;
        private Text garageLabel;
        private Canvas canvas;
        private Material roadMat, groundMat, buildingMat, glassMat, tireMat;

        private readonly string[] carNames = { "BMW M3 E46" };
        private readonly Color[] carColors = { new Color(.12f,.15f,.19f) };

        private void Awake()
        {
            Instance = this;
            Application.targetFrameRate = 60;
            QualitySettings.vSyncCount = 0;
            QualitySettings.antiAliasing = 2;
            CreateMaterials();
            CreateEnvironment();
            CreateLighting();
            for (int i = 0; i < carNames.Length; i++)
            {
                var car = CreateCar(i, new Vector3(i * 4f, .02f, -5f), i == 0);
                cars.Add(car);
                if (i != 0) car.gameObject.SetActive(false);
            }
            Player = cars[0];
            Player.transform.position = new Vector3(0, .02f, 0);
            Player.gameObject.name = "PLAYER_VEHICLE";
            CreateTraffic();
            CreateCamera();
            CreateUI();
        }

        private Material MakeMat(Color c, float metallic, float smooth)
        {
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            var m = new Material(shader);
            m.color = c;
            if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", metallic);
            if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", smooth);
            return m;
        }

        private void CreateMaterials()
        {
            roadMat = MakeMat(new Color(.105f,.115f,.13f), .05f, .35f);
            groundMat = MakeMat(new Color(.19f,.27f,.19f), 0f, .2f);
            buildingMat = MakeMat(new Color(.25f,.28f,.31f),.1f,.3f);
            glassMat = MakeMat(new Color(.045f,.075f,.095f,.82f), .15f, .88f);
            tireMat = MakeMat(new Color(.025f,.028f,.03f), 0f, .25f);
            
        }

        private GameObject Cube(string name, Vector3 pos, Vector3 scale, Material mat, Transform parent = null)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name; go.transform.position = pos; go.transform.localScale = scale;
            if (parent != null) go.transform.SetParent(parent, true);
            go.GetComponent<Renderer>().sharedMaterial = mat;
            return go;
        }

        private void CreateEnvironment()
        {
            Cube("Terrain_Base", new Vector3(0,-.7f,0), new Vector3(420,1f,420), groundMat);
            for (int i=-4;i<=4;i++)
            {
                Cube("Road_NorthSouth_"+i, new Vector3(i*34f,-.16f,0), new Vector3(11f,.22f,360f), roadMat);
                Cube("Road_EastWest_"+i, new Vector3(0,-.15f,i*34f), new Vector3(360f,.22f,11f), roadMat);
                for (int j=-4;j<=4;j++)
                {
                    if ((i+j)%2==0)
                    {
                        var block = Cube("City_Block", new Vector3(i*34f+17f,1.8f,j*34f+17f),
                            new Vector3(13f,Random.Range(3f,13f),13f), buildingMat);
                        block.transform.position = new Vector3(block.transform.position.x, block.transform.localScale.y/2f-.2f, block.transform.position.z);
                    }
                }
            }
            var markingMat = MakeMat(new Color(.82f,.79f,.65f),0,.2f);
            for (int i=-4;i<=4;i++)
            {
                Cube("Road_Centerline_NS_"+i,new Vector3(i*34f,-.035f,0),new Vector3(.12f,.025f,360f),markingMat);
                Cube("Road_Centerline_EW_"+i,new Vector3(0,-.03f,i*34f),new Vector3(360f,.025f,.12f),markingMat);
            }
        }

        private void CreateLighting()
        {
            RenderSettings.ambientLight = new Color(.48f,.5f,.54f);
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(.55f,.62f,.69f);
            RenderSettings.fogDensity = .0018f;
            var sun = new GameObject("Sun").AddComponent<Light>();
            sun.type = LightType.Directional; sun.intensity = 1.15f;
            sun.transform.rotation = Quaternion.Euler(48f,-32f,0f);
        }

        private VehicleController CreateCar(int index, Vector3 pos, bool isPlayer)
        {
            var root = new GameObject(carNames[index]);
            root.transform.position = pos;
            bool realModel = false;
            GameObject modelPrefab = Resources.Load<GameObject>("Vehicles/BMW_M3_E46");
            if (modelPrefab != null)
            {
                var visual = Instantiate(modelPrefab, root.transform, false);
                visual.name = "BMW_E46_Visual";
                visual.transform.localPosition = Vector3.zero;
                visual.transform.localRotation = Quaternion.identity;
                visual.transform.localScale = Vector3.one;
                realModel = true;
            }
            else
            {
                Debug.LogError("BMW M3 E46 prefab fehlt. glTFast-Import prüfen: Assets/Resources/Vehicles/BMW_M3_E46.prefab");
                var body = Cube("Body_Main_Fallback", Vector3.zero, new Vector3(1.9f,.55f,4.2f), MakeMat(carColors[index],.72f,.82f), root.transform);
                body.transform.localPosition = new Vector3(0,.68f,0);
                var cabin = Cube("Cabin_Fallback",Vector3.zero,new Vector3(1.55f,.68f,1.95f),glassMat,root.transform);
                cabin.transform.localPosition = new Vector3(0,1.22f,-.22f);
                var bonnet = Cube("Bonnet_Fallback",Vector3.zero,new Vector3(1.78f,.18f,1.1f),MakeMat(carColors[index],.75f,.85f),root.transform);
                bonnet.transform.localPosition = new Vector3(0,.98f,1.32f);
                var rear = Cube("Rear_Deck_Fallback",Vector3.zero,new Vector3(1.78f,.17f,.8f),MakeMat(carColors[index],.75f,.85f),root.transform);
                rear.transform.localPosition = new Vector3(0,.98f,-1.55f);
            }

            var wc = new List<WheelCollider>();
            var wheelMeshes = new List<Transform>();
            Vector3[] wheelPos =
            {
                new Vector3(-.77f,.36f,1.65f), new Vector3(.77f,.36f,1.65f),
                new Vector3(-.77f,.36f,-1.25f), new Vector3(.77f,.36f,-1.25f)
            };
            for(int w=0;w<4;w++)
            {
                var wheel = new GameObject("WheelCollider_"+w);
                wheel.transform.SetParent(root.transform,false);
                wheel.transform.localPosition=wheelPos[w];
                var col=wheel.AddComponent<WheelCollider>();
                col.radius=.34f;
                col.suspensionDistance=.18f;
                col.mass=22f;
                col.wheelDampingRate=1.1f;
                col.forceAppPointDistance=.12f;
                JointSpring spring=col.suspensionSpring;
                spring.spring=35000f; spring.damper=4500f; spring.targetPosition=.5f;
                col.suspensionSpring=spring;
                WheelFrictionCurve forward=col.forwardFriction;
                forward.stiffness=1.35f; col.forwardFriction=forward;
                WheelFrictionCurve sideways=col.sidewaysFriction;
                sideways.stiffness=1.6f; col.sidewaysFriction=sideways;
                col.ConfigureVehicleSubsteps(5,12,15);
                wc.Add(col);

                if (!realModel)
                {
                    var visual=GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                    visual.name="WheelMesh_Fallback_"+w;
                    visual.transform.SetParent(root.transform,false);
                    visual.transform.localPosition=wheelPos[w];
                    visual.transform.localRotation=Quaternion.Euler(0,0,90);
                    visual.transform.localScale=new Vector3(.68f,.14f,.68f);
                    visual.GetComponent<Renderer>().sharedMaterial=tireMat;
                    Object.Destroy(visual.GetComponent<Collider>());
                    wheelMeshes.Add(visual.transform);
                }
            }

            if (realModel)
            {
                var chassis = root.AddComponent<BoxCollider>();
                chassis.center = new Vector3(0f,.66f,0f);
                chassis.size = new Vector3(1.82f,.58f,4.28f);
            }

            AddLamp(root.transform,new Vector3(-.66f,.73f,2.19f),false);
            AddLamp(root.transform,new Vector3(.66f,.73f,2.19f),false);
            AddLamp(root.transform,new Vector3(-.66f,.73f,-2.19f),true);
            AddLamp(root.transform,new Vector3(.66f,.73f,-2.19f),true);
            AddIndicator(root.transform,new Vector3(-.84f,.72f,2.18f),true);
            AddIndicator(root.transform,new Vector3(.84f,.72f,2.18f),false);
            AddIndicator(root.transform,new Vector3(-.84f,.72f,-2.18f),true);
            AddIndicator(root.transform,new Vector3(.84f,.72f,-2.18f),false);

            var rb=root.AddComponent<Rigidbody>();
            rb.mass=1450f;
            rb.drag=.025f;
            rb.angularDrag=.55f;
            rb.centerOfMass=new Vector3(0,-.32f,0);
            var controller=root.AddComponent<VehicleController>();
            controller.Setup(wc.ToArray(),wheelMeshes.ToArray(),isPlayer);
            return controller;
        }

        private void CreateTraffic()
        {
            Vector3[] route =
            {
                new Vector3(2.2f,.02f,2.2f),
                new Vector3(2.2f,.02f,65.8f),
                new Vector3(65.8f,.02f,65.8f),
                new Vector3(65.8f,.02f,2.2f)
            };
            Vector3[] spawn =
            {
                new Vector3(2.2f,.02f,12f), new Vector3(2.2f,.02f,34f),
                new Vector3(2.2f,.02f,55f), new Vector3(22f,.02f,65.8f),
                new Vector3(50f,.02f,65.8f), new Vector3(65.8f,.02f,48f),
                new Vector3(65.8f,.02f,20f), new Vector3(44f,.02f,2.2f),
                new Vector3(20f,.02f,2.2f)
            };
            float[] headings = { 0f,0f,0f,90f,90f,180f,180f,270f,270f };
            int[] targets = { 1,1,1,2,2,3,3,0,0 };
            for(int i=0;i<spawn.Length;i++)
            {
                VehicleController vehicle=CreateCar(i%carNames.Length,spawn[i],false);
                vehicle.transform.rotation=Quaternion.Euler(0f,headings[i],0f);
                vehicle.gameObject.name="TRAFFIC_VEHICLE_"+(i+1);
                var ai=vehicle.gameObject.AddComponent<TrafficVehicleAI>();
                ai.Setup(vehicle.GetComponentsInChildren<WheelCollider>(),route,targets[i]);
            }
        }

        private void AddLamp(Transform parent, Vector3 local, bool rear)
        {
            var go = new GameObject(rear ? "Rear_Light_Source" : "Front_Headlight_Source");
            go.transform.SetParent(parent,false);
            go.transform.localPosition=local;
            if (rear) go.transform.localRotation=Quaternion.Euler(0f,180f,0f);
            var light=go.AddComponent<Light>();
            light.type=rear?LightType.Point:LightType.Spot;
            light.color=rear?new Color(1f,.025f,.01f):new Color(.78f,.86f,1f);
            light.intensity=0f;
            light.range=rear?2.8f:34f;
            light.spotAngle=54f;
            light.enabled=false;
            var registry=parent.GetComponent<VehicleLampRegistry>();
            if(registry==null)registry=parent.gameObject.AddComponent<VehicleLampRegistry>();
            registry.Register(light,null,rear);
        }

        private void AddIndicator(Transform parent,Vector3 local,bool left)
        {
            var go=GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name=left?"Indicator_Left":"Indicator_Right";
            go.transform.SetParent(parent,false);
            go.transform.localPosition=local;
            go.transform.localScale=new Vector3(.14f,.10f,.035f);
            var mat=MakeMat(new Color(.38f,.12f,.005f),0f,.85f);
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor",Color.black);
            var renderer=go.GetComponent<Renderer>();
            renderer.sharedMaterial=mat;
            Object.Destroy(go.GetComponent<Collider>());
            var registry=parent.GetComponent<VehicleLampRegistry>();
            if(registry!=null)registry.RegisterIndicator(renderer,left);
        }

        private void CreateCamera()
        {
            var cam=Camera.main;
            if(cam==null){var c=new GameObject("Main Camera");cam=c.AddComponent<Camera>();c.tag="MainCamera";}
            cam.fieldOfView=65f; cam.nearClipPlane=.08f; cam.farClipPlane=650f;
            var follow=cam.gameObject.AddComponent<ChaseCamera>(); follow.target=Player.transform;
            cam.transform.position=Player.transform.position+new Vector3(0,5,-9);
        }

        private void CreateUI()
        {
            var ev=Object.FindObjectOfType<EventSystem>();
            if(ev==null){var e=new GameObject("EventSystem");e.AddComponent<EventSystem>();e.AddComponent<StandaloneInputModule>();}
            var c=new GameObject("Mobile_UI"); canvas=c.AddComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;
            c.AddComponent<CanvasScaler>().uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
            c.AddComponent<GraphicRaycaster>();
            hud=MakeText("Speed_HUD",new Vector2(.5f,1f),new Vector2(0,-48),new Vector2(420,70),26,TextAnchor.MiddleCenter);
            MakeControl("◀",new Vector2(0,0),new Vector2(90,90),new Vector2(70,70),DriveInput.Left);
            MakeControl("▶",new Vector2(0,0),new Vector2(180,90),new Vector2(70,70),DriveInput.Right);
            MakeControl("BRAKE",new Vector2(1,0),new Vector2(-190,90),new Vector2(120,72),DriveInput.Brake);
            MakeControl("REV",new Vector2(1,0),new Vector2(-75,170),new Vector2(100,58),DriveInput.Reverse);
            MakeControl("GAS",new Vector2(1,0),new Vector2(-75,90),new Vector2(100,72),DriveInput.Gas);
            MakeButton("LIGHTS",new Vector2(1,1),new Vector2(-90,-65),new Vector2(130,48),ToggleLights);
            MakeButton("LEFT_SIGNAL",new Vector2(0,1),new Vector2(90,-65),new Vector2(130,48),()=>{if(Player!=null)Player.ToggleIndicatorLeft();});
            MakeButton("RIGHT_SIGNAL",new Vector2(0,1),new Vector2(90,-120),new Vector2(130,48),()=>{if(Player!=null)Player.ToggleIndicatorRight();});
            MakeButton("HAZARD",new Vector2(0,1),new Vector2(90,-175),new Vector2(130,48),()=>{if(Player!=null)Player.ToggleHazards();});
            MakeButton("MODE",new Vector2(.5f,1),new Vector2(0,-65),new Vector2(145,48),()=>{if(Player!=null)Player.ToggleTransmissionMode();});
            MakeButton("GEAR_DOWN",new Vector2(.5f,1),new Vector2(-82,-120),new Vector2(125,48),()=>{if(Player!=null)Player.ShiftGear(-1);});
            MakeButton("GEAR_UP",new Vector2(.5f,1),new Vector2(82,-120),new Vector2(125,48),()=>{if(Player!=null)Player.ShiftGear(1);});
            MakeButton("GARAGE",new Vector2(1,1),new Vector2(-90,-120),new Vector2(130,48),ToggleGarage);
            // Vehicle selection is intentionally disabled: the E46 is the only supported car for this phase.
            garageLabel=MakeText("Garage_Label",new Vector2(.5f,.55f),Vector2.zero,new Vector2(500,120),24,TextAnchor.MiddleCenter);
            garageLabel.gameObject.SetActive(false);
        }

        private Text MakeText(string name,Vector2 anchor,Vector2 offset,Vector2 size,int font,TextAnchor align)
        {
            var go=new GameObject(name);go.transform.SetParent(canvas.transform,false);
            var rt=go.AddComponent<RectTransform>();rt.anchorMin=anchor;rt.anchorMax=anchor;rt.anchoredPosition=offset;rt.sizeDelta=size;
            var t=go.AddComponent<Text>();t.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");t.fontSize=font;t.alignment=align;t.color=Color.white;
            t.horizontalOverflow=HorizontalWrapMode.Wrap;t.verticalOverflow=VerticalWrapMode.Overflow;
            var shadow=go.AddComponent<Shadow>();shadow.effectColor=Color.black;shadow.effectDistance=new Vector2(2,-2);
            return t;
        }

        private void MakeControl(string label,Vector2 anchor,Vector2 offset,Vector2 size,DriveInput input)
        {
            var go=MakeButton(label,anchor,offset,size,null);
            go.AddComponent<HoldControl>().input=input;
        }

        private GameObject MakeButton(string label,Vector2 anchor,Vector2 offset,Vector2 size,UnityEngine.Events.UnityAction action)
        {
            var go=new GameObject("Button_"+label);go.transform.SetParent(canvas.transform,false);
            var rt=go.AddComponent<RectTransform>();rt.anchorMin=anchor;rt.anchorMax=anchor;rt.anchoredPosition=offset;rt.sizeDelta=size;
            var image=go.AddComponent<Image>();image.color=new Color(.025f,.04f,.06f,.72f);
            var button=go.AddComponent<Button>();button.targetGraphic=image;if(action!=null)button.onClick.AddListener(action);
            var tx=MakeText("Label_"+label,new Vector2(.5f,.5f),Vector2.zero,size,18,TextAnchor.MiddleCenter);tx.transform.SetParent(go.transform,false);
            return go;
        }

        private void ToggleLights(){if(Player!=null)Player.ToggleLights();}
        private void ToggleGarage()
        {
            garageOpen=!garageOpen;garageLabel.gameObject.SetActive(garageOpen);
            garageLabel.text=garageOpen?"GARAGE  |  "+carNames[selectedCar]+"\nBMW M3 E46 — one-car setup": "";
            if(garageOpen)Player.SetDriveEnabled(false);else Player.SetDriveEnabled(true);
        }

        private void Update()
        {
            if(Player==null)return;
            if(Input.GetKeyDown(KeyCode.G))ToggleGarage();
            if(Input.GetKeyDown(KeyCode.L))ToggleLights();
            if(Input.GetKeyDown(KeyCode.M) && Player!=null)Player.ToggleTransmissionMode();
            if(Input.GetKeyDown(KeyCode.E) && Player!=null)Player.ShiftGear(1);
            if(Input.GetKeyDown(KeyCode.Q) && Player!=null)Player.ShiftGear(-1);
            if(garageOpen && Input.GetKeyDown(KeyCode.RightArrow))SelectCar(1);
            if(garageOpen && Input.GetKeyDown(KeyCode.LeftArrow))SelectCar(-1);
            float speed=Player.SpeedKmh;
            hud.text=string.Format("{0:000} km/h   |   {1}",speed,Player.GearLabel);
            if(garageOpen)Player.SetDriveEnabled(false);
        }

        private void SelectCar(int direction)
        {
            selectedCar=(selectedCar+direction+cars.Count)%cars.Count;
            Player.SetPlayerControlled(false);
            Player.gameObject.SetActive(false);
            Player=cars[selectedCar];
            Player.gameObject.SetActive(true);
            Player.SetPlayerControlled(true);
            Player.transform.position=new Vector3(0,1,0);Player.transform.rotation=Quaternion.identity;
            var camera=Object.FindObjectOfType<ChaseCamera>();if(camera!=null)camera.target=Player.transform;
            garageLabel.text="GARAGE  |  "+carNames[selectedCar];
        }
    }

    public enum DriveInput { Left, Right, Gas, Brake, Reverse }
    public static class DriveState
    {
        public static readonly HashSet<DriveInput> Held=new HashSet<DriveInput>();
    }

    public sealed class HoldControl:MonoBehaviour,IPointerDownHandler,IPointerUpHandler,IPointerExitHandler
    {
        public DriveInput input;
        public void OnPointerDown(PointerEventData e){DriveState.Held.Add(input);}
        public void OnPointerUp(PointerEventData e){DriveState.Held.Remove(input);}
        public void OnPointerExit(PointerEventData e){DriveState.Held.Remove(input);}
        private void OnDisable(){DriveState.Held.Remove(input);}
    }

    public sealed class VehicleLampRegistry:MonoBehaviour
    {
        private readonly List<Light> frontLights=new List<Light>();
        private readonly List<Light> rearLights=new List<Light>();
        private readonly List<Renderer> leftIndicators=new List<Renderer>();
        private readonly List<Renderer> rightIndicators=new List<Renderer>();
        private readonly List<Material> realHeadlampMaterials=new List<Material>();
        private readonly List<Material> realTaillampMaterials=new List<Material>();
        private bool headlightsOn;

        private void Awake()
        {
            // The supplied E46 GLB has dedicated headlight_led and taillight materials.
            // Only those lamp materials are emissive-controlled; glass and body materials stay untouched.
            var renderers=GetComponentsInChildren<Renderer>(true);
            for(int r=0;r<renderers.Length;r++)
            {
                var materials=renderers[r].materials;
                for(int m=0;m<materials.Length;m++)
                {
                    if(materials[m]==null)continue;
                    string materialName=materials[m].name.ToLowerInvariant();
                    if(materialName.Contains("headlight_led"))
                        realHeadlampMaterials.Add(materials[m]);
                    else if(materialName.Contains("taillight") && !materialName.Contains("glass"))
                        realTaillampMaterials.Add(materials[m]);
                }
            }
            SetMaterialEmission(realHeadlampMaterials,Color.black);
            SetMaterialEmission(realTaillampMaterials,Color.black);
        }

        public void Register(Light light,Material material,bool rear)
        {
            if(rear) rearLights.Add(light);
            else frontLights.Add(light);
        }

        public void RegisterIndicator(Renderer renderer,bool left)
        {
            if(left)leftIndicators.Add(renderer);
            else rightIndicators.Add(renderer);
        }

        public void SetIndicators(bool left,bool right)
        {
            SetIndicatorGroup(leftIndicators,left);
            SetIndicatorGroup(rightIndicators,right);
        }

        private void SetIndicatorGroup(List<Renderer> group,bool on)
        {
            for(int i=0;i<group.Count;i++)
            {
                if(group[i]==null)continue;
                Material material=group[i].material;
                material.SetColor("_EmissionColor",on?new Color(2.4f,1.05f,.04f):Color.black);
            }
        }

        private void SetMaterialEmission(List<Material> materials,Color color)
        {
            for(int i=0;i<materials.Count;i++)
            {
                Material material=materials[i];
                if(material==null)continue;
                if(material.HasProperty("_EmissionColor"))
                {
                    material.EnableKeyword("_EMISSION");
                    material.SetColor("_EmissionColor",color);
                }
                else if(material.HasProperty("_EmissiveColor"))
                {
                    material.SetColor("_EmissiveColor",color);
                }
            }
        }

        public void SetOn(bool on)
        {
            headlightsOn=on;
            for(int i=0;i<frontLights.Count;i++)
            {
                frontLights[i].enabled=on;
                frontLights[i].intensity=on?2.2f:0f;
            }
            SetMaterialEmission(realHeadlampMaterials,on?new Color(2.2f,2.2f,1.9f):Color.black);
            SetBrake(false);
        }

        public void SetBrake(bool braking)
        {
            bool active=braking||headlightsOn;
            for(int i=0;i<rearLights.Count;i++)
            {
                rearLights[i].enabled=active;
                rearLights[i].intensity=braking?2.4f:(headlightsOn?.45f:0f);
            }
            Color rearEmission=braking?new Color(2.2f,.025f,.012f):
                (headlightsOn?new Color(.35f,.008f,.004f):Color.black);
            SetMaterialEmission(realTaillampMaterials,rearEmission);
        }
    }

    public sealed class VehicleController:MonoBehaviour
    {
        private WheelCollider[] wheels;
        private Transform[] wheelMeshes;
        private Rigidbody body;
        private bool player,driveEnabled=true,lightsOn;
        private bool leftIndicator,rightIndicator,hazards;
        private float steering;
        private VehicleLampRegistry lamps;
        private bool manualTransmission;
        private int manualGear = 1;
        private float shiftCooldown;
        private static readonly float[] GearRatios = { 0f, 3.10f, 2.12f, 1.55f, 1.18f, .92f };
        public float SpeedKmh=>body==null?0:body.velocity.magnitude*3.6f;
        public string GearLabel
        {
            get
            {
                if (DriveState.Held.Contains(DriveInput.Reverse)) return "R";
                if (SpeedKmh < .8f && !manualTransmission) return "N";
                return manualTransmission ? "M" + manualGear : "D" + GetAutomaticGear();
            }
        }
        private int GetAutomaticGear()
        {
            if (SpeedKmh < 32f) return 1;
            if (SpeedKmh < 66f) return 2;
            if (SpeedKmh < 105f) return 3;
            if (SpeedKmh < 150f) return 4;
            return 5;
        }
        public void ToggleTransmissionMode()
        {
            manualTransmission = !manualTransmission;
            manualGear = Mathf.Clamp(GetAutomaticGear(), 1, 5);
        }
        public void ShiftGear(int direction)
        {
            if (!manualTransmission || shiftCooldown > 0f) return;
            manualGear = Mathf.Clamp(manualGear + direction, 1, 5);
            shiftCooldown = .25f;
        }
        public void Setup(WheelCollider[] w,Transform[] meshes,bool isPlayer){wheels=w;wheelMeshes=meshes;player=isPlayer;body=GetComponent<Rigidbody>();lamps=GetComponent<VehicleLampRegistry>();}
        public void SetPlayerControlled(bool value){player=value;}
        public void ToggleIndicatorLeft(){leftIndicator=!leftIndicator;rightIndicator=false;hazards=false;}
        public void ToggleIndicatorRight(){rightIndicator=!rightIndicator;leftIndicator=false;hazards=false;}
        public void ToggleHazards(){hazards=!hazards;leftIndicator=false;rightIndicator=false;}
        private void Update()
        {
            if(!player||lamps==null)return;
            bool blink=Mathf.Repeat(Time.time,.8f)<.4f;
            lamps.SetIndicators(blink&&(leftIndicator||hazards),blink&&(rightIndicator||hazards));
        }
        private void LateUpdate()
        {
            if(wheels==null||wheelMeshes==null)return;
            for(int i=0;i<wheels.Length&&i<wheelMeshes.Length;i++)
            {
                Vector3 position;Quaternion rotation;
                wheels[i].GetWorldPose(out position,out rotation);
                wheelMeshes[i].position=position;
                wheelMeshes[i].rotation=rotation*Quaternion.Euler(0,0,90);
            }
        }
        public void SetDriveEnabled(bool enabled){driveEnabled=enabled;}
        public void ToggleLights(){lightsOn=!lightsOn;if(lamps!=null)lamps.SetOn(lightsOn);}
        private void FixedUpdate()
        {
            if(!player||body==null)return;
            if(shiftCooldown>0f)shiftCooldown-=Time.fixedDeltaTime;
            float steer=0f,throttle=0f,brake=0f;
            bool reverseRequested=false;
            if(driveEnabled)
            {
                steer=(DriveState.Held.Contains(DriveInput.Left)?-1f:0f)+(DriveState.Held.Contains(DriveInput.Right)?1f:0f);
                throttle=DriveState.Held.Contains(DriveInput.Gas)?1f:0f;
                brake=DriveState.Held.Contains(DriveInput.Brake)?1f:0f;
                reverseRequested=DriveState.Held.Contains(DriveInput.Reverse);
                if(Input.GetKey(KeyCode.W)||Input.GetKey(KeyCode.UpArrow))throttle=1f;
                if(Input.GetKey(KeyCode.S)||Input.GetKey(KeyCode.DownArrow))brake=1f;
                if(Input.GetKey(KeyCode.A)||Input.GetKey(KeyCode.LeftArrow))steer=-1f;
                if(Input.GetKey(KeyCode.D)||Input.GetKey(KeyCode.RightArrow))steer=1f;
            }
            float forwardSpeed=Vector3.Dot(body.velocity,transform.forward)*3.6f;
            bool reversing=reverseRequested && Mathf.Abs(forwardSpeed)<3.5f;
            if(reverseRequested && forwardSpeed>3.5f) brake=Mathf.Max(brake,.85f);
            if(reversing) throttle=1f;
            if(lamps!=null) lamps.SetBrake(brake>0.01f || (reverseRequested && !reversing));
            steering=Mathf.Lerp(steering,steer,Time.fixedDeltaTime*5f);
            float speedFactor=Mathf.Clamp01(1f-Mathf.Abs(forwardSpeed)/230f);
            float maxSteer=Mathf.Lerp(30f,9f,1f-speedFactor);
            int selectedGear=manualTransmission?manualGear:GetAutomaticGear();
            float gearRatio=GearRatios[Mathf.Clamp(selectedGear,1,5)];
            float speedTorqueFade=Mathf.Clamp01((220f-Mathf.Abs(forwardSpeed))/35f);
            float driveTorque=reversing?-300f:throttle*170f*gearRatio*speedTorqueFade;
            for(int i=0;i<wheels.Length;i++)
            {
                wheels[i].steerAngle=i<2?steering*maxSteer:0f;
                wheels[i].motorTorque=i>=2?driveTorque:0f;
                wheels[i].brakeTorque=brake*3000f+(driveEnabled?0f:1800f);
            }
            if(body.velocity.magnitude>1f)
            {
                Vector3 local=transform.InverseTransformDirection(body.velocity);
                body.AddForce(transform.right*(-local.x*Mathf.Lerp(2.8f,5f,Mathf.Clamp01(body.velocity.magnitude/25f))),ForceMode.Acceleration);
            }
        }
    }

    public sealed class TrafficVehicleAI:MonoBehaviour
    {
        private WheelCollider[] wheels;
        private Vector3[] route;
        private Rigidbody body;
        private int targetIndex;
        private const float CruiseSpeed=9.5f;
        private const float MaxSteer=28f;

        public void Setup(WheelCollider[] vehicleWheels,Vector3[] waypoints,int firstTarget)
        {
            wheels=vehicleWheels;
            route=waypoints;
            targetIndex=firstTarget;
            body=GetComponent<Rigidbody>();
        }

        private void FixedUpdate()
        {
            if(wheels==null||wheels.Length<4||route==null||route.Length<2||body==null)return;
            Vector3 target=route[targetIndex];
            Vector3 toTarget=target-transform.position;
            toTarget.y=0f;
            if(toTarget.magnitude<7f)
            {
                targetIndex=(targetIndex+1)%route.Length;
                target=route[targetIndex];
                toTarget=target-transform.position;
                toTarget.y=0f;
            }
            if(toTarget.sqrMagnitude<.01f)return;
            float angle=Vector3.SignedAngle(transform.forward,toTarget.normalized,Vector3.up);
            float steer=Mathf.Clamp(angle/42f,-1f,1f);
            float speed=body.velocity.magnitude;
            float targetSpeed=Mathf.Abs(angle)>58f?5.0f:CruiseSpeed;

            bool blocked=false;
            RaycastHit[] hits=Physics.RaycastAll(transform.position+Vector3.up*.65f,transform.forward,7.5f);
            for(int i=0;i<hits.Length;i++)
            {
                if(hits[i].collider==null||hits[i].transform.root==transform)continue;
                if(hits[i].transform.root.GetComponent<TrafficVehicleAI>()!=null)
                {
                    blocked=true;
                    break;
                }
            }
            if(blocked)targetSpeed=1.0f;

            float throttle=speed<targetSpeed-.6f?1f:0f;
            float brake=speed>targetSpeed+1.2f?1f:0f;
            for(int i=0;i<wheels.Length;i++)
            {
                wheels[i].steerAngle=i<2?steer*MaxSteer:0f;
                wheels[i].motorTorque=i>=2?throttle*850f:0f;
                wheels[i].brakeTorque=brake*2400f;
            }
            if(speed>12f)
            {
                Vector3 local=transform.InverseTransformDirection(body.velocity);
                body.AddForce(transform.right*(-local.x*2.5f),ForceMode.Acceleration);
            }
        }
    }

    public sealed class ChaseCamera:MonoBehaviour
    {
        public Transform target;
        private Vector3 velocity;
        private void LateUpdate()
        {
            if(target==null)return;
            Vector3 desired=target.position+target.TransformDirection(new Vector3(0,4.1f,-8.5f));
            transform.position=Vector3.SmoothDamp(transform.position,desired,ref velocity,.18f);
            transform.LookAt(target.position+Vector3.up*1.1f);
        }
    }
}
