package defpackage;

import android.view.animation.Interpolator;
import androidx.constraintlayout.core.motion.utils.Easing;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class o11 implements Interpolator {
    public final /* synthetic */ byte a;
    public final /* synthetic */ Object b;

    public /* synthetic */ o11(Object obj, byte b) {
        this.a = b;
        this.b = obj;
    }

    @Override // android.animation.TimeInterpolator
    public final float getInterpolation(float f) {
        byte b = this.a;
        Object obj = this.b;
        switch (b) {
            case 0:
                return (float) ((Easing) obj).get(f);
            case 1:
                return (float) ((Easing) obj).get(f);
            case 2:
                return (float) ((Easing) obj).get(f);
            default:
                return ((ub2) obj).w.getInterpolation(f);
        }
    }
}
