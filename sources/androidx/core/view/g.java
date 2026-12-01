package androidx.core.view;

import android.view.View;
import android.view.ViewGroup;
import android.view.WindowInsets;
import android.view.animation.AccelerateInterpolator;
import android.view.animation.DecelerateInterpolator;
import android.view.animation.PathInterpolator;
import androidx.interpolator.view.animation.FastOutLinearInInterpolator;
import defpackage.gf2;
import defpackage.qf;
import defpackage.tg1;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class g extends gf2 {
    public static final PathInterpolator f = new PathInterpolator(qf.HUE_RED, 1.1f, qf.HUE_RED, 1.0f);
    public static final FastOutLinearInInterpolator g = new FastOutLinearInInterpolator();
    public static final DecelerateInterpolator h = new DecelerateInterpolator(1.5f);
    public static final AccelerateInterpolator i = new AccelerateInterpolator(1.5f);

    public static void i(View view, WindowInsetsAnimationCompat windowInsetsAnimationCompat) {
        WindowInsetsAnimationCompat.Callback callbackN = n(view);
        if (callbackN != null) {
            callbackN.onEnd(windowInsetsAnimationCompat);
            if (callbackN.getDispatchMode() == 0) {
                return;
            }
        }
        if (view instanceof ViewGroup) {
            ViewGroup viewGroup = (ViewGroup) view;
            for (int i2 = 0; i2 < viewGroup.getChildCount(); i2++) {
                i(viewGroup.getChildAt(i2), windowInsetsAnimationCompat);
            }
        }
    }

    public static void j(View view, WindowInsetsAnimationCompat windowInsetsAnimationCompat, WindowInsetsCompat windowInsetsCompat, boolean z) {
        WindowInsetsAnimationCompat.Callback callbackN = n(view);
        if (callbackN != null) {
            callbackN.mDispachedInsets = windowInsetsCompat;
            if (!z) {
                callbackN.onPrepare(windowInsetsAnimationCompat);
                z = callbackN.getDispatchMode() == 0;
            }
        }
        if (view instanceof ViewGroup) {
            ViewGroup viewGroup = (ViewGroup) view;
            for (int i2 = 0; i2 < viewGroup.getChildCount(); i2++) {
                j(viewGroup.getChildAt(i2), windowInsetsAnimationCompat, windowInsetsCompat, z);
            }
        }
    }

    public static void k(View view, WindowInsetsCompat windowInsetsCompat, List list) {
        WindowInsetsAnimationCompat.Callback callbackN = n(view);
        if (callbackN != null) {
            windowInsetsCompat = callbackN.onProgress(windowInsetsCompat, list);
            if (callbackN.getDispatchMode() == 0) {
                return;
            }
        }
        if (view instanceof ViewGroup) {
            ViewGroup viewGroup = (ViewGroup) view;
            for (int i2 = 0; i2 < viewGroup.getChildCount(); i2++) {
                k(viewGroup.getChildAt(i2), windowInsetsCompat, list);
            }
        }
    }

    public static void l(View view, WindowInsetsAnimationCompat windowInsetsAnimationCompat, WindowInsetsAnimationCompat.BoundsCompat boundsCompat) {
        WindowInsetsAnimationCompat.Callback callbackN = n(view);
        if (callbackN != null) {
            callbackN.onStart(windowInsetsAnimationCompat, boundsCompat);
            if (callbackN.getDispatchMode() == 0) {
                return;
            }
        }
        if (view instanceof ViewGroup) {
            ViewGroup viewGroup = (ViewGroup) view;
            for (int i2 = 0; i2 < viewGroup.getChildCount(); i2++) {
                l(viewGroup.getChildAt(i2), windowInsetsAnimationCompat, boundsCompat);
            }
        }
    }

    public static WindowInsets m(View view, WindowInsets windowInsets) {
        return view.getTag(tg1.tag_on_apply_window_listener) != null ? windowInsets : view.onApplyWindowInsets(windowInsets);
    }

    public static WindowInsetsAnimationCompat.Callback n(View view) {
        Object tag = view.getTag(tg1.tag_window_insets_animation_callback);
        if (tag instanceof f) {
            return ((f) tag).a;
        }
        return null;
    }
}
