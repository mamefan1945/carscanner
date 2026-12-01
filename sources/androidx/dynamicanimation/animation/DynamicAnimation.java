package androidx.dynamicanimation.animation;

import android.animation.ValueAnimator;
import android.os.Build;
import android.util.AndroidRuntimeException;
import android.view.View;
import androidx.constraintlayout.motion.widget.Key;
import androidx.dynamicanimation.animation.AnimationHandler.DurationScaleChangeListener33;
import androidx.dynamicanimation.animation.DynamicAnimation;
import defpackage.g9;
import defpackage.gi0;
import defpackage.h7;
import defpackage.hv1;
import defpackage.jj1;
import defpackage.qf;
import defpackage.x10;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class DynamicAnimation<T extends DynamicAnimation<T>> implements h7 {
    public static final float MIN_VISIBLE_CHANGE_ALPHA = 0.00390625f;
    public static final float MIN_VISIBLE_CHANGE_PIXELS = 1.0f;
    public static final float MIN_VISIBLE_CHANGE_ROTATION_DEGREES = 0.1f;
    public static final float MIN_VISIBLE_CHANGE_SCALE = 0.002f;
    public float a;
    public float b;
    public boolean c;
    public final Object d;
    public final FloatPropertyCompat e;
    public boolean f;
    public float g;
    public float h;
    public long i;
    public float j;
    public final ArrayList k;
    public final ArrayList l;
    public AnimationHandler m;
    public static final ViewProperty TRANSLATION_X = new f("translationX");
    public static final ViewProperty TRANSLATION_Y = new g("translationY");
    public static final ViewProperty TRANSLATION_Z = new h("translationZ");
    public static final ViewProperty SCALE_X = new i("scaleX");
    public static final ViewProperty SCALE_Y = new j("scaleY");
    public static final ViewProperty ROTATION = new k(Key.ROTATION);
    public static final ViewProperty ROTATION_X = new l("rotationX");
    public static final ViewProperty ROTATION_Y = new m("rotationY");
    public static final ViewProperty X = new n("x");
    public static final ViewProperty Y = new a("y");
    public static final ViewProperty Z = new b("z");
    public static final ViewProperty ALPHA = new c("alpha");
    public static final ViewProperty SCROLL_X = new d("scrollX");
    public static final ViewProperty SCROLL_Y = new e("scrollY");

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface OnAnimationEndListener {
        void a(float f, boolean z);
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface OnAnimationUpdateListener {
        void d(float f);
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static abstract class ViewProperty extends FloatPropertyCompat<View> {
    }

    public DynamicAnimation(Object obj, FloatPropertyCompat floatPropertyCompat) {
        this.a = qf.HUE_RED;
        this.b = Float.MAX_VALUE;
        this.c = false;
        this.f = false;
        this.g = Float.MAX_VALUE;
        this.h = -Float.MAX_VALUE;
        this.i = 0L;
        this.k = new ArrayList();
        this.l = new ArrayList();
        this.d = obj;
        this.e = floatPropertyCompat;
        if (floatPropertyCompat == ROTATION || floatPropertyCompat == ROTATION_X || floatPropertyCompat == ROTATION_Y) {
            this.j = 0.1f;
            return;
        }
        if (floatPropertyCompat == ALPHA) {
            this.j = 0.00390625f;
        } else if (floatPropertyCompat == SCALE_X || floatPropertyCompat == SCALE_Y) {
            this.j = 0.002f;
        } else {
            this.j = 1.0f;
        }
    }

    public final void a(boolean z) {
        ArrayList arrayList;
        int i = 0;
        this.f = false;
        AnimationHandler animationHandler = getAnimationHandler();
        animationHandler.a.remove(this);
        ArrayList arrayList2 = animationHandler.b;
        int iIndexOf = arrayList2.indexOf(this);
        if (iIndexOf >= 0) {
            arrayList2.set(iIndexOf, null);
            animationHandler.f = true;
        }
        this.i = 0L;
        this.c = false;
        while (true) {
            arrayList = this.k;
            if (i >= arrayList.size()) {
                break;
            }
            if (arrayList.get(i) != null) {
                ((OnAnimationEndListener) arrayList.get(i)).a(this.b, z);
            }
            i++;
        }
        for (int size = arrayList.size() - 1; size >= 0; size--) {
            if (arrayList.get(size) == null) {
                arrayList.remove(size);
            }
        }
    }

    public T addEndListener(OnAnimationEndListener onAnimationEndListener) {
        ArrayList arrayList = this.k;
        if (!arrayList.contains(onAnimationEndListener)) {
            arrayList.add(onAnimationEndListener);
        }
        return this;
    }

    public T addUpdateListener(OnAnimationUpdateListener onAnimationUpdateListener) {
        if (isRunning()) {
            gi0.i("Error: Update listeners must be added beforethe animation.");
            return null;
        }
        ArrayList arrayList = this.l;
        if (!arrayList.contains(onAnimationUpdateListener)) {
            arrayList.add(onAnimationUpdateListener);
        }
        return this;
    }

    public final void b(float f) {
        ArrayList arrayList;
        this.e.setValue(this.d, f);
        int i = 0;
        while (true) {
            arrayList = this.l;
            if (i >= arrayList.size()) {
                break;
            }
            if (arrayList.get(i) != null) {
                ((OnAnimationUpdateListener) arrayList.get(i)).d(this.b);
            }
            i++;
        }
        for (int size = arrayList.size() - 1; size >= 0; size--) {
            if (arrayList.get(size) == null) {
                arrayList.remove(size);
            }
        }
    }

    public abstract void c(float f);

    public void cancel() {
        if (!getAnimationHandler().e.m()) {
            throw new AndroidRuntimeException("Animations may only be canceled from the same thread as the animation handler");
        }
        if (this.f) {
            a(true);
        }
    }

    public abstract boolean d(long j);

    @Override // defpackage.h7
    public boolean doAnimationFrame(long j) {
        long j2 = this.i;
        if (j2 == 0) {
            this.i = j;
            b(this.b);
            return false;
        }
        long j3 = j - j2;
        this.i = j;
        float durationScale = getAnimationHandler().getDurationScale();
        boolean zD = d(durationScale == qf.HUE_RED ? hv1.NodeLinkMask : (long) (j3 / durationScale));
        float fMin = Math.min(this.b, this.g);
        this.b = fMin;
        float fMax = Math.max(fMin, this.h);
        this.b = fMax;
        b(fMax);
        if (zD) {
            a(false);
        }
        return zD;
    }

    public AnimationHandler getAnimationHandler() {
        AnimationHandler animationHandler = this.m;
        if (animationHandler != null) {
            return animationHandler;
        }
        ThreadLocal threadLocal = AnimationHandler.g;
        if (threadLocal.get() == null) {
            threadLocal.set(new AnimationHandler(new g9((byte) 2)));
        }
        return (AnimationHandler) threadLocal.get();
    }

    public float getMinimumVisibleChange() {
        return this.j;
    }

    public FrameCallbackScheduler getScheduler() {
        AnimationHandler animationHandler = this.m;
        if (animationHandler != null) {
            return animationHandler.e;
        }
        ThreadLocal threadLocal = AnimationHandler.g;
        if (threadLocal.get() == null) {
            threadLocal.set(new AnimationHandler(new g9((byte) 2)));
        }
        return ((AnimationHandler) threadLocal.get()).e;
    }

    public boolean isRunning() {
        return this.f;
    }

    public void removeEndListener(OnAnimationEndListener onAnimationEndListener) {
        ArrayList arrayList = this.k;
        int iIndexOf = arrayList.indexOf(onAnimationEndListener);
        if (iIndexOf >= 0) {
            arrayList.set(iIndexOf, null);
        }
    }

    public void removeUpdateListener(OnAnimationUpdateListener onAnimationUpdateListener) {
        ArrayList arrayList = this.l;
        int iIndexOf = arrayList.indexOf(onAnimationUpdateListener);
        if (iIndexOf >= 0) {
            arrayList.set(iIndexOf, null);
        }
    }

    public T setMaxValue(float f) {
        this.g = f;
        return this;
    }

    public T setMinValue(float f) {
        this.h = f;
        return this;
    }

    public T setMinimumVisibleChange(float f) {
        if (f <= qf.HUE_RED) {
            jj1.h("Minimum visible change must be positive.");
            return null;
        }
        this.j = f;
        c(f * 0.75f);
        return this;
    }

    public void setScheduler(FrameCallbackScheduler frameCallbackScheduler) {
        AnimationHandler animationHandler = this.m;
        if (animationHandler == null || animationHandler.e != frameCallbackScheduler) {
            if (this.f) {
                throw new AndroidRuntimeException("Animations are still running and the animationhandler should not be set at this timming");
            }
            this.m = new AnimationHandler(frameCallbackScheduler);
        }
    }

    public T setStartValue(float f) {
        this.b = f;
        this.c = true;
        return this;
    }

    public T setStartVelocity(float f) {
        this.a = f;
        return this;
    }

    public void start() {
        if (!getAnimationHandler().e.m()) {
            throw new AndroidRuntimeException("Animations may only be started on the same thread as the animation handler");
        }
        boolean z = this.f;
        if (z || z) {
            return;
        }
        this.f = true;
        if (!this.c) {
            this.b = this.e.getValue(this.d);
        }
        float f = this.b;
        if (f > this.g || f < this.h) {
            jj1.h("Starting value need to be in between min value and max value");
            return;
        }
        AnimationHandler animationHandler = getAnimationHandler();
        ArrayList arrayList = animationHandler.b;
        if (arrayList.size() == 0) {
            animationHandler.e.l(animationHandler.d);
            if (Build.VERSION.SDK_INT >= 33) {
                animationHandler.mDurationScale = ValueAnimator.getDurationScale();
                AnimationHandler.DurationScaleChangeListener durationScaleChangeListener33 = animationHandler.mDurationScaleChangeListener;
                if (durationScaleChangeListener33 == null) {
                    durationScaleChangeListener33 = animationHandler.new DurationScaleChangeListener33();
                    animationHandler.mDurationScaleChangeListener = durationScaleChangeListener33;
                }
                durationScaleChangeListener33.register();
            }
        }
        if (arrayList.contains(this)) {
            return;
        }
        arrayList.add(this);
    }

    public DynamicAnimation(FloatValueHolder floatValueHolder) {
        this.a = qf.HUE_RED;
        this.b = Float.MAX_VALUE;
        this.c = false;
        this.f = false;
        this.g = Float.MAX_VALUE;
        this.h = -3.4028235E38f;
        this.i = 0L;
        this.k = new ArrayList();
        this.l = new ArrayList();
        this.d = null;
        this.e = new x10(floatValueHolder);
        this.j = 1.0f;
    }
}
