package androidx.transition;

import android.animation.Animator;
import android.content.Context;
import android.content.res.TypedArray;
import android.util.AttributeSet;
import android.view.View;
import android.view.ViewGroup;
import android.view.animation.AccelerateInterpolator;
import android.view.animation.DecelerateInterpolator;
import defpackage.aw1;
import defpackage.bw1;
import defpackage.cw1;
import defpackage.e72;
import defpackage.jj1;
import defpackage.wm3;
import java.lang.annotation.Retention;
import java.lang.annotation.RetentionPolicy;
import org.xmlpull.v1.XmlPullParser;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class Slide extends Visibility {
    public static final DecelerateInterpolator T = new DecelerateInterpolator();
    public static final AccelerateInterpolator U = new AccelerateInterpolator();
    public static final aw1 V = new aw1((byte) 0);
    public static final aw1 W = new aw1((byte) 1);
    public static final bw1 X = new bw1((byte) 0);
    public static final aw1 Y = new aw1((byte) 2);
    public static final aw1 Z = new aw1((byte) 3);
    public static final bw1 a0 = new bw1((byte) 1);
    public cw1 R;
    public int S;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    @Retention(RetentionPolicy.SOURCE)
    public @interface GravityFlag {
    }

    public Slide(Context context, AttributeSet attributeSet) {
        super(context, attributeSet);
        this.R = a0;
        this.S = 80;
        TypedArray typedArrayObtainStyledAttributes = context.obtainStyledAttributes(attributeSet, wm3.h);
        int iB = e72.b(typedArrayObtainStyledAttributes, (XmlPullParser) attributeSet, "slideEdge", 0, 80);
        typedArrayObtainStyledAttributes.recycle();
        setSlideEdge(iB);
    }

    @Override // androidx.transition.Visibility, androidx.transition.Transition
    public final void captureEndValues(TransitionValues transitionValues) {
        super.captureEndValues(transitionValues);
        int[] iArr = new int[2];
        transitionValues.view.getLocationOnScreen(iArr);
        transitionValues.values.put("android:slide:screenPosition", iArr);
    }

    @Override // androidx.transition.Visibility, androidx.transition.Transition
    public final void captureStartValues(TransitionValues transitionValues) {
        super.captureStartValues(transitionValues);
        int[] iArr = new int[2];
        transitionValues.view.getLocationOnScreen(iArr);
        transitionValues.values.put("android:slide:screenPosition", iArr);
    }

    public int getSlideEdge() {
        return this.S;
    }

    @Override // androidx.transition.Transition
    public final boolean isSeekingSupported() {
        return true;
    }

    @Override // androidx.transition.Visibility
    public final Animator onAppear(ViewGroup viewGroup, View view, TransitionValues transitionValues, TransitionValues transitionValues2) {
        if (transitionValues2 == null) {
            return null;
        }
        int[] iArr = (int[]) transitionValues2.values.get("android:slide:screenPosition");
        float translationX = view.getTranslationX();
        float translationY = view.getTranslationY();
        return r.a(view, transitionValues2, iArr[0], iArr[1], this.R.a(view, viewGroup), this.R.b(view, viewGroup), translationX, translationY, T, this);
    }

    @Override // androidx.transition.Visibility
    public final Animator onDisappear(ViewGroup viewGroup, View view, TransitionValues transitionValues, TransitionValues transitionValues2) {
        if (transitionValues == null) {
            return null;
        }
        int[] iArr = (int[]) transitionValues.values.get("android:slide:screenPosition");
        return r.a(view, transitionValues, iArr[0], iArr[1], view.getTranslationX(), view.getTranslationY(), this.R.a(view, viewGroup), this.R.b(view, viewGroup), U, this);
    }

    public void setSlideEdge(int i) {
        if (i == 3) {
            this.R = V;
        } else if (i == 5) {
            this.R = Y;
        } else if (i == 48) {
            this.R = X;
        } else if (i == 80) {
            this.R = a0;
        } else if (i == 8388611) {
            this.R = W;
        } else {
            if (i != 8388613) {
                jj1.h("Invalid slide direction");
                return;
            }
            this.R = Z;
        }
        this.S = i;
        SidePropagation sidePropagation = new SidePropagation();
        sidePropagation.setSide(i);
        setPropagation(sidePropagation);
    }

    public Slide(int i) {
        this.R = a0;
        this.S = 80;
        setSlideEdge(i);
    }

    public Slide() {
        this.R = a0;
        this.S = 80;
        setSlideEdge(80);
    }
}
