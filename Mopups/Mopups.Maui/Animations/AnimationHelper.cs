using System;
namespace Mopups.Animations;

public static class AnimationHelper
{
	public static bool SystemAnimationsEnabled
	{
		get
		{
#if __ANDROID__
			if (OperatingSystem.IsAndroidVersionAtLeast(26))
			{
				return Android.Animation.ValueAnimator.AreAnimatorsEnabled();
			}
#endif
			return true;
		}
	}
}