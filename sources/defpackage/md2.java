package defpackage;

import android.graphics.Rect;
import android.view.animation.Interpolator;
import androidx.constraintlayout.core.motion.utils.KeyCache;
import androidx.constraintlayout.motion.widget.MotionController;
import androidx.constraintlayout.motion.widget.ViewTransitionController;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class md2 {
    public final int a;
    public final int b;
    public final MotionController c;
    public final int d;
    public final ViewTransitionController f;
    public final Interpolator g;
    public float i;
    public float j;
    public final boolean m;
    public final KeyCache e = new KeyCache();
    public boolean h = false;
    public final Rect l = new Rect();
    public long k = System.nanoTime();

    public md2(ViewTransitionController viewTransitionController, MotionController motionController, int i, int i2, int i3, Interpolator interpolator, int i4, int i5) {
        this.m = false;
        this.f = viewTransitionController;
        this.c = motionController;
        this.d = i2;
        ArrayList arrayList = viewTransitionController.e;
        if (arrayList == null) {
            arrayList = new ArrayList();
            viewTransitionController.e = arrayList;
        }
        arrayList.add(this);
        this.g = interpolator;
        this.a = i4;
        this.b = i5;
        if (i3 == 3) {
            this.m = true;
        }
        this.j = i == 0 ? Float.MAX_VALUE : 1.0f / i;
        a();
    }

    public final void a() {
        boolean z = this.h;
        Interpolator interpolator = this.g;
        int i = this.a;
        int i2 = this.b;
        MotionController motionController = this.c;
        ViewTransitionController viewTransitionController = this.f;
        if (z) {
            long jNanoTime = System.nanoTime();
            long j = jNanoTime - this.k;
            this.k = jNanoTime;
            float interpolation = this.i - (((float) (j * 1.0E-6d)) * this.j);
            this.i = interpolation;
            if (interpolation < qf.HUE_RED) {
                this.i = qf.HUE_RED;
                interpolation = 0.0f;
            }
            if (interpolator != null) {
                interpolation = interpolator.getInterpolation(interpolation);
            }
            boolean zF = motionController.f(motionController.b, interpolation, jNanoTime, this.e);
            if (this.i <= qf.HUE_RED) {
                if (i != -1) {
                    motionController.getView().setTag(i, Long.valueOf(System.nanoTime()));
                }
                if (i2 != -1) {
                    motionController.getView().setTag(i2, null);
                }
                viewTransitionController.f.add(this);
            }
            if (this.i > qf.HUE_RED || zF) {
                viewTransitionController.a.invalidate();
                return;
            }
            return;
        }
        long jNanoTime2 = System.nanoTime();
        long j2 = jNanoTime2 - this.k;
        this.k = jNanoTime2;
        float interpolation2 = (((float) (j2 * 1.0E-6d)) * this.j) + this.i;
        this.i = interpolation2;
        if (interpolation2 >= 1.0f) {
            this.i = 1.0f;
            interpolation2 = 1.0f;
        }
        if (interpolator != null) {
            interpolation2 = interpolator.getInterpolation(interpolation2);
        }
        boolean zF2 = motionController.f(motionController.b, interpolation2, jNanoTime2, this.e);
        if (this.i >= 1.0f) {
            if (i != -1) {
                motionController.getView().setTag(i, Long.valueOf(System.nanoTime()));
            }
            if (i2 != -1) {
                motionController.getView().setTag(i2, null);
            }
            if (!this.m) {
                viewTransitionController.f.add(this);
            }
        }
        if (this.i < 1.0f || zF2) {
            viewTransitionController.a.invalidate();
        }
    }

    public final void b() {
        this.h = true;
        int i = this.d;
        if (i != -1) {
            this.j = i == 0 ? Float.MAX_VALUE : 1.0f / i;
        }
        this.f.a.invalidate();
        this.k = System.nanoTime();
    }
}
