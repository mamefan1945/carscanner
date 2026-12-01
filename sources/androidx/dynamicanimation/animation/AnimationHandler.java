package androidx.dynamicanimation.animation;

import android.animation.ValueAnimator;
import android.animation.ValueAnimator$DurationScaleChangeListener;
import androidx.dynamicanimation.animation.AnimationHandler;
import defpackage.gv0;
import defpackage.i7;
import defpackage.k2;
import defpackage.qv1;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class AnimationHandler {
    public static final ThreadLocal g = new ThreadLocal();
    public final FrameCallbackScheduler e;
    public DurationScaleChangeListener mDurationScaleChangeListener;
    public final qv1 a = new qv1(0);
    public final ArrayList b = new ArrayList();
    public final gv0 c = new gv0((Object) this, (byte) 3);
    public final k2 d = new k2(this, 1);
    public boolean f = false;
    public float mDurationScale = 1.0f;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface DurationScaleChangeListener {
        boolean register();

        boolean unregister();
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public class DurationScaleChangeListener33 implements DurationScaleChangeListener {
        public i7 a;

        public DurationScaleChangeListener33() {
        }

        /* JADX WARN: Type inference failed for: r0v1, types: [i7] */
        @Override // androidx.dynamicanimation.animation.AnimationHandler.DurationScaleChangeListener
        public boolean register() {
            if (this.a != null) {
                return true;
            }
            ?? r0 = new ValueAnimator$DurationScaleChangeListener() { // from class: i7
                public final void onChanged(float f) {
                    AnimationHandler.this.mDurationScale = f;
                }
            };
            this.a = r0;
            return ValueAnimator.registerDurationScaleChangeListener(r0);
        }

        @Override // androidx.dynamicanimation.animation.AnimationHandler.DurationScaleChangeListener
        public boolean unregister() {
            boolean zUnregisterDurationScaleChangeListener = ValueAnimator.unregisterDurationScaleChangeListener(this.a);
            this.a = null;
            return zUnregisterDurationScaleChangeListener;
        }
    }

    public AnimationHandler(FrameCallbackScheduler frameCallbackScheduler) {
        this.e = frameCallbackScheduler;
    }

    public float getDurationScale() {
        return this.mDurationScale;
    }
}
