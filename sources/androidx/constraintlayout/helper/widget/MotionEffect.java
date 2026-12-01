package androidx.constraintlayout.helper.widget;

import android.content.Context;
import android.content.res.TypedArray;
import android.util.AttributeSet;
import androidx.constraintlayout.motion.widget.MotionHelper;
import defpackage.gi1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class MotionEffect extends MotionHelper {
    public static final int AUTO = -1;
    public static final int EAST = 2;
    public static final int NORTH = 0;
    public static final int SOUTH = 1;
    public static final String TAG = "FadeMove";
    public static final int WEST = 3;
    public float e;
    public int f;
    public int g;
    public int h;
    public int i;
    public boolean j;
    public int k;
    public int l;

    public MotionEffect(Context context, AttributeSet attributeSet) {
        super(context, attributeSet);
        this.e = 0.1f;
        this.f = 49;
        this.g = 50;
        this.h = 0;
        this.i = 0;
        this.j = true;
        this.k = -1;
        this.l = -1;
        f(context, attributeSet);
    }

    public final void f(Context context, AttributeSet attributeSet) {
        if (attributeSet != null) {
            TypedArray typedArrayObtainStyledAttributes = context.obtainStyledAttributes(attributeSet, gi1.MotionEffect);
            int indexCount = typedArrayObtainStyledAttributes.getIndexCount();
            for (int i = 0; i < indexCount; i++) {
                int index = typedArrayObtainStyledAttributes.getIndex(i);
                if (index == gi1.MotionEffect_motionEffect_start) {
                    int i2 = typedArrayObtainStyledAttributes.getInt(index, this.f);
                    this.f = i2;
                    this.f = Math.max(Math.min(i2, 99), 0);
                } else if (index == gi1.MotionEffect_motionEffect_end) {
                    int i3 = typedArrayObtainStyledAttributes.getInt(index, this.g);
                    this.g = i3;
                    this.g = Math.max(Math.min(i3, 99), 0);
                } else if (index == gi1.MotionEffect_motionEffect_translationX) {
                    this.h = typedArrayObtainStyledAttributes.getDimensionPixelOffset(index, this.h);
                } else if (index == gi1.MotionEffect_motionEffect_translationY) {
                    this.i = typedArrayObtainStyledAttributes.getDimensionPixelOffset(index, this.i);
                } else if (index == gi1.MotionEffect_motionEffect_alpha) {
                    this.e = typedArrayObtainStyledAttributes.getFloat(index, this.e);
                } else if (index == gi1.MotionEffect_motionEffect_move) {
                    this.l = typedArrayObtainStyledAttributes.getInt(index, this.l);
                } else if (index == gi1.MotionEffect_motionEffect_strict) {
                    this.j = typedArrayObtainStyledAttributes.getBoolean(index, this.j);
                } else if (index == gi1.MotionEffect_motionEffect_viewTransition) {
                    this.k = typedArrayObtainStyledAttributes.getResourceId(index, this.k);
                }
            }
            int i4 = this.f;
            int i5 = this.g;
            if (i4 == i5) {
                if (i4 > 0) {
                    this.f = i4 - 1;
                } else {
                    this.g = i5 + 1;
                }
            }
            typedArrayObtainStyledAttributes.recycle();
        }
    }

    @Override // androidx.constraintlayout.motion.widget.MotionHelper
    public final boolean isDecorator() {
        return true;
    }

    /* JADX WARN: Code duplicated, block: B:48:0x015c  */
    /* JADX WARN: Code duplicated, block: B:89:0x01c0  */
    /* JADX WARN: Code duplicated, block: B:91:0x01d0  */
    /* JADX WARN: Code duplicated, block: B:94:0x01da  */
    /* JADX WARN: Code duplicated, block: B:96:0x01e3  */
    /* JADX WARN: Code restructure failed: missing block: B:56:0x0180, code lost:
    
        if (r14 == defpackage.qf.HUE_RED) goto L59;
     */
    /* JADX WARN: Code restructure failed: missing block: B:67:0x0196, code lost:
    
        if (r14 == defpackage.qf.HUE_RED) goto L59;
     */
    /* JADX WARN: Code restructure failed: missing block: B:76:0x01a7, code lost:
    
        if (r15 == defpackage.qf.HUE_RED) goto L59;
     */
    @Override // androidx.constraintlayout.motion.widget.MotionHelper
    /*
        Code decompiled incorrectly, please refer to instructions dump.
        To view partially-correct code enable 'Show inconsistent code' option in preferences
    */
    public final void onPreSetup(androidx.constraintlayout.motion.widget.MotionLayout r23, java.util.HashMap r24) {
        /*
            Method dump skipped, instruction units count: 499
            To view this dump change 'Code comments level' option to 'DEBUG'
        */
        throw new UnsupportedOperationException("Method not decompiled: androidx.constraintlayout.helper.widget.MotionEffect.onPreSetup(androidx.constraintlayout.motion.widget.MotionLayout, java.util.HashMap):void");
    }

    public MotionEffect(Context context) {
        super(context);
        this.e = 0.1f;
        this.f = 49;
        this.g = 50;
        this.h = 0;
        this.i = 0;
        this.j = true;
        this.k = -1;
        this.l = -1;
    }

    public MotionEffect(Context context, AttributeSet attributeSet, int i) {
        super(context, attributeSet, i);
        this.e = 0.1f;
        this.f = 49;
        this.g = 50;
        this.h = 0;
        this.i = 0;
        this.j = true;
        this.k = -1;
        this.l = -1;
        f(context, attributeSet);
    }
}
