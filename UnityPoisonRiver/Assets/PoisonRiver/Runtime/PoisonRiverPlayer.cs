using UnityEngine;

namespace SoloWG.PoisonRiver
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class PoisonRiverPlayer : MonoBehaviour
    {
        CharacterController controller; Transform view; float pitch, vertical;
        Light flashlight; bool lightOn=true; AudioSource footsteps; float stepClock;
        void Start()
        {
            controller=GetComponent<CharacterController>();view=GetComponentInChildren<Camera>().transform;
            flashlight=view.GetComponentInChildren<Light>();
            footsteps=gameObject.AddComponent<AudioSource>();footsteps.spatialBlend=.65f;footsteps.volume=.18f;footsteps.playOnAwake=false;
            Cursor.lockState=CursorLockMode.Locked;Cursor.visible=false;
        }
        void Update()
        {
            if(Input.GetKeyDown(KeyCode.Escape)){Cursor.lockState=CursorLockState.None;Cursor.visible=true;}
            if(Input.GetMouseButtonDown(0)){Cursor.lockState=CursorLockMode.Locked;Cursor.visible=false;}
            if(Input.GetKeyDown(KeyCode.F)&&flashlight){lightOn=!lightOn;flashlight.enabled=lightOn;}
            if(Cursor.lockState==CursorLockMode.Locked)
            {
                float sens=2.1f;transform.Rotate(0,Input.GetAxis("Mouse X")*sens,0);
                pitch=Mathf.Clamp(pitch-Input.GetAxis("Mouse Y")*sens,-82,82);view.localRotation=Quaternion.Euler(pitch,0,0);
            }
            Vector3 input=new Vector3(Input.GetAxisRaw("Horizontal"),0,Input.GetAxisRaw("Vertical"));input=Vector3.ClampMagnitude(input,1);
            float speed=Input.GetKey(KeyCode.LeftShift)?6.2f:3.8f;
            Vector3 move=transform.TransformDirection(input)*speed;
            if(controller.isGrounded&&vertical<0)vertical=-1.2f;
            vertical+=Physics.gravity.y*Time.deltaTime;move.y=vertical;
            controller.Move(move*Time.deltaTime);
            if(controller.isGrounded&&input.sqrMagnitude>.08f)
            {
                stepClock-=Time.deltaTime;
                if(stepClock<=0){stepClock=Input.GetKey(KeyCode.LeftShift)?.32f:.48f;MakeStep();}
            }
            else stepClock=0;
        }
        void MakeStep()
        {
            // Lightweight procedural footfall transient; no unlicensed sample is bundled.
            int rate=16000,len=2400;var data=new float[len];
            for(int i=0;i<len;i++){float e=1f-i/(float)len;data[i]=(Random.value-.5f)*e*e*.14f;}
            var clip=AudioClip.Create("Footstep cloth rustle",len,1,rate,false);clip.SetData(data,0);
            footsteps.PlayOneShot(clip,.45f);Destroy(clip,1f);
        }
        void OnDisable(){if(footsteps)footsteps.Stop();}
        void OnApplicationFocus(bool focused){if(!focused&&footsteps)footsteps.Stop();}
    }
}
