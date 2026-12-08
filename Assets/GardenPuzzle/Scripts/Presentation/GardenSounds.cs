using UnityEngine;

namespace GardenPuzzle.Presentation
{
    [RequireComponent(typeof(AudioSource))]
    public sealed class GardenSounds : MonoBehaviour
    {
        private AudioSource source;
        private AudioClip place, celebration;
        public bool Muted { get; private set; }
        private void Awake()
        {
            source=GetComponent<AudioSource>();source.playOnAwake=false;source.spatialBlend=0;source.volume=0.16f;
            Muted=PlayerPrefs.GetInt("GardenPuzzle.AudioV1.Muted",0)!=0;source.mute=Muted;
            place=Tone("Plant placed",0.12f,new[]{440f});
            celebration=Tone("Garden happy",0.55f,new[]{523.25f,659.25f,783.99f});
            if(FindAnyObjectByType<AudioListener>()==null)gameObject.AddComponent<AudioListener>();
        }
        private static AudioClip Tone(string name,float seconds,float[] notes)
        {
            const int rate=22050;var samples=new float[Mathf.CeilToInt(seconds*rate)];
            for(int i=0;i<samples.Length;i++)
            {
                float t=i/(float)rate;int note=Mathf.Min(notes.Length-1,(int)(t/seconds*notes.Length));
                float local=t%(seconds/notes.Length);float envelope=Mathf.Exp(-local*20)*Mathf.Min(1,t*90)*Mathf.Min(1,(seconds-t)*70);
                samples[i]=Mathf.Sin(2*Mathf.PI*notes[note]*t)*envelope*0.7f;
            }
            var clip=AudioClip.Create(name,samples.Length,1,rate,false);clip.SetData(samples,0);return clip;
        }
        public void SetVolume(float master,float effects) {source.volume=0.16f*master*effects;}
        public void Place() {source.PlayOneShot(place);}
        public void Celebrate() {source.PlayOneShot(celebration);}
        public void ToggleMute() {Muted=!Muted;source.mute=Muted;PlayerPrefs.SetInt("GardenPuzzle.AudioV1.Muted",Muted?1:0);PlayerPrefs.Save();}
        private void OnDestroy() {if(place!=null)Destroy(place);if(celebration!=null)Destroy(celebration);}
    }
}
