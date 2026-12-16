using UnityEngine;

namespace ShahrEFarsh
{
    /// <summary>Lightweight procedural locomotion for the current character blockout rigs.</summary>
    public sealed class CharacterVisualRig : MonoBehaviour
    {
        [SerializeField] Transform leftArm, rightArm, leftLeg, rightLeg, torso;
        [SerializeField] float stride = 34f;
        PlayerMotor player;
        CharacterThreatAI threat;
        Vector3 torsoStart;
        public void Configure(Transform la, Transform ra, Transform ll, Transform rl, Transform body)
        {
            leftArm=la; rightArm=ra; leftLeg=ll; rightLeg=rl; torso=body;
            if(torso) torsoStart=torso.localPosition;
            player=GetComponentInParent<PlayerMotor>(); threat=GetComponentInParent<CharacterThreatAI>();
        }
        void Update()
        {
            float speed=0f;
            if(!player) player=GetComponentInParent<PlayerMotor>();
            if(!threat) threat=GetComponentInParent<CharacterThreatAI>();
            if(player && player.IsMoving) speed=player.IsActuallySprinting?1f:.58f;
            else if(threat && (threat.State==CharacterThreatAI.BrainState.Chasing || threat.State==CharacterThreatAI.BrainState.Suspicious)) speed=threat.State==CharacterThreatAI.BrainState.Chasing?1f:.45f;
            float phase=Time.time*(speed>0?9f:2f);
            float swing=Mathf.Sin(phase)*stride*speed;
            if(leftArm) leftArm.localRotation=Quaternion.Euler(swing,0,0);
            if(rightArm) rightArm.localRotation=Quaternion.Euler(-swing,0,0);
            if(leftLeg) leftLeg.localRotation=Quaternion.Euler(-swing,0,0);
            if(rightLeg) rightLeg.localRotation=Quaternion.Euler(swing,0,0);
            if(torso) torso.localPosition=torsoStart+Vector3.up*(Mathf.Abs(Mathf.Sin(phase*2f))*.025f*speed);
        }
    }
}
