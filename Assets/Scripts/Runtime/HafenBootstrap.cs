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
        private Material roadMat, groundMat, paintMat, glassMat, tireMat, lampMat;

        private readonly string[] carNames = { "Sport Sedan", "Street Coupe", "Executive Wagon" };
        private readonly Color[] carColors = { new Color(.08f,.28f,.72f), new Color(.72f,.08f,.055f), new Color(.72f,.72f,.68f) };

        private void Awake()
        {
            Instance = this;
            Application.targetFrameRate = 60;
            QualitySettings.vSyncCount = 0;
            QualitySettings.antiAliasing = 2;
            CreateMaterials();
            CreateEnvironment();
            CreateLighting();
            for (int i = 0; i < carNames.Length; i++) cars.Add(CreateCar(i, new Vector3(i * 4f, 1f, -5f), false));
            Player = cars[0];
            Player.transform.position = new Vector3(0, 1f, 0);
            Player.gameObject.name = "PLAYER_VEHICLE";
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
            paintMat = MakeMat(carColors[0], .72f, .78f);
            glassMat = MakeMat(new Color(.045f,.075f,.095f,.82f), .15f, .88f);
            tireMat = MakeMat(new Color(.025f,.028f,.03f), 0f, .25f);
            lampMat = MakeMat(new Color(1f,.88f,.62f), .1f, .9f);
            if (lampMat.IsKeywordEnabled("_EMISSION") == false)
            {
                lampMat.EnableKeyword("_EMISSION");
                lampMat.SetColor("_EmissionColor", new Color(2.2f,1.8f,1.2f));
            }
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
                            new Vector3(13f,Random.Range(3f,13f),13f), MakeMat(new Color(.25f,.28f,.31f),.1f,.3f));
                        block.transform.position = new Vector3(block.transform.position.x, block.transform.localScale.y/2f-.2f, block.transform.position.z);
                    }
                }
            }
            for(int z=-170;z<=170;z+=10)
                Cube("Road_Marking",new Vector3(0,-.035f,z),new Vector3(.16f,.025f,4f),MakeMat(new Color(.82f,.79f,.65f),0,.2f));
            for(int x=-170;x<=170;x+=10)
                Cube("Road_Marking",new Vector3(x,-.03f,0),new Vector3(4f,.025f,.16f),MakeMat(new Color(.82f,.79f,.65f),0,.2f));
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
            var body = Cube("Body_Main", new Vector3(0,0,0), new Vector3(1.9f,.55f,4.2f), MakeMat(carColors[index],.72f,.82f), root.transform);
            body.transform.localPosition = new Vector3(0,.68f,0);
            var cabin = Cube("Cabin_Glass",new Vector3(0,0,0),new Vector3(1.55f,.68f,1.95f),glassMat,root.transform);
            cabin.transform.localPosition = new Vector3(0,1.22f,-.22f);
            var bonnet = Cube("Bonnet",Vector3.zero,new Vector3(1.78f,.18f,1.1f),MakeMat(carColors[index],.75f,.85f),root.transform);
            bonnet.transform.localPosition = new Vector3(0,.98f,1.32f);
            var rear = Cube("Rear_Deck",Vector3.zero,new Vector3(1.78f,.17f,.8f),MakeMat(carColors[index],.75f,.85f),root.transform);
            rear.transform.localPosition = new Vector3(0,.98f,-1.55f);
            var wc = new List<WheelCollider>();
            Vector3[] wheelPos = { new Vector3(-.98f,.38f,1.35f),new Vector3(.98f,.38f,1.35f),new Vector3(-.98f,.38f,-1.35f),new Vector3(.98f,.38f,-1.35f) };
            for(int w=0;w<4;w++)
            {
                var wheel = new GameObject("WheelCollider_"+w); wheel.transform.SetParent(root.transform,false); wheel.transform.localPosition=wheelPos[w];
                var col=wheel.AddComponent<WheelCollider>(); col.radius=.36f; col.suspensionDistance=.18f; col.mass=22f; col.wheelDampingRate=1.1f;
                col.forceAppPointDistance=.12f; col.motorTorque=0;
                var visual=GameObject.CreatePrimitive(PrimitiveType.Cylinder); visual.name="WheelMesh_"+w; visual.transform.SetParent(root.transform,false);
                visual.transform.localPosition=wheelPos[w]; visual.transform.localRotation=Quaternion.Euler(0,0,90);
                visual.transform.localScale=new Vector3(.72f,.16f,.72f); visual.GetComponent<Renderer>().sharedMaterial=tireMat;
                Object.Destroy(visual.GetComponent<Collider>());
                col.ConfigureVehicleSubsteps(5,12,15);
                wc.Add(col);
            }
            AddLamp(root.transform,new Vector3(-.62f,.78f,2.105f),false);
            AddLamp(root.transform,new Vector3(.62f,.78f,2.105f),false);
            AddLamp(root.transform,new Vector3(-.62f,.78f,-2.105f),true);
            AddLamp(root.transform,new Vector3(.62f,.78f,-2.105f),true);
            var rb=root.AddComponent<Rigidbody>(); rb.mass=1450f; rb.drag=.025f; rb.angularDrag=.55f;
            rb.centerOfMass=new Vector3(0,-.32f,0);
            var controller=root.AddComponent<VehicleController>();
            controller.Setup(wc.ToArray(),isPlayer);
            return controller;
        }

        private void AddLamp(Transform parent, Vector3 local, bool rear)
        {
            var go=GameObject.CreatePrimitive(PrimitiveType.Cube); go.name=rear?"Tail_Lamp":"Headlamp";
            go.transform.SetParent(parent,false); go.transform.localPosition=local; go.transform.localScale=new Vector3(.36f,.13f,.045f);
            var mat=MakeMat(rear?new Color(.5f,.015f,.01f):new Color(.85f,.85f,.72f),.1f,.8f);
            go.GetComponent<Renderer>().sharedMaterial=mat; Object.Destroy(go.GetComponent<Collider>());
            var light=go.AddComponent<Light>(); light.type=rear?LightType.Point:LightType.Spot;
            light.color=rear?new Color(1f,.025f,.01f):new Color(.78f,.86f,1f);
            light.intensity=rear?0f:0f; light.range=rear?2.5f:32f; light.spotAngle=52f;
            light.enabled=false;
            var toggle=parent.gameObject.GetComponent<VehicleLampRegistry>();
            if(toggle==null) toggle=parent.gameObject.AddComponent<VehicleLampRegistry>();
            toggle.Register(light,mat,rear);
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
            MakeControl("GAS",new Vector2(1,0),new Vector2(-75,90),new Vector2(100,72),DriveInput.Gas);
            MakeButton("LIGHTS",new Vector2(1,1),new Vector2(-90,-65),new Vector2(130,48),ToggleLights);
            MakeButton("GARAGE",new Vector2(1,1),new Vector2(-90,-120),new Vector2(130,48),ToggleGarage);
            garageLabel=MakeText("Garage_Label",new Vector2(.5f,.55f),Vector2.zero,new Vector2(500,120),24,TextAnchor.MiddleCenter);
            garageLabel.gameObject.SetActive(false);
        }

        private Text MakeText(string name,Vector2 anchor,Vector2 offset,Vector2 size,int font,TextAnchor align)
        {
            var go=new GameObject(name);go.transform.SetParent(canvas.transform,false);
            var rt=go.AddComponent<RectTransform>();rt.anchorMin=anchor;rt.anchorMax=anchor;rt.anchoredPosition=offset;rt.sizeDelta=size;
            var t=go.AddComponent<Text>();t.font=Resources.GetBuiltinResource<Font>("Arial.ttf");t.fontSize=font;t.alignment=align;t.color=Color.white;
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
            garageLabel.text=garageOpen?"GARAGE  |  "+carNames[selectedCar]+"\nTap GARAGE again to close": "";
            if(garageOpen)Player.SetDriveEnabled(false);else Player.SetDriveEnabled(true);
        }

        private void Update()
        {
            if(Player==null)return;
            if(Input.GetKeyDown(KeyCode.G))ToggleGarage();
            if(Input.GetKeyDown(KeyCode.L))ToggleLights();
            if(garageOpen && Input.GetKeyDown(KeyCode.RightArrow))SelectCar(1);
            if(garageOpen && Input.GetKeyDown(KeyCode.LeftArrow))SelectCar(-1);
            float speed=Player.SpeedKmh;
            hud.text=string.Format("{0:000} km/h   |   {1}",speed,Player.GearLabel);
            if(garageOpen)Player.SetDriveEnabled(false);
        }

        private void SelectCar(int direction)
        {
            selectedCar=(selectedCar+direction+cars.Count)%cars.Count;
            Player.gameObject.SetActive(false);Player=cars[selectedCar];Player.gameObject.SetActive(true);
            Player.transform.position=new Vector3(0,1,0);Player.transform.rotation=Quaternion.identity;
            var camera=Object.FindObjectOfType<ChaseCamera>();if(camera!=null)camera.target=Player.transform;
            garageLabel.text="GARAGE  |  "+carNames[selectedCar]+"\nUse left/right arrows to browse";
        }
    }

    public enum DriveInput { Left, Right, Gas, Brake }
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
        private readonly List<Light> lights=new List<Light>();
        private readonly List<Material> materials=new List<Material>();
        public void Register(Light l,Material m,bool rear){lights.Add(l);materials.Add(m);}
        public void SetOn(bool on)
        {
            for(int i=0;i<lights.Count;i++){lights[i].enabled=on;lights[i].intensity=on?lights[i].range>5?2.2f:1.2f:0f;}
        }
    }

    public sealed class VehicleController:MonoBehaviour
    {
        private WheelCollider[] wheels;
        private Rigidbody body;
        private bool player,driveEnabled=true,lightsOn;
        private float steering;
        private VehicleLampRegistry lamps;
        public float SpeedKmh=>body==null?0:body.velocity.magnitude*3.6f;
        public string GearLabel=>SpeedKmh<1?"N":SpeedKmh<8?"1":"D";
        public void Setup(WheelCollider[] w,bool isPlayer){wheels=w;player=isPlayer;body=GetComponent<Rigidbody>();lamps=GetComponent<VehicleLampRegistry>();}
        public void SetDriveEnabled(bool enabled){driveEnabled=enabled;}
        public void ToggleLights(){lightsOn=!lightsOn;if(lamps!=null)lamps.SetOn(lightsOn);}
        private void FixedUpdate()
        {
            if(!player||body==null)return;
            float steer=0,throttle=0,brake=0;
            if(driveEnabled)
            {
                steer=(DriveState.Held.Contains(DriveInput.Left)?-1:0)+(DriveState.Held.Contains(DriveInput.Right)?1:0);
                throttle=DriveState.Held.Contains(DriveInput.Gas)?1:0;
                brake=DriveState.Held.Contains(DriveInput.Brake)?1:0;
                if(Input.GetKey(KeyCode.W)||Input.GetKey(KeyCode.UpArrow))throttle=1;
                if(Input.GetKey(KeyCode.S)||Input.GetKey(KeyCode.DownArrow))brake=1;
                if(Input.GetKey(KeyCode.A)||Input.GetKey(KeyCode.LeftArrow))steer=-1;
                if(Input.GetKey(KeyCode.D)||Input.GetKey(KeyCode.RightArrow))steer=1;
            }
            steering=Mathf.Lerp(steering,steer,Time.fixedDeltaTime*5f);
            float speedFactor=Mathf.Clamp01(1f-body.velocity.magnitude/65f);
            for(int i=0;i<wheels.Length;i++)
            {
                wheels[i].steerAngle=i<2?steering*30f:0;
                wheels[i].motorTorque=i>=2?throttle*480f:0;
                wheels[i].brakeTorque=brake*2600f+(driveEnabled?0:1800f);
            }
            if(body.velocity.magnitude>1f)
            {
                Vector3 local=transform.InverseTransformDirection(body.velocity);
                body.AddForce(transform.right*(-local.x*2.8f),ForceMode.Acceleration);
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
