package defpackage;

import android.animation.TimeInterpolator;
import android.os.Handler;
import android.os.Looper;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class kf {
    public static final int ANIMATION_MODE_FADE = 1;
    public static final int ANIMATION_MODE_SLIDE = 0;
    public static final int LENGTH_INDEFINITE = -2;
    public static final int LENGTH_LONG = 0;
    public static final int LENGTH_SHORT = -1;

    static {
        TimeInterpolator timeInterpolator = k7.LINEAR_INTERPOLATOR;
        new Handler(Looper.getMainLooper(), new ff((byte) 0));
    }
}
