using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal; // Use .HighDefinition if using HDRP

public class PostProcessControl : MonoBehaviour
{
    private Volume _volume;
    private Bloom _bloom;
    private Vignette _vignette;
    private DepthOfField _depthOfField; // <--- NEW VARIABLE
	private ColorAdjustments _colorAdjustments;

    void Start()
    {
        // Get the Volume component attached to this object
        _volume = GetComponent<Volume>();

        // Try to find the Overrides in the profile
        _volume.profile.TryGet(out _bloom);
        _volume.profile.TryGet(out _vignette);
        _volume.profile.TryGet(out _depthOfField); // <--- INITIALIZE NEW VARIABLE
		_volume.profile.TryGet(out _colorAdjustments);
    }

    // EXISTING METHODS
    public void SetBloomIntensity(float amount)
    {
        if (_bloom != null)
        {
            _bloom.intensity.value = amount;
        }
    }

    public void SetVignetteIntensity(float amount)
    {
        if (_vignette != null)
        {
            _vignette.intensity.value = amount;
        }
    }

    // NEW METHOD FOR DEPTH OF FIELD
    public void SetDepthOfFieldFocusDistance(float distance)
    {
        if (_depthOfField != null)
        {
            // Set the value of the Focus Distance parameter
            _depthOfField.focusDistance.value = distance;
        }
    }
	
	public void SetColorAdjustmentsSaturation(float hue)
    {
        if (_colorAdjustments != null)
        {
            // Set the value of the Focus Distance parameter
            _colorAdjustments.saturation.value = hue;
        }
    }
}