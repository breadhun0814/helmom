using UnityEngine;
namespace Sightline {
    internal sealed class CampusShadows:MonoBehaviour {
        float original,applied;
        int quality,savedSplits,activeSplits;
        void OnEnable(){Refresh();}
        void Refresh(){
            quality=QualitySettings.GetQualityLevel();
            original=QualitySettings.shadowDistance;
            savedSplits=QualitySettings.shadowCascades;
            bool high=(int)QualitySettings.shadowResolution>=(int)ShadowResolution.High
                &&QualitySettings.shadows==ShadowQuality.All&&savedSplits>=2;
            activeSplits=high?4:savedSplits;
            applied=Mathf.Min(high?43f:36f,original);
            QualitySettings.shadowDistance=applied;
            if(activeSplits!=savedSplits)QualitySettings.shadowCascades=activeSplits;
        }
        void LateUpdate(){
            if(quality!=QualitySettings.GetQualityLevel()){
                Refresh();return;
            }
            if(!Mathf.Approximately(QualitySettings.shadowDistance,applied)||
                QualitySettings.shadowCascades!=activeSplits){
                Restore();Refresh();
            }
        }
        void Restore(){
            if(quality!=QualitySettings.GetQualityLevel())return;
            if(Mathf.Approximately(QualitySettings.shadowDistance,applied))
                QualitySettings.shadowDistance=original;
            if(activeSplits!=savedSplits&&QualitySettings.shadowCascades==activeSplits)
                QualitySettings.shadowCascades=savedSplits;
        }
        void OnDisable(){Restore();}
    }
}