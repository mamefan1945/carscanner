package defpackage;

import android.animation.TimeInterpolator;
import android.content.Context;
import android.util.Log;
import android.view.View;
import android.view.animation.PathInterpolator;
import androidx.activity.BackEventCompat;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class ew0 {
    public final TimeInterpolator a;
    public BackEventCompat b;
    protected final int cancelDuration;
    protected final int hideDurationMax;
    protected final int hideDurationMin;
    protected final View view;

    public ew0(View view) {
        this.view = view;
        Context context = view.getContext();
        this.a = b43.v(context, nf1.motionEasingStandardDecelerateInterpolator, new PathInterpolator(qf.HUE_RED, qf.HUE_RED, qf.HUE_RED, 1.0f));
        this.hideDurationMax = bw0.c(context, nf1.motionDurationMedium2, dx0.DEFAULT_FADE_ANIM_DURATION);
        this.hideDurationMin = bw0.c(context, nf1.motionDurationShort3, 150);
        this.cancelDuration = bw0.c(context, nf1.motionDurationShort2, 100);
    }

    public final BackEventCompat a() {
        if (this.b == null) {
            Log.w("MaterialBackHelper", "Must call startBackProgress() and updateBackProgress() before cancelBackProgress()");
        }
        BackEventCompat backEventCompat = this.b;
        this.b = null;
        return backEventCompat;
    }
}
